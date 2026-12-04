using RogueDeck.Run;

namespace BnbContent.Converter;

// THE TUTORIAL (user, 2026-09-26: "ein tutorial …, wo der spieler alles einmal gezeigt bekommt und erklaert
// bekommt"; 2026-10-23: one per character, offered the first time it is played, "nicht länger als 5 min").
// Not a second game: three rooms of the city, walked in a fixed order on the real content, each paying what its
// role pays in a real run — the payload of every room is realised by the same MapNodeRealizer, from the same
// Act-I spec, that a generated map uses. What is taught is the character and the fight:
//
//   1. an easy fight against one enemy          — the hand, Energy, an intent, Block, ending the turn
//   2. a fight against two                       — aiming a card, statuses, the reward
//   3. the waiting room                          — rest or improve
//
// Events, shops and elites were rooms of the first tutorial (six rooms, well over five minutes); they explain
// themselves on the map and are left to the first run.
//
// The coach's words for each moment ride in Presentation.Game.Extra under "tutorial:<moment>" (title) and
// "tutorial.text:<moment>" (text); the frontend decides WHEN a moment has come, the game says what it means.
public static class Tutorial
{
    private static readonly (MapNodeKind Kind, string? Encounter, string? Ref)[] Rooms =
    [
        (MapNodeKind.Combat, "city_easy_queue_01", null),
        (MapNodeKind.MultiCombat, "city_easy_counter_04", null),
        (MapNodeKind.Rest, null, null),
    ];

    public static RunTutorial Build(MapGenerationSpec cityRules, RunStart start)
    {
        var nodes = Rooms.Select((room, index) =>
        {
            var content = MapNodeRealizer.Realize(
                cityRules, room.Kind, room.Encounter is { } id ? new EncounterId(id) : null, room.Ref);
            return new Node(new NodeId($"t{index}"), content.Type, content.Payload, content.Tags);
        }).ToList();

        // A learner's body: enough health that a mistake teaches rather than ends the lesson.
        var learner = start with
        {
            MaxHealth = 100,
            StartingHealth = 100,
            Resources = new Dictionary<string, int>(start.Resources) { ["gold"] = 120 },
            // One relic from the start, so the relics can be shown at work in the first fight: Black Salt Charm
            // guards you as the fight opens, and its tile lights up when it does.
            StartingRelics = [.. start.StartingRelics, "black_salt_charm"],
        };
        return new RunTutorial(new RunMap(nodes), learner);
    }

    // Her learner's deck carries a Fortune card and a card that Plucks: her starter has neither, and Misfortune and
    // the Morsel are part of her lesson.
    public static RunStart WitchLearner(RunStart her) =>
        her with { Deck = [.. her.Deck, new RogueDeck.Core.Combat.CardDefinitionId("black_cat"),
            new RogueDeck.Core.Combat.CardDefinitionId("crows_peck")] };

    // The Lieutenant's carries Armguard: her starter never spends Strength, and spending it is half of her.
    public static RunStart LieutenantLearner(RunStart her) =>
        her with { Deck = [.. her.Deck, new RogueDeck.Core.Combat.CardDefinitionId("lt_armguard")] };

    // The coach's script, moment by moment, in the order a player meets them.
    public static readonly IReadOnlyList<(string Moment, string Title, string Text)> Steps =
    [
        ("welcome", "Welcome to the Old City Offices",
            "Three short rooms — two fights and a rest — show you how this character plays. Follow the notes; you " +
            "can skip the tutorial at any time."),
        ("map", "The map",
            "This is the act's map. Each room is a symbol — a fight, an event, a shop, a rest — and the legend says " +
            "which is which. In a real run you choose your own path between them; press M at any time to look."),
        ("combat.hand", "Your hand",
            "These are your cards. Click one to play it. A card that needs a target is aimed: click it, then click " +
            "an enemy. Right-click puts it back."),
        ("combat.energy", "Energy",
            "The number with the lightning bolt is your Energy. Each card costs what is printed in its top-left " +
            "corner. You get your Energy back every turn."),
        ("combat.intent", "What the enemy will do",
            "Under every enemy is its intent: the move's name, then what it does. ⚔ 6 means it will hit you for 6 " +
            "when you end your turn. Hover it for details."),
        ("combat.block", "Block",
            "Block cards give you a shield for this round: damage takes Block before HP. \"Incoming\" under your " +
            "health shows how much would get through right now."),
        ("combat.endturn", "Ending your turn",
            "When you have played what you want, press End turn (or E). The enemies act, then you draw a new hand."),
        ("combat.statuses", "Statuses",
            "The small chips under a body are statuses — Paperwork, Doubt and many more. The number is how much. " +
            "Hover any of them to read what it does; a chip lights up when it changes."),
        ("act3.docket", "The Green Docket",
            "Every party here lives under customary law. Each enemy's chip names its own law; break it and you " +
            "owe that party a Trespass. Three Trespass to one party become its Claim. A Safe-Conduct refuses one " +
            "Trespass."),
        ("act4.labyrinth", "The Licensing Labyrinth",
            "The road to the Judgment of the Dead. Burdened: every card costs 1 more until the surcharge is paid. " +
            "A Scale weighs your turn: as many Deeds as Workings earns a Feather, anything else 1 Burdened. Canopic " +
            "jars give their master powers until you break them, and the Risen get up once more. Entombed, from the " +
            "elites on: at 5 you lose a turn."),
        ("combat.relics", "Relics",
            "The little tiles above you are your relics. They work on their own; a relic lights up when it " +
            "triggers. Hover one to read it."),
        ("reward", "Your reward",
            "After a fight you get gold, and you may take one of three cards into your deck — or skip. A smaller " +
            "deck draws its best cards more often. Right-click a card to see its improved version."),
        ("combat.multiple", "More than one enemy",
            "Now there are two. Pick a card, then click the enemy you want it to hit. The arrow keys aim, Space " +
            "plays."),
        ("rest", "The waiting room",
            "Rest to heal, or improve one card for good. If nothing can be improved, the button says so."),
        ("compendium", "The compendium",
            "Every effect and status in the game is explained in the Compendium, with an example. Open it from " +
            "the title screen or with Esc during a run."),
        ("complete", "Ready for a real run",
            "That is how this character fights. A real run is five acts: you choose your path on the map, and meet " +
            "events (?), shops, elites and a boss at the end of every act — each explains itself. Good luck."),
    ];

    // THE HEDGE WITCH'S LESSON (v2, 2026-12-03). The same rooms, walked as her: everything above is still told, and
    // these beside it — the moments the frontend detects only while the hero has a cauldron.
    public static readonly IReadOnlyList<(string Moment, string Title, string Text)> WitchSteps =
    [
        ("witch.cauldron", "The Pot",
            "Your pot sits beside you. Drag a card from your hand onto it to put it in instead of playing it — the " +
            "first each turn is free, every further one costs 1 Energy. A card in the pot is not played."),
        ("witch.families", "Families",
            "Every card you hold belongs to a family — Fang, Hex, Husk, Hearth or Fortune — written on its face. In " +
            "the pot each family adds its gift: damage, Hexed, Block, a card and a little healing, or Misfortune."),
        ("witch.brew", "It boils",
            "When the third card goes in, the pot boils by itself: you get a Brew card in your hand, 0 Energy, kept " +
            "until you play it. Three of one family make a Strong Brew. The ingredients go to your discard pile."),
        ("witch.hexed", "Hexed",
            "Hexed never fades. Every time your pot boils, each Hexed enemy loses HP equal to its Hexed. Curse first, " +
            "then fill the pot."),
        ("witch.misfortune", "Misfortune",
            "Misfortune is a chance, in %, that an enemy is Jinxed — its next action fails. It is rolled when your pot " +
            "boils; a miss leaves it there to grow."),
        ("witch.pluck", "Pluck",
            "A card that Plucks puts a Morsel of the enemy into your pot: a free ingredient of the card's family that " +
            "vanishes once boiled."),
        ("witch.hearth", "Mend",
            "Mend heals only what THIS fight took — never more than you began it with. Mend when it hurts, not before."),
        ("witch.recipes", "The Recipe Book",
            "Every Rare hides a recipe: put it in the pot with the right two families and it makes something of its " +
            "own. The Recipe Book — beside End turn — has a clue for each."),
    ];

    // THE SORCERER'S APPRENTICE'S LESSON: told only while the hero carries a wand, each the first time the fight
    // shows it.
    public static readonly IReadOnlyList<(string Moment, string Title, string Text)> ApprenticeSteps =
    [
        ("ap.wand", "The Wand",
            "Your staff has four slots. Drag a card from your hand onto a slot to inscribe it instead of playing it; " +
            "it stays there. Click the staff to cast: the whole wand runs, slot by slot, each card doing its Wand part."),
        ("ap.focus", "Focus",
            "The wand runs on Focus. Every card you play gives 1 Focus (at most 6), kept from turn to turn. A cast " +
            "costs 2 Focus for one or two wand cards, more for longer wands."),
        ("ap.cast", "Casting",
            "Your wand holds a card: click the staff to cast. Modifiers like Heighten change the Speak after them, so " +
            "order matters: drag a slot onto another to swap them, or off the staff to withdraw it."),
        ("ap.exhaustion", "Exhaustion",
            "Each cast adds Exhaustion. At the limit the wand will not cast; it falls by 3 at the start of your turn. " +
            "Right-click a slot to Burn Out when you need room."),
        ("ap.elements", "The four elements",
            "Singe on an enemy makes each direct hit deal more and is spent; Grit softens enemy hits; Flow refunds " +
            "Focus after a cast; Gust lets you draw and discard next turn."),
    ];

    // THE LIEUTENANT'S LESSON: told only while the hero carries her command, each the first time the fight shows it.
    // The rebuilt Apprentice's (zauberlehrling_master.md §6), under his id's "ap." moments while the old one is shelved.
    public static readonly IReadOnlyList<(string Moment, string Title, string Text)> ZauberlehrlingSteps =
    [
        ("ap.brooms", "Your brooms",
            "You do not fight; your brooms do. At the end of your turn every broom sweeps: it strikes the front enemy " +
            "for its Momentum (the number under it), adds 1 Puddle and gains 1 Momentum."),
        ("ap.bucket", "Buckets",
            "Block goes into a bucket: your front broom stands still and holds the water. Hits drain buckets front to " +
            "back; one hit for more than it holds breaks, and that broom is gone. The Old Broom always stands up again."),
        ("ap.puddles", "Puddles",
            "Every sweep adds a Puddle. At 10 the Overflow comes: 10 damage to every enemy and to you, past Block. " +
            "Wring Out turns the Puddles into damage first."),
        ("ap.sweepings", "Sweepings",
            "Sweepings pile up on an enemy and never go away. When its HP is at or below its Sweepings, it is swept out."),
    ];

    // THE BUREAUCRAT'S LESSON (v2, bureaucrat_master.md §8): told only while the hero keeps a desk, each the first time the
    // fight shows it.
    public static readonly IReadOnlyList<(string Moment, string Title, string Text)> BureaucratSteps =
    [
        ("bu.desk", "The desk",
            "Your forms come to the desk beside you: today's and tomorrow's. Today's form asks for boxes in order: a " +
            "Deed, a Working, an Archive, a Seal or Any card. Hover a form to read it."),
        ("bu.stamp", "Stamping",
            "Play the card the next box asks for and the box is stamped. Other cards still work, but stamp nothing. " +
            "Cards that fit the next box glow."),
        ("bu.approved", "Approved",
            "When the last box is stamped the form is Approved: every enemy loses HP equal to its Paperwork, then you " +
            "get the form's reward. Each form is Approved once per fight."),
        ("bu.queue", "The Queue",
            "A Queue card is paid now and plays at the start of your next turn, before you draw; it stamps that " +
            "day's form then. The row on the desk shows what waits."),
        ("bu.ratified", "Seal and Ratified",
            "At 3 Seal an enemy gains Ratified, and today's next box is stamped. Your Deeds deal double damage to a " +
            "Ratified enemy; hitting it costs one Ratified at the end of the turn."),
    ];

    public static readonly IReadOnlyList<(string Moment, string Title, string Text)> LieutenantSteps =
    [
        ("lt.authority", "Authority",
            "You earn Authority by keeping your word — each kept Order or Challenge gives 1. Cards like Signal spend " +
            "it. You hold at most 6, and it is gone when the fight ends."),
        ("lt.order", "An Order",
            "An Order is a promise about your own actions, shown on you: what it asks and by when. First Orders: play " +
            "a Deed later this turn. The card that issues it never counts."),
        ("lt.challenge", "A Challenge",
            "A Challenge is a promise about one enemy, shown on it — most must be kept before that enemy acts. Watch " +
            "Cut deals 2 more to a Challenged enemy."),
        ("lt.open_guard", "Open Guard",
            "Open Guard is risk you take on purpose: the next enemy hit deals 25% more per stack (rounded down, at least 1), before Block, and " +
            "spends it. Enough Block makes it cost nothing."),
        ("lt.strength", "Spending Strength",
            "Strength makes every hit stronger — and some of your cards can spend it for something else, like " +
            "Armguard's Ward Wax. Only Strength you really have can be spent."),
    ];

    public static IReadOnlyDictionary<string, string> Extra() =>
        Steps.Concat(WitchSteps).Concat(Archived.WithApprentice(() => ApprenticeSteps))
            .Concat(Archived.WithZauberlehrling(() => ZauberlehrlingSteps)).Concat(LieutenantSteps)
            .Concat(Archived.WithNewBureaucrat(() => BureaucratSteps)).SelectMany((step, index) => new[]
        {
            KeyValuePair.Create($"tutorial:{step.Moment}", step.Title),
            KeyValuePair.Create($"tutorial.text:{step.Moment}", step.Text),
            KeyValuePair.Create($"tutorial.order:{step.Moment}", index.ToString(System.Globalization.CultureInfo.InvariantCulture)),
        }).ToDictionary(p => p.Key, p => p.Value);
}
