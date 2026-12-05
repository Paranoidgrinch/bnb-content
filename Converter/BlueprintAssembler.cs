using RogueDeck.Core.Combat;
using RogueDeck.Run;
using RogueDeck.Scenario.Authoring;

namespace BnbContent.Converter;

// Assembles the full RunBlueprint: every mapped section, the act's MAP RULES (the engine generates a fresh
// layout per run), the character roster, the presentation manifest. One call, deterministic per seed.
public static class BlueprintAssembler
{
    // The GAME's title. Which act the player is in is the act's own NameKey ("Act I: The Old City Offices",
    // "Act II: The Endless Archives"), carried per act in RunBlueprint.Acts — a run crosses more than one, so
    // the title cannot name one of them.
    public const string GameTitle = "Bureaucrats & Broomsticks";

    public static RunBlueprint Build(BabData data, int seed, bool tuned = true)
    {
        // One set of card pools and one set of map rules PER ACT, each drawing only from its own act. The run
        // is one walk across all of them: the engine lays every act out at run start (RunSetup.BuildActPlan,
        // its own seed per act) and advances by itself when an act's boss falls.
        var pools = data.Acts.ToDictionary(a => a.Act, a => ConversionPools.Build(a.Act));
        Relics.ModifierRelics.UsePools(pools);
        // The events an act AUTHORS (Act I's fifteen), built before its map so the map can draw from them.
        var authored = data.Acts.ToDictionary(
            a => a.Act, a => Events.AuthoredEvents.For(a.Act, pools[a.Act], new Random(seed + a.Act)));
        var maps = data.Acts
            .Select((act, index) =>
                (Act: act, Map: MapSpecBuilder.Build(data, pools[act.Act], seed + index, act,
                    authored[act.Act])))
            .ToList();

        // Only enemies an encounter actually fields contribute action definitions.
        var referencedEnemies = data.Encounters.SelectMany(e => e.Enemies).ToHashSet();
        var enemies = data.Enemies.Where(e => referencedEnemies.Contains(e.Id)).ToList();
        var enemiesById = data.Enemies.ToDictionary(e => e.Id);

        // Every door in the game is authored now — the ported v2 event JSON is gone, and with it the mapper
        // that converted it. What is left here is the act's own fifteen plus the furniture its map builds
        // (the waiting room, the treasure rooms), each offering what its OWN act offers.
        var events = new Dictionary<string, EventScript>();
        foreach (var authoredEvent in authored.Values.SelectMany(e => e))
            events[authoredEvent.Id] = authoredEvent.Script;
        foreach (var (_, actMap) in maps)
            foreach (var (id, script) in actMap.Events)
                events[id] = script;
        // The encounter trial's stage packages (EncounterTrial): stops only its own walk ever reaches.
        foreach (var (id, script) in EncounterTrial.Events(data, pools))
            events[id] = script;

        // The Bureaucrat's start: the rebuilt one's (his starter, his four forms and his desk) while the old pool is shelved.
        var start = Archived.Bureaucrat
            ? Bureaucrat.BuCharacter.Start
            : new RunStart
            {
                HeroName = data.Bureaucrat.Name,
                MaxHealth = data.Bureaucrat.MaxHp,
                StartingHealth = data.Bureaucrat.MaxHp,
                Resources = new Dictionary<string, int> { [StandardRunIds.Gold.Value] = 0 },
                Deck = data.Bureaucrat.StartingDeck.Select(id => new CardDefinitionId(id)).ToList(),
            };

        var blueprint = new RunBlueprint(
            start.Deck.ToList(),
            events,
            data.Encounters.Select(e => EncounterMapper.Map(e, enemiesById, data.Bureaucrat.StartingEnergy)).ToList(),
            // The authored pool and nothing else. The ported v2 cards used to ride along here because the
            // ported events named some of them; those events were replaced act by act, and on 2026-09-10 the
            // document was checked for what still reached the leftovers — nothing did, in any pool, event,
            // encounter, reward or card program. A card the game cannot deal is not content, it is noise in
            // every list that counts cards.
            [
                .. Cards.FinalCards.Compile(),
                // The events' temporary cards: never dealt into a deck, only pushed into a fight.
                .. Events.ActOneEventObjects.Compile(), .. Events.ActTwoEventObjects.Compile(),
                .. ActThree.GivenCards(),
                // The Act-IV elites' offers: two boundaries and three seals, never dealt into a deck.
                .. ActFour.EliteCards(),
                // …and the bosses' own: the Architect's blueprints, the Lady's four seals.
                .. ActFour.BossCards(),
                .. ActFour.CutCards(),
                // …and Act V's: the reed sheets the First Tablet lays in hand.
                .. ActFive.GivenCards(),
                .. Relics.ActThreeBossRelicCards.All(),
                .. Relics.ActFourBossRelicCards.All(),
                DeputyUndersecretary.ReviewCard(),
                .. QueueCommissioner.Cards(), .. LordSealkeeper.Cards(), .. MunicipalDragon.Cards(),
                .. LivingCharter.Cards(), .. ActTwo.FightCards(),
                // The Hedge Witch's cards and her two actions (Witch/, plan W1). Appended LAST, so nothing the
                // Bureaucrat's game reads moves.
                .. Witch.WitchCards.Compile(),
                .. Witch.WitchActions.All(),
                // The Sorcerer's Apprentice's cards and his five wand actions (Apprentice/), after hers, while he is
                // not shelved (Archived).
                .. Archived.WithApprentice(() => Apprentice.ApprenticeCards.Compile()),
                .. Archived.WithApprentice(() => Apprentice.ApprenticeWand.All()),
                // …or, in his place, the rebuilt Apprentice's (Zauberlehrling/).
                .. Archived.WithZauberlehrling(() => Zauberlehrling.ZlCards.Compile()),
                // The Lieutenant's cards (Lieutenant/), after his.
                .. Lieutenant.LieutenantCards.Compile(),
                // Wê's cards and his action, Take Wing (We/), after hers.
                .. We.WeCards.Compile(),
                We.WeKeywords.TakeWing(),
            ],
            EnemyMapper.MapActions(enemies).ToList(),
            // The act's map is GENERATED per run from MapGeneration below; the authored map stays empty.
            new RunMap([]))
        {
            // A PARTY'S FIGHTS (multiplayer): each hero beyond the first adds three quarters of every enemy's
            // health, and an enemy picks its hero at random each round — shown on its intent before it acts — so
            // no seat is always the one standing in front.
            Balance = new BalanceManifest { PartyEnemyHealthPerExtraMember = 0.75, PartyEnemyTargeting = "Random" },
            // The first act's rules stay on the blueprint as well: they are the fallback for anything that asks
            // a document for "the" map (and what a one-act reader sees), while Acts below is what a run walks.
            MapGeneration = maps[0].Map.Spec,
            // …and its strategic twin beside it, for the same reason and with the same reach: a document that
            // carries only one of the two would offer a generator choice it cannot honour (plan §2.3 — the
            // switch is a property of the DOCUMENT, not an argument the caller picks).
            StrategicMapGeneration = maps[0].Map.Strategic,
            Acts = maps
                .Select(m => new RunAct(m.Act.Id, m.Map.Spec, NameKey: m.Act.Name)
                {
                    StrategicMapGeneration = m.Map.Strategic,
                    // ── THE GATES OF AN ACT PUT THE BODY BACK TOGETHER ───────────────────────────────────
                    // Whatever the last act cost, the next one begins whole. It is a design decision and it
                    // is worth naming both halves of what it buys:
                    //
                    //   FOR THE PLAYER — an act is a chapter with its own arc rather than a tax on the one
                    //   before it. A boss fought at four health stops being a fight and starts being a
                    //   verdict passed three rooms earlier, and a run that limps into act three at nine
                    //   health was decided in act two by nothing the player can still answer.
                    //
                    //   FOR EVERY MEASUREMENT WE TAKE — it makes the run DECOMPOSABLE. Health is the one
                    //   number that ties act four's difficulty to act one's luck; cut it at the gates and
                    //   each act can be asked about on its own, and what crosses the boundary is only the
                    //   deck, the relics and the purse. That is the difference between a search that
                    //   multiplies across five acts and one that adds.
                    //
                    // ⚠ ACT I RECEIVES IT TOO, and receives nothing: a run starts at full health, so healing
                    // the missing none is a no-op. The rule is stated for every act rather than for "every
                    // act but the first", because the second phrasing is the kind nobody remembers.
                    //
                    // ⚠ ACT V TOO — the gauntlet of three bosses. Its design says no healing BETWEEN them
                    // (BnB Boss Master §Act V), which this does not touch: it opens the doors at full and
                    // then hands out nothing until the end. "The build that enters is the build that must
                    // win" reads better when the build enters whole.
                    Opening =
                    [
                        new ComputedHealRunEffect(RunExpr.MissingHealth),
                        // The city's Dragon takes its fees after the fight; the collector is opened with the city.
                        .. m.Act.Act == 1
                            ? [new InstallProgramByIdRunEffect(new RunProgramSourceId(MunicipalDragon.FeesProgramId)),
                               new InstallProgramByIdRunEffect(new RunProgramSourceId(EncounterPassives.SignpostSpoilsProgramId))]
                            : Array.Empty<IRunEffectRequest>(),
                        // …and the Green Docket's Toll Frog pays out what it spits.
                        .. m.Act.Act == 3
                            ? [new InstallProgramByIdRunEffect(new RunProgramSourceId(ActThree.FrogSpoilsProgramId))]
                            : Array.Empty<IRunEffectRequest>(),
                        // …and the Labyrinth's ledgers: Feathers carried, and what the tomb counts as taken.
                        .. m.Act.Act == 4
                            ? ActFour.CutProgramIds().Select(id =>
                                (IRunEffectRequest)new InstallProgramByIdRunEffect(new RunProgramSourceId(id))).ToArray()
                            : Array.Empty<IRunEffectRequest>(),
                    ],
                })
                .ToList(),
            Statuses = RuleTexts.Apply(
            [
                .. StatusMapper.Map("statuses", data.Statuses),
                .. Cards.FinalCards.Statuses(),
                .. Relics.FinalRelics.Statuses(),
                .. PassiveStatuses.All(),
                .. AmbushFooting.All(),
                .. ActTwo.All(),
                .. Testator.Statuses(),
                .. ActThree.All(),
                .. ActFour.All(),
                .. ActFive.All(),
                .. Events.ActOneEventObjects.Statuses(), .. Events.ActTwoEventObjects.Statuses(),
                .. Events.ActThreeEventObjects.Statuses(),
                .. Witch.WitchKeywords.All(), .. Witch.WitchRules.All(), .. Witch.WitchRelics.Statuses(),
                .. Archived.WithApprentice(() => Apprentice.ApprenticeKeywords.All()),
                .. Archived.WithZauberlehrling(() => Zauberlehrling.ZlKeywords.All()),
                .. Archived.WithZauberlehrling(() => Zauberlehrling.ZlRelics.Statuses()),
                .. Lieutenant.LieutenantKeywords.All(),
                .. We.WeKeywords.All(), .. We.WeRites.All(), .. We.WeRelics.Statuses(),
            ]),
            // The Apprentice's wand: who carries one, and every number it works with (Apprentice/ApprenticeWand).
            // No wand at all while he is shelved: nobody else carries one.
            Wand = Archived.Apprentice ? null : Apprentice.ApprenticeWand.Rules,
            // The rebuilt Apprentice's line of brooms (Zauberlehrling/ZlKeywords): who carries one and its numbers.
            Brooms = Archived.Apprentice ? Zauberlehrling.ZlKeywords.Rules : null,
            // The rebuilt Bureaucrat's desk (Bureaucrat/BuKeywords): who keeps one, and how his rites and relics bend it.
            Forms = Archived.Bureaucrat ? Bureaucrat.BuKeywords.Rules : null,
            // ONLY THE AUTHORED POOLS SHIP. Until 2026-09-10 every ported v2 relic whose id did not meet a
            // final one shipped alongside them — 47 of them — because the ported events granted some by
            // name. Nothing does any more: every faucet in the game (elite, boss, mimic, treasure, shop, the
            // three markets and the events that award "a random relic") draws from a final pool, so the old
            // definitions are dead weight that the relic shelf would have had to draw a frame for.
            Relics = [.. Relics.FinalRelics.Compile()],
            Shops = maps.SelectMany(m => m.Map.Shops).ToDictionary(e => e.Key, e => e.Value),
            // What the authored events promise for AFTER a fight. The bodies live here once; the events that
            // hand them out name them (fx.installProgramById).
            // Every act's promise bodies in one dictionary. An act's programs are its OWN — the extra card
            // reward draws from the act's pool — so a run that walks them all carries every set, under names
            // that say which act made the promise.
            Programs = AuthoredPrograms(pools),
            Start = start,
            // The roster: the Bureaucrat first (the default every older save is read as), each with what is
            // offered to it alone — the Bureaucrat's own reward cards and relics, the Witch's cards (plan C1/W1).
            // Each but the Lieutenant is locked until earned (CharacterUnlocks), and each learns from a lesson of
            // its own: the same three rooms, walked as that character.
            Characters =
            [
                new RunCharacter(data.Bureaucrat.Id, start, UnlockFlag: CharacterUnlocks.FlagOf(data.Bureaucrat.Id),
                    Exclusive: BureaucratExclusive()),
                Witch.WitchCharacter.Roster() with
                {
                    UnlockFlag = CharacterUnlocks.FlagOf(Witch.WitchCharacter.Id),
                    Tutorial = Tutorial.Build(maps[0].Map.Spec, Tutorial.WitchLearner(Witch.WitchCharacter.Start)),
                },
                .. Archived.WithApprentice(() => new[]
                {
                    Apprentice.ApprenticeCharacter.Roster() with
                    {
                        UnlockFlag = CharacterUnlocks.FlagOf(Apprentice.ApprenticeCharacter.Id),
                        Tutorial = Tutorial.Build(maps[0].Map.Spec, Apprentice.ApprenticeCharacter.Start),
                    },
                }),
                .. Archived.WithZauberlehrling(() => new[]
                {
                    Zauberlehrling.ZlCharacter.Roster() with
                    {
                        UnlockFlag = CharacterUnlocks.FlagOf(Zauberlehrling.ZlCharacter.Id),
                        Tutorial = Tutorial.Build(maps[0].Map.Spec, Zauberlehrling.ZlCharacter.Start),
                    },
                }),
                Lieutenant.LieutenantCharacter.Roster() with
                {
                    Tutorial = Tutorial.Build(maps[0].Map.Spec, Tutorial.LieutenantLearner(Lieutenant.LieutenantCharacter.Start)),
                },
                We.WeCharacter.Roster() with
                {
                    UnlockFlag = CharacterUnlocks.FlagOf(We.WeCharacter.Id),
                    Tutorial = Tutorial.Build(maps[0].Map.Spec, We.WeCharacter.Start),
                },
            ],
            // The Bureaucrat's tutorial: three city rooms in a fixed order, realised from the city's own rules.
            Tutorial = Tutorial.Build(maps[0].Map.Spec, start),
            // Victory now means the WHOLE run — the city and the archives behind it. (The engine's meta rules
            // key off the run's result; a per-act flag would need an act-completed hook that is not data yet.)
            MetaRules = [new MetaRule([RunResult.Victory], [new SetMetaFlag("bnb.run.cleared")])],
            Presentation = BuildPresentation(
                data, enemies, [.. authored.Values.SelectMany(e => e)],
                EncounterTrial.Extra(data, maps.ToDictionary(m => m.Act.Act, m => m.Map.Spec), Lieutenant.LieutenantCharacter.Start)),
        };

        // …and then let anything the manifest did not name explain itself from its own rules text.
        blueprint = blueprint with { Presentation = WithEveryCard(blueprint.Presentation, blueprint.Cards) };
        // The Witch's action says what it is, and carries what the pot can make — every Brew's name and effect and
        // the Hidden Recipes with their clues — so the pot can say what it is about to make (Witch/WitchRecipes).
        blueprint = blueprint with
        {
            Presentation = blueprint.Presentation with
            {
                Cards = new Dictionary<string, EntityPresentation>(blueprint.Presentation.Cards, StringComparer.Ordinal)
                {
                    [Witch.WitchActions.AddIngredient] = new()
                    {
                        Art = $"cards/{Witch.WitchActions.AddIngredient}.png",
                        FlavorText = blueprint.Cards.First(c => c.Id == Witch.WitchActions.AddIngredient).DescriptionKey,
                        Tags = ["action"],
                        Extra = new Dictionary<string, string>(Witch.WitchRecipes.Presentation(), StringComparer.Ordinal),
                    },
                },
            },
        };
        // …and so do the Apprentice's five wand actions.
        var withWand = new Dictionary<string, EntityPresentation>(blueprint.Presentation.Cards, StringComparer.Ordinal);
        foreach (var id in Archived.WithApprentice(() => Apprentice.ApprenticeWand.Actions))
            withWand[id] = new EntityPresentation
            {
                Art = $"cards/{id}.png",
                FlavorText = blueprint.Cards.First(c => c.Id == id).DescriptionKey,
                Tags = ["action"],
            };
        blueprint = blueprint with { Presentation = blueprint.Presentation with { Cards = withWand } };
        // …and where the archive shelves each card and relic (ArchiveSections).
        var annotated = ArchiveSections.Annotate(blueprint);
        // The general cards' wand parts (their "Wand:" lines and imprints) only while the Apprentice is not shelved.
        var cooked = Witch.WitchFamilies.Mark(ArchiveSections.MarkUncookable(blueprint, annotated));
        var finished = blueprint with
        {
            Presentation = Archived.Apprentice ? annotated : Apprentice.ApprenticeProxies.Describe(annotated),
            Cards = Cards.CardAuthoring.MarkFleeting(Archived.Apprentice ? cooked : Apprentice.ApprenticeProxies.Mark(cooked)),
        };
        // …and, last, how hard each act hits (ActTuning). `tuned: false` is the document as AUTHORED — what the
        // mechanics tests pin, number for number; the shipped game is tuned.
        finished = ShortTexts(finished, data.CardTexts);
        return tuned ? ActTuning.ApplyApprenticeDamage(ActTuning.Apply(finished, data)) : finished;
    }

    // A shelved character's face leaves the roster's presentation with it (Archived), and the rebuilt Apprentice's
    // takes its place under the same id.
    private static Dictionary<string, EntityPresentation> Unshelved(Dictionary<string, EntityPresentation> characters)
    {
        if (Archived.Apprentice)
            characters[Zauberlehrling.ZlCharacter.Id] = new()
            {
                Art = $"characters/{Zauberlehrling.ZlCharacter.Id}.png",
                FlavorText = "Woke the brooms with half a spell, and cannot remember the word that stops them.",
            };
        return characters;
    }

    // THE SHORT CARD TEXTS (source-data/cards/card_texts.json, playtest 3 F1) replace a card's description and the
    // words on its face. Applied last, after everything that reads a card's text to build something else.
    private static RunBlueprint ShortTexts(RunBlueprint blueprint, IReadOnlyDictionary<string, string> texts)
    {
        if (texts.Count == 0)
            return blueprint;
        var faces = new Dictionary<string, EntityPresentation>(blueprint.Presentation.Cards, StringComparer.Ordinal);
        foreach (var (id, text) in texts)
            if (faces.TryGetValue(id, out var face))
                faces[id] = face with { FlavorText = text };
        return blueprint with
        {
            Cards = [.. blueprint.Cards.Select(c => texts.TryGetValue(c.Id, out var text) ? c with { DescriptionKey = text } : c)],
            Presentation = blueprint.Presentation with { Cards = faces },
        };
    }

    // What only the Bureaucrat may be offered: the Bureaucrat's own reward cards (every act, upgrades included) and the
    // relics written for him.
    private static IReadOnlyList<string> BureaucratExclusive() => Archived.Bureaucrat ? Bureaucrat.BuCharacter.Exclusive :
    [
        .. Cards.FinalCards.CharacterPool(5).SelectMany(c => new[] { c.Id, c.Id + "+" }),
        .. Relics.FinalRelics.All().Where(r => r.Eligibility == Relics.RelicAuthoring.Eligibility.Bureaucrat)
            .Select(r => r.Id),
    ];

    // Every authored run program the document ships: the bodies an event installs by name.
    private static IReadOnlyDictionary<string, ITriggeredRunEffectDefinition>? AuthoredPrograms(
        IReadOnlyDictionary<int, ConversionPools> pools)
    {
        var programs = new Dictionary<string, ITriggeredRunEffectDefinition>
        {
            [MunicipalDragon.FeesProgramId] = MunicipalDragon.FeesProgram(),
            [EncounterPassives.SignpostSpoilsProgramId] = EncounterPassives.SignpostSpoilsProgram(),
            [ActThree.FrogSpoilsProgramId] = ActThree.FrogSpoilsProgram(),
        };
        foreach (var (id, program) in ActFour.CutPrograms())
            programs[id] = program;
        if (pools.TryGetValue(Events.ActOneEvents.Act, out var actOne))
            foreach (var (id, body) in Events.ActOneEventPrograms.All(actOne))
                programs[id] = body;
        if (pools.TryGetValue(Events.ActTwoEvents.Act, out var actTwo))
            foreach (var (id, body) in Events.ActTwoEventPrograms.All(actTwo))
                programs[id] = body;
        if (pools.TryGetValue(Events.ActThreeEvents.Act, out var actThree))
            foreach (var (id, body) in Events.ActThreeEventPrograms.All(actThree))
                programs[id] = body;
        if (pools.TryGetValue(Events.ActFourEvents.Act, out var actFour))
            foreach (var (id, body) in Events.ActFourEventPrograms.All(actFour))
                programs[id] = body;
        return programs;
    }

    // Anything the document ships that the manifest above did not name explains itself from its OWN
    // DescriptionKey. That is what the encounter-given cards have — a Notice, a Clause, a Fragment, a boss's
    // action card — and they are the cards a player meets without warning, so they are the last ones that
    // should reach the hand unexplained.
    private static PresentationManifest WithEveryCard(PresentationManifest manifest, IReadOnlyList<CardData> cards)
    {
        var byId = new Dictionary<string, EntityPresentation>(manifest.Cards, StringComparer.Ordinal);
        foreach (var card in cards)
        {
            if (byId.TryGetValue(card.Id, out var known) && !string.IsNullOrWhiteSpace(known.FlavorText))
                continue;
            if (string.IsNullOrWhiteSpace(card.DescriptionKey))
                continue;
            byId[card.Id] = new EntityPresentation
            {
                Art = $"cards/{card.Id.TrimEnd('+')}.png",
                FlavorText = card.DescriptionKey,
                Tags = [.. card.Tags.Select(t => t.value)],
            };
        }
        return manifest with { Cards = byId };
    }

    private static PresentationManifest BuildPresentation(
        BabData data, IReadOnlyList<BabEnemy> enemies, IReadOnlyList<Events.BnbEvent> authored,
        IEnumerable<KeyValuePair<string, string>> trials)
    {
        // Worked out once over all 294 encounters, not once per body.
        var enemyRoles = EnemyRole.Of(data);
        return new()
        {
            Cards = Cards.FinalCards.All().Concat(Witch.WitchCards.All()).Concat(Archived.WithApprentice(() => Apprentice.ApprenticeCards.All()))
                .Concat(Archived.WithZauberlehrling(() => Zauberlehrling.ZlCards.All()))
                .Concat(Lieutenant.LieutenantCards.All()).Concat(We.WeCards.All()).ToDictionary(
                c => c.Id,
                c => new EntityPresentation
                {
                    // An improvement changes what a card DOES, not what it is a picture of: `levy_stamp+`
                    // draws `levy_stamp.png`, and no file name in this game carries a `+`.
                    Art = $"cards/{c.Id.TrimEnd('+')}.png",
                    // The engine has no rules-text renderer: a card's ability text IS presentation, and
                    // this is what both UIs show on a reward or in the hand.
                    FlavorText = c.RulesText,
                    Rarity = c.Rarity,
                    Tags = c.AllTags.ToList(),
                }),
            // One entry per relic the document actually ships, which since 2026-09-10 is the authored pools
            // and nothing else. `Art` is the file the frontend looks for and the id IS the name of it.
            Relics = Relics.FinalRelics.All().ToDictionary(
                r => r.Id,
                r => new EntityPresentation
                {
                    Art = $"relics/{r.Id}.png",
                    FlavorText = r.Text,
                    Rarity = r.Rarity.ToString().ToLowerInvariant(),
                    // WHICH POOL A RELIC CAME FROM IS A LOOK, NOT A RULE. The visual canon does not describe
                    // relics one by one and then a border: it fixes ONE frame per pool (§10.4 "Pool frames and
                    // color identity" — normal slate, shop copper, event pale violet, boss dark purple and
                    // antique gold; the elite canon §2 adds the plainer boss frame the elites and the mimic
                    // wear), so a shelf of relics is read by pool before a single object on it is recognised.
                    // `Frame` is the contract's own slot for exactly that ("card-frame / border style"), the
                    // engine ignores it, and the pool name is the value because the pool IS the frame here.
                    Frame = r.Pool.ToString().ToLowerInvariant(),
                    Tags = [],
                }),
            Statuses = data.Statuses
                .ToDictionary(
                    s => s.Id,
                    s => new EntityPresentation
                    {
                        Icon = $"statuses/{s.Id}.png",
                        FlavorText = s.Description,
                        Tags = LogOnlyStatuses.Ids.Contains(s.Id) ? [.. s.Tags ?? [], LogOnlyStatuses.Tag] : s.Tags ?? [],
                    })
                // …and the phase markers, which are authored rather than ported and so had no entry at all.
                // A frontend cannot tell "the boss is in its second phase" from "the boss has 3 Paperwork" by
                // looking at either — the status has to say which it is, and this is where it says it.
                .Concat(BossPhases.Markers.Select(id => KeyValuePair.Create(
                    id, new EntityPresentation { Tags = [BossPhases.PhaseTag] })))
                // …and the log-only statuses that are authored here rather than ported (LogOnlyStatuses).
                // (The wand's tag goes with the Apprentice while he is shelved: Archived.)
                .Concat(LogOnlyStatuses.Ids.Where(id => data.Statuses.All(s => s.Id != id))
                    .Where(id => !(Archived.Apprentice && id == Apprentice.ApprenticeKeywords.Wand)).Select(id => KeyValuePair.Create(
                    id, new EntityPresentation { Tags = [LogOnlyStatuses.Tag] })))
                // …and Act V's live rule-area statuses (the decree and the moon, now and next), which are phases too:
                // their tags are merged, not replaced.
                .Concat(ActFive.LiveStatuses().Select(id => KeyValuePair.Create(
                    id, new EntityPresentation { Tags = [ActFive.LiveTag] })))
                // …and what an event left on the hero (EventMarkers), most of it authored with its event, not ported.
                .Concat(EventMarkers.Ids.Select(id => KeyValuePair.Create(
                    id, new EntityPresentation { Tags = [EventMarkers.Tag] })))
                .GroupBy(e => e.Key)
                .ToDictionary(g => g.Key, g => g.Last().Value with
                {
                    Tags = [.. g.SelectMany(e => e.Value.Tags).Distinct(StringComparer.Ordinal)],
                }),
            // Every body in the game is a picture too, on the same terms as a card or a relic: the id is the
            // file name, `Art` is the path the frontend resolves, and an empty slot draws the stick figure
            // that stands there today. Two fields beyond the path, both of them things the frontend cannot
            // work out for itself:
            //   • the NAME, because a body's display name lives inside the encounters that use it, and the
            //     art table has to be able to say who it is drawing;
            //   • WHAT KIND of body it is (`Frame`, the contract's own look slot — the same one the relic
            //     shelf reads its pool from). A standard enemy, an elite, a boss and a mimic are drawn at
            //     different sizes and with different frames, and NONE of that is a property of the enemy: it
            //     is a property of the fights it appears in. So it is worked out here, once, from the
            //     encounters — the frontend never sees an encounter while it is drawing a body.
            Enemies = enemies.ToDictionary(
                e => e.Id,
                e => new EntityPresentation
                {
                    Art = $"enemies/{e.Id}.png",
                    FlavorText = e.Name,
                    Frame = enemyRoles.GetValueOrDefault(e.Id, EnemyRole.Standard),
                    Tags = e.Tags ?? [],
                }),
            Encounters = data.Encounters.ToDictionary(
                e => e.Id,
                e => new EntityPresentation
                {
                    // ★ THE ROOM A FIGHT HAPPENS IN IS A PICTURE, AND THE SLOT FOR IT WAS ALREADY HERE. Every
                    // encounter has carried an `Art` since the manifest was written and all 294 of them were
                    // null; nothing new is declared, the slot that exists is filled. It is filled PER ACT
                    // because that is what the design asks for — and filling it per act buys per-encounter
                    // for free: the day one boss deserves a room of its own, one value changes and nothing
                    // else does. (D3's rule a third time: the path of the contract is the path on disk.)
                    Art = $"backgrounds/{ActSlot(data, e.Act)}.png",
                    FlavorText = e.Name,
                    Tags = [e.Difficulty, .. e.Tags ?? []],
                    // Act V's shared rule is a UI rule: each god owns a Divine Rule Area, and this is where its
                    // words come from (ActFive). Empty for every other fight in the game, which shows no panel.
                    Extra = ActFive.Extra(e.Id),
                }),
            Events = authored.ToDictionary(
                a => a.Id,
                a => new EntityPresentation { FlavorText = a.Name, Tags = a.Tags ?? [] }),
            Characters = Unshelved(new Dictionary<string, EntityPresentation>
            {
                [data.Bureaucrat.Id] = new()
                {
                    Art = $"characters/{data.Bureaucrat.Id}.png",
                    FlavorText = "Armed with forms, stamps, and a fireproof sense of procedure.",
                },
                [Witch.WitchCharacter.Id] = new()
                {
                    Art = $"characters/{Witch.WitchCharacter.Id}.png",
                    FlavorText = "Turns cards into ingredients and hides behind the pot when she is not cooking.",
                },
                [Apprentice.ApprenticeCharacter.Id] = new()
                {
                    Art = $"characters/{Apprentice.ApprenticeCharacter.Id}.png",
                    FlavorText = "Knows every incantation, and not quite what happens when one is put after another.",
                },
                [Lieutenant.LieutenantCharacter.Id] = new()
                {
                    Art = $"characters/{Lieutenant.LieutenantCharacter.Id}.png",
                    FlavorText = "New stripes on an old uniform, and always first through the door.",
                },
                [We.WeCharacter.Id] = new()
                {
                    Art = $"characters/{We.WeCharacter.Id}.png",
                    FlavorText = "The god they spent on clay, come back as a swarm of bats for what was taken.",
                },
            }),
            Game = new EntityPresentation
            {
                Art = "title.png",
                FlavorText = GameTitle,
                // The compendium's plain words and examples (Compendium.cs): a wiki is about the GAME, so its
                // words hang off the game's own entry.
                Extra = Compendium.Extra().Concat(Tutorial.Extra()).Concat(CharacterUnlocks.Extra()).Concat(Progression.Extra())
                    .Concat(trials)
                    .Append(new KeyValuePair<string, string>("event-outcomes", System.Text.Json.JsonSerializer.Serialize(data.EventOutcomes)))
                    .ToDictionary(p => p.Key, p => p.Value),
            },
        };
    }

    // Which picture an act's rooms are drawn on. The act NUMBER an encounter carries is the authority (the
    // loader says so in as many words: which encounters belong to an act is decided by the number the entry
    // carries, not by the file it came from), and the act's own id is the file name — so a sixth act brings
    // its background with it and nothing here has to learn about it.
    private static string ActSlot(BabData data, int act) =>
        act >= 1 && act <= data.Acts.Count ? data.Acts[act - 1].Id : $"act_{act}";

}

// WHAT KIND OF BODY THIS IS. An enemy id says nothing about whether it is a mook, an elite or a god — the
// FIGHT says it, in its difficulty, and the same id can be met in more than one fight. The strongest room a
// body is ever used in is what it is: a creature that guards a boss room is drawn as a boss even if it also
// turns up as filler somewhere, because the biggest thing it has to look like is the thing it has to look
// like. Ranked, not merged: "elite or boss" is not a look.
public static class EnemyRole
{
    public const string Standard = "standard";
    public const string Elite = "elite";
    public const string Boss = "boss";
    public const string Mimic = "mimic";

    // Weakest first. This array is the ONLY statement of the ranking — the strongest room a body is met in
    // wins, and "strongest" is this order and nothing else.
    private static readonly string[] ByStrength = [Standard, Mimic, Elite, Boss];

    // The difficulty an encounter declares, as a body's look. Everything the source data calls easy, normal
    // or hard is one thing to draw: a standard body.
    private static string Of(string? difficulty) => difficulty?.ToLowerInvariant() switch
    {
        "boss" => Boss,
        "elite" => Elite,
        "mimic" => Mimic,
        _ => Standard,
    };

    public static IReadOnlyDictionary<string, string> Of(BabData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        var roles = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var encounter in data.Encounters)
        {
            var role = Of(encounter.Difficulty);
            foreach (var id in encounter.Enemies)
            {
                if (!roles.TryGetValue(id, out var known)
                    || Array.IndexOf(ByStrength, role) > Array.IndexOf(ByStrength, known))
                {
                    roles[id] = role;
                }
            }
        }
        return roles;
    }
}
