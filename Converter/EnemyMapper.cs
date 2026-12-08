using RogueDeck.Core.Combat;
using RogueDeck.Run;
using RogueDeck.Scenario.Authoring;

namespace BnbContent.Converter;

// Original enemies → engine EnemyActionData (one per intent, id "<enemy>.<intent>") + encounter
// rosters. Intent cycles map 1:1 (the engine rotates the Actions list by round). The two
// weighted_random enemies fall back to that same cycle — see ADAPTATIONS.md. Attack intents carry
// their telegraphed number in the intent label ("Bite with Reservation (7)"), since the engine's
// intent is a label + kind, not a computed number.
public static class EnemyMapper
{
    public static string ActionId(string enemyId, string intentId) => $"{enemyId}.{intentId}";

    public static IReadOnlyList<EnemyActionData> MapActions(IReadOnlyList<BabEnemy> enemies) =>
        enemies.SelectMany(MapEnemy).ToList();

    private static IEnumerable<EnemyActionData> MapEnemy(BabEnemy enemy)
    {
        if (enemy.IntentPattern is not ("cycle" or "weighted_random"))
            throw new ConversionException($"enemy '{enemy.Id}'", $"unmapped intent_pattern '{enemy.IntentPattern}'");
        foreach (var intent in enemy.Intents)
            yield return MapIntent(enemy, intent);
        // The early-round stand-ins of an enemy whose every cycled move files Paperwork (EncounterMapper's
        // paperwork grace): the same move without the Paperwork, defined so a rule can name it.
        foreach (var intent in EncounterMapper.GraceVariants(enemy))
            yield return MapIntent(enemy, intent);
    }

    private static EnemyActionData MapIntent(BabEnemy enemy, BabIntent intent)
    {
        var where = $"enemy '{enemy.Id}' intent '{intent.Id}'";
        var shapes = new[] { intent.Damage is not null, intent.Effects is not null, intent.Actions is not null };
        if (shapes.Count(s => s) != 1)
            throw new ConversionException(where, "expected exactly one payload shape (damage | effects | actions)");

        var program = intent.Damage is { } damage
            ? new CombatNodeModel("dealDamage", "eventTarget", CombatAmountSpec.FromConst(damage))
            : EffectMapper.MapAll(where, intent.Effects ?? intent.Actions, EffectMapper.EnemyTargets);

        return new EnemyActionData
        {
            Id = ActionId(enemy.Id, intent.Id),
            NameKey = intent.Name,
            Intent = new ActionIntent(LabelOverrides.GetValueOrDefault(ActionId(enemy.Id, intent.Id))
                ?? RawIntentPrograms.LabelFor(enemy.Id, intent.Id) ?? Label(intent),
                Kind(where, intent.IntentType)),
            // A handful of elite intents are authored as raw programs (a parameterised selector the curated
            // model has no key for); everything else is built from the effect DSL.
            Program = RawIntentPrograms.For(enemy.Id, intent.Id)
                ?? CombatProgramModel.Build<EnemyActionContext>(program),
        };
    }

    // Moves whose program is written in code (not the source DSL) and hits for something the DSL label cannot say.
    // The Queen counts her line: 12, and 4 more for each Bearer standing (ActThreeEliteQueen) — the source's flat 24
    // was the full line, shown even with every Bearer down (run review 2026-11-25).
    private static readonly Dictionary<string, string> LabelOverrides = new(StringComparer.Ordinal)
    {
        ["ant_queen_of_the_proper_line.count_the_proper_order"] = "Count the Proper Order · 12 dmg +4 per standing Bearer",
        // The refill is the move (audit 2026-12-08: the label showed only its Block).
        // Shown until your first card of the turn picks a road (audit 2026-12-08: it read as a plain guard).
        ["contradictory_signpost.turn_in_place"] = "Turn in Place · 8 block, until your first card picks a road",
        ["second_line_bearer.waits_in_line"] = "Waits in Line · it acts once no Bearer ahead of it stands",
        ["third_line_bearer.waits_in_line"] = "Waits in Line · it acts once no Bearer ahead of it stands",
        ["surveyor_of_the_errant_cord.refill"] = "Refilling of the Jars · refills a broken jar, 12 block",
        // Moves whose program is written in code, so the DSL label had only their name (audit 2026-12-08).
        ["cairn_of_stray_paths.loose_stone"] = $"Loose Stones · {ActThree.StoneDamage} dmg per stone",
        // The source sheet's numbers, where the program is written in code with others (audit 2026-12-08: the telegraph
        // promised 8 and the Fish struck for 12; the first Bearer, with nobody ahead of it, never bites for 13).
        ["streamside_oath_fish.current_strike"] = "Current Strike · 12 dmg",
        ["first_line_bearer.bite_out_of_order"] = "Bite Out of Order · 9 dmg",
        ["whispering_catalogue_boss.read_you_back"] =
            "Read You Back · 3 dmg per Deed you played, 4 block per Working; nothing played: 10 dmg",
        ["grandmother_web.hospitality_has_its_price"] = "Hospitality Has Its Price · spins 2 threads",
        ["ant_queen_of_the_proper_line.replace_the_fallen"] = "Replace the Fallen · a fallen Bearer rises",
        ["living_charter.judicial_review"] = "Judicial Review · 6 dmg, then you uphold the Article or strike it down",
    };

    // The telegraph: the intent name plus a plain-language summary of what it DOES, so the player can
    // read the meaning (not just a flavor name). "Bite with Reservation · 7 dmg", "File Complaint ·
    // Panic +1", "Brace · 4 block". Effects come from a bare damage value or the effect/action DSL list.
    private static string Label(BabIntent intent)
    {
        var effects = new List<BabEffect>();
        if (intent.Damage is { } bare)
            effects.Add(new BabEffect("deal_damage", null, bare, null, null, null, null, null, null, null));
        effects.AddRange(intent.Effects ?? intent.Actions ?? []);

        var parts = new List<string>();
        var hits = effects.Where(e => e.Type == "deal_damage").Select(e => e.Amount ?? 0).ToList();
        var damage = hits.Sum();
        // A blow struck several times says so — "13 dmg ×2", not "26 dmg": Block, Thorns and Open Guard meet each
        // hit on its own (run review 2026-11-25: the Old Web's Needle-Leg Courtesy read as one blow of 26).
        if (hits.Count > 1 && hits.Distinct().Count() == 1 && hits[0] > 0)
            parts.Add($"{hits[0]} dmg ×{hits.Count}");
        else if (damage > 0)
            parts.Add($"{damage} dmg");
        foreach (var effect in effects)
        {
            switch (effect.Type)
            {
                case "heal" when effect.Amount is { } healed:
                    parts.Add($"heal {healed}");
                    break;
                // Block for the whole side says so: "4 block, 2 block" read as two blocks for one body.
                case "gain_block" when effect.Amount is { } block:
                    parts.Add(effect.Target is "all_enemies" or "allies" ? $"{block} block to all" : $"{block} block");
                    break;
                // Act III: a Trespass becomes the filer's Claim the moment it lands (user, 2026-11-03), so the
                // telegraph says what it costs.
                case "apply_status" when effect.Status == "trespass":
                    parts.Add("it gains a Claim");
                    break;
                case "apply_status" when effect.Status is { } status:
                    parts.Add($"{Capitalize(status)} +{effect.Amount ?? 1}");
                    break;
                case "gain_strength":
                    parts.Add($"Strength +{effect.Amount ?? 1}");
                    break;
                // The scaling attacks telegraph their whole formula: base, per-stack bonus and its cap —
                // "7 dmg +3 per Panic (max +9)". Without the base the number the player must plan against
                // is missing from the intent.
                case "damage_per_status" when effect.Status is { } status:
                    // "+2 per 2 own Paperwork": the group size and whose status it is both change how the
                    // player plans, so both belong in the telegraph.
                    var group = effect.PerStacks is { } per && per > 1 ? $"{per} " : "";
                    var whose = effect.StatusOn is "owner" or "self" ? "own " : "";
                    var scaling = $"+{effect.AmountPerStack ?? 0} per {group}{whose}{Capitalize(status)}";
                    if (effect.Cap is { } cap)
                        scaling += $" (max +{cap})";
                    parts.Add(effect.Amount is { } baseDamage && baseDamage != 0
                        ? $"{baseDamage} dmg {scaling}"
                        : $"dmg {scaling}");
                    break;
                // A blow that grows with a counter of its own (the Hourglass's banked sand) telegraphs it the same
                // way; it used to print nothing at all, so the hit came out of a blank intent.
                case "damage_per_counter" when effect.Counter is { } counter:
                    var counterScaling = $"+{effect.AmountPerStack ?? 0} per {Capitalize(counter)}";
                    if (effect.Cap is { } counterCap)
                        counterScaling += $" (max +{counterCap})";
                    parts.Add(effect.Amount is { } counterBase && counterBase != 0
                        ? $"{counterBase} dmg {counterScaling}"
                        : $"dmg {counterScaling}");
                    break;
                // …and the same for a scaling defence, so a body that spends its own resource on Block
                // telegraphs what that comes to rather than only its floor.
                case "block_per_status" when effect.Status is { } blockStatus:
                    var blockGroup = effect.PerStacks is { } blockPer && blockPer > 1 ? $"{blockPer} " : "";
                    var blockWhose = effect.StatusOn is "owner" or "self" ? "own " : "";
                    var blockScaling =
                        $"+{effect.AmountPerStack ?? 0} per {blockGroup}{blockWhose}{Capitalize(blockStatus)}";
                    if (effect.Cap is { } blockCap)
                        blockScaling += $" (max +{blockCap})";
                    parts.Add(effect.Amount is { } baseBlock && baseBlock != 0
                        ? $"{baseBlock} block {blockScaling}"
                        : $"block {blockScaling}");
                    break;
            }
        }
        return parts.Count > 0 ? $"{intent.Name} · {string.Join(", ", parts)}" : intent.Name;
    }

    // A status id read out loud. The telegraph is the one line a player plans against, and it had been
    // printing raw ids into it — "Safe_conduct +1", "+3 per own Royal_favor" — for every status whose id is
    // more than one word. Words, then, with the small joining ones left in lower case, which is how the
    // statuses are named where they are authored.
    private static readonly HashSet<string> Particles =
        new(StringComparer.Ordinal) { "of", "the", "in", "and", "to", "a", "for" };

    private static string Capitalize(string text) =>
        string.Join(' ', text.Split('_', StringSplitOptions.RemoveEmptyEntries)
            .Select((word, index) => index > 0 && Particles.Contains(word)
                ? word
                : char.ToUpperInvariant(word[0]) + word[1..]));

    private static IntentKind Kind(string where, string intentType) => intentType switch
    {
        "attack" => IntentKind.Attack,
        "block" => IntentKind.Defend,
        "buff" => IntentKind.Buff,
        "debuff" => IntentKind.Debuff,
        "mixed" => IntentKind.Special,
        // A body that only stands by this turn (the rear Line-Bearers while one ahead stands).
        "wait" => IntentKind.Unknown,
        var other => throw new ConversionException(where, $"unmapped intent_type '{other}'"),
    };
}

// Original encounters → engine EncounterDefinition. Duplicate roster entries get "#n" instance ids
// (the fight needs unique combatant ids); their look rides on the DisplayName + presentation entries
// the assembler emits per instance id.
public static class EncounterMapper
{
    public static EncounterDefinition Map(
        BabEncounter encounter, IReadOnlyDictionary<string, BabEnemy> enemies, int startingEnergy)
    {
        var where = $"encounter '{encounter.Id}'";
        if (encounter.EnemyHealth is { } health && health.Count != encounter.Enemies.Count)
            throw new ConversionException(where,
                $"enemy_health has {health.Count} entries for {encounter.Enemies.Count} enemies");

        var seen = new Dictionary<string, int>();
        var roster = new List<EncounterEnemy>();
        for (var slot = 0; slot < encounter.Enemies.Count; slot++)
        {
            var enemyId = encounter.Enemies[slot];
            if (!enemies.TryGetValue(enemyId, out var enemy))
                throw new ConversionException(where, $"references unknown enemy '{enemyId}'");
            var count = seen[enemyId] = seen.TryGetValue(enemyId, out var n) ? n + 1 : 1;
            roster.Add(new EncounterEnemy(
                count == 1 ? enemyId : $"{enemyId}#{count}",
                // Per-roster HP wins where the encounter states one (duos field reduced bodies).
                encounter.EnemyHealth?[slot] ?? enemy.MaxHp,
                // The round-robin cycle excludes SPECIAL intents; they fire only via intent rules. All intents
                // (special or not) still get action definitions (EnemyMapper.MapActions), so rules can name them.
                enemy.Intents.Where(i => i.Special != true)
                    .Select(i => new EnemyActionDefinitionId(EnemyMapper.ActionId(enemyId, i.Id))).ToList(),
                StartingStatuses: MapStartingStatuses(enemy, encounter, slot),
                DisplayName: enemy.Name,
                // Not for a boss: its Paperwork is scripted mechanics, and a boss is not a fight meant to be won
                // unhurt (playtest feedback 2, E1).
                IntentRules: encounter.Role == "boss"
                    ? MapIntentRules(where, enemyId, enemy, grace: false)
                    : WithPaperworkGrace(enemyId, enemy, MapIntentRules(where, enemyId, enemy, grace: true))));
        }
        // Cross-combatant enemy passives (reactions to player actions) become per-encounter triggered effects,
        // one set per distinct enemy present.
        var triggeredEffects = encounter.Enemies.Distinct()
            .SelectMany(EncounterPassives.ForEnemy)
            .ToList();

        return new EncounterDefinition(
            new EncounterId(encounter.Id),
            roster,
            // A GAIN may take energy past its max for the rest of the turn (user, 2026-09-28): "Gain 1 Energy" on a
            // full pool gave nothing. The turn-start refill still sets it back, so nothing carries over.
            [new ResourceSpec(StandardCombatIds.EnergyResource, startingEnergy, startingEnergy, CanExceedMax: true)],
            // Every fight marks the hero as "the applicant". Selectors are structural — they can say "allies of
            // the source" but never "the player" — so a cross-combatant passive that must know whether something
            // happened TO THE PLAYER (Old Statute Ghost) has no other handle. One inert marker, every encounter.
            heroStartingStatuses:
            [
                new StartingStatusSpec(new StatusDefinitionId(PassiveStatuses.ApplicantId), 1),
                // Some enemies serve something ON the player at the first bell (the Knight's Final Notice).
                .. encounter.Enemies.Distinct().SelectMany(EncounterPassives.HeroOpeningStatuses),
                // …and an ACT may serve something once per fight, whoever is standing in it (Act III's
                // customs and the Safe-Conduct it opens you with).
                .. EncounterPassives.ActOpeningStatuses(encounter.Enemies, encounter.Role),
                // An ambush cannot open with more than 20 (playtest 3, D1; AmbushFooting).
                .. encounter.Role != "boss" && encounter.Enemies.Count >= 2
                    ? [new StartingStatusSpec(new StatusDefinitionId(AmbushFooting.Id), AmbushFooting.Budget)]
                    : Array.Empty<StartingStatusSpec>(),
            ],
            triggeredEffects: triggeredEffects);
    }

    // Passive signatures + standing buffs the enemy carries into the fight (a status with triggers), plus
    // whatever THIS encounter scaffolds onto that particular body — a Claim the Boundary Stone holds in its
    // two teaching fights and nowhere else.
    private static IReadOnlyList<StartingStatusSpec>? MapStartingStatuses(
        BabEnemy enemy, BabEncounter encounter, int slot)
    {
        var own = enemy.StartingStatuses ?? [];
        var scaffolded = (encounter.EnemyStatuses ?? []).Where(s => s.Index == slot).ToList();
        if (own.Count == 0 && scaffolded.Count == 0)
            return null;

        return
        [
            .. own.Select(s => new StartingStatusSpec(new StatusDefinitionId(s.Status), s.Stacks ?? 1)),
            .. scaffolded.Select(s => new StartingStatusSpec(new StatusDefinitionId(s.Status), s.Stacks ?? 1)),
        ];
    }

    // NO PAPERWORK BEFORE ROUND THREE (user, playtest feedback 2, E1: "da es sonst unmoeglich ist manche kaempfe
    // ohne hp verlust zu spielen"). Paperwork never decays, so a stack filed on the first turn costs HP every turn of
    // the fight however well the player answers it. Where the plain cycle would file Paperwork on the player in
    // round 1 or 2, a LOWEST-priority rule plays the next intent of the cycle that does not instead — so every
    // rule the enemy already has still wins, the cycle from round 3 on is untouched, and the telegraph shows the
    // move that will really be made. An enemy whose every cycled intent files Paperwork keeps its cycle; the
    // measurement in the tests names it.
    public const int PaperworkGraceRounds = 2;
    public const int GracePriority = -1000;

    private static IReadOnlyList<EnemyIntentRule>? WithPaperworkGrace(
        string enemyId, BabEnemy enemy, IReadOnlyList<EnemyIntentRule>? rules)
    {
        var grace = GracePicks(enemy).Select(pick => new EnemyIntentRule(
            new RoundCondition(ComparisonOperator.Equal, pick.Round),
            new EnemyActionDefinitionId(EnemyMapper.ActionId(enemyId, pick.Instead.Id)),
            GracePriority)).ToList();
        return grace.Count == 0 ? rules : [.. rules ?? [], .. grace];
    }

    // What each early round plays instead of a cycled move that files Paperwork: the next move of the cycle that
    // does not. Two exceptions play the same move without the Paperwork (GraceVariants) instead:
    // · every move files Paperwork, so there is no other to borrow;
    // · the move borrowed only blocks and is the one the cycle plays next round anyway — it would guard two turns
    //   running and do nothing else (user, 2026-12-08: the Wax Notary, the Living Certificate and the Middle
    //   Appellate Step opened Block, Block).
    private static IReadOnlyList<(int Round, BabIntent Instead)> GracePicks(BabEnemy enemy)
    {
        var cycle = enemy.Intents.Where(i => i.Special != true).ToList();
        var picks = new List<(int, BabIntent)>();
        if (cycle.Count == 0)
            return picks;
        for (var round = 1; round <= PaperworkGraceRounds; round++)
        {
            var at = (round - 1) % cycle.Count;
            if (!FilesPaperworkOnThePlayer(cycle[at]))
                continue;
            var variant = WithoutPaperwork(enemy, cycle[at]);
            var instead = Enumerable.Range(1, cycle.Count - 1)
                .Select(step => cycle[(at + step) % cycle.Count])
                .FirstOrDefault(intent => !FilesPaperworkOnThePlayer(intent));
            if (instead is not null && variant is not null && OnlyBlocks(enemy, instead)
                && instead.Id == cycle[round % cycle.Count].Id)
                instead = variant;
            instead ??= variant;
            if (instead is not null)
                picks.Add((round, instead));
        }
        return picks;
    }

    // The Paperwork-free stand-ins the early rounds play — Special, so only the grace rule ever plays them. A move
    // that is nothing but Paperwork has no stand-in.
    public static IEnumerable<BabIntent> GraceVariants(BabEnemy enemy) =>
        GracePicks(enemy).Select(pick => pick.Instead).Where(intent => intent.Id.EndsWith(GraceSuffix, StringComparison.Ordinal))
            .DistinctBy(intent => intent.Id);

    private static BabIntent? WithoutPaperwork(BabEnemy enemy, BabIntent intent)
    {
        if (intent.Damage is not null || RawIntentPrograms.For(enemy.Id, intent.Id) is not null)
            return null;
        static List<BabEffect>? Without(IReadOnlyList<BabEffect>? effects) =>
            effects?.Where(e => !(e.Status == Cards.Keywords.Paperwork && e.Target == "player")).ToList();
        var effects = Without(intent.Effects);
        var actions = Without(intent.Actions);
        return (effects ?? actions ?? []).Count == 0
            ? null
            : intent with { Id = GraceId(intent.Id), Effects = effects, Actions = actions, Special = true };
    }

    private static bool OnlyBlocks(BabEnemy enemy, BabIntent intent) =>
        intent.Damage is null && RawIntentPrograms.For(enemy.Id, intent.Id) is null
        && (intent.Effects ?? []).Concat(intent.Actions ?? []).ToList() is { Count: > 0 } all
        && all.All(effect => effect.Type == "gain_block");

    private const string GraceSuffix = "__early";

    private static string GraceId(string intentId) => intentId + GraceSuffix;

    public static bool FilesPaperworkOnThePlayer(BabIntent intent) =>
        (intent.Effects ?? []).Concat(intent.Actions ?? []).Any(effect =>
            effect.Status == Cards.Keywords.Paperwork && effect.Target is "player" or "target" or "enemy");

    // State-conditional intents → engine EnemyIntentRule. Action names an intent on this enemy.
    // A rule whose move files Paperwork on the player waits for round three like the cycle does (playtest
    // feedback 2, E1): its condition gains "from round 3 on", and until then the enemy does what it otherwise would.
    private static IReadOnlyList<EnemyIntentRule>? MapIntentRules(string where, string enemyId, BabEnemy enemy, bool grace) =>
        enemy.IntentRules is null || enemy.IntentRules.Count == 0
            ? null
            : enemy.IntentRules
                .Select(r =>
                {
                    var condition = MapCondition($"{where} intent rule", r.Condition);
                    if (grace && enemy.Intents.FirstOrDefault(i => i.Id == r.Action) is { } move && FilesPaperworkOnThePlayer(move))
                        condition = new AllOfCondition(
                            [condition, new RoundCondition(ComparisonOperator.GreaterOrEqual, PaperworkGraceRounds + 1)]);
                    return new EnemyIntentRule(
                        condition, new EnemyActionDefinitionId(EnemyMapper.ActionId(enemyId, r.Action)), r.Priority ?? 0);
                })
                .ToList();

    private static EnemyIntentCondition MapCondition(string where, BabIntentCondition c)
    {
        ComparisonOperator Op() => c.Op switch
        {
            "eq" => ComparisonOperator.Equal,
            "ne" => ComparisonOperator.NotEqual,
            "lt" => ComparisonOperator.Less,
            "le" => ComparisonOperator.LessOrEqual,
            "gt" => ComparisonOperator.Greater,
            "ge" => ComparisonOperator.GreaterOrEqual,
            var other => throw new ConversionException(where, $"unmapped comparison op '{other}'"),
        };
        int Val() => c.Value ?? throw new ConversionException(where, $"'{c.Kind}' condition missing value");
        string Str(string? s, string field) => s ?? throw new ConversionException(where, $"'{c.Kind}' missing {field}");
        IReadOnlyList<EnemyIntentCondition> Kids() => (c.Conditions ?? throw new ConversionException(where, $"'{c.Kind}' missing conditions"))
            .Select(k => MapCondition(where, k)).ToList();

        return c.Kind switch
        {
            "health_percent" => new EnemyHealthPercentCondition(Op(), c.Percent ?? Val()),
            "round" => new RoundCondition(Op(), Val()),
            "self_status" => new SelfHasStatusCondition(new StatusDefinitionId(Str(c.Status, "status")), c.MinStacks ?? 1),
            "opponent_status" => new OpponentHasStatusCondition(new StatusDefinitionId(Str(c.Status, "status")), c.MinStacks ?? 1),
            "ally_status" => new AllyHasStatusCondition(new StatusDefinitionId(Str(c.Status, "status")), c.MinStacks ?? 1),
            "self_counter" => new SelfHasCounterCondition(new CounterId(Str(c.Counter, "counter")), Op(), Val()),
            "self_resource" => new SelfResourceCondition(new ResourceId(Str(c.Resource, "resource")), Op(), Val()),
            "opponent_cards_played" => new OpponentCardsPlayedCondition(Op(), Val(), c.LastTurn ?? true),
            "all_of" => new AllOfCondition(Kids()),
            "any_of" => new AnyOfCondition(Kids()),
            "not" => new NotCondition(Kids()[0]),
            var other => throw new ConversionException(where, $"unmapped intent condition kind '{other}'"),
        };
    }
}
