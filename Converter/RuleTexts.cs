namespace BnbContent.Converter;

// THE RULES OF ELITES AND BOSSES, IN THE PLAYER'S WORDS (playtest 3, B7: "elite regeln sind nicht immer richtig klar
// und oft hinter wording versteckt (zb portcullis judicator)"). A rule badge on an enemy shows its name; its hover
// shows this text. Each line says what triggers the rule and what it does, with the numbers, and leaves the fiction
// to the enemy's name and art. A new name is given where the old one only repeated the enemy's.
//
// The texts are kept here, together, so the whole rulebook can be read and corrected in one place; they replace the
// statuses' own descriptions when the document is assembled (BlueprintAssembler). The mechanics are unchanged.
public static class RuleTexts
{
    public static readonly IReadOnlyDictionary<string, (string? Name, string Text)> All =
        new Dictionary<string, (string? Name, string Text)>(StringComparer.Ordinal)
        {
            // ── Act I elites ────────────────────────────────────────────────────────────────────────────────
            ["iron_warrant"] = (null,
                "Each turn it gives an order about your cards: obey and it takes 2 damage, disobey and it gains 1 Strength."),
            ["seizure_marshal"] = ("Profits from Seizures",
                "Gains 1 Strength for every card the Lock Cart locks away."),
            ["inventory_lantern"] = ("Wax Seal",
                "Each turn it seals a card in your hand: play it this turn, or it is locked away and the Marshal gains 1 Strength."),
            ["lock_cart"] = ("Locks Sealed Cards",
                "A sealed card still in your hand at turn end is locked away for this fight (2 at most)."),
            ["the_gatehouse"] = (null, "12+ damage in one turn (shown here) raises the gate a step: it takes more damage and hits harder. A weaker turn lowers it."),
            ["gate_shut"] = (null, "Gate down: it guards and hits lightly."),
            ["gate_half_raised"] = (null, "Gate half up: it hits harder."),
            ["gate_open"] = (null, "Gate open: it takes 20% more damage but hits hardest."),
            ["held_open"] = (null, "You forced the gate this turn: it will not fall at the end of the round."),
            ["the_waiting_room"] = (null,
                "Play exactly the shown number of cards: next turn it has no Block and takes double damage. Otherwise a Patron sits down."),
            ["office_hours"] = (null,
                "Closed for 2 turns, open for 1. Damage dealt while it is closed is saved and hits all at once when it opens."),
            ["closing_time"] = (null, "Counts down each turn; at 0 the Bell rings for 25. A turn you play 4+ cards adds 1 back."),

            // ── Act I bosses and the appellate stairs ──────────────────────────────────────────────────────
            ["the_deputy"] = (null,
                "Each turn it files up to two tasks, 2 turns each. Unfinished tasks become Backlog; at 4 Backlog or 58 HP it takes over."),
            ["appointment_due_first"] = (null, "Its Due In counts down at the end of each of its turns. When it runs out, it hits you for 7."),
            ["appointment_due_second"] = (null, "Its Due In counts down at the end of each of its turns. When it runs out, it hits you for 10."),
            ["appointment_due_final"] = (null, "Its Due In counts down at the end of each of its turns. When it runs out, it hits you for 15."),
            ["step_lower"] = (null, "Bottom step of the case."),
            ["step_middle"] = (null, "Middle step of the case."),
            ["step_upper"] = (null, "Top step: if the Case stays up here, its next action is the Final Ruling."),
            ["holds_the_case"] = (null, "A Deed each turn sends the Case down a step, else it climbs. At the top the Final Ruling falls. Its holder hits 2 harder."),
            ["the_commissioner"] = (null,
                "You move up the queue each turn (twice if you play 4+ cards). At the Counter it loses its Block and takes more damage."),
            ["the_sealkeeper"] = (null,
                "3 Seals give it 6 Block each turn. Break that Block and wound it in one turn: a Seal breaks, and its next phase begins."),
            ["the_municipal_dragon"] = (null,
                "Every second turn it demands 15 Gold: pay and it hoards a Permit (it gets stronger), refuse and you take 8 damage."),
            ["hoarded_permit"] = (null, "3 Block a turn, and 2 more damage on the Dragon's Assessment."),
            ["the_living_charter"] = (null,
                "One Article changes the rules for both sides. Every second turn you may keep it or strike it down for the next one."),
            ["article_of_continuance"] = (null, "Both sides keep half their Block when their turn comes round."),

            // ── Act II standard bodies (content cut 2026-10-29: every law readable on its enemy) ───────────
            ["brass_maw_delinquency"] = (null, "At 2 Overdue it collects: 7 damage. Skip a Return Slip you could have paid and it gains a Return Parcel (at most 2)."),
            ["return_parcel"] = (null, $"Its next attack deals {ActTwo.ReturnParcelDamage} more per Parcel, then the Parcels are spent."),
            ["ouroboros_delinquency"] = (null, "At 2 Overdue it collects: 7 damage and 6 Block, then files 1 Overdue anew. While it stands, a returned card costs 1 more."),
            ["mnemonic_chain_collect"] = (null, "Leave the remembered card unplayed when it comes back: 1 Overdue, owed to the Chain."),
            ["remembered_volume_rule"] = (null, "The first card you play at the Chain is remembered. Back in hand it costs 1 more; play it and the Chain takes 8."),
            ["second_person_reference"] = (null, "Cites a card in your discard. A Requisition Slip (1 Energy) returns it; else it is exhausted and the Entry gains 4 Block per cost."),
            ["orphan_citation_reference"] = (null, "After your draw, take one of your top 3 draw-pile cards into your hand: play it this turn, or owe 1 Overdue."),
            ["learned_letter"] = (null, "Play two cards of the same printed cost in a row and it learns that cost (shown here); a later pair teaches it anew."),
            ["fanged_alphabet_reference"] = (null, "Each turn it cites a card of the cost it learned. Play it, or owe it 1 Overdue."),
            ["blank_certificate_reference"] = (null, "Each turn it cites a card. Play it, or owe the Certificate 1 Overdue."),
            ["certification_required"] = (null, "Unless you played its cited card this turn, its first death leaves it at 35 HP instead."),
            ["certification_clause"] = (null, "Its death clause comes back at the start of each of its turns, until it has been used once."),
            ["stored_life"] = (null, "While the Jar stands, the body beside it survives its first death at 50% HP. Break the Jar first."),
            ["archive_regulations"] = (null, "A Misfiled card is skipped when you draw it: it goes away and you draw another."),
            ["wrong_edition_rule"] = (null, "One card in your hand is the wrong edition: it works, then it is Misfiled."),

            // ── Act II elites ──────────────────────────────────────────────────────────────────────────────
            ["colossus_distance"] = (null, $"Drops 1 each turn; at 0 it crushes you for {Elites.RollingStacksColossus.CrushDamage} and rolls back to {Elites.RollingStacksColossus.StartDistance}. Under {Elites.RollingStacksColossus.StartDistance}, each turn brings a Wheel Chock."),
            ["the_black_catalogue"] = (null, "Each turn name a card in your hand: it costs 1 less and Exhausts, or 1 more and stays in hand, until played."),
            ["catalogue_rules"] = (null, "Each turn name a card in your hand: it costs 1 less and Exhausts, or 1 more and stays in hand, until played."),
            ["the_black_ink_oracle"] = (null,
                "Every second turn it Clashes: see your top card (you may bottom it) against a plate costing 0-2. Higher: draw it. Lower: take 5 damage."),
            ["riddle_rules"] = (null,
                "Every second turn it Clashes: see your top card (you may bottom it) against a plate costing 0-2. Higher: draw it. Lower: take 5 damage."),
            ["the_volume_of_causes"] = (null, "Damage dealt to one Volume becomes Block on the other."),
            ["the_volume_of_consequences"] = (null, "Damage dealt to one Volume becomes Block on the other."),
            ["the_drawer"] = (null, "Each turn from your second it demands a card. Played, it goes in and the drawer takes double damage. Kept, you take 6."),
            ["drawer_open"] = (null, "It holds a fed card: double damage until the end of your next turn. Shut, it gains 10 Block."),
            ["the_obituary"] = (null, "It must be killed three times: each death returns it as a new life with new attacks."),

            // ── Act II bosses ──────────────────────────────────────────────────────────────────────────────
            ["the_whispering_catalogue"] = (null,
                "It mirrors you: each Deed you play this turn is 3 damage to you, each Working 4 Block for it. Play nothing: 10 damage."),
            ["the_warden_of_sealed_volumes"] = (null, "Each turn it seals a card from your hand (3 at most). Deal it 20 in one turn (shown here) to free them all."),
            ["warden_custody"] = (null, "Each card it holds adds 3 damage to its attacks."),
            ["the_curator_of_misplaced_hours"] = (null,
                "Each turn it lends a Borrowed Hour: 1 Energy now, 6 Kept Hours. Each Energy unspent at turn's end strikes off 3."),
            ["kept_hours"] = (null, "Its next attack deals 1 more damage for each, and spends them all."),
            ["the_auditor_of_returned_lives"] = (null, "Every second turn is an Audit: each card left in your hand at turn end costs you 3 HP."),
            ["audit_due"] = (null, "Each card still in your hand at the end of this turn costs you 3 HP."),
            ["the_premise"] = (null, "Two volumes are linked and share their Block. The Isolated one does nothing and takes double damage."),
            ["the_authority"] = (null, "Two volumes are linked and share their Block. The Isolated one does nothing and takes double damage."),
            ["the_conclusion"] = (null, "Two volumes are linked and share their Block. The Isolated one does nothing and takes double damage."),
            ["isolated_in_the_margin"] = ("Isolated", "Does nothing and takes double damage. Moves to the next volume when its turns run out."),

            // ── Act III elites and bosses (reworked 2026-11-03: every rule a law, every broken law a Claim) ──
            ["green_docket_body"] = (null, "Break an enemy's law and it gains a Claim: +7 damage on its attacks, at most 3."),
            ["pre_approved_violence"] = (null, "Odd rounds: violence approved, your Deeds and its attacks deal 50% more. Even rounds: every Deed breaks its law."),
            ["grandmother_web_threads"] = (null, "Every card you play spins a thread (6 at most); every Working cuts 2. On its turn each thread hits you for 3."),
            ["debt_before_passage"] = (null, "Your first hit each turn breaks its law. At half health it turns: 8 damage to itself per Claim, then your first hits deal double."),
            ["nothing_crosses_for_free"] = (null, "Each turn pay 10 Gold, or it swallows your dearest card and you break its law. 25 damage in one turn (shown here) returns them."),
            ["the_proper_line"] = (null, "Only the front Bearer acts; hitting one behind it breaks her law. She takes half damage while Bearers stand; each fallen one rises once."),
            ["line_bearer_first"] = (null, "First Line-Bearer of the procession. Only the frontmost living Bearer acts each enemy turn."),
            ["line_bearer_second"] = (null, "Second Line-Bearer of the procession. It acts only once no Bearer ahead of it stands; hitting it while one does breaks the Queen's law."),
            ["line_bearer_third"] = (null, "Third Line-Bearer of the procession. It acts only once no Bearer ahead of it stands; hitting it while one does breaks the Queen's law."),
            ["the_survey_map"] = (null, "Two laws trade places each round. Breaking the Current one breaks its law; breaking the Former gives you 1 Energy next turn."),
            ["the_magistrate_of_thorns"] = (null, "Keep the Judgment you chose and it loses 8 HP. Break it and it gains a Claim and 10 Block."),
            ["grounds_of_complaint"] = (null, "Odd rounds: no two cards of one cost in a row. Even rounds: no more than 3 cards. From half health, both."),
            ["three_rings_of_law"] = (null, "One of three laws is read each round. A law you break becomes a ring: it always stands and adds 3 to its attacks."),
            ["the_courtesies"] = (null, "Each turn she gives a gift: play it and she loses 6 HP; keep it and you break her law. Below half, gifts cost 1."),
            ["the_landscape_has_standing"] = (null, "What you played most last turn is forbidden: each one breaks its law. At 2/3 and 1/3 health it hits you 5 per Claim."),
            ["the_hill_court"] = (null, "Your first card each turn must be a Working, or you break her law. Keep it 3 turns running and she sits out a turn."),

            // ── Act IV standard bodies (reworked 2026-11-04: the Scale, the jars, Risen; each rule on its body) ──
            ["weighed"] = (null,
                "The measure: spend exactly this much Energy this turn. How far off you end up is what the labyrinth answers."),
            // ── Act IV elites ──────────────────────────────────────────────────────────────────────────────
            ["labyrinth_body"] = (null, "Uses Act IV law: Burdened, the Scale, the jars and Risen."),
            ["raising_the_obelisk"] = (null,
                "While a Hauler stands the obelisk moves 1 each round; at 4 it falls on you for 40. Haulers return 2 rounds after falling."),
            ["the_dawn_song"] = (null, "Every third round is dawn: it sings, and up to 2 of your Burdened become Entombed."),
            ["the_coils"] = (null,
                "Each round it coils tighter: 1 card fewer drawn per Coil (at most 3). Deal it 20 in one turn to loosen one."),
            ["the_riddle"] = (null,
                "Each round she names Deeds or Workings: play more of those than the other for a Sign, else 1 Entombed. At 3 she is solved."),
            ["the_devourer_waits"] = (null,
                "When your turn ends she devours your dearest card in hand for the fight and gains 2 Strength. A Feather of Truth spares it."),
            ["sekhmets_rage"] = (null,
                "Every time you lose HP she gains 1 Rage. Block one of her attacks completely and she loses all Rage."),
            ["the_four_sons"] = (null,
                "A jar of each son of Horus stands beside him, each a power. Every third round he refills a broken one."),
            ["the_brood"] = (null,
                "Three brood jars stand beside her. Every second round each intact jar hatches a Scarab that bites you 3 times for 3."),
            ["the_linen_house"] = (null,
                "Each turn it wraps a card in your hand. A wrapped card costs 0, but playing it gives you 1 Entombed."),
            ["tombbreaker"] = (null,
                "When one dies, the others gain 3 Strength and one takes up its tool. Kill all three and Tomb Gold joins your deck."),

            // ── Act IV bosses (reworked 2026-11-04) ─────────────────────────────────────────────────────────
            ["the_sealed_name"] = (null,
                "Each round he gives a command. Obey 3 and a name breaks: he loses a turn. Break all 3 names and his Ward falls."),
            ["cartouche_ward"] = (null,
                "While one of his names stands he takes 20 % less damage."),
            ["the_great_scale"] = (null, "Deeds tip it to the heart, Workings to the feather; it never resets. Level at turn end: a Feather; tipped, he bites or guards."),
            ["the_impossible_pyramid"] = (null,
                "He builds 2 courses a round. Any single hit of 12 or more tears one down. At 6 his next action is the Capstone."),
            ["her_bounty"] = (null, "Each turn Her Bounty comes to your hand: lose 7 HP, draw 4, gain 1 Energy, she stores 1 Grain. At 7 Grain: Harvest, 49."),
            ["the_house_of_life"] = (null, "He writes your first 3 Deeds and Workings; at his turn's end Deeds hit you 6, Workings give him 6 Block. Rites erase one."),
            ["selkets_vessels"] = (null,
                "Her 4 vessels pour on you in turn, one each turn of hers; broken ones pour nothing. From half, or all broken, she rises once."),
            ["the_nilometer"] = (null,
                "End your turn with 0 Energy and the Nile rises a step; with Energy left it falls. Each of the 5 levels does something."),
        };

    // Every status the rulebook names, with its name and text replaced.
    public static List<RogueDeck.Scenario.Authoring.StatusData> Apply(IReadOnlyList<RogueDeck.Scenario.Authoring.StatusData> statuses) =>
        [.. statuses.Select(s => All.TryGetValue(s.Id, out var rule)
            ? s with { NameKey = rule.Name ?? s.NameKey, DescriptionKey = rule.Text }
            : s)];
}
