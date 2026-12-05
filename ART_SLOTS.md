# Art slots — every picture the game looks for

Generated: `dotnet run --project Converter -- --art-slots ART_SLOTS.md`. **Do not edit by hand.**

**1101 pictures**: 662 cards, 292 relics, 142 bodies
(every enemy, elite and boss) and 5 the player can be. Every one of them is filled today by a PLACEHOLDER — a plate with the file's own
name and the word placeholder on it, written by `bnb-godot/tools/make-card-art.py`,
`make-relic-art.py` and `make-enemy-art.py`. A painted picture replaces one by being saved over it, so
the list below can be worked down in any order and nothing has to be registered anywhere. A slot with no
file at all is a normal state as well: a card draws an empty socket with its own code in it, a relic
draws its code, and a body draws a stick figure. Every slot on this list is a picture the game can
actually show: the demo game's leftovers left the document on 2026-09-10.

## How a slot is filled

1. Name the file after the **code** in the table and drop it in:
   `bnb-godot/assets/art/cards/<code>.png` · `bnb-godot/assets/art/relics/<code>.png` ·
   `bnb-godot/assets/art/enemies/<code>.png` · `bnb-godot/assets/art/characters/<code>.png`
2. Run `bnb-godot/tools/import-art.sh` once afterwards. Godot only reads textures it has imported, so a
   file that was merely copied in is invisible to the game until that runs (the editor does it by itself
   on focus; the headless probes do not).

The code is the entity's id, which is also what the export contract's `Presentation.Art` already says.
**An upgraded card has no slot of its own**: `levy_stamp+` is drawn from `levy_stamp.png`, so an
improvement never changes the picture. Dropping `levy_stamp+.png` in does nothing — the `+` is not part
of any file name in this game.

## What the picture has to be

- **Card art** is drawn into the frame's window at **122 × 110** points (11:10 landscape), cropped to
  fill. Draw it larger — 488 × 440 or 976 × 880 — and let the mipmaps do the reduction; the window is
  the only part of the card the picture may occupy, and the frame is printed over everything else.
- **Relic art** will be drawn (D4) as a **small square** in the right-hand strip, roughly 34 × 34
  points, larger on hover. It has to survive being that small: one object, a clear silhouette, no fine
  text. Square source, 512 × 512 or more.
- **A body** stands in its column in the arena, in a window as wide as that column and **90 to 150
  points tall**, its aspect KEPT (never cropped, never squashed): a portrait ends up about 110 points
  wide with the health bar directly under its feet. Draw it portrait on transparency — 600 × 900 or
  more — and let the mipmaps reduce it. A crowd of four narrows every column to about 110 points, so
  the silhouette has to read at half the room a duel gives it. ⚠ **And it must read at 90**: the
  figure is the part of a column that YIELDS when the arena is short (an Act V fight spends 104 points
  on its divine rule), because what a body is about to do has to be legible without scrolling and a
  picture of it does not. **Draw the body facing LEFT**, towards the
  player, who stands on the left of the arena: a picture is never mirrored by the game (a flipped body
  wears its sash on the wrong side), so the direction it faces is the direction it was drawn in.
- **A character** is the same picture as a body and drawn the same way, on transparency, portrait — but
  facing RIGHT, because the player stands on the left of the arena and looks across it. It is seen on the
  title screen beside the name, and it is the first picture of the game anybody ever sees.
- PNG, RGBA. Transparency is welcome — a card's socket is a dark recess and a relic's square carries
  its pool's frame colour, and both are meant to show through.

The relic briefs below are the design canon's own words
(`source-data/design/BnB_Final_Relics_Master_PostAudit_VISUAL_DESIGN_CANON.md` for #1–168,
`BnB_Elite_Relics_MASTER_AND_VISUAL_CANON.md` for #169–210). Frames, palettes and the label rule live
there in full; only the object line is repeated here, because that is the line that differs per relic.

## Relics — 292 pictures

The catalogue number is the design canon's, and it is not part of the file name: the id is.

### Normal relics — 98

| # | code | title | rarity | the object |
|---:|---|---|---|---|
| 1 | `levy_stamp` | Levy Stamp | common | A squat late-18th-century wooden tax stamp with a broad oval handle and a heavy oval brass stamping plate. The plate bears a simple crown-and-tally emblem rather than a modern currency symbol. |
| 2 | `brass_bookmark` | Brass Bookmark | common | A long, narrow brass bookmark with a hooked top, one pierced hole, and a short cloth tassel. Keep the silhouette tall and blade-like, more like an old reading marker than a modern bookmark strip. |
| 3 | `conservators_thread` | Conservator's Thread | common | A small wooden spool of fine conservation thread with a blunt binding needle laid diagonally across it. The thread loops around a tiny torn-paper patch as if repairing it. |
| 4 | `sun_warmed_waystone` | Sun-Warmed Waystone | common | A simple standing boundary stone with a shallow sun disk carved near the top and a single horizontal tally cut near the base. The upper edge is softened by age, not neatly geometric. |
| 5 | `five_notch_bead` | Five-Notch Bead | common | One large oval bone or hardwood bead threaded on a short cord. Exactly five deep notches are cut around the outer rim and must be clearly countable at icon size. |
| 7 | `rootbound_walking_staff` | Rootbound Walking Staff | uncommon | A crooked wooden walking staff with a simple hooked top. Its lower end has grown into three exposed roots that curl outward rather than ending in a ferrule. |
| 8 | `counterfeit_toll_writ` | Counterfeit Toll Writ | uncommon | A rolled roadside toll writ partly unfurled, with a rough border and a stamped seal that is visibly misaligned with the written authority line. The paper looks copied and suspiciously patched. |
| 9 | `emergency_inkwell` | Emergency Inkwell | uncommon | A squat ceramic or thick-glass inkwell with a simple painted cross on the front and a large goose quill standing in it. The form should resemble a portable 18th–19th-century writing bottle. |
| 10 | `ashen_wax_knife` | Ashen Wax Knife | uncommon | A short wax-and-paper knife with a rounded wooden handle and a broad, slightly asymmetrical blade appropriate for scraping and cutting sealing wax. The blade tip is darkened by soot. |
| 11 | `quiet_readers_cord` | Quiet Reader's Cord | uncommon | A looped reading cord with two modest tassels, tied in a low central knot. It should resemble a cord used to mark or hold pages in a large bound volume. |
| 14 | `withheld_hourglass` | Withheld Hourglass | rare | A narrow wooden-framed hourglass with a small cord tied tightly around its waist, visually 'holding' the sand in the upper bulb. The glass itself is plain and period-appropriate. |
| 15 | `road_claim_token` | Road-Claim Token | rare | A thick old travel token with an irregular round edge. Its face shows a winding road ending at a small boundary stake and two tiny milestone marks. |
| 19 | `lead_counterweight` | Lead Counterweight | common | A compact bell-shaped lead weight with a thick iron loop. The surface is pitted and carries one old tally line rather than a printed mass label. |
| 20 | `hollow_wax_bead` | Hollow Wax Bead | common | A thick ring-shaped wax bead with a very large central hole and one softened drip at the lower edge. It should look hand-formed, slightly lopsided, and tactile. |
| 21 | `binders_awl` | Binder's Awl | common | A short wooden-handled binder's awl with a narrow steel spike. Beside the spike is a tiny strip of parchment pierced by two stitch holes, grounding it in bookbinding rather than weaponry. |
| 22 | `carved_bone_buckle` | Carved Bone Buckle | common | A rectangular-to-oval belt buckle carved from bone, with softened corners, a central bar, and simple leaf scoring around the rim. It should look handmade and worn. |
| 24 | `redaction_knife` | Redaction Knife | uncommon | A broad scraping knife used to lift ink from parchment: short blade, rounded back, plain horn handle. One portion of the blade edge is stained dark from scraped ink. |
| 25 | `alms_basin` | Alms Basin | uncommon | A shallow pewter alms basin with a rolled lip and small foot ring. Three old coins rest inside, but the vessel remains dominant. |
| 26 | `index_bone` | Index Bone | rare | A slender carved bone index pointer shaped like an elongated finger bone, with three incised reference ticks along one side. It should resemble an old scholarly pointer, not an anatomical specimen display. |
| 30 | `iron_astrolabe` | Iron Astrolabe | rare | A compact iron astrolabe with a thick outer ring, one pierced star plate, and a single movable rule. Keep the geometry simple enough to draw repeatedly. |
| 31 | `twin_ember_brazier` | Twin-Ember Brazier | rare | A squat portable brazier with two distinct fire bowls sharing one base. Each flame is small and simple; the metal body has only a few punched air holes. |
| 33 | `rebinding_spindle` | Rebinding Spindle | rare | A broad wooden binding spindle tightly wound with book thread, crossed by two slim binding needles. A short loose end curls outward. |
| 35 | `iron_prayer_bead` | Iron Prayer Bead | common | One dense iron prayer bead on a very short cord, oversized compared with ordinary rosary beads. A simple vertical groove and a tiny punched dot decorate it. |
| 37 | `tarnished_bell` | Tarnished Bell | common | A small old hand bell with a thick lip, visible clapper, and uneven patina. One hairline crack runs upward from the rim. |
| 38 | `grave_coin` | Grave Coin | common | A worn burial coin with a chipped rim and a simple closed-eye or skull relief at the center. It should feel ancient and handled rather than decorative. |
| 39 | `bruise_cup` | Bruise Cup | common | A small dented pewter cup with a low stem. A dark violet stain pools along one side of the interior, as if the metal itself bruised. |
| 41 | `blood_price_token` | Blood-Price Token | uncommon | A flat iron or bone token pierced by a single teardrop-shaped cutout. One edge is lightly stained dark red, but the object remains mostly austere. |
| 42 | `blackthorn_brooch` | Blackthorn Brooch | uncommon | A circular thorn wreath used as a brooch, closed by a long straight pin that crosses the center. The thorn points are uneven and natural. |
| 43 | `executioners_measure` | Executioner's Measure | uncommon | A rigid measuring rod with fifteen clearly grouped notches and a broad, slightly blade-like end cap. It should read first as a measure, second as something ominous. |
| 44 | `sootglass_lens` | Sootglass Lens | uncommon | A single round smoked-glass lens in a thick old brass rim with a tiny finger loop. The glass should be almost black but still reflective. |
| 47 | `blood_stamped_bond` | Blood-Stamped Bond | rare | A formal bond folded vertically and tied with cord, bearing one dark red thumb-like seal near the lower edge. The paper remains clean and legalistic. |
| 48 | `thorn_crowned_reliquary` | Thorn-Crowned Reliquary | rare | A small domed reliquary surrounded at its roofline by a literal crown of black thorns. The reliquary body is simple enough that the thorn ring dominates. |
| 49 | `blank_folio` | Blank Folio | rare | A thick closed folio with absolutely no title, crest, clasp, or writing on the cover. One pale page corner protrudes where something was removed. |
| — | `witness_slate` | Witness Slate | common | The first time each turn you apply Liable, apply 1 more. |
| — | `ash_pan` | Ash Pan | common | The first time each combat your Exhausted pile holds 5 cards, gain 1 Energy and draw 1 card. |
| — | `remembrance_string` | Remembrance String | uncommon | At the end of your turn, each card you Retain costs 1 less until it is played. |
| — | `ember_box` | Ember Box | uncommon | Whenever Held Energy arrives, draw 1 card. |
| — | `charnel_ledger` | Charnel Ledger | rare | Unread effects happen twice. |
| — | `rowan_pin` | Rowan Pin | common | The first card you put into the pot each turn also gives 3 Block. |
| — | `three_knot_cord` | Three-Knot Cord | common | Whenever a Hex bursts, that enemy gains 1 Hexed. |
| — | `stock_bone` | Stock Bone | common | Each fight starts with a Hearth Morsel in the pot. |
| — | `greasy_ladle` | Greasy Ladle | uncommon | Whenever the pot boils, draw 1 card. |
| — | `crows_toe` | Crow's Toe | uncommon | Your first hit each turn Plucks. |
| — | `found_button` | Found Button | uncommon | Whenever an enemy's Misfortune misses, gain 4 Block. |
| — | `iron_trivet` | Iron Trivet | uncommon | At the end of your turn, gain 3 Block for each Brew in your hand. |
| — | `bone_strainer` | Bone Strainer | uncommon | Junk in the pot counts as a family you name when it boils. |
| — | `false_bottom_pot` | False-Bottom Pot | rare | The pot holds four. The Brew is made from the first three; the fourth card's gift happens when it boils. |
| — | `passing_bell` | Passing Bell | rare | When the pot boils, every Hex bursts twice. |
| — | `black_cats_collar` | Black Cat's Collar | rare | When the pot boils, Misfortune rolls twice; either roll can land. |
| — | `grandams_ember` | Grandam's Ember | rare | At the start of your turn, if the pot holds two cards, add a Hearth Morsel. |
| — | `zl_relic_bent_bristles` | Bent Bristles | common | Brooms you animate start with 2 more Momentum. |
| — | `zl_relic_coopers_hoop` | Cooper's Hoop | common | Every new bucket holds 3 more. |
| — | `zl_relic_floor_cloth` | Floor Cloth | common | When the Overflow comes, gain 1 Energy and draw 2 more cards next turn. |
| — | `zl_relic_soggy_grimoire` | Soggy Grimoire | uncommon | After each Overflow, animate a broom. |
| — | `zl_relic_oiled_handles` | Oiled Handles | uncommon | Buckets gain 1 Momentum at the end of your turn too. |
| — | `zl_relic_bristle_comb` | Bristle Comb | uncommon | Your brooms sweep the enemy with the lowest HP, not the front one. |
| — | `zl_relic_rag_bag` | Rag Bag | uncommon | When an enemy is swept out, animate a broom. |
| — | `zl_relic_drain_grate` | Drain Grate | uncommon | At the end of your turn, if no broom swept, remove 3 Puddles. |
| — | `zl_relic_masters_birch_binding` | Master's Birch Binding | rare | The Old Broom starts each fight Restless, with 2 more Momentum. |
| — | `zl_relic_iron_bound_pail` | Iron-Bound Pail | rare | A bucket that breaks stops the whole hit. |
| — | `zl_relic_dowsing_rod` | Dowsing Rod | rare | Whenever you remove Puddles, deal that much damage to a random enemy. |
| — | `zl_relic_silver_ferrule` | Silver Ferrule | rare | Your front broom's strikes hit ALL enemies. |
| — | `lt_relic_tin_fife` | Tin Fife | common | The first time each turn you issue an Order, draw 1 card, then put a card from your hand on the bottom of your draw pile. |
| — | `lt_relic_chipped_buckler` | Chipped Buckler | common | The first time each turn a Deed of yours hits a Challenged enemy, gain 4 Block. |
| — | `lt_relic_split_chinstrap` | Split Chinstrap | common | At the start of your turn, if your Open Guard lapses unspent, draw 1 card. |
| — | `lt_relic_sword_knot` | Sword Knot | uncommon | The first time each turn you spend Strength on a card, gain 1 Authority. |
| — | `lt_relic_warrant_cord` | Warrant Cord | uncommon | The first time each turn you keep a Challenge, draw 1 card. |
| — | `lt_relic_parade_spur` | Parade Spur | uncommon | At the end of your turn, if you have Open Guard, gain 1 Authority the next time an enemy attacks you before your next turn. |
| — | `lt_relic_pay_chest` | Pay Chest | uncommon | At the end of your turn, if you have 3 or more Authority, gain 5 Block. |
| — | `lt_relic_dented_gorget` | Dented Gorget | uncommon | Once each enemy phase, when an enemy hit spends your Open Guard, your first Deed next turn costs 1 less. |
| — | `lt_relic_torn_standard` | Torn Standard | rare | Whenever an Order fails, gain 1 Strength. The first time each turn you keep an Order, gain 1 Authority. |
| — | `lt_relic_full_tang` | Full Tang | rare | The first time each turn you spend Strength on a card, deal 6 damage to the weakest enemy for each Strength spent (at most 3). |
| — | `lt_relic_scarlet_epaulette` | Scarlet Epaulette | rare | The first time each turn you gain Open Guard, your next Deed this turn strikes its target once more for half of its blow. |
| — | `lt_relic_commission` | Commission | rare | Your Authority cap is 8. After a victory, keep up to 3 Authority you have left for the start of the next combat. |
| — | `we_relic_night_perch` | Night Perch | common | Whenever a bat dies, gain 5 Block. |
| — | `we_relic_copper_fang` | Copper Fang | common | Bite and Swarm Out deal 3 more damage. |
| — | `we_relic_bone_whistle` | Bone Whistle | common | At the start of your turn, if no bat is missing, gain 3 Block. |
| — | `we_relic_cracked_bowl` | Cracked Bowl | uncommon | Surplus holds 30 instead of 20. |
| — | `we_relic_mourning_veil` | Mourning Veil | uncommon | Whenever a bat dies, gain 1 more Shade. |
| — | `we_relic_rams_horn_drum` | Ram's-Horn Drum | uncommon | Whenever a bat comes back, draw 1 card. |
| — | `we_relic_owl_feather` | Owl Feather | uncommon | Taking Wing costs 5 less. |
| — | `we_relic_potters_wheel` | Potter's Wheel | uncommon | Cards that make you lose HP make you lose 1 less. |
| — | `we_relic_hollow_bones` | Hollow Bones | rare | You have 1 more bat. Your max HP doesn't change, so every bat is smaller. |
| — | `we_relic_great_wings` | Great Wings | rare | Taking Wing always costs 10. |
| — | `we_relic_iron_teeth` | Iron Teeth | rare | Your Feed works even when the attack is blocked. |
| — | `we_relic_death_mask` | Death-Mask | rare | When an enemy leaves you with one bat, you Take Wing at once if you can pay. |
| — | `bu_relic_blotting_sand` | Blotting Sand | common | Whenever a form is Approved, gain 4 Block. |
| — | `bu_relic_inkstand` | Inkstand | common | At the start of each fight, apply 3 Paperwork to ALL enemies. |
| — | `bu_relic_letter_opener` | Letter Opener | common | Whenever you Archive a Junk card, draw 1. |
| — | `bu_relic_rubber_stamp` | Rubber Stamp | uncommon | Your first card each turn stamps the next box, whatever it asks for. |
| — | `bu_relic_carbon_paper` | Carbon Paper | uncommon | When a form is Approved, the next form starts with its first box stamped. |
| — | `bu_relic_signet_ring` | Signet Ring | uncommon | Whenever you Ratify an enemy, draw 1. |
| — | `bu_relic_pending_tray` | Pending Tray | uncommon | Whenever a Queued card resolves, gain 3 Block. |
| — | `bu_relic_ear_trumpet` | Ear Trumpet | uncommon | At the start of your turn, apply 1 Doubt to an enemy that intends to attack. |
| — | `bu_relic_seal_press` | Seal Press | rare | Enemies are Ratified at 2 Seal instead of 3. |
| — | `bu_relic_double_entry` | Double Entry | rare | When a form with 4+ boxes is Approved, Paperwork hits twice. |
| — | `bu_relic_night_porter` | Night Porter | rare | At the end of your turn, your oldest Queued card resolves. |
| — | `bu_relic_dead_letter_box` | Dead Letter Box | rare | Whenever you Archive a card, deal 3 damage to ALL enemies. |

### Shop relics — 49

| # | code | title | rarity | the object |
|---:|---|---|---|---|
| 51 | `pawnbrokers_loupe` | Pawnbroker's Loupe | shop | A folding jeweler's loupe with a large circular lens and a smaller protective cover hinged beneath it. Place one tiny old coin under the lens. |
| 54 | `bounty_hook` | Bounty Hook | shop | A strong curved copper hook with a small waxed bounty tag tied near the eye. The hook is blunt enough to look like gear rather than a weapon. |
| 56 | `bent_auction_gavel` | Bent Auction Gavel | shop | An old wooden auction gavel whose handle visibly bows sideways, banded once with copper. The head is simple and heavy. |
| 60 | `apprentices_whetstone` | Apprentice's Whetstone | shop | A plain rectangular sharpening stone sitting in a shallow wooden tray, with one deep worn groove where blades have repeatedly passed. No industrial holder. |
| 61 | `backroom_kettle` | Backroom Kettle | shop | A squat copper kettle with a high swinging handle, short spout, and heavily soot-darkened underside. The lid knob resembles an old coin. |
| 62 | `crooked_display_case` | Crooked Display Case | shop | A small glass-front cabinet on short feet, built from dark wood with copper corner brackets. One shelf is visibly slanted and the whole case leans slightly. |
| 63 | `turnover_bell` | Turnover Bell | shop | A small period hand/service bell on a low copper stand, with a circular arrow engraved around the base to suggest changing stock. It should feel like a tavern or shop bell, not a modern reception bell. |
| 64 | `debtors_signet` | Debtor's Signet | shop | A broad copper signet ring with a split coin motif crossed by a small chain link on the face. One side of the ring is visibly worn thin. |
| 67 | `twin_lock_chest_key` | Twin-Lock Chest Key | shop | A large copper-and-iron key with a double-loop bow and two distinct sets of teeth on the bit. The shaft is slightly too long, emphasizing its special access function. |
| 68 | `appraisers_chalk` | Appraiser's Chalk | shop | Two short sticks of white appraisal chalk tied together with thin copper wire. One stick bears a small star cut into its end. |
| — | `copper_receipt_roll` | Glass Inkwell | shop | Your attacks deal 25% more damage. Attacks against you deal 25% more damage. |
| — | `oilcloth_wrap` | Oilcloth Wrap | shop | Your hand is not discarded at the end of your turn. You draw 2 fewer cards at the start of each turn. |
| — | `witchmarket_purse` | Iron Thimble | shop | Every attack hit against you deals 1 less damage. Every Block you gain is 1 less. |
| — | `rushlight` | Rushlight | shop | Your first card each turn costs 0. You draw 1 fewer card at the start of each turn. |
| — | `tinder_pouch` | Tinder Pouch | shop | Whenever a card is Exhausted, gain 5 Block. Resting at a campfire heals 10 HP less. |
| — | `merchant_punchcard` | Stale Loaf | shop | Your first turn each combat has 2 less Energy. Every later turn, gain 1 Energy. |
| — | `warranty_tag` | Pawned Wedding Ring | shop | When picked up, lose 7 Max HP. Start each combat with 2 Strength. |
| — | `indemnity_stamp` | Long-Form Ledger | shop | Every card reward shows one more card to choose from. Everything in a Shop costs 10% more. |
| — | `cracked_cauldron` | Cracked Cauldron | shop | The pot boils at two. Brews give only those two gifts. |
| — | `yesterdays_jar` | Yesterday's Jar | shop | After each boil, the last ingredient stays. Your first ingredient each turn isn't free. |
| — | `apothecarys_scale` | Apothecary's Scale | shop | Ingredients cost no Energy. Brews lose Retain. |
| — | `hag_stone` | Hag Stone | shop | Two of one family make a Strong Brew. You can't make Hidden Recipes. |
| — | `blood_pudding` | Blood Pudding | shop | Every Morsel fills two places. Whenever you Pluck, lose 1 HP. |
| — | `mandrake_root` | Mandrake Root | shop | Whenever the pot boils, gain 1 Energy and lose 2 HP. |
| — | `zl_relic_rain_barrel` | Rain Barrel | shop | The Overflow comes at 15 Puddles and deals 15. |
| — | `zl_relic_pump_handle` | Pump Handle | shop | Sweeps give 2 Momentum, and each brings 2 Puddles. |
| — | `zl_relic_lead_lined_pail` | Lead-Lined Pail | shop | Buckets can't break. A bucket that would break adds 3 Puddles instead. |
| — | `zl_relic_wash_copper` | Wash Copper | shop | Start each fight with 2 more brooms and 5 Puddles. |
| — | `zl_relic_masters_hourglass` | Master's Hourglass | shop | Gain 1 Energy each turn. Sweeping no longer adds Momentum. |
| — | `zl_relic_leaky_roof` | Leaky Roof | shop | Draw 1 more card each turn. Add 1 Puddle at the start of each turn. |
| — | `lt_relic_lead_knuckles` | Lead Knuckles | shop | Once each turn, when you play a Deed with Open Guard, you may Exhaust another card from your hand to deal 8 more damage to its target. |
| — | `lt_relic_iron_shackle` | Iron Shackle | shop | The first time each turn you issue a Challenge, you may gain 1 Open Guard to apply 2 Doubt to its target. |
| — | `lt_relic_brandy_flask` | Brandy Flask | shop | After a victorious combat, heal half the HP Open Guard cost you in it (at most 6). |
| — | `lt_relic_badge_chain` | Badge Chain | shop | Once each turn, when you keep a Challenge, you may turn 1 of the Authority it gave you into 1 Strength. |
| — | `lt_relic_worn_epaulette` | Order of the Day | shop | The first time each turn you keep an Order, your next Working costs 1 less, this turn or the next. |
| — | `lt_relic_spur_buckle` | Promissory Note | shop | Once each turn, after a card spends your Strength, you may spend 1 more Strength to gain 1 Energy. |
| — | `lt_relic_regimental_drum` | Regimental Drum | shop | Start each combat with 1 Open Guard, 1 Authority and 1 Strength. |
| — | `we_relic_blood_ledger` | Blood Ledger | shop | When you win a fight with no HP lost, gain 1 Reclaimed Blood. Taking Wing costs 5 more. |
| — | `we_relic_second_heart` | Second Heart | shop | You draw 1 more card each turn. A hit can kill two bats. |
| — | `we_relic_clay_mask` | Clay Mask | shop | You have 1 more bat. Hits can kill any number of bats. |
| — | `we_relic_funeral_bell` | Funeral Bell | shop | Whenever a bat dies, deal 6 damage to ALL enemies. Your Feed heals 1 less. |
| — | `we_relic_gluttons_bowl` | Glutton's Bowl | shop | Your Feed heals 2 more. Taking Wing costs 10 more. |
| — | `we_relic_tablet_shard` | Tablet Shard | shop | Each Aspect needs 5 less Reclaimed Blood. Each fight starts with your front bat dead. |
| — | `bu_relic_clerks_bonus` | Clerk's Bonus | shop | When a form is Approved, gain 1 Energy. You can't see tomorrow's form. |
| — | `bu_relic_express_lane` | Express Lane | shop | Forms have one box fewer. Approved forms don't make Paperwork hit. |
| — | `bu_relic_burn_bag` | Burn Bag | shop | Whenever you Archive a card, draw 1. At the end of your turn, add a Red Tape to your discard pile. |
| — | `bu_relic_ticket_roll` | Ticket Roll | shop | Queued cards resolve twice. You draw 1 fewer card each turn. |
| — | `bu_relic_witness_box` | Witness Box | shop | Enemies' Doubt makes their attacks deal 50% less instead of 25%. Enemies lose all Doubt at the end of their turn. |
| — | `bu_relic_lead_seal` | Lead Seal | shop | Each Ratify gives 2 Ratified, but no longer stamps a box. |

### Event relics — 43

| # | code | title | rarity | the object |
|---:|---|---|---|---|
| 75 | `originality_stamp` | Originality Stamp | event | A distinctive star-edged hand stamp with a feather-and-spark engraving. Beside it lie two slightly offset violet seal impressions, one darker than the other. |
| 76 | `unclaimed_property_tag` | Unclaimed Property Tag | event | A blank old property tag with no owner name, tied to an empty loop of cord as though removed from an object. The pale-violet frame supplies the uncanny event identity. |
| 77 | `uncalled_ticket` | Uncalled Ticket | event | A thick numbered waiting ticket with scalloped edges and a tiny clock-hand emblem, but no validation tear or call mark. The number is hand-written, not machine printed. |
| 78 | `threshold_ward` | Threshold Ward | event | A small old doorway and threshold stone seen front-on, with a restrained violet ward sigil painted across the threshold. The door is half open into darkness. |
| 79 | `crossed_out_map` | Crossed-Out Map | event | A folded old road map covered in faint hand-drawn paths, with one enormous violet X crossing the official route and a thinner alternate path sneaking around it. |
| 80 | `inherited_bone_folder` | Inherited Bone Folder | event | A polished bone paper-folder, long and leaf-shaped, with a worn family initial near the handle and one old repair band around the middle. |
| 81 | `unreturned_library_card` | Unreturned Library Card | event | A hand-written library borrowing card with several old due-date entries, the latest one crossed repeatedly but never closed. The lower edge is softened from years of use. |
| 82 | `reversible_shelf_label` | Reversible Shelf Label | event | Two small wooden or ivory shelf labels connected back-to-back by a simple hinge, with opposing arrows or category marks on the two faces. |
| 83 | `blank_cameo` | Blank Cameo | event | An ornate oval cameo brooch frame containing nothing but a smooth blank pale-violet field. The clasp is visible at the back edge. |
| 84 | `vow_bead` | Vow Bead | event | A single pale bead threaded between two tight knots on a short cord. The cord continues only a little beyond each knot, making the object feel deliberately constrained. |
| 85 | `inverted_sealstone` | Inverted Sealstone | event | A carved sealstone mounted upside down on a short pedestal so the engraved seal face points upward instead of downward. A faint violet impression appears above it like a reversed echo. |
| 86 | `mootcap` | Mootcap | event | A broad mushroom cap worn like a tiny cap, with no visible stem except a short central nub. A restrained ring of spores drifts around the edge. |
| 87 | `dissenting_spore` | Dissenting Spore | event | One round spore head on a thin stalk releasing a halo of tiny dots, except for one larger spore visibly drifting in the opposite direction. |
| 88 | `antway_marker` | Antway Marker | event | A small boundary marker stone with a single-file ant trail entering on one side and leaving on the other. One ant is carved larger at the center. |
| 89 | `complaint_leaf` | Complaint Leaf | event | A dry broad leaf covered with tiny scratch-like lines resembling cramped petitions along the veins. One edge is folded as if repeatedly handled. |
| 90 | `guest_right_brooch` | Guest-Right Brooch | event | An oval brooch shaped like an open doorway, with a tiny cup and loaf relief facing each other across the opening. The pin runs horizontally behind it. |
| 91 | `cup_of_the_lowest_mark` | Cup of the Lowest Mark | event | A simple old measuring cup or goblet with several faint etched level lines, but one unusually low line is darkened and violet. |
| 92 | `red_linen_knot` | Red Linen Knot | event | A thick strip of red funerary linen tied into one compact square knot with two broad frayed tails. Keep the knot simple and physical. |
| 93 | `blank_cartouche` | Blank Cartouche | event | A stone or ivory cartouche frame with a completely scraped-clean center. Fine chisel dust sits at the bottom edge. |
| 94 | `jar_of_borrowed_breath` | Jar of Borrowed Breath | event | A small corked glass jar containing a pale violet spiral of breath or vapor that curls upward but never escapes. The jar itself is plain and old. |
| 95 | `broken_royal_weight` | Broken Royal Weight | event | A crowned ceremonial weight split by a large diagonal crack, with the two halves still touching at the base. The royal emblem is visibly bisected. |
| 96 | `petition_chisel` | Petition Chisel | event | A short stoneworker's chisel with a wooden striking end and several tiny petition lines incised along the flat blade. It looks used for carving words, not masonry alone. |
| 97 | `tablet_of_the_missing_name` | Tablet of the Missing Name | event | A thick stone tablet with a broad rectangular name panel deliberately scraped away, leaving rough borders around a smooth blank center. |
| 98 | `funerary_linen_coil` | Funerary Linen Coil | event | A compact roll of funerary linen with one long frayed strip unwinding downward. Faint violet funerary marks appear only on the outer wrap. |
| 99 | `mercy_counterweight` | Mercy Counterweight | event | A small hanging counterweight engraved with a feather on one face and a single shallow crack on the other. A tiny loop allows it to hang from a scale. |
| — | `we_aspect_remembered` | Remembered | event | Aspect. You have 1 more bat. |
| — | `we_aspect_winged_god` | Winged God | event | Aspect. Your Feed heals 1 more. |
| — | `we_aspect_written_back_in` | Written Back In | event | Aspect. You have 1 more bat. |
| — | `we_relic_reclaimed_blood` | Reclaimed Blood | event | Surplus left at the end of a fight becomes Reclaimed Blood (10 Surplus each). At 8, 20 and 35 you take a new Aspect. |
| — | `trial_infirmary` | The Infirmary | event | Encounter Trial only: after every fight you win, heal to full. |
| — | `mod_overtime` | Overtime | event | Run modifier. Enemies start every fight with 1 Strength per act. |
| — | `mod_statute_of_limitations` | Statute of Limitations | event | Run modifier. From round 8 of a fight, enemies gain 3 Strength every round. |
| — | `mod_spite_filing` | Spite Filing | event | Run modifier. Every enemy that falls deals 5 damage to you. |
| — | `mod_strict_filing` | Strict Filing | event | Run modifier. Card rewards offer one card fewer. |
| — | `mod_inherited_debt` | Inherited Debt | event | Run modifier. You started with two curses in your deck. |
| — | `mod_glass_seal` | Glass Seal | event | Run modifier. You deal double damage, but have half your max HP. |
| — | `mod_paper_trail` | Paper Trail | event | Run modifier. You gain double gold; cards, relics and potions in shops cost double. |
| — | `mod_clerical_error` | Clerical Error | event | Run modifier. Each turn one random card in your hand costs 0 and another costs 1 more. |
| — | `mod_sealed_envelopes` | Sealed Envelopes | event | Run modifier. Card rewards are face down, but offer one card more. |
| — | `mod_bureaucratic_sacrifice` | Bureaucratic Sacrifice | event | Run modifier. No card rewards; each enemy that falls leaves a card to choose with a chance of 1 in 4. |
| — | `mod_requisition_form` | Requisition Form | event | Run modifier. At the start of every act, choose one of ten cards from your pool. |
| — | `mod_second_opinion` | Second Opinion | event | Run modifier. Every card reward can be drawn anew once. |
| — | `mod_signing_bonus` | Signing Bonus | event | Run modifier. You started with a random rare relic. |

### Boss relics — 66

| # | code | title | rarity | the object |
|---:|---|---|---|---|
| 100 | `unfinished_docket` | Unfinished Docket | boss | A half-bound docket with several written pages at the top and a conspicuously blank lower half. One loose sheet protrudes from the unfinished binding. |
| 101 | `red_ribboned_matter` | Red-Ribboned Matter | boss | A thick bundle of official papers wrapped in an exaggerated deep-red ribbon tied across both axes. A small gold seal sits at the knot. |
| 102 | `backlog_counterseal` | Backlog Counterseal | boss | A heavy round counterseal with three stepped concentric levels, each carrying a small backlog notch. It should look weighty, layered, and official. |
| 103 | `brass_service_bell` | Brass Service Bell | boss | An ornate old brass service bell with a domed body, visible clapper, and a ring of small queue numerals engraved around the base. |
| 104 | `priority_sash` | Priority Sash | boss | A broad ceremonial sash folded into a loop, with one large numbered priority medallion pinned at the lower crossing. Fringed ends hang unevenly. |
| 105 | `ivory_number_disc` | Ivory Number Disc | boss | A thick ivory service disc with a large hand-carved number at center and three tiny queue dots around the rim. The edge is slightly worn and chipped. |
| 106 | `access_seal_shard` | Access Seal-Shard | boss | A jagged fragment of a once-large royal seal, with a clear keyhole cut into the surviving face. Gold veins mark where it broke from the whole. |
| 107 | `testimony_seal_shard` | Testimony Seal-Shard | boss | A second jagged seal fragment, differently shaped, engraved with a quill crossing a small eye. Keep the broken edges asymmetrical. |
| 108 | `execution_seal_shard` | Execution Seal-Shard | boss | A narrow spear-shaped seal shard engraved with a downward sword. One edge is sharper and darker than the others. |
| 109 | `stamped_expedition_writ` | Stamped Expedition Writ | boss | A rolled expedition writ partly unfurled to reveal a winding route and three small milestone marks, finished with a large gold civic seal. |
| 110 | `civic_entry_warrant` | Civic Entry Warrant | boss | A stiff formal warrant framed by a simple city-gate arch motif. The central text area is sparse and the lower corner carries a royal/civic seal. |
| 111 | `inspectors_brass_charter` | Inspector's Brass Charter | boss | A rigid brass-edged charter plate with a central eye-over-balance engraving and four riveted corners. It should look inspectorial and durable rather than like a loose paper. |
| 112 | `continuance_fragment` | Continuance Fragment | boss | A torn charter fragment whose decorative border line continues cleanly off the broken edge, as if the law extends beyond the surviving piece. |
| 113 | `right_of_redress` | Right of Redress | boss | A formal writ with a circular return-arrow ornament curling around the seal at the bottom. The arrow should look engraved and historical, not UI-like. |
| 114 | `margin_of_appeal` | Margin of Appeal | boss | A legal page with an absurdly wide decorated margin taking nearly half the sheet, while the actual text is compressed into the remaining space. A small appeal ribbon hangs below. |
| 115 | `errata_ribbon` | Errata Ribbon | boss | A long narrow ribbon marked by a sequence of tiny stitched corrections, crosses, and replacement strokes. One end is folded back over itself. |
| 116 | `index_of_contradictions` | Index of Contradictions | boss | A compact index volume with three tabs on each side pointing in opposing directions. Two small index arrows on the cover contradict each other. |
| 117 | `registry_tab` | Registry Tab | boss | One oversized brass-and-ivory registry tab detached from a larger ledger, shaped like a broad stepped label with a short insertion tongue. |
| 118 | `custody_shackle` | Custody Shackle | boss | A single old iron cuff attached by a short chain to a tiny book-shaped lock plate. The cuff is open only a finger's width. |
| 119 | `master_release_key` | Master Release Key | boss | A large ornate master key whose bow resembles an open book and whose long bit has a single oversized release tooth. |
| 120 | `release_tag` | Release Tag | boss | A thick parchment tag with a broken chain ring still attached to its eyelet. The lower edge bears one broad gold release stripe. |
| 121 | `misdated_pocket_watch` | Misdated Pocket Watch | boss | An old pocket watch with two conflicting date rings and hands that disagree. One tiny calendar wheel peeks through the face. |
| 122 | `borrowed_minute` | Borrowed Minute | boss | A tiny removable minute-hand token attached to a short watch chain and one circular pivot piece, as though literally borrowed from a clock. |
| 123 | `deferred_appointment_book` | Deferred Appointment Book | boss | A small appointment book clasped shut by an hourglass-shaped metal latch. Several page tabs protrude, but none is open. |
| 124 | `identity_writ` | Identity Writ | boss | A formal identity parchment with an empty oval portrait medallion near the top and a tied seal at the bottom. The portrait space is deliberately blank. |
| 125 | `settled_ledger` | Settled Ledger | boss | A thick ledger closed with a horizontal balance-shaped clasp and a neat final ribbon marker tucked fully inside. No loose pages or unresolved tags remain. |
| 126 | `closure_writ` | Closure Writ | boss | A completed writ rolled inward from both top and bottom and tied at the center with a dark cord, leaving almost no text exposed. |
| 127 | `premise_slip` | Premise Slip | boss | A very small single slip of paper with one heavily decorated first line and a folded lower corner. It should look deliberately preliminary and incomplete. |
| 128 | `concordance_thread` | Concordance Thread | boss | One taut thread connecting two tiny brass page tabs, each facing the other. The thread forms a shallow arc and nothing else distracts from it. |
| 129 | `conclusion_leaf` | Conclusion Leaf | boss | A single leaf-shaped parchment slip with a strong final flourish at its pointed lower end. A tiny closing dot sits above the point. |
| 130 | `boundary_tally` | Boundary Tally | boss | A carved boundary stake with alternating road marks on one side and root-like cuts on the other. Three deep tally notches run down the center. |
| 131 | `counter_petition_twine` | Counter-Petition Twine | boss | Two cords twisted in opposite directions around a miniature rolled petition, ending in a firm central knot. The cords visibly oppose each other. |
| 132 | `signed_settlement` | Signed Settlement | boss | Two narrow settlement papers overlap and are joined by one shared signature seal at their crossing point. Both ends are neatly trimmed and calm. |
| 133 | `countersealed_ring_of_passage` | Countersealed Ring of Passage | boss | A thick old signet ring whose face is a deep arched doorway with a small path entering it. Leaf engraving runs around the band. |
| 134 | `countersealed_ring_of_restraint` | Countersealed Ring of Restraint | boss | A matching ring family silhouette, but the face contains one heavy chain link trapped inside an oval border. The band has tighter thorn-like engravings. |
| 135 | `countersealed_ring_of_keeping` | Countersealed Ring of Keeping | boss | The third matching ring uses a square lock and keyhole on its face, with two tiny leaf curls holding the lock in place. |
| 136 | `honey_spoon` | Honey Spoon | boss | A simple old silver spoon with a long narrow handle and one visible drop of honey hanging from the bowl. A tiny domestic floral engraving sits near the grip. |
| 137 | `better_chair_cushion` | Better Chair Cushion | boss | A thick tufted chair cushion with four corner tassels and one neatly stitched clause mark in the center. It should feel domestic and old-fashioned. |
| 138 | `last_slice_tin` | Last-Slice Tin | boss | A round lidded tin whose lid has a pie-slice-shaped gap revealing the final piece inside. Small old floral marks ring the rim. |
| 139 | `surveyed_milestone` | Surveyed Milestone | boss | A standing milestone carved with three clear horizontal threshold lines at descending heights and a small route mark above them. |
| 140 | `survey_cairn` | Survey Cairn | boss | A carefully balanced cairn of four stones with a small sealed tablet visibly buried beneath the lowest stone. The stack is stable and symmetrical. |
| 141 | `loadstone_cairn` | Loadstone Cairn | boss | A rough cairn built around one dark magnetic lodestone at the center, with two tiny iron fragments visibly pulled toward it. The stack is more irregular than Survey Cairn. |
| 142 | `royal_grace_cup` | Royal Grace Cup | boss | An ornate fae court chalice with three small reliefs around the bowl: a flame/spark, a parchment leaf, and a shield. Keep the shape elegant and old, not jeweled excess. |
| 143 | `hollow_court_token` | Hollow-Court Token | boss | A royal token with a large hollow center and exactly three deep notches around its rim. A tiny crown sits at the top of the inner ring. |
| 144 | `silver_name_tally` | Silver Name-Tally | boss | A narrow silver tally stick with three groups of carved name-runes and a small loop at the top. The lower tip is pointed like an old counting tag. |
| 145 | `crown_of_the_three_names` | Crown of the Three Names | boss | A dramatic royal crown with three tall front plaques, each shaped like a tiny cartouche and each carrying a different abstract name-mark. Avoid modern lettering or Latin words. |
| 146 | `edict_of_the_open_audience` | Edict of the Open Audience | boss | A large formal scroll held open by two side rods, with the lower seal visibly broken and the text fully exposed. The scroll feels ceremonial rather than administrative-modern. |
| 147 | `eternal_cartouche` | Eternal Cartouche | boss | A thick unbroken cartouche loop of stone and gold with no beginning or end, enclosing a deep-purple empty field. The base is minimal. |
| 148 | `feather_of_perfect_measure` | Feather of Perfect Measure | boss | A long pale feather resting exactly level across a tiny gold balance line, with no visible pan. The quill tip aligns precisely with the center mark. |
| 149 | `acquittal_scarab` | Acquittal Scarab | boss | A funerary scarab with its wing cases open and a tiny broken chain falling beneath it. The body remains compact and symmetrical. |
| 150 | `balance_of_the_two_pans` | Balance of the Two Pans | boss | An ornate funerary balance with two shallow pans, one engraved with a small blade and the other with a small scroll. The central post uses a feather finial. |
| 151 | `impossible_capstone` | Impossible Capstone | boss | A heavy pyramid capstone drawn with subtly impossible perspective: one edge appears to meet two incompatible faces. Keep the geometry simple enough to redraw by hand. |
| 152 | `pyramidion_of_repetition` | Pyramidion of Repetition | boss | A small pyramidion with a faint second outline echoing behind it, offset just enough to imply repetition. The front face has one repeating chevron motif. |
| 153 | `crooked_plumb_line` | Crooked Plumb Line | boss | A plumb bob hanging from a visibly bent or kinked cord, yet the heavy bob still points straight down. A short crossbar anchors the top. |
| 154 | `black_granary_key` | Black Granary Key | boss | A large blackened key whose bow is shaped like a grain sheaf and whose bit resembles a simple granary door latch. It should look heavy and agricultural. |
| 155 | `granary_reserve_seal` | Granary Reserve Seal | boss | A round reserve seal showing a tightly bound sheaf of grain surrounded by a thick raised rim. A tiny fullness line arcs beneath the sheaf. |
| 156 | `ration_seal` | Ration Seal | boss | A divided ration seal with one simple loaf at center and four wedge-like measure marks around the edge. The form is flatter and more utilitarian than the Reserve Seal. |
| 157 | `palimpsest_reed` | Palimpsest Reed | boss | A reed pen whose current dark stroke is shadowed by one faint older stroke beneath it, as if writing over erased text. The reed itself is slim and traditional. |
| 158 | `erasure_tablet` | Erasure Tablet | boss | A stone writing tablet with a large scraped-smooth center, faint former lines barely visible at the edges, and a small pile of scraping dust below. |
| 159 | `correction_reed` | Correction Reed | boss | A reed pen with a tiny hooked scraping blade at the opposite end, making it a two-ended writing/correction tool. One corrected line sits beside it. |
| 160 | `canopic_cabinet` | Canopic Cabinet | boss | A compact four-compartment wooden cabinet with four simple canopic-jar silhouette plaques on the doors. The cabinet stands on short block feet and has one side ring. |
| 161 | `resin_shroud` | Resin Shroud | boss | A folded funerary shroud draped into a broad triangular silhouette, with three glossy black resin bands crossing the linen. The edges are frayed and old. |
| 162 | `basin_of_black_natron` | Basin of Black Natron | boss | A shallow stone ritual basin filled with coarse black natron crystals, with one small wooden scoop resting against the rim. The basin is low and wide. |
| 166 | `sluice_gate_of_the_two_lands` | Sluice Gate of the Two Lands | boss | A miniature double sluice gate with two adjacent shutters: one visibly raised, one lowered. Reed motifs flank the structure and a small water line runs beneath. |
| 167 | `flood_reckoning_crown` | Flood-Reckoning Crown | boss | A royal crown whose band carries four stepped water-level marks and reed finials. One side rises slightly higher, hinting at changing flood state. |
| 168 | `black_flood_vessel` | Black Flood Vessel | boss | A broad black ceramic flood jar with a carved wave band and a single dark stream spilling over one side. The jar body is almost silhouette-black against the ivory icon field. |

### Elite relics — 32

| # | code | title | rarity | the object |
|---:|---|---|---|---|
| — | `case_that_climbed` | Docket Clip | elite | The first time an enemy falls each fight, gain 1 Energy and draw a card. |
| — | `thrice_struck_appointment` | Appointment Card | elite | Every third turn, draw one more card. |
| — | `shutter_key_late_hour` | Shutter Key | elite | End a turn having played nothing and the shutter pays for it: 12 Block and 1 Energy at your next hand. |
| — | `chair_of_the_ninth_hour` | Waiting Chair | elite | Two more cards in your opening hand, and one fewer on the turn after. |
| — | `contempt_ledger_nail` | Ledger Nail | elite | Every negative status you take is filed against the weakest enemy: 1 Doubt. |
| — | `inventory_lantern_glass` | Lantern Glass | elite | Every shop will strike one card from your deck for nothing. |
| — | `gate_chain_counterweight` | Gate Weight | elite | Deal 20 or more damage in one turn and your first card next turn costs 1 less. |
| — | `cracked_bell_lip` | Bell Shard | elite | The first Overdue filed against you each fight: 10 Block and a card. |
| — | `roller_pin_of_the_stacks` | Stack Roller | elite | The first card misfiled against you each fight is replaced. |
| — | `blank_line_black_book` | Black Book | elite | Every card reward shows one more card to choose from. |
| — | `strip_of_censoring_ink` | Censor's Strip | elite | Every fight opens with 8 Block: the first blow is blacked out. |
| — | `line_between_the_volumes` | Volume Clasps | elite | The second card you play each turn strikes 4 harder. |
| — | `drawer_within_a_drawer` | Nested Drawer | elite | The first card you exhaust each fight comes back to your discard pile. |
| — | `the_third_ending` | Third Obituary | elite | Once each fight, the blow that would end you is struck through instead: you stand at 8. |
| — | `pre_approved_antler_tine` | Antler Tine | elite | The first Safe-Conduct you spend each fight is not spent. |
| — | `mended_thread` | Mended Silk | elite | Every fight opens with 1 Safe-Conduct, and spending one gives 3 Block. |
| — | `toll_stone_wrong_bank` | Toll Stone | elite | The first Claim laid on you each fight also gives 6 Block. |
| — | `coin_left_in_the_throat` | Throat Coin | elite | Every Claim laid on you leaves 2 Block behind, and every victory leaves 10 Gold. |
| — | `head_of_the_line` | Notched Bark | elite | Play three cards in a turn and the line is kept: draw 2. |
| — | `obsolete_boundary_cord` | Boundary Cord | elite | Every turn in which something on you lapsed of its own accord: 3 Block. |
| — | `thorn_chosen_from_three` | Three Thorns | elite | At every opening hand, choose: 10 Block, a card and 1 Energy, or 6 damage to every enemy. |
| — | `libation_bowl` | Libation Bowl | elite | Every fight opens with a Feather on you: your first attack deals 5 more. |
| — | `sekhmets_claw` | Sekhmet's Claw | elite | The first time you lose HP each fight, gain 2 Strength. |
| — | `broken_granary_seal` | Granary Seal | elite | The first time each fight you strike an enemy that is behind Block: 8 more damage. |
| — | `cut_corvee_rope` | Cut Rope | elite | Every third Burdened surcharge you pay gives 1 Energy back. |
| — | `a_ring_put_back` | Returned Ring | elite | What you did not keep keeps paying: every victory leaves 15 Gold. |
| — | `heart_lighter_than_the_feather` | Light Heart | elite | Not devoured: every victory heals 4. |
| — | `overseers_linen_shears` | Linen Shears | elite | The first thing that fades from you each fight: heal 3 and gain 3 Block. |
| — | `riddles_third_answer` | Riddle Tablet | elite | Every fight opens with 2 Ward Wax on you and 1 Seal on the enemy with the least health. |
| — | `lamp_thiefs_wick` | Stolen Wick | elite | When an enemy falls, gain 2 Block for every enemy still standing. |
| — | `decan_star_table_chip` | Star Table | elite | Every sixth turn, one affliction leaves you. |
| — | `processional_step_stone` | Step Stone | elite | Every third turn, your first card costs nothing. |

### Mimic relics — 4

| # | code | title | rarity | the object |
|---:|---|---|---|---|
| 207 | `tooth_from_the_false_lid_1` | Tooth From the False Lid I | mimic | Every fight opens behind the tooth: 4 Block. It comes with a splinter of the oak it grew through. |
| 208 | `tooth_from_the_false_lid_2` | Tooth From the False Lid II | mimic | Every fight opens behind the tooth: 8 Block. It comes with a brass hinge, still screwed to it. |
| 209 | `tooth_from_the_false_lid_3` | Tooth From the False Lid III | mimic | Every fight opens behind the tooth: 12 Block and heal 2. It comes with the lock-plate, its keyhole ringed with tooth-marks. |
| 210 | `tooth_from_the_false_lid_4` | Tooth From the False Lid IV | mimic | Every fight opens behind the tooth: 16 Block and heal 4. It comes with the whole false lid, folded shut around it like a jaw at rest. |

## Bodies — 142 pictures

Every enemy, elite and boss in the game. No visual canon was written for the bodies, so
the row carries what the fight itself says: how much it can take, how many rooms use it,
and one of those rooms by name. The role is what the picture has to BE — a body that is
ever met in a boss room is drawn as a boss, even if it also turns up as filler.

### Boss bodies — 30

| code | title | HP | rooms | met in |
|---|---|---:|---:|---|
| `architect_of_the_impossible_pyramid` | The Architect | 631 | 1 | The Architect |
| `auditor_of_returned_lives` | The Auditor of Returned Lives | 288 | 1 | The Auditor of Returned Lives |
| `curator_of_misplaced_hours` | The Curator of Misplaced Hours | 278 | 1 | The Curator of Misplaced Hours |
| `deputy_undersecretary` | The Deputy Undersecretary | 130 | 1 | The Deputy Undersecretary |
| `enlil_voice_of_the_unalterable_decree` | Enlil, Lord of the Wind, Whose Word Cannot Be Unspoken | 1100 | 1 | The Ring of Decrees |
| `first_scribe_of_the_house_of_life` | The First Scribe | 569 | 1 | The First Scribe |
| `gcr_authority` | The Authority | 72 | 1 | The Grand Cross-Reference |
| `gcr_conclusion` | The Conclusion | 76 | 1 | The Grand Cross-Reference |
| `gcr_premise` | The Premise | 68 | 1 | The Grand Cross-Reference |
| `grandmother_clause` | Grandmother Clause | 350 | 1 | Grandmother Clause |
| `inanna_mistress_of_the_eanna_ledger` | Inanna, Queen of Heaven, Who Descended to the Great Below | 1050 | 1 | The Seven Gates |
| `lady_of_the_black_granaries` | Renenutet | 585 | 1 | Renenutet |
| `living_charter` | The Living Charter | 134 | 1 | The Living Charter |
| `lord_sealkeeper` | The Lord Sealkeeper | 136 | 1 | The Lord Sealkeeper |
| `mother_of_natron_and_resin` | Selket | 600 | 1 | Selket |
| `municipal_dragon` | The Municipal Dragon | 142 | 1 | The Municipal Dragon |
| `nanna_sin_lord_of_the_counted_moon` | Nanna-Suen, Lord of the Counted Moon, Father of the Sun and the Morning Star | 1000 | 1 | The Counted Moon |
| `nanshe_keeper_of_the_just_ration` | Nanshe, Lady of the Just Measure, Who Reads the Dreams of Kings | 900 | 1 | The Just Measure |
| `nisaba_keeper_of_the_first_tablet` | Nisaba, Lady of the Reed Stylus, Who Writes What Must Come | 950 | 1 | The Reed Stylus |
| `notary_of_old_growth` | The Notary of Old Growth | 360 | 1 | The Notary of Old Growth |
| `ombudsman_of_root_and_road` | The Ombudsman of Root and Road | 342 | 1 | The Ombudsman of Root and Road |
| `pharaoh_of_the_sealed_name` | The Pharaoh | 615 | 1 | The Pharaoh |
| `queen_of_the_flood_reckoning` | Anuket of the Cataract | 615 | 1 | Anuket of the Cataract |
| `queen_under_the_hill` | The Queen Under the Hill | 392 | 1 | The Queen Under the Hill |
| `queue_commissioner` | The Queue Commissioner | 126 | 1 | The Queue Commissioner |
| `the_answering_hill` | The Answering Hill | 374 | 1 | The Answering Hill |
| `utu_witness_of_every_oath` | Utu-Shamash, Judge of Heaven and Earth, Witness of Every Oath | 950 | 1 | The Oath and the Saw |
| `warden_of_sealed_volumes` | The Warden of Sealed Volumes | 270 | 1 | The Warden of Sealed Volumes |
| `weigher_of_the_unspoken_heart` | The Weigher | 600 | 1 | The Weigher |
| `whispering_catalogue_boss` | The Whispering Catalogue | 258 | 1 | The Whispering Catalogue |

### Elite bodies — 45

| code | title | HP | rooms | met in |
|---|---|---:|---:|---|
| `after_hours_return_bell` | After-Hours Return Bell | 118 | 1 | After-Hours Return Bell |
| `ammit_devourer_of_the_unworthy` | Ammit | 250 | 1 | Ammit |
| `ant_queen_of_the_proper_line` | Ant Queen of the Proper Line | 160 | 1 | Ant Queen of the Proper Line |
| `black_ink_oracle` | Black-Ink Oracle | 150 | 1 | Black-Ink Oracle |
| `catalogue_of_unwise_names` | The Catalogue of Unwise Names | 136 | 1 | The Catalogue of Unwise Names |
| `colossus_of_the_endless_procession` | Colossus of Memnon | 388 | 1 | Colossus of Memnon |
| `curse_bearer` | Curse-Bearer | 104 | 1 | The Three Robbers |
| `curse_of_the_opened_tomb` | The Restless King | 240 | 1 | The Restless King |
| `devouring_waiting_room` | Devouring Waiting Room | 88 | 1 | The Waiting Room Eats the Day |
| `drawer_of_infinite_returns` | The Drawer of Infinite Returns | 130 | 1 | The Drawer of Infinite Returns |
| `final_appointment` | Final Appointment | 34 | 1 | The Three Appointments |
| `first_appointment` | First Appointment | 24 | 1 | The Three Appointments |
| `first_line_bearer` | First Line-Bearer | 27 | 1 | Ant Queen of the Proper Line |
| `grandmother_web` | The Old Web | 154 | 1 | The Old Web |
| `great_toll_frog` | Great Toll Frog | 176 | 1 | Great Toll Frog |
| `inventory_lantern` | Inventory Lantern | 24 | 1 | The Seizure Procession |
| `iron_warrant_avatar` | Iron Warrant Avatar | 94 | 1 | The Warrant Becomes Iron |
| `keeper_of_the_thirty_six_decans` | Coils of Apep | 348 | 1 | Coils of Apep |
| `lamp_thief` | Lamp Thief | 104 | 1 | The Three Robbers |
| `lioness_of_sekhmet` | Lioness of Sekhmet | 261 | 1 | Lioness of Sekhmet |
| `lock_cart` | Lock Cart | 32 | 1 | The Seizure Procession |
| `lower_appellate_step` | Lower Appellate Step | 24 | 1 | The Appeal Climbs the Stairs |
| `magistrate_of_thorns` | Magistrate of Thorns | 220 | 1 | Magistrate of Thorns |
| `middle_appellate_step` | Middle Appellate Step | 30 | 1 | The Appeal Climbs the Stairs |
| `mummified_overseer_of_the_linen_house` | Overseer of the Linen House | 318 | 1 | Overseer of the Linen House |
| `obituary_with_three_endings` | The Obituary with Three Endings | 128 | 1 | The Obituary with Three Endings |
| `portcullis_judicator` | Portcullis Judicator | 98 | 1 | The Gatehouse Drops the Portcullis |
| `pry_bar_veteran` | Pry-Bar Veteran | 104 | 1 | The Three Robbers |
| `red_tape_golem` | Red Tape Golem | 96 | 1 | The Red Tape Golem |
| `reopening_hours_monolith` | Reopening-Hours Monolith | 92 | 1 | The Office That Reopens Itself |
| `rolling_stacks_colossus` | The Rolling Stacks Colossus | 132 | 1 | The Rolling Stacks Colossus |
| `rope_master_of_the_corvee` | Overseer of the Corvée Register | 261 | 1 | Overseer of the Corvée Register |
| `scarab_host_of_the_sealed_granary` | Brood Mother | 255 | 1 | Brood Mother |
| `second_appointment` | Second Appointment | 28 | 1 | The Three Appointments |
| `second_line_bearer` | Second Line-Bearer | 27 | 1 | Ant Queen of the Proper Line |
| `seizure_marshal` | Seizure Marshal | 40 | 1 | The Seizure Procession |
| `sphinx_of_the_processional_measure` | Sphinx of the Processional Way | 344 | 1 | Sphinx of the Processional Way |
| `stag_of_pre_approved_violence` | The Stag of Pre-Approved Violence | 138 | 1 | The Stag of Pre-Approved Violence |
| `surveyor_of_forgotten_paths` | Surveyor of Forgotten Paths | 198 | 1 | Surveyor of Forgotten Paths |
| `surveyor_of_the_errant_cord` | Priest of the Four Sons | 248 | 1 | Priest of the Four Sons |
| `the_wrong_bridge_in_person` | The Wrong Bridge in Person | 200 | 1 | The Wrong Bridge in Person |
| `third_line_bearer` | Third Line-Bearer | 27 | 1 | Ant Queen of the Proper Line |
| `upper_appellate_step` | Upper Appellate Step | 36 | 1 | The Appeal Climbs the Stairs |
| `volume_of_causes` | Volume of Causes | 76 | 1 | Volumes of Cause and Consequence |
| `volume_of_consequences` | Volume of Consequences | 84 | 1 | Volumes of Cause and Consequence |

### Mimic bodies — 3

| code | title | HP | rooms | met in |
|---|---|---:|---:|---|
| `brass_maw_of_returns` | Brass Maw of Returns | 50 | 3 | Brass Maw of Returns |
| `cairn_of_stray_paths` | Cairn of Stray Paths | 58 | 4 | Every Detour Leaves a Stone |
| `cursed_loot_bearer` | Unlicensed Excavator | 100 | 4 | Tomb Gold |

### Standard bodies — 64

| code | title | HP | rooms | met in |
|---|---|---:|---:|---|
| `a_very_official_line` | A Very Official Line | 29 | 3 | A Very Official Line |
| `assessor_of_the_forty_two` | The Forty-Second Judge | 126 | 2 | The Forty-Second Question |
| `blackthorn_bride` | The Blackthorn Bride | 101 | 2 | The Bride at the Threshold |
| `blank_death_certificate` | Blank Death Certificate | 100 | 1 | Blank Death Certificate |
| `charter_shell_snail` | Charter-Shell Snail | 90 | 1 | Shell Charter |
| `checkout_codex` | Checkout Codex | 89 | 1 | Checkout Codex |
| `clerkling_apprentice` | Clerkling Apprentice | 28 | 1 | First Day at the Counter |
| `contradictory_signpost` | Contradictory Signpost | 49 | 2 | Mandatory in Every Direction |
| `corridor_in_the_wrong_edition` | Corridor in the Wrong Edition | 60 | 2 | Corridor in the Wrong Edition |
| `crabwise_shelf` | Crabwise Shelf | 56 | 2 | Crabwise Shelf |
| `crocodile_of_the_short_measure` | Crocodile of the Short Measure | 90 | 2 | The Tithe |
| `crooked_rod_bearer` | Bearer of the Crooked Cubit | 79 | 2 | Bent Measure |
| `crossroads_cup` | Crossroads Cup | 82 | 3 | A Cup at the Crossroads |
| `dead_letter_ouroboros` | Dead-Letter Ouroboros | 47 | 3 | Dead-Letter Ouroboros |
| `eclipse_scarab` | Eclipse Beetle | 157 | 2 | Black Noon |
| `elsewhere_path` | Elsewhere Path | 113 | 2 | The Path Points Past the Hare |
| `embossed_seal` | Embossed Seal | 24 | 1 | The Certificate Is Alive |
| `errant_boundary_stone` | Errant Boundary Stone | 75 | 2 | The Errant Line |
| `exception_imp` | Exception Imp | 40 | 2 | Exception to the Exception |
| `fading_number_token` | Fading Number Token | 43 | 2 | Your Number Fades |
| `fallen_capstone_golem` | Pyramidion Golem | 130 | 2 | The Capstone |
| `false_door_finder` | False-Door Ka | 135 | 3 | The False Door |
| `fanged_alphabet` | Fanged Alphabet | 58 | 1 | Fanged Alphabet |
| `filing_beetle` | Filing Beetle | 40 | 1 | Misplaced Files |
| `form_rat_a` | Form Rat | 11 | 1 | Forms in the Gutter |
| `form_rat_b` | Form Rat | 11 | 1 | Forms in the Gutter |
| `form_rat_c` | Form Rat | 11 | 1 | Forms in the Gutter |
| `fourfold_vessel_guardian` | Keeper of the Four Vessels | 153 | 2 | Four Jars |
| `hawthorn_tenant` | The Hawthorn Tenant | 83 | 3 | Thorn Lease |
| `hungry_grain_thief` | Pilferer of the Granary Rolls | 86 | 2 | Empty Granary |
| `inverted_hourglass` | Inverted Hourglass | 51 | 2 | The Sand Runs Upward |
| `jackal_of_the_western_gate` | Keeper of the Western Gate | 99 | 2 | Anubis Takes Notice |
| `jar_seal_scarab_swarm` | Jar-Seal Scarabs | 85 | 1 | The Swarm |
| `levy_constable` | Levy Constable | 44 | 1 | The Levy Comes Due |
| `living_certificate` | Living Certificate | 28 | 1 | The Certificate Is Alive |
| `margin_note_gnawer` | Margin-Note Gnawer | 33 | 1 | Correction in the Margin |
| `minute_moth` | Minute Moth | 36 | 1 | Minutes Become Moths |
| `mnemonic_chain` | Mnemonic Chain | 93 | 1 | Mnemonic Chain |
| `moon_cycle_ibis` | Thoth's Ibis | 140 | 2 | The Hall of Two Truths |
| `municipal_gargoyle` | Municipal Gargoyle | 48 | 1 | Stone Ordinance |
| `name_erasing_chisel_spirit` | Eraser of Names | 149 | 1 | Defaced |
| `natron_bearer` | Bearer of the Natron | 130 | 2 | Salt Rite |
| `number_ticket_wisp` | Number-Ticket Wisp | 25 | 1 | Now Serving the Wrong Number |
| `oath_candle` | Oath Candle | 39 | 2 | Witness at the Sealed Threshold |
| `ordinance_tablet` | Ordinance Tablet | 46 | 1 | Subsection Carved in Stone |
| `orphan_citation` | Orphan Citation | 62 | 2 | Orphan Citation |
| `permit_hare` | Permit Hare | 66 | 3 | The Hare Checks the Road |
| `queue_crier_homunculus` | Queue-Crier Homunculus | 31 | 2 | The Line Has Started Moving |
| `reckoning_hedge` | Reckoning Hedge | 77 | 3 | Counter-Survey |
| `reed_cord_surveyor` | Rope-Stretcher | 76 | 3 | Measuring the Field |
| `roadside_witchling` | Roadside Witchling | 92 | 2 | The Witch at the Milestone |
| `runaway_laborer` | Truant of the Corvée | 92 | 2 | Deserters |
| `sealed_door_ward` | Sealed Door Ward | 56 | 2 | The Sealed Door |
| `second_person_entry` | Second-Person Entry | 60 | 2 | Second-Person Entry |
| `self_correcting_record` | Self-Correcting Record | 53 | 1 | The Record Corrects You |
| `silt_buried_farmer_shade` | Shade of the Silted Field | 98 | 2 | Silt |
| `spare_life_jar` | Spare-Life Jar | 83 | 2 | Dead-Letter Revival |
| `stone_hauler_ushabti` | Answerer of the Quarry | 115 | 2 | Stone for the Dead |
| `streamside_oath_fish` | Streamside Oath-Fish | 84 | 2 | Oaths in Running Water |
| `the_testator` | The Testator | 70 | 2 | The Last Will of Nobody in Particular |
| `two_bank_toll_ford` | Two-Bank Toll Ford | 97 | 2 | Both Banks Demand Payment |
| `unfinished_mummy` | Half-Wrapped Mummy | 144 | 3 | Half-Wrapped |
| `wax_notary` | Wax Notary | 48 | 2 | The Wax Is Still Warm |
| `wrong_window_scribe` | Wrong-Window Scribe | 25 | 2 | The Wrong Window |

## Characters — 5 pictures

Drawn like a body and facing RIGHT — the player stands on the left of the arena.

| code | title | who they are |
|---|---|---|
| `bureaucrat` | The Bureaucrat | Armed with forms, stamps, and a fireproof sense of procedure. |
| `hedge_witch` | The Hedge Witch | Turns cards into ingredients and hides behind the pot when she is not cooking. |
| `lieutenant` | The Lieutenant | New stripes on an old uniform, and always first through the door. |
| `sorcerers_apprentice` | The Sorcerer's Apprentice | Woke the brooms with half a spell, and cannot remember the word that stops them. |
| `we` | Wê | The god they spent on clay, come back as a swarm of bats for what was taken. |

## Cards — 662 pictures

No visual canon was ever written for the cards, so the row carries the card's own rules
text instead of a brief. Act = the act that unlocks it; the starters, the Junk and the
cards a boss or a door hands over are never offered and have no act.

### Starters and Junk — 8

| code | title | type | rarity | what it does |
|---|---|---|---|---|
| `cower_behind_a_desk` | Under the Desk | working | starter | Gain 5 Block. |
| `duplicate_copy` | Duplicate Copy | junk | junk | Exhaust. No other effect. |
| `misfiled_paper` | Misfiled Paper | junk | junk | Draw 1 card. Exhaust. |
| `paper_cut` | Paper Cut | deed | starter | Deal 6 damage. |
| `permit_a38` | Permit A38 | working | starter | Apply 5 Paperwork. |
| `red_tape` | Red Tape | junk | junk | Unplayable. |
| `strong_binder` | Strong Binder | working | starter | Gain 7 Block. Apply 1 Doubt. |
| `unsigned_form` | Unsigned Form | junk | junk | Exhaust. Add a fresh Unsigned Form to your discard pile. |

### General — Energy — 10

| code | title | type | rarity | what it does |
|---|---|---|---|---|
| `banked_embers` | Banked Embers | working | common | Gain 2 Held Energy. Draw 1 card. |
| `coin_under_the_tongue` | Charon's Obol | working | uncommon | Pledge. Draw 2 cards. The next card you play this turn costs 1 less. |
| `false_signature` | False Signature | working | uncommon | Your next card this turn costs 1 less. The card after it this turn costs 1 more. Exhaust. |
| `melted_down` | Melted Down | working | uncommon | Exhaust a card from your hand. Gain Energy equal to its cost. |
| `misers_coffer` | Miser's Coffer | rite | rare | Whenever you end your turn with Energy left, keep up to 2 of it as Held Energy. Exhaust. |
| `sanctioned_charm` | Second Wind | working | common | Gain 1 Energy. Draw 1 card. Exhaust. |
| `stolen_hour` | Stolen Hour | working | common | Gain 2 Energy. Exhaust. |
| `tallow_stub` | Tallow Stub | working | common | Gain 1 Held Energy. Unread: gain 1 Held Energy. |
| `vigil_lamp` | Vigil Lamp | rite | rare | For the rest of this combat, at the end of your turn gain 8 Block for each Energy you have left. Exhaust. |
| `wick_burnt_short` | Wick Burnt Short | working | uncommon | Gain 2 Energy. At the start of your next turn, gain 1 Fatigue. |

### General — Draw — 10

| code | title | type | rarity | what it does |
|---|---|---|---|---|
| `borrowed_candle` | Borrowed Candle | working | common | Draw 3 cards. Put a card from your hand on top of your draw pile. Exhaust. |
| `crossed_sigil` | Fresh Ledger | working | uncommon | Exhaust another card from your hand. Draw 2 cards. |
| `dog_eared_almanac` | Almanac | working | common | Retain. Draw 1 card. If this was in your hand since last turn, draw 2 more. |
| `errand_rook` | Errand Rook | rite | rare | At the start of each of your turns, draw 1 more card. Whenever your hand is full, gain 3 Block. Exhaust. |
| `gathered_gossip` | Gathered Gossip | working | uncommon | Draw 1 card, plus 1 for each enemy. Exhaust. |
| `lamplit_study` | Lamplit Study | working | common | Draw 2 cards. Then gain 1 Block for each card in your hand. |
| `moonlit_counterfeit` | Counterfeit | working | rare | Create a Temporary copy of a card in your hand. It costs 0. Exhaust. |
| `night_scrivener` | Night Scrivener | working | uncommon | Draw 3 cards. Choose a card in your hand: it gains Retain this combat. |
| `sieve_and_shears` | Sieve and Shears | working | common | Look at the top 3 cards of your draw pile. Put any of them on the bottom. Draw 1 card. |
| `wheat_from_chaff` | Wheat from Chaff | working | uncommon | Reveal the top 3 cards of your draw pile. Put either the Deeds or the rest into your hand; discard the others. |

### General — Discard and Exhaust — 10

| code | title | type | rarity | what it does |
|---|---|---|---|---|
| `ash_remembers` | Ash Remembers | working | uncommon | Put a card from your discard pile into your hand. It costs 0 this turn. Exhaust. |
| `ashen_receipt` | Ashen Receipt | working | common | Gain 7 Block. Unread: draw 1 card. |
| `burnt_offering` | Burnt Offering | working | uncommon | Exhaust a card from your hand. Gain 8 Block. Draw 1 card. |
| `hearth_kindling` | Hearth Kindling | working | uncommon | Discard any number of cards. Draw that many. Gain 3 Block for each. |
| `pyre_of_old_records` | Record Pyre | rite | rare | Whenever a card is exhausted, deal 7 damage to a random enemy and gain 7 Block. Exhaust. |
| `scattered_notes` | Scattered Notes | working | common | Discard 1 card. Draw 2 cards. |
| `smouldering_correspondence` | Burning Letter | deed | common | Deal 5 damage to ALL enemies. Unread: deal 5 damage to ALL enemies. |
| `spiteful_draft` | Spiteful Draft | deed | common | Deal 7 damage. Unread: deal 7 damage to a random enemy. |
| `weight_of_paper` | Weight of Paper | deed | uncommon | Deal 6 damage, plus 2 for each card in your discard pile. Count at most 12. |
| `whispering_gallery` | Whispers | rite | rare | Whenever a card leaves your hand without being played, a random enemy gets 1 Doubt. Exhaust. |

### General — Debuffs — 10

| code | title | type | rarity | what it does |
|---|---|---|---|---|
| `bill_of_attainder` | Bill of Attainder | rite | rare | Whenever you apply Doubt or Liable, apply 1 more. Exhaust. |
| `compounded_grievance` | Escalation | working | rare | Double every debuff on an enemy. Exhaust. |
| `curdled_milk` | Curdled Milk | working | common | Apply 3 Doubt to ALL enemies. |
| `hares_mark` | Hare's Mark | working | uncommon | Apply 2 Liable. If the enemy has Doubt, apply 2 more. |
| `ill_wind` | Ill Wind | deed | uncommon | Apply 1 Liable to ALL enemies, then deal 8 damage to ALL enemies. |
| `lingering_malison` | Lingering Malison | working | uncommon | Every enemy with Doubt gets 1 more Doubt; every enemy with Liable gets 1 more Liable. Draw 1 card. |
| `named_in_the_roll` | Named in the Roll | working | common | Apply 2 Liable. Draw 1 card. |
| `overlooking` | Overlooking | working | common | Apply 1 Doubt and 1 Liable. |
| `seed_of_misgiving` | Seed of Misgiving | working | common | Apply 2 Doubt. Gain 4 Block. |
| `spreading_rumour` | Spreading Rumour | working | uncommon | Apply 1 Doubt and 1 Liable. Then every other enemy gets the Doubt and Liable this enemy has. |

### General — Defence — 10

| code | title | type | rarity | what it does |
|---|---|---|---|---|
| `barred_door` | Barred Door | working | common | Retain. Gain 14 Block. |
| `besom_guard` | Besom Guard | working | common | Gain 8 Block. Unread: put this on top of your draw pile. |
| `rowan_over_the_door` | Rowan Sprig | working | uncommon | Gain 7 Block. Until your next turn, every enemy that attacks you gets 1 Doubt. |
| `salt_on_the_sill` | Salt on the Sill | working | common | Gain 6 Block. Every enemy that intends to attack gets 1 Doubt. |
| `sealed_mantle` | Sealed Mantle | working | uncommon | Gain 8 Block. If enemies attack this turn and nothing gets through, gain 3 Ward Wax. |
| `standing_stones` | Standing Stones | working | rare | Your Block does not expire at the start of your next 2 turns. Exhaust. |
| `stay_of_proceedings` | Recess | working | rare | An enemy's next action does nothing. Exhaust. |
| `tallow_reserve` | Tallow Reserve | working | uncommon | Needs 6 Block. Lose 6 Block. Gain 6 Ward Wax. Exhaust. |
| `wax_reliquary` | Wax Reliquary | working | uncommon | Gain 5 Ward Wax. Until your next turn, Ward Wax does not decay faster. |
| `waxen_surety` | Waxen Surety | working | common | Gain 7 Ward Wax. |

### General — Damage — 10

| code | title | type | rarity | what it does |
|---|---|---|---|---|
| `beadles_cudgel` | Beadle's Cudgel | deed | common | Deal 9 damage. If the enemy is Liable, draw 1 card. |
| `blacklisted` | Blunt Instrument | deed | uncommon | Discard a card. Deal 18 damage. |
| `dawn_summons` | Dawn Summons | deed | rare | Deal 16 damage. +10 if it is your first card this turn. |
| `hailstones` | Hailstones | deed | common | Deal 4 damage to ALL enemies twice. |
| `midnight_toll` | Midnight Toll | deed | uncommon | Deal 5 damage for each card you played this turn. Count at most 6. |
| `poppet_pin` | Poppet Pin | deed | common | Deal 4 damage. If you have played 2 or more cards this turn, deal 4 more. |
| `tallow_judgment` | Tallow Judgment | deed | uncommon | Spend up to 6 Ward Wax. Deal 10 damage, +5 per Wax. |
| `third_and_final_writ` | Final Writ | deed | rare | Retain. Deal 12 damage. If the enemy has Doubt and Liable, deal it twice. |
| `thrown_inkpot` | Thrown Inkpot | deed | common | Deal 8 damage. Apply 1 Doubt. |
| `volley_of_quills` | Volley of Quills | deed | uncommon | Deal 3 damage to ALL enemies, once for each card in your hand. |

### General — The Exhausted Pile — 10

| code | title | type | rarity | what it does |
|---|---|---|---|---|
| `ashen_effigy` | Ashen Effigy | deed | uncommon | Costs 1 less for each 2 cards in your Exhausted pile. Deal 18 damage. |
| `bone_meal` | Bone Meal | working | common | Exhaust up to 2 cards from your discard pile. Gain 5 Block for each. |
| `cold_hearth` | Cold Hearth | working | common | Gain 6 Block, plus 3 for each card in your Exhausted pile. Count at most 8. |
| `corpse_candle` | Corpse Candle | deed | uncommon | Deal 5 damage. Exhaust. Whenever you Exhaust another card while this is Exhausted, return it to your hand. |
| `last_ember` | Last Ember | working | rare | Play the card you Exhausted most recently again, for free. Exhaust. |
| `raked_from_the_ashes` | From the Ashes | working | uncommon | Put a card from your Exhausted pile into your hand. It Exhausts when played. Exhaust. |
| `read_by_firelight` | Read by Firelight | working | uncommon | Exhaust the top 2 cards of your draw pile. You may play them this turn. |
| `salamander_in_the_grate` | Salamander | deed | rare | Deal 8 damage twice. Exhaust. At the start of your turn, if 6 or more cards are Exhausted, return this to your hand. |
| `sifted_ashes` | Sifted Ashes | deed | uncommon | Deal 5 damage, plus 4 for each kind of card in your Exhausted pile (Deed, Working, Rite, Junk). |
| `unburied` | Unburied | working | rare | Shuffle every Exhausted card except Junk into your draw pile. Gain 3 Block for each. Exhaust. |

### Hedge Witch — 175

| code | title | type | rarity | what it does |
|---|---|---|---|---|
| `a_watched_pot` | A Watched Pot | rite | rare | If the pot holds two cards at turn end, your Block doesn't fade. |
| `adders_nip` | Adder's Nip | deed | starter | Deal 6 damage. |
| `bad_penny` | Bad Penny | working | uncommon | Apply 15% Misfortune. Whenever it misses, it gains 10% more. |
| `birch_bark_wrap` | Birch-Bark Wrap | working | common | Gain 8 Block. |
| `bird_in_the_hand` | Bird in the Hand | deed | rare | Deal 5 damage twice. Pluck twice. |
| `bite_the_hand` | Bite the Hand | deed | uncommon | Deal 7 damage. If it has a buff, deal 7 more and Pluck. |
| `black_cat` | Black Cat | deed | common | Deal 5 damage. Apply 15% Misfortune. |
| `blackthorn_winter` | Blackthorn Winter | rite | rare | Whenever you're attacked, the attacker takes 3 and gains 2 Hexed. |
| `bottle_tree` | Bottle Tree | rite | uncommon | Whenever you play a Brew, ALL enemies gain 1 Hexed. |
| `bramble_switch` | Bramble Switch | deed | common | Deal 7 damage, 11 if it is Hexed. |
| `brew_fang` | Thin Brew | working | token | Deal 6 damage. |
| `brew_fang_fang` | Thin Brew | working | token | Deal 12 damage. |
| `brew_fang_fang_fang` | Red Teeth | working | token | Deal 8 damage 3 times. |
| `brew_fang_fang_fortune` | Hare's Luck | working | token | Deal 12 damage. Apply 15% Misfortune. |
| `brew_fang_fang_hearth` | Hunter's Stew | working | token | Deal 12 damage. Draw 1. Mend 2. |
| `brew_fang_fang_hex` | Snake-Curse | working | token | Deal 12 damage. Apply 3 Hexed. |
| `brew_fang_fang_husk` | Thornhide | working | token | Deal 12 damage. Gain 6 Block. |
| `brew_fang_fortune` | Thin Brew | working | token | Deal 6 damage. Apply 15% Misfortune. |
| `brew_fang_fortune_fortune` | Cat's Claw | working | token | Deal 6 damage. Apply 30% Misfortune. |
| `brew_fang_hearth` | Thin Brew | working | token | Deal 6 damage. Draw 1. Mend 2. |
| `brew_fang_hearth_fortune` | Rook Pie | working | token | Deal 6 damage. Apply 15% Misfortune. Draw 1. Mend 2. |
| `brew_fang_hearth_hearth` | Oxtail Soup | working | token | Deal 6 damage. Draw 2. Mend 4. |
| `brew_fang_hex` | Thin Brew | working | token | Deal 6 damage. Apply 3 Hexed. |
| `brew_fang_hex_fortune` | Snake Oil | working | token | Deal 6 damage. Apply 3 Hexed. Apply 15% Misfortune. |
| `brew_fang_hex_hearth` | Hotchpotch | working | token | Deal 6 damage. Apply 3 Hexed. Draw 1. Mend 2. |
| `brew_fang_hex_hex` | Witch-Bite | working | token | Deal 6 damage. Apply 6 Hexed. |
| `brew_fang_hex_husk` | Briar Hex | working | token | Deal 6 damage. Apply 3 Hexed. Gain 6 Block. |
| `brew_fang_husk` | Thin Brew | working | token | Deal 6 damage. Gain 6 Block. |
| `brew_fang_husk_fortune` | Fox's Chance | working | token | Deal 6 damage. Apply 15% Misfortune. Gain 6 Block. |
| `brew_fang_husk_hearth` | Poacher's Pot | working | token | Deal 6 damage. Gain 6 Block. Draw 1. Mend 2. |
| `brew_fang_husk_husk` | Hedgehog Broth | working | token | Deal 6 damage. Gain 12 Block. |
| `brew_fortune` | Thin Brew | working | token | Apply 15% Misfortune. |
| `brew_fortune_fortune` | Thin Brew | working | token | Apply 30% Misfortune. |
| `brew_fortune_fortune_fortune` | Black Cat's Luck | working | token | It is Jinxed. |
| `brew_hearth` | Thin Brew | working | token | Draw 1. Mend 2. |
| `brew_hearth_fortune` | Thin Brew | working | token | Apply 15% Misfortune. Draw 1. Mend 2. |
| `brew_hearth_fortune_fortune` | Tea Leaves | working | token | Apply 30% Misfortune. Draw 1. Mend 2. |
| `brew_hearth_hearth` | Thin Brew | working | token | Draw 2. Mend 4. |
| `brew_hearth_hearth_fortune` | Wassail | working | token | Apply 15% Misfortune. Draw 2. Mend 4. |
| `brew_hearth_hearth_hearth` | Hearth Physic | working | token | Draw 2. Gain 1 Energy. Mend 5. |
| `brew_hex` | Thin Brew | working | token | Apply 3 Hexed. |
| `brew_hex_fortune` | Thin Brew | working | token | Apply 3 Hexed. Apply 15% Misfortune. |
| `brew_hex_fortune_fortune` | Ill Star | working | token | Apply 3 Hexed. Apply 30% Misfortune. |
| `brew_hex_hearth` | Thin Brew | working | token | Apply 3 Hexed. Draw 1. Mend 2. |
| `brew_hex_hearth_fortune` | Poppy Tea | working | token | Apply 3 Hexed. Apply 15% Misfortune. Draw 1. Mend 2. |
| `brew_hex_hearth_hearth` | Fever Tea | working | token | Apply 3 Hexed. Draw 2. Mend 4. |
| `brew_hex_hex` | Thin Brew | working | token | Apply 6 Hexed. |
| `brew_hex_hex_fortune` | Crooked Moon | working | token | Apply 6 Hexed. Apply 15% Misfortune. |
| `brew_hex_hex_hearth` | Bitter Ale | working | token | Apply 6 Hexed. Draw 1. Mend 2. |
| `brew_hex_hex_hex` | Third Night | working | token | Apply 5 Hexed to ALL enemies. Every Hex bursts. |
| `brew_hex_hex_husk` | Black Bark | working | token | Apply 6 Hexed. Gain 6 Block. |
| `brew_hex_husk` | Thin Brew | working | token | Apply 3 Hexed. Gain 6 Block. |
| `brew_hex_husk_fortune` | Witch Cake | working | token | Apply 3 Hexed. Apply 15% Misfortune. Gain 6 Block. |
| `brew_hex_husk_hearth` | Countercharm | working | token | Apply 3 Hexed. Gain 6 Block. Draw 1. Mend 2. |
| `brew_hex_husk_husk` | Bark and Bane | working | token | Apply 3 Hexed. Gain 12 Block. |
| `brew_husk` | Thin Brew | working | token | Gain 6 Block. |
| `brew_husk_fortune` | Thin Brew | working | token | Apply 15% Misfortune. Gain 6 Block. |
| `brew_husk_fortune_fortune` | Salt Pork | working | token | Apply 30% Misfortune. Gain 6 Block. |
| `brew_husk_hearth` | Thin Brew | working | token | Gain 6 Block. Draw 1. Mend 2. |
| `brew_husk_hearth_fortune` | House Blessing | working | token | Apply 15% Misfortune. Gain 6 Block. Draw 1. Mend 2. |
| `brew_husk_hearth_hearth` | Thick Stew | working | token | Gain 6 Block. Draw 2. Mend 4. |
| `brew_husk_husk` | Thin Brew | working | token | Gain 12 Block. |
| `brew_husk_husk_fortune` | Wishbone Soup | working | token | Apply 15% Misfortune. Gain 12 Block. |
| `brew_husk_husk_hearth` | Bone Broth | working | token | Gain 12 Block. Draw 1. Mend 2. |
| `brew_husk_husk_husk` | Heartwood | working | token | Gain 14 Block and 5 Ward Wax. |
| `briar_sweep` | Briar Sweep | deed | uncommon | Deal 9 damage to ALL enemies. |
| `broken_mirror` | Broken Mirror | working | uncommon | Apply 40% Misfortune. Shuffle a Mirror Shard into your draw pile. |
| `call_the_third_night` | Witching Hour | working | rare | Every Hex bursts twice. |
| `carrion_flight` | Carrion Flight | deed | rare | Apply 2 Ripe to ALL enemies. Deal 3 damage to random enemies 6 times. |
| `crooked_finger` | Crooked Finger | working | starter | Apply 4 Hexed. |
| `crows_peck` | Crow's Peck | deed | common | Deal 3 damage. Pluck. |
| `dead_mans_hex` | Speak Ill of the Dead | working | uncommon | Apply 5 Hexed. When it dies, a random enemy gets its Hexed. |
| `double_or_nothing` | Double or Nothing | working | rare | Double its Misfortune. |
| `early_bird` | Early Bird | deed | common | Deal 8 damage. If it's your first card this turn, Pluck. |
| `evil_eye` | Evil Eye | deed | common | Deal 4 damage. Apply 3 Hexed. |
| `feed_a_cold` | Feed a Cold | working | common | Draw 2. Mend 2. |
| `finders_keepers` | Finders Keepers | rite | rare | Whenever an enemy becomes Jinxed, Pluck from it. |
| `for_what_ails_you` | For What Ails You | working | uncommon | Choose one: Mend 5; draw 2; your next 2 ingredients are free. |
| `fortune_favours_the_bold` | Fortune Favours the Bold | rite | rare | Jinxed enemies take double damage from you. |
| `full_pot` | Full Pot | working | uncommon | Gain 5 Block, +4 per card in the pot. |
| `hair_of_the_dog` | Hair of the Dog | working | rare | The next Brew you play this turn is played twice. |
| `hedgehog_curl` | Hedgehog Curl | working | uncommon | Gain 6 Block. Enemies that attack you this turn take 3. |
| `hex_in_the_rafters` | Hex in the Rafters | rite | rare | Whenever a Hex bursts, every other enemy gains 2 Hexed. |
| `honey_and_onion` | Honey and Onion | working | uncommon | Mend 3. Remove 2 debuff stacks. Draw 1. |
| `horn_spoon` | Horn Spoon | working | uncommon | Gain 6 Block. Pot: gain 3 Ward Wax when it boils. |
| `horseshoe_over_the_door` | Horseshoe over the Door | rite | uncommon | The first time each turn you're attacked, the attacker gains 15% Misfortune. |
| `ill_wishing` | Ill-Wishing | rite | rare | At the start of your turn, ALL enemies gain 2 Hexed. |
| `into_the_pot_with_you` | Into the Pot With You | deed | rare | Deal 10 damage. If it dies, it goes into the pot: Pluck 3 times. |
| `ironwood` | Ironwood | rite | uncommon | Whenever the pot boils, gain 5 Block. |
| `keep_the_pot_boiling` | Keep the Pot Boiling | rite | rare | Each turn, put the top card of your draw pile into the pot. |
| `kill_two_birds` | Kill Two Birds | deed | uncommon | Deal 6 damage to it and to another random enemy. |
| `knock_on_wood` | Knock on Wood | working | common | Gain 3 Block, 6 if any enemy has Misfortune. |
| `knotted_cord` | Knotted Cord | working | uncommon | Apply 3 Hexed. Pot: fills two places. |
| `last_breath_hex` | Last-Breath Hex | working | rare | Apply 6 Hexed. When it dies, ALL enemies gain its Hexed. |
| `last_drop` | Last Drop | deed | rare | Deal 7 damage for each Brew in your hand. |
| `leftovers` | Leftovers | working | uncommon | Put a card from your discard pile into the pot. |
| `lock_of_hair` | Lock of Hair | working | common | Apply 2 Hexed. Pluck. |
| `many_a_slip` | Many a Slip | working | common | Apply 10% Misfortune. Roll its Misfortune now. |
| `mirror_shard` | Mirror Shard | junk | junk | Unplayable. Pot: counts as Fortune. |
| `morsel_fang` | Morsel (Fang) | junk | token | Unplayable. In the pot, it is Fang; it vanishes once boiled. |
| `morsel_fortune` | Morsel (Fortune) | junk | token | Unplayable. In the pot, it is Fortune; it vanishes once boiled. |
| `morsel_hearth` | Morsel (Hearth) | junk | token | Unplayable. In the pot, it is Hearth; it vanishes once boiled. |
| `morsel_hex` | Morsel (Hex) | junk | token | Unplayable. In the pot, it is Hex; it vanishes once boiled. |
| `morsel_husk` | Morsel (Husk) | junk | token | Unplayable. In the pot, it is Husk; it vanishes once boiled. |
| `murder_of_crows` | Murder of Crows | deed | uncommon | Deal 3 damage to random enemies 4 times. |
| `muttered_name` | Muttered Name | working | uncommon | Apply 3 Hexed to ALL enemies. |
| `nail_in_the_doorpost` | Nail in the Doorpost | rite | uncommon | Whenever you apply Hexed, a random other enemy gains 1 Hexed. |
| `name_written_backwards` | Reversed Name | working | rare | Double its Hexed. Exhaust. |
| `nettle_tea` | Nettle Tea | working | starter | Draw 1. Mend 2. |
| `never_wash_the_pot` | Never Wash the Pot | rite | rare | After each boil, one ingredient of your choice stays in the pot. |
| `old_grudge` | Bad Blood | working | common | Apply 9 Hexed. |
| `one_for_sorrow` | One for Sorrow | working | uncommon | Apply 25% Misfortune. |
| `out_of_the_frying_pan` | Out of the Frying Pan | working | rare | Fill the pot from the top of your draw pile. |
| `pass_the_jug` | Pass the Jug | working | uncommon | Draw 2. If you hold a Brew, gain 1 Energy. |
| `pot_lid` | Pot-Lid | working | starter | Gain 5 Block. |
| `put_the_kettle_on` | Put the Kettle On | working | common | Gain 4 Block. Your next 2 ingredients this turn are free. |
| `rabbits_foot` | Rabbit's Foot | working | rare | Retain. Every enemy rolls its Misfortune now. |
| `recipe_a_fine_kettle_of_fish` | A Fine Kettle of Fish | working | token | Deal 20 damage. If it dies, gain 2 Energy. |
| `recipe_backwards_brew` | Backwards Brew | working | token | Double every enemy's Hexed. |
| `recipe_bad_moon` | Bad Moon | working | token | ALL enemies gain 4 Hexed and 20% Misfortune. |
| `recipe_blackbird_pie` | Blackbird Pie | working | token | Deal 6 damage 3 times. Draw 2. |
| `recipe_cracked_glass` | Cracked Glass | working | token | Every enemy is Jinxed. |
| `recipe_crooked_sixpence` | Crooked Sixpence | working | token | Double every enemy's Misfortune. |
| `recipe_crow_s_feast` | Crow's Feast | working | token | Apply 3 Ripe and 3 Hexed to ALL enemies. |
| `recipe_dead_man_s_ale` | Dead Man's Ale | working | token | Apply 8 Hexed to ALL enemies. |
| `recipe_fool_s_luck` | Fool's Luck | working | token | It is Jinxed. Deal 20 damage. |
| `recipe_grandmother_s_stock` | Grandmother's Stock | working | token | Gain 2 Energy. Draw 3. Mend 6. |
| `recipe_hearth_and_home` | Hearth and Home | working | token | Gain 8 Block for each Brew in your hand. |
| `recipe_hedge_pudding` | Hedge Pudding | working | token | Gain 10 Ward Wax. |
| `recipe_into_the_fire` | Into the Fire | working | token | Deal 12 damage to ALL enemies. |
| `recipe_it_never_boils` | It Never Boils | working | token | Gain 20 Block. Next turn, gain 1 Energy. |
| `recipe_jugged_hare` | Jugged Hare | working | token | Deal 15 damage. It gains 30% Misfortune. |
| `recipe_last_orders` | Last Orders | working | token | Gain 1 Energy and draw 1 for each Brew in your hand. |
| `recipe_magpie_s_hoard` | Magpie's Hoard | working | token | Draw 3. Gain 1 Energy. |
| `recipe_midnight_broth` | Midnight Broth | working | token | Every Hex bursts twice. Mend 5. |
| `recipe_morning_after` | Morning After | working | token | Mend 10. Remove all your debuffs. |
| `recipe_perpetual_stew` | Perpetual Stew | working | token | Draw 2. Gain 2 Energy. |
| `recipe_sloe_gin` | Sloe Gin | working | token | Gain 10 Block. ALL enemies gain 4 Hexed. |
| `recipe_smoke_in_the_rafters` | Smoke in the Rafters | working | token | Every Hex bursts. ALL enemies gain 4 Hexed. |
| `recipe_spoiled_broth` | Spoiled Broth | working | token | Deal 6 damage to ALL enemies. Draw 3. |
| `recipe_the_hunt_rides_out` | The Hunt Rides Out | working | token | Deal 8 damage to ALL enemies twice. Each gains 20% Misfortune. |
| `recipe_tortoise_soup` | Tortoise Soup | working | token | Gain 12 Block. Your Block doesn't fade next turn. |
| `ripe_for_picking` | Ripe for Picking | working | uncommon | Apply 4 Ripe. Draw 1. |
| `safe_as_houses` | Safe as Houses | working | rare | Gain 6 Block, +6 per Brew in your hand. |
| `scar_bark` | Once Bitten | working | uncommon | Gain 5 Block, +1 per HP you lost last turn (max +12). |
| `seven_magpies` | Seven Magpies | working | uncommon | Apply 10% Misfortune to ALL enemies. |
| `seven_years_bad_luck` | Seven Years' Bad Luck | working | rare | Apply 30% Misfortune. It keeps its Misfortune even when it lands. |
| `shed_skin` | Shed Skin | working | common | Gain 4 Block. |
| `slow_and_steady` | Slow and Steady | rite | rare | Whenever a card goes into the pot, gain 3 Block. |
| `snail_shell` | Snail Shell | working | common | Gain 6 Block. If nothing gets through this turn, gain 3 Ward Wax. |
| `soup_stone_fang` | Soup Stone (Fang) | junk | junk | Unplayable. Pot: counts as Fang. |
| `soup_stone_fortune` | Soup Stone (Fortune) | junk | junk | Unplayable. Pot: counts as Fortune. |
| `soup_stone_hearth` | Soup Stone (Hearth) | junk | junk | Unplayable. Pot: counts as Hearth. |
| `soup_stone_hex` | Soup Stone (Hex) | junk | junk | Unplayable. Pot: counts as Hex. |
| `soup_stone_husk` | Soup Stone (Husk) | junk | junk | Unplayable. Pot: counts as Husk. |
| `spilled_salt` | Spilled Salt | working | common | Gain 5 Block. Apply 15% Misfortune. |
| `stir_the_pot` | Stir the Pot | working | uncommon | Swap a card in your hand with one in the pot. |
| `stone_soup` | Stone Soup | working | uncommon | Put a Junk from your hand into the pot; name its family. Draw 1. |
| `strike_while_its_hot` | Strike While It's Hot | deed | uncommon | Deal 7 damage. If the pot boiled this turn, deal 7 more. |
| `take_down_a_peg` | Take Down a Peg | working | uncommon | Remove all its Block. Apply 3 Hexed. |
| `taste_the_broth` | Taste the Broth | working | common | Take a card from the pot into your hand. Mend 2. |
| `tell_the_bees` | Tell the Bees | rite | uncommon | Whenever an enemy dies, Mend 3 and draw 1. |
| `third_knock` | Third Knock | working | common | Apply 2 Hexed. Its Hex bursts. |
| `third_time_lucky` | Third Time Lucky | working | uncommon | Apply 10% Misfortune. Its next roll is made three times. |
| `thorn_hedge` | Thorn Hedge | working | common | Gain 6 Block. The first enemy to attack you this turn takes 5. |
| `thrice_spoken_name` | Thrice Named | working | uncommon | Apply 4 Hexed. Its next burst happens twice. |
| `too_many_cooks` | Too Many Cooks | working | rare | Put 2 cards from your hand into the pot for free. Draw 2. |
| `two_teeth` | Two Teeth | deed | common | Deal 4 damage twice. |
| `under_the_hedge` | Under the Hedge | rite | rare | Whenever the pot boils, gain 4 Ward Wax. |
| `under_the_ladder` | Under the Ladder | deed | uncommon | Deal 8 damage, 16 if it is Jinxed. |
| `waste_not` | Waste Not | working | common | Put the top card of your draw pile into the pot. |
| `wild_hunt` | Wild Hunt | deed | rare | Deal 5 damage to ALL enemies 3 times. Every hit Plucks. |
| `winter_bark` | Hard Nut to Crack | working | uncommon | Gain 15 Block. Next turn, up to 6 leftover Block becomes Ward Wax. |
| `witch_bottle` | Witch Bottle | rite | uncommon | Whenever you play a Brew, gain 4 Block. |
| `wolf_at_the_door` | Wolf at the Door | deed | uncommon | Retain. Deal 18 damage. Costs 1 less for each turn it waits. |

### Sorcerer's Apprentice — the brooms — 84

| code | title | type | rarity | what it does |
|---|---|---|---|---|
| `zl_ankle_deep` | Ankle Deep | working | uncommon | Gain Block equal to your Puddles. |
| `zl_bail_water` | Bail Water | working | uncommon | Remove up to 5 Puddles. Gain 2 Block for each. |
| `zl_beat_the_rug` | Beat the Rug | deed | common | Strike twice. |
| `zl_bow_wave` | Bow Wave | deed | rare | Deal damage equal to your Puddles to ALL enemies, twice. |
| `zl_brimful` | Brimful | working | uncommon | Double the water in your front bucket. |
| `zl_brimming_over` | Brimming Over | working | uncommon | The Overflow comes now. Exhaust. |
| `zl_broom_cupboard` | Broom Cupboard | working | common | Gain 3 Block for each broom. |
| `zl_brooms_and_buckets` | Brooms and Buckets | rite | rare | Buckets sweep too. |
| `zl_brush_off` | Brush Off | deed | common | Deal 7 damage. Apply 2 Sweepings. |
| `zl_bucket_line` | Bucket Line | working | uncommon | Your two front brooms become buckets. Each holds 4 more. |
| `zl_clean_corners` | Clean Corners | deed | common | Every broom strikes. |
| `zl_clean_sweep` | Clean Sweep | deed | uncommon | Strike. If it kills, gain 1 Energy and draw 1 card. |
| `zl_cloudburst` | Cloudburst | working | uncommon | Apply Doused to ALL enemies. Add 5 Puddles. |
| `zl_cobwebs` | Cobwebs | working | common | Apply 3 Sweepings. Draw 1 card. |
| `zl_copper_bottoms` | Copper Bottoms | rite | rare | Block you gain goes into every bucket, not just the front one. |
| `zl_deluge` | Deluge | rite | rare | The Overflow deals double damage to enemies. |
| `zl_dishwater` | Dishwater | deed | common | Deal damage equal to twice your Puddles. |
| `zl_dry_socks` | Dry Socks | rite | uncommon | After each Overflow, heal 4 HP. |
| `zl_dust_devil` | Dust Devil | deed | uncommon | Deal 3 damage to ALL enemies three times. Each hit applies 1 Sweepings. |
| `zl_dust_sheet` | Dust Sheet | working | uncommon | Gain 6 Block. Apply 2 Sweepings to ALL enemies. |
| `zl_dust_storm` | Dust Storm | deed | rare | Every broom strikes ALL enemies. Each strike applies 1 Sweepings. |
| `zl_dust_to_dust` | Dust to Dust | deed | rare | Deal damage to ALL enemies equal to their own Sweepings. |
| `zl_dust_up` | Dust Up | deed | common | Your front broom strikes ALL enemies. Apply 2 Sweepings to ALL enemies. |
| `zl_dustpan_and_brush` | Dustpan and Brush | rite | uncommon | Whenever a broom strikes, apply 1 Sweepings. |
| `zl_elbow_grease` | Elbow Grease | working | common | Your front broom gains 3 Momentum. |
| `zl_faster_and_faster` | Faster and Faster | rite | uncommon | Brooms gain 2 Momentum when they sweep, not 1. |
| `zl_fill_the_basin` | Fill the Basin | working | common | Add 3 Puddles. Every broom gains 1 Momentum. |
| `zl_flying_bristles` | Flying Bristles | deed | uncommon | Deal 2 damage to ALL enemies for each broom. |
| `zl_fresh_bristles` | Fresh Bristles | rite | uncommon | Brooms you animate or split start with 2 more Momentum. |
| `zl_head_count` | Head Count | working | uncommon | Draw 2 cards. With 4 or more brooms, gain 1 Energy. |
| `zl_heap_upon_heap` | Heap Upon Heap | rite | rare | Enemies are swept out at twice their Sweepings. |
| `zl_heavy_handle` | Heavy Handle | deed | uncommon | Strike for double. |
| `zl_hold_the_pail` | Hold the Pail | working | starter | Gain 5 Block. |
| `zl_hoops_and_staves` | Hoops and Staves | rite | uncommon | A bucket that would break empties instead. Its broom stays. |
| `zl_in_die_ecke_besen` | In die Ecke, Besen! | working | rare | Every broom strikes, then becomes a bucket. Remove all Puddles. Exhaust. |
| `zl_into_the_dustpan` | Into the Dustpan | deed | common | Strike. Apply 4 Sweepings. |
| `zl_ladle_out` | Ladle Out | deed | uncommon | Deal damage equal to half your Block. |
| `zl_let_it_rise` | Let It Rise | rite | uncommon | When the Overflow comes, every broom gains 3 Momentum. |
| `zl_line_up` | Line Up | working | uncommon | Your strongest broom moves to the front. Draw 1 card. |
| `zl_many_hands` | Many Hands | working | common | Every broom gains 1 Momentum. |
| `zl_marching_in_step` | Marching in Step | rite | rare | Whenever you animate a broom, every broom strikes. |
| `zl_mop_up` | Mop Up | working | common | Remove 3 Puddles. Draw 1 card. |
| `zl_more_water` | More Water! | working | uncommon | Animate 2 brooms. Add 3 Puddles. |
| `zl_out_the_door` | Out the Door | working | rare | Sweep out an enemy whose HP is at most twice its Sweepings. Exhaust. |
| `zl_pail_and_ladle` | Pail and Ladle | working | common | Gain 6 Block. Remove 2 Puddles. |
| `zl_pass_the_handle` | Pass the Handle | working | uncommon | Every other broom gives 1 Momentum to your front broom. |
| `zl_pile_it_up` | Pile It Up | deed | uncommon | Deal damage equal to the enemy's Sweepings. |
| `zl_pour_it_all_out` | Pour It All Out | deed | rare | Tip out every bucket. Deal their water to ALL enemies. |
| `zl_quick_as_lightning` | Quick as Lightning | deed | rare | Strike three times. |
| `zl_rap_on_the_knuckles` | Rap on the Knuckles | deed | uncommon | Strike. If the enemy intends to attack, strike again. |
| `zl_rising_damp` | Rising Damp | rite | rare | At the start of your turn, gain 1 Energy and add 2 Puddles. |
| `zl_runaway_broom` | Runaway Broom | deed | uncommon | Strike +8. Your front broom loses 3 Momentum. |
| `zl_shake_the_rug` | Shake the Rug | deed | uncommon | Strike. Apply Sweepings equal to your front broom's Momentum. |
| `zl_shoo` | Shoo! | deed | starter | Strike +3. |
| `zl_sleepless_brooms` | Sleepless Brooms | rite | rare | Every broom is Restless. |
| `zl_slosh` | Slosh | deed | common | Tip out your front bucket. Deal damage equal to its water. |
| `zl_soapsuds` | Soapsuds | working | common | Your front broom is Soaked. Draw 2 cards. |
| `zl_spare_broom` | Spare Broom | working | common | Animate a broom. Draw 1 card. |
| `zl_splash` | Splash | deed | common | Deal 6 damage. Apply Doused. |
| `zl_splash_back` | Splash Back | working | uncommon | Gain 6 Block. Every enemy that intends to attack is Doused. |
| `zl_spring_cleaning` | Spring Cleaning | rite | rare | At the end of your turn, ALL enemies gain 1 Sweepings per broom. |
| `zl_stehe_stehe` | Stehe! Stehe! | working | uncommon | Every broom becomes a bucket. |
| `zl_swat` | Swat | deed | common | Deal 3 damage. Your front broom gains 1 Momentum. |
| `zl_sweep_them_out` | Sweep Them Out | deed | rare | Strike. If it kills, strike the next enemy, and so on. |
| `zl_the_forgotten_word` | The Forgotten Word | working | rare | Double your Puddles. Every broom gains 3 Momentum. Exhaust. |
| `zl_the_hatchet` | The Hatchet | working | uncommon | Split your front broom in two, each with half its Momentum. |
| `zl_the_masters_broom` | The Master's Broom | working | rare | Double your front broom's Momentum. Exhaust. |
| `zl_the_spirits_i_called` | The Spirits I Called | deed | rare | Spend all your Energy: every broom strikes that many times. |
| `zl_the_whole_cupboard` | The Whole Cupboard | working | rare | Animate brooms until you have 5. Exhaust. |
| `zl_they_keep_coming` | They Keep Coming | rite | rare | At the start of your turn, animate a broom. |
| `zl_top_to_bottom` | Top to Bottom | deed | uncommon | Every broom strikes twice. |
| `zl_top_up` | Top Up | working | uncommon | If you have a bucket, gain 5 Block. |
| `zl_under_the_rug` | Under the Rug | working | uncommon | Double an enemy's Sweepings. |
| `zl_undertow` | Undertow | deed | uncommon | Deal 8 damage. With 5 or more Puddles, deal it to ALL enemies. |
| `zl_walle_walle` | Walle! Walle! | working | starter | Animate a broom. |
| `zl_washtub` | Washtub | working | common | Gain 12 Block. Every other broom gains 1 Momentum. |
| `zl_water_butt` | Water Butt | rite | rare | Your buckets don't tip out at the start of your turn. |
| `zl_wehe_wehe` | Wehe! Wehe! | working | rare | Split your front broom. Both halves keep its full Momentum. Exhaust. |
| `zl_well_struck` | Well Struck! | deed | rare | Strike. If your front broom has 10 or more Momentum, strike twice more. |
| `zl_wet_mop` | Wet Mop | deed | common | Strike. Gain 4 Block. |
| `zl_wetted_bristles` | Wetted Bristles | working | uncommon | Every broom is Soaked. Add 2 Puddles. |
| `zl_wetter_and_wetter` | Wetter and Wetter | rite | rare | Whenever you add Puddles, deal that much damage to a random enemy. |
| `zl_wont_stand_still` | Won't Stand Still | working | uncommon | Your front broom becomes Restless. Exhaust. |
| `zl_wring_out` | Wring Out | working | starter | Remove all Puddles. Deal that much damage to ALL enemies. |

### Lieutenant — 84

| code | title | type | rarity | what it does |
|---|---|---|---|---|
| `lt_against_the_wall` | Against the Wall | working | uncommon | Gain 7 Block. Order: end this turn with at least 14 Block. Success: 1 Authority. |
| `lt_armguard` | Armguard | working | common | Gain 8 Block. You may spend 1 Strength to gain 4 Ward Wax. |
| `lt_arms_drill` | Arms Drill | deed | uncommon | Deal 5 damage twice. Spend up to 2 Strength: deal 5 damage once more for each. |
| `lt_armsmaster` | Armsmaster | rite | rare | Gain 1 Strength and 8 Block. At the start of your turn, choose: gain 1 Strength, or your next payment of 2 or more Strength this turn costs 1 less. |
| `lt_arrest` | Arrest | deed | common | Deal 8 damage. Challenge: defeat it by the end of your next turn. Success: 1 Authority, 1 Strength and draw 1 card. |
| `lt_black_gauntlet` | Black Gauntlet | deed | rare | Deal 11 damage. Challenge: survive its next Attack, within its next two actions, then hit it with a Deed before it acts again. Success: 2 Authority and 2 Strength. |
| `lt_blood_debt` | Blood Debt | working | rare | Gain 6 Block. The first time next enemy phase Open Guard costs you HP, the enemy that struck takes that much at the start of your turn (at most 18). |
| `lt_bloody_cobbles` | Bloody Cobbles | deed | uncommon | Deal 9 damage; twice if an enemy Attack took your HP last enemy phase. Gain 1 Open Guard. |
| `lt_braced_pike` | Braced Pike | working | common | Gain 9 Block. If the target intends to attack: Challenge: its next Attack, within its next two actions, takes none of your HP. Success: 1 Authority and 2 Strength. |
| `lt_brevet` | Brevet | rite | rare | The first Authority you spend each turn costs 1 less. |
| `lt_broken_nose` | Broken Nose | rite | uncommon | The first time each enemy phase Open Guard costs you HP, gain 2 Authority. |
| `lt_broken_pike` | Broken Pike | deed | uncommon | Deal 12 damage. Then you may spend 2 Strength: every other enemy takes 7 damage. |
| `lt_buckle` | Gird | working | common | Gain 1 Strength, 5 Block and 1 Open Guard. If you keep an Order this turn, lose that Open Guard. |
| `lt_buckler_up` | Buckler Up | working | starter | Gain 5 Block. If you have Open Guard, gain 2 more. |
| `lt_cadence` | Cadence | working | uncommon | Draw 1 card. Order: play exactly two more cards this turn. Success: 1 Authority. |
| `lt_chain_of_command` | Chain of Command | rite | rare | Gain 7 Block. You may hold two Orders. If you keep two Orders in a turn, draw 2 more cards next turn. |
| `lt_clear_the_square` | Clear the Square | deed | common | Deal 10 damage to ALL enemies. Gain 1 Open Guard for each enemy hit, at most 3. |
| `lt_clenched_jaw` | Clenched Jaw | working | common | Gain 8 Block. If an enemy Attack took your HP last enemy phase, gain 1 Strength. |
| `lt_countercharge` | Countercharge | deed | rare | Deal 9 damage. Then spend up to 2 Strength: for each, apply 1 Doubt and gain 1 Authority. |
| `lt_cut_the_strap` | Cut the Strap | deed | common | Remove up to 8 Block from the target, then deal 8 damage. |
| `lt_dare` | Dare | working | uncommon | Gain 8 Block and 1 Open Guard. If the target intends to attack: Challenge: let its next Attack, within its next two actions, take your HP. Success: 2 Authority and 2 Strength. |
| `lt_dispatch` | Dispatch | working | uncommon | Gain 6 Block. You may spend 2 Authority to return a Deed from your discard pile to your hand. |
| `lt_double_file` | Double File | working | uncommon | Draw 1 card. Gain 4 Block. Order: hit two different enemies with Deeds later this turn. Success: 1 Authority and 4 Block. |
| `lt_drum_major` | Drum Major | working | rare | Gain 6 Block and draw 1 card. The first Order you keep before your next turn gives 1 Energy. |
| `lt_field_pardon` | Field Pardon | working | rare | Gain 10 Block. Every Order and Challenge you have out is kept now. Exhaust. |
| `lt_first_orders` | First Orders | working | starter | Gain 4 Block. Order: play a Deed later this turn. Success: 1 Authority. |
| `lt_flank` | Flank | deed | uncommon | Deal 10 damage. You may spend 1 Authority to deal 8 damage to another enemy. |
| `lt_forced_march` | Forced March | working | rare | Gain 3 Strength and 1 Open Guard. At the end of this turn, lose up to 3 of the Strength you still have. |
| `lt_front_rank` | Front Rank | deed | uncommon | Deal 11 damage, 7 more if you have Open Guard. Then gain 1 Open Guard. |
| `lt_full_tilt` | Full Tilt | deed | rare | Deal 9 damage. You may spend 1 or 2 more Energy: for each, deal 9 damage again and gain 1 Open Guard. |
| `lt_gatehouse` | Gatehouse | working | common | Gain 10 Block. Order: in the next enemy phase, an enemy attacks you and no Attack damage gets through to your HP. Success: 1 Authority. |
| `lt_gauntlet` | Gauntlet | deed | uncommon | Deal 9 damage. Challenge: take at least 12 of its HP with one later Deed hit before it acts. Success: 1 Authority and 2 Strength. |
| `lt_grip` | Grip | working | uncommon | Spend up to 2 Strength: for each, draw 1 card and gain 4 Block. If you spend none, gain 2 Block. |
| `lt_headlong` | Headlong | working | common | Gain 2 Open Guard. Your next two Deeds this turn cost 1 less. |
| `lt_heave` | Heave | deed | uncommon | Deal 10 damage. Then you may spend 2 Strength to deal 10 damage again. |
| `lt_heel_turn` | Volte | deed | common | Deal 4 damage. If you have Open Guard, deal 4 damage twice instead. |
| `lt_hilt_knot` | Hard Bargain | rite | rare | Gain 1 Strength. The first time each turn you spend Strength on a card, draw 1 card and gain 5 Block. |
| `lt_insubordination` | Insubordination | deed | rare | Deal 10 damage. You may abandon your oldest Order to deal 10 damage again and gain 1 Open Guard. |
| `lt_last_bell` | Last Bell | deed | common | Deal 9 damage. Order: end this turn with exactly 0 Energy. Success: 1 Authority. |
| `lt_last_ditch` | Last Ditch | deed | rare | Deal 12 damage, plus 1 for every 3 HP you are missing (at most 12). You may gain 1 Open Guard to double that bonus. |
| `lt_make_an_example` | Make an Example | deed | uncommon | Deal 14 damage. You may spend 1 Authority: every other enemy takes half the HP it lost. |
| `lt_marked_man` | Marked Man | deed | common | Deal 7 damage. Challenge: hit it twice more before it acts. Success: 1 Authority and 1 Strength. |
| `lt_mind_the_gap` | Hold the Breach | deed | uncommon | Deal 10 damage. Order: end this turn with Open Guard and at least 8 Block. Success: 1 Authority. |
| `lt_new_stripes` | New Stripes | working | starter | Gain 1 Strength. You may gain 1 Open Guard to issue a Challenge: hit it with a Deed before it acts. Success: 1 Authority and 1 Strength. |
| `lt_no_excuses` | Standing Orders | deed | uncommon | Deal 10 damage. Order: the first card you play next turn is a Deed. Success: 1 Authority and 4 Block. |
| `lt_no_running` | No Running | deed | uncommon | Deal 11 damage. If the target had Block: Challenge: a later Deed hit takes its HP before it acts. Success: 1 Authority, 1 Strength and draw 1 card. |
| `lt_no_surrender` | No Surrender | working | uncommon | Gain 5 Block. Order: go into the next enemy phase with Open Guard; an enemy attacks you and no Attack damage gets through to your HP. Success: 2 Authority. |
| `lt_on_your_feet` | On Your Feet | working | uncommon | Gain 8 Block. If an enemy Attack took your HP last enemy phase: Challenge: hit it with a Deed before it acts. Success: 1 Authority and 2 Strength. |
| `lt_open_visor` | Open Visor | working | rare | Gain 7 Block. If you have no Open Guard, you may gain 1. With Open Guard, your next Deed this turn ignores Block. |
| `lt_overhand` | Overhand | deed | uncommon | Deal 14 damage. With 3 or more Strength, this ignores up to 10 of the target's Block. |
| `lt_overreach` | Overreach | rite | uncommon | Your Deeds' first hit deals 4 more damage for each Open Guard you have. |
| `lt_parade_ground` | Parade Ground | working | rare | Gain 10 Block. If you keep an Order before this turn ends, gain 5 Ward Wax for each Energy you end it with (at most 2). |
| `lt_pike_butt` | Pike Butt | deed | common | Deal 5 damage twice. |
| `lt_pike_square` | Pike Square | working | rare | Gain 12 Block. This enemy phase, the first hit of each enemy action on you deals 4 less, and 2 less for each Strength you have now; that enemy takes as much back (at most 12). |
| `lt_poise` | Poise | working | uncommon | Gain 10 Block. You may spend 1 Authority: until your next Deed this turn has resolved, you gain no Open Guard. |
| `lt_pursuit` | Pursuit | working | uncommon | Draw 1 card. Challenge: hit it with a Deed later this turn and again next turn. Success: 2 Authority and 1 Strength. |
| `lt_recoil` | Recoil | working | uncommon | Gain 8 Block. If you go into the enemy phase with Open Guard and an enemy Attack takes your HP, draw 2 more cards next turn. |
| `lt_redress` | Redress | working | rare | Gain 8 Block. Copy your Challenge onto every other enemy; each copy is judged and pays on its own. Exhaust. |
| `lt_remand` | Remand | working | uncommon | Gain 7 Block. You may spend 1 Authority: your Challenge survives one more deadline (once per Challenge). |
| `lt_reprimand` | Reprimand | working | rare | Gain 9 Block. You may let your Order fail now: gain 2 Strength and 1 Open Guard. |
| `lt_riposte` | Riposte | rite | rare | Gain 6 Block. Once each enemy phase, when a Challenged enemy has attacked you, deal it 5 damage plus your Strength. |
| `lt_rising_star` | Rising Star | rite | rare | Gain 1 Authority. The first time each turn spending Authority leaves you with exactly 0, gain 1 Strength and 4 Block. |
| `lt_roll_call` | Roll Call | working | common | Draw 1 card. Order: play a Deed and a Working later this turn. Success: 1 Authority. |
| `lt_ruckus` | Ruckus | deed | uncommon | Deal 3 damage to ALL enemies. If it hits two or more, gain 1 Open Guard and draw 1 card. |
| `lt_scabbard` | Scabbard | working | common | Gain 4 Block. Order: play no further Deed this turn and end it with Energy left. Success: 1 Authority. |
| `lt_scar` | Scar | rite | uncommon | The first time each enemy phase an enemy Attack takes your HP, gain 2 Strength. |
| `lt_second_blade` | Second Blade | deed | uncommon | Deal 6 damage twice. Challenge: hit it with two different Deeds before it acts. Success: 1 Authority and 2 Strength. |
| `lt_second_rank` | Second Rank | working | common | Gain 7 Block. You may spend 1 Authority: your next Deed this turn costs 0. |
| `lt_service_record` | Service Record | deed | rare | Deal 8 damage, plus 4 for each Challenge you have kept this combat (at most 4). |
| `lt_shield_punch` | Shield Boss | deed | uncommon | Deal 7 damage. Gain 5 Block, plus 1 for each Strength. |
| `lt_signal` | Signal | working | common | Gain 2 Block. You may spend 1 Authority to gain 1 Energy. |
| `lt_splintered_shield` | Splintered Shield | working | rare | Gain 14 Block. You may lose all your Block to gain 1 Strength, 1 Authority and 2 Open Guard. |
| `lt_split_lip` | Split Lip | deed | common | Deal 9 damage. If this kills the target, draw 1 card; otherwise gain 1 Open Guard. |
| `lt_stand_down` | Stand Down | working | uncommon | Gain 4 Block. You may spend 1 Authority to withdraw your Challenge and draw 3 cards. |
| `lt_succession` | Succession | rite | rare | Gain 1 Strength and 5 Block. Once each turn, when you keep a Challenge, Challenge another enemy: hit it with a Deed before it acts (1 Authority, 1 Strength). If there is none, draw 1 more card next turn. |
| `lt_testimony` | Testimony | working | uncommon | Gain 6 Block. Challenge: keep an Order before it acts. Success: 1 Authority, 1 Strength and draw 1 card. |
| `lt_ultimatum` | Ultimatum | deed | uncommon | Deal 8 damage. You may spend 2 Authority to apply 2 Doubt. |
| `lt_under_the_colours` | Under the Colours | rite | uncommon | The first time each turn you keep an Order, gain 1 Strength. |
| `lt_watch_cut` | Watch Cut | deed | starter | Deal 6 damage. If the target is Challenged, deal 2 more. |
| `lt_watch_surgeon` | Watch Surgeon | rite | rare | Gain 8 Block. Whenever you keep an Order or a Challenge, heal 2 HP. |
| `lt_watchword` | Watchword | working | rare | Gain 5 Block. If you keep both an Order and a Challenge before your next turn, it begins with 1 Strength, 1 Authority and a card more. |
| `lt_whetstone` | Whetstone | working | common | Gain 2 Strength. If you spent Strength earlier this turn, draw 1 card. |
| `lt_whistle` | Whistle | working | uncommon | Gain 3 Block. You may spend 1 Authority to draw 2 cards. |
| `lt_witness` | Witness | working | common | Gain 4 Block. Your next Deed this turn counts toward your Challenge, whichever enemy it hits. |

### Bureaucrat — the desk — 100

| code | title | type | rarity | what it does |
|---|---|---|---|---|
| `bu_adjournment` | Adjournment | working | common | Queue: gain 11 Block. |
| `bu_agenda` | Agenda | working | common | Queue: draw 2. |
| `bu_arrears` | Arrears | working | uncommon | Apply 2 Paperwork for each box stamped this turn. |
| `bu_attestation` | Attestation | working | common | Apply 1 Seal. Stamp: draw 1. |
| `bu_blanket_approval` | Blanket Approval | working | rare | Today's form is Approved. You can't play more cards this turn. |
| `bu_box_file` | Box File | working | uncommon | Archive a card from your hand. Put a card from your discard pile into your hand. |
| `bu_burden_of_proof` | Burden of Proof | deed | rare | Deal 14 damage, +5 for each Doubt on it. Remove its Doubt. |
| `bu_carbon_copy` | Carbon Copy | working | uncommon | Apply 2 Paperwork. Add a Duplicate Copy to your hand. |
| `bu_carry_forward` | Carry Forward | rite | rare | At the end of your turn, Queue a card from your hand for free. |
| `bu_case_load` | Case Load | deed | uncommon | Deal 6 damage, +4 for each Queued card. |
| `bu_caveat` | Caveat | working | common | Gain 6 Block. Apply 1 Doubt to ALL enemies. |
| `bu_clean_desk` | Clean Desk | working | rare | Archive your hand. Draw that many cards. Exhaust. |
| `bu_clearance` | Clearance | working | rare | Resolve all your Queued cards now. Draw 1 for each. |
| `bu_contempt` | Contempt | working | rare | Double the Doubt on ALL enemies. Exhaust. |
| `bu_cross_examination` | Cross-Examination | deed | uncommon | Deal 8 damage, +4 for each Doubt on it. |
| `bu_cross_reference` | Cross-Reference | working | uncommon | Every other enemy gains half its Paperwork. |
| `bu_dead_letter_office` | Dead Letter Office | deed | uncommon | Deal 3 damage to ALL enemies for each Junk in your Exhaust pile (max 8). |
| `bu_deferred_payment` | Deferred Payment | deed | common | Queue: deal 13 damage. |
| `bu_demurrer` | Demurrer | rite | uncommon | Whenever an attack uses up Doubt, gain 3 Block next turn. |
| `bu_diary_entry` | Diary Entry | working | uncommon | Queue: gain 5 Block. Stamp the next box. |
| `bu_disclaimer` | Disclaimer | working | uncommon | Gain 4 Block. Apply 2 Doubt to each enemy that intends to attack. |
| `bu_disposal_order` | Disposal Order | working | uncommon | Archive all Junk in your hand. Draw 1 for each. |
| `bu_dissenting_opinion` | Dissenting Opinion | rite | rare | Whenever an attack uses up Doubt, that enemy gains 1 Seal. |
| `bu_dossier` | Dossier | working | uncommon | Gain 4 Block, +1 for each Paperwork on it (max +10). |
| `bu_embossing` | Embossing | deed | uncommon | Deal 5 damage 3 times. Each hit applies 1 Seal. |
| `bu_endless_suit` | Endless Suit | rite | rare | When a form is Approved, every enemy gains 1 Paperwork. |
| `bu_endorsement` | Endorsement | working | uncommon | Apply 1 Seal to ALL enemies. |
| `bu_final_demand` | Final Demand | deed | rare | Deal 12 damage, doubled if it has 10+ Paperwork. |
| `bu_foolscap` | Foolscap | working | common | Apply 4 Paperwork. Stamp: draw 1. |
| `bu_form_affidavit` | Affidavit | form | common | Working, Archive, Deed. Approved: draw 2. Gain 1 Energy. |
| `bu_form_annual_return` | Annual Return | form | rare | Deed, Working, Deed, Working, Deed. Approved: gain 1 Energy. It goes back into the form deck, not filed. |
| `bu_form_application` | Application | form | starter | Working, Working, Deed. Approved: every enemy gains 1 Seal. |
| `bu_form_charge_sheet` | Charge Sheet | form | uncommon | Seal, Deed. Approved: gain 2 Energy. |
| `bu_form_chit` | Chit | form | starter | Working, Deed, Deed. Approved: gain 1 Energy. |
| `bu_form_circular` | Circular | form | uncommon | Deed, Deed, Deed. Approved: every enemy gains 2 Seal. |
| `bu_form_day_sheet` | Day Sheet | form | starter | Deed, Deed. Approved: gain 6 Block. |
| `bu_form_declaration` | Declaration | form | common | Deed, Working, Deed, Working. Approved: apply 2 Doubt to ALL enemies. Gain 8 Block. |
| `bu_form_deposition` | Deposition | form | uncommon | Deed, Archive, Deed. Approved: Queue a card from your hand for free. |
| `bu_form_indenture` | Indenture | form | rare | Working, Archive, Seal, Deed. Approved: tomorrow's form becomes today's form now. |
| `bu_form_letters_patent` | Letters Patent | form | rare | Seal, Any, Seal. Approved: Paperwork hits once more. |
| `bu_form_licence` | Licence | form | common | Archive, Archive. Approved: gain 2 Energy. |
| `bu_form_mandate` | Mandate | form | uncommon | Working, Seal, Deed, Deed. Approved: draw 3. Gain 1 Energy. |
| `bu_form_memorandum` | Memorandum | form | common | Any, Any, Any, Any. Approved: draw 2. |
| `bu_form_testimonial` | Testimonial | form | uncommon | Working, Working, Working, Working. Approved: gain 14 Block. Apply 2 Doubt to ALL enemies. |
| `bu_form_voucher` | Voucher | form | starter | Deed, Working, Working. Approved: draw 2. |
| `bu_fresh_wax` | Fresh Wax | rite | rare | Whenever one of your Deeds hits a Ratified enemy, it gains 1 Seal. |
| `bu_grand_inquest` | Grand Inquest | deed | rare | Deal 8 damage to ALL enemies, +4 for each Doubt each one has. |
| `bu_grand_ledger` | Grand Ledger | rite | rare | When a form is Approved, Paperwork hits twice. |
| `bu_hearsay` | Hearsay | working | common | Apply 1 Doubt. Draw 1. |
| `bu_impress` | Impress | deed | uncommon | Deal 6 damage, +6 for each Ratified it has. |
| `bu_incinerator` | Incinerator | deed | rare | Archive all Junk in your hand and discard pile. Deal 6 damage to ALL enemies for each. |
| `bu_initials` | Initials | deed | common | Deal 3 damage. Apply 1 Seal. |
| `bu_itemised_bill` | Itemised Bill | deed | uncommon | Deal 6 damage, +1 for each Paperwork on it (max +10). |
| `bu_late_sitting` | Late Sitting | rite | uncommon | Once a turn, when you Queue a card, gain 1 Energy. |
| `bu_leading_question` | Leading Question | deed | common | Deal 7 damage. Stamp: apply 2 Doubt. |
| `bu_misfiling` | Misfiling | working | common | Draw 2. Add a Misfiled Paper to your discard pile. |
| `bu_muniment_room` | Muniment Room | rite | rare | The first card you Archive each turn comes back next turn as a free copy that Exhausts. |
| `bu_night_session` | Night Session | working | uncommon | Resolve your oldest Queued card now. |
| `bu_notarise` | Notarise | working | uncommon | If it has 2+ Seal, remove them and Ratify it. Draw 1. |
| `bu_objection` | Objection | working | common | Gain 5 Block. If it intends to attack, apply 2 Doubt. |
| `bu_out_tray` | Out-Tray | rite | uncommon | Whenever a Queued card resolves, deal 4 damage to a random enemy. |
| `bu_overdue_dispatch` | Overdue Dispatch | deed | rare | Queue: deal 30 damage. |
| `bu_paper_cut` | Paper Cut | deed | starter | Deal 6 damage. |
| `bu_paper_mill` | Paper Mill | rite | rare | At the start of your turn, add a Duplicate Copy to your hand. |
| `bu_paper_spike` | Paper Spike | working | common | Archive a card from your hand. Gain 7 Block. |
| `bu_paperweight` | Paperweight | rite | rare | Unfinished forms keep their stamps when shuffled back. |
| `bu_permit_a38` | Permit A38 | working | starter | Apply 4 Paperwork. Stamp: apply 2 more. |
| `bu_pigeonhole` | Pigeonhole | working | uncommon | Queue a card from your hand. It costs 1 less. |
| `bu_plea` | Plea | working | uncommon | Gain 4 Block for each Doubt on ALL enemies (max 20). |
| `bu_point_of_order` | Point of Order | working | uncommon | Apply 3 Doubt. Stamp: gain 6 Block. |
| `bu_postscript` | Postscript | working | common | Apply 2 Paperwork. |
| `bu_privy_seal` | Privy Seal | working | rare | Ratify it. Exhaust. |
| `bu_proclamation` | Proclamation | deed | rare | Deal 10 damage to ALL enemies. Ratify each of them. |
| `bu_pulp` | Pulp | deed | uncommon | Archive a card from your hand. Deal 10 damage, or 16 if it was Junk. |
| `bu_ream` | Ream | working | common | Apply 3 Paperwork to ALL enemies. |
| `bu_reasonable_doubt` | Reasonable Doubt | rite | uncommon | Enemies with 3+ Doubt deal 50% less instead of 25%. |
| `bu_rebuttal` | Rebuttal | deed | uncommon | Deal 6 damage. Gain 3 Block for each Doubt on it. |
| `bu_records_room` | Records Room | rite | uncommon | Whenever you Archive a card, gain 3 Block. |
| `bu_red_ink` | Red Ink | working | uncommon | Double its Paperwork (at most +8). |
| `bu_register_of_the_dead` | Register of the Dead | deed | rare | Deal 5 damage for each card Archived this fight (max 8). |
| `bu_reschedule` | Reschedule | working | common | Swap today's form and tomorrow's. Draw 1. |
| `bu_retention_schedule` | Retention Schedule | working | uncommon | Archive one of the top 3 cards of your draw pile. Draw 1. |
| `bu_royal_assent` | Royal Assent | working | rare | Ratify every enemy that has Seal; they lose their Seal. |
| `bu_seal_of_office` | Seal of Office | deed | rare | Deal 10 damage twice. If it is Ratified, it gains 1 Ratified. |
| `bu_sealing_clerk` | Sealing Clerk | rite | uncommon | Whenever you Ratify an enemy, gain 4 Block. |
| `bu_sealing_wax` | Sealing Wax | working | common | Apply 2 Seal. Gain 4 Block. |
| `bu_second_signature` | Second Signature | deed | uncommon | Deal 7 damage. If it is Ratified, stamp the next box. |
| `bu_small_print` | Small Print | deed | common | Deal 5 damage. Apply 2 Paperwork. |
| `bu_spot_check` | Spot Check | working | rare | Its Paperwork hits now. Exhaust. |
| `bu_strong_binder` | Strong Binder | working | starter | Gain 7 Block. Apply 1 Doubt. |
| `bu_strongroom` | Strongroom | rite | uncommon | Once a turn, when you Archive a Junk card, gain 1 Energy. |
| `bu_supplement` | Supplement | working | uncommon | Apply 3 Paperwork. Stamp: apply it to ALL enemies instead. |
| `bu_the_doorkeeper` | The Doorkeeper | rite | rare | Once each enemy turn, an attack from an enemy with 3+ Doubt deals 0. It loses 3 Doubt. |
| `bu_under_the_desk` | Under the Desk | working | starter | Gain 5 Block. |
| `bu_waiting_bench` | Waiting Bench | working | rare | Queue up to 3 cards from your hand. They cost 0. Exhaust. |
| `bu_waiting_list` | Waiting List | deed | uncommon | Queue: deal 8 damage to ALL enemies. |
| `bu_waste_paper_basket` | Waste-Paper Basket | deed | common | Deal 9 damage. Add a Duplicate Copy to your discard pile. |
| `bu_wax_jack` | Wax Jack | deed | common | Deal 6 damage. Apply 1 Seal. Stamp: apply 1 more. |
| `bu_wax_wafer` | Wax Wafer | working | uncommon | Retain. Apply 2 Seal. |
| `bu_weeding` | Weeding | working | common | Archive a card from your hand. Draw 1. |

### Wê — the swarm — 85

| code | title | type | rarity | what it does |
|---|---|---|---|---|
| `we_banquet` | Banquet | deed | rare | Deal 20 damage. Feed 8. Exhaust. |
| `we_bite` | Bite | deed | starter | Deal 6 damage. Feed 2. |
| `we_bite_of_the_dead` | Bite of the Dead | deed | common | Deal 6 damage, +2 for each Shade. |
| `we_black_sky` | Black Sky | deed | rare | Deal 4 damage to ALL enemies once for each bat. Exhaust. |
| `we_blood_bulwark` | Blood Bulwark | working | uncommon | Gain 5 Block, +1 for every 2 Surplus. |
| `we_blood_for_clay` | Blood for Clay | working | common | Lose 3 HP. Gain 1 Energy. |
| `we_bloodied_mouths` | Bloodied Mouths | deed | uncommon | Deal 7 damage to ALL enemies. Feed 2 for each enemy that lost HP. |
| `we_bloodletting` | Bloodletting | working | uncommon | Lose 4 HP. Draw 3 cards. |
| `we_blot_out_the_moon` | Blot Out the Moon | working | uncommon | Apply 1 Doubt to ALL enemies for each bat. Exhaust. |
| `we_breath_into_clay` | Breath into Clay | working | uncommon | Lose 6 HP. Gain 3 Energy. Exhaust. |
| `we_burial_gift` | Burial Gift | deed | uncommon | Deal 9 damage. If it dies, gain 2 Shades. |
| `we_burn_the_tools` | Burn the Tools | deed | rare | Lose 8 HP. Deal 30 damage. |
| `we_call_back` | Call Back | working | uncommon | Feed 5. Exhaust. |
| `we_call_below` | Call Below | working | uncommon | Lose 4 HP. Gain 1 Shade. Draw 1 card. |
| `we_clay_bite` | Clay Bite | deed | token | Deal 6 damage. Feed 2. Exhaust. |
| `we_clay_remembers` | Clay Remembers | deed | rare | Deal damage equal to the HP you lost this fight (max 40). Exhaust. |
| `we_clay_skin` | Clay Skin | working | common | Lose 3 HP. Gain 12 Block. |
| `we_clothed_like_birds` | Clothed Like Birds | rite | rare | At the end of your turn, deal 3 damage to a random enemy for each missing bat. |
| `we_cloud_of_teeth` | Cloud of Teeth | deed | common | Deal 2 damage to ALL enemies once for each bat. |
| `we_dense_swarm` | Dense Swarm | rite | uncommon | While no bat is missing, your attacks deal 2 more damage. |
| `we_dig_the_canals` | Dig the Canals | working | uncommon | Lose 3 HP. Your next 2 cards this turn cost 1 less. |
| `we_dirge` | Dirge | deed | uncommon | Deal 2 damage to ALL enemies, +2 for each Shade. |
| `we_drink_deep` | Drink Deep | deed | common | Deal 13 damage. Feed 4. |
| `we_dust_bread` | Dust-Bread | working | common | Spend 2 Shades: Feed 7. |
| `we_dust_their_food` | Dust Their Food | working | rare | Spend all Shades. Feed 5 for each. Exhaust. |
| `we_fall_away` | Fall Away | working | common | Your front bat dies (not your last). Gain 1 Energy. |
| `we_feast_of_many` | Feast of Many | deed | rare | Deal 3 damage once for each bat. Feed 1 for each hit that got through. |
| `we_fired_clay` | Fired Clay | rite | uncommon | Whenever you lose HP on your turn, gain 2 Block. |
| `we_full_belly` | Full Belly | rite | uncommon | Whenever you Feed at full HP, gain 2 Block. |
| `we_glut` | Glut | deed | rare | Spend all your Surplus. Deal 3 damage for each. |
| `we_gorge` | Gorge | deed | uncommon | Deal 10 damage. Feed 3. If it dies, Feed 3 more. |
| `we_grave_dirt` | Grave Dirt | deed | common | Deal 7 damage. If a bat died since your last turn, deal 7 more. |
| `we_hang_together` | Hang Together | working | common | Gain 6 Block. Next turn, draw 1 card. |
| `we_haunting` | Haunting | working | uncommon | Apply 2 Liable. Spend 1 Shade: apply 2 Doubt too. |
| `we_hearing_in_the_dark` | Hearing in the Dark | working | common | Look at the top 3 cards of your draw pile. Put 1 into your hand and discard the others. |
| `we_heart_drum` | Heart Drum | rite | rare | Whenever you lose HP on your turn, draw 1 card (at most 3 each turn). |
| `we_heartbeat` | Heartbeat | working | starter | Draw 2 cards. If a bat died since your last turn, draw 1 more. |
| `we_heavy_with_blood` | Heavy with Blood | deed | uncommon | Deal 6 damage, +1 for every 2 Surplus. |
| `we_hive_of_night` | Hive of Night | rite | rare | Gain 1 bat for this fight. It arrives full. |
| `we_house_of_dust` | House of Dust | rite | rare | Whenever a bat dies, gain 1 more Shade and draw 1 card. |
| `we_huddle` | Huddle | working | starter | Gain 5 Block. |
| `we_insatiable` | Insatiable | rite | rare | Your Feed heals 1 more. |
| `we_leech` | Leech | deed | uncommon | Retain. Deal 6 damage. Feed 3. |
| `we_lent_to_the_clay` | Lent to the Clay | rite | rare | At the start of your turn, Feed the HP you lost during your last turn. |
| `we_many_eyes` | Many Eyes | rite | uncommon | At the start of your turn, if no bat is missing, draw 1 card. |
| `we_martyrs_due` | Martyr's Due | rite | uncommon | Whenever you lose HP on your turn, deal 3 damage to a random enemy. |
| `we_mixed_with_blood` | Mixed with Blood | working | uncommon | Lose 5 HP. Your next attack this turn deals double damage. |
| `we_mob` | Mob | deed | uncommon | Deal 4 damage to a random enemy once for each bat. |
| `we_nip` | Nip | deed | common | Deal 3 damage. Feed 1. |
| `we_one_cloud` | One Cloud | working | rare | Until your next turn, the first time a bat dies, you Take Wing for free. |
| `we_open_the_vein` | Open the Vein | deed | common | Deal 8 damage. Feed 2. |
| `we_overflowing_cup` | Overflowing Cup | working | rare | Double your Surplus. Exhaust. |
| `we_pick_at_the_bones` | Pick at the Bones | deed | uncommon | Deal 2 damage three times. Feed 1. |
| `we_pound_the_clay` | Pound the Clay | deed | uncommon | Deal 8 damage twice. If you lost HP this turn, three times. |
| `we_red_harvest` | Red Harvest | rite | rare | Whenever an enemy dies, Feed 5. |
| `we_rend` | Rend | deed | common | Lose 2 HP. Deal 11 damage. |
| `we_restless_dead` | Restless Dead | rite | uncommon | Whenever a bat dies, deal 4 damage to ALL enemies. |
| `we_return_from_below` | Return from Below | working | rare | Spend all Shades. For every 2, a dead bat comes back full. |
| `we_rise_again` | Rise Again | working | uncommon | Spend 2 Shades: gain 2 Energy and draw 2 cards. |
| `we_screech` | Screech | working | common | Apply 1 Doubt to ALL enemies. |
| `we_sevenfold_dark` | Sevenfold Dark | deed | rare | Deal 5 damage. Repeat once for each Shade (max 6). |
| `we_shaped_from_clay` | Shaped from Clay | working | uncommon | Lose 4 HP. Add 2 Clay Bites to your hand. |
| `we_spilt_blood` | Spilt Blood | working | uncommon | Spend 5 Surplus: gain 2 Energy. |
| `we_spit_blood` | Spit Blood | deed | common | Lose 1 HP. Deal 6 damage. |
| `we_strike_against_the_gods` | Strike Against the Gods | rite | rare | Cards that make you lose HP cost 1 less. |
| `we_swarm_of_the_dead_god` | Swarm of the Dead God | rite | rare | At the end of your turn, deal 1 damage to ALL enemies once for each bat. |
| `we_swarm_out` | Swarm Out | deed | starter | Deal 2 damage once for each bat. |
| `we_swarm_strike` | Swarm Strike | deed | uncommon | Deal 3 damage, +2 for each bat. |
| `we_taste_first` | Taste First | deed | uncommon | Deal 3 damage. Your next attack this turn Feeds 2 more. |
| `we_the_ghost_in_the_clay` | The Ghost in the Clay | rite | uncommon | At the end of your turn, spend 1 Shade to gain 8 Block. |
| `we_the_ghost_remains` | The Ghost Remains | rite | rare | Dead bats still count for your draw. |
| `we_the_slaughtered_god` | The Slaughtered God | rite | rare | At the start of your turn, lose 3 HP and gain 1 Energy. |
| `we_thirst` | Thirst | working | uncommon | This turn, your Feed heals 1 more. Draw 1 card. |
| `we_thousand_wings` | Thousand Wings | rite | rare | Cards that count your bats count 2 more. |
| `we_through_the_seven_gates` | Through the Seven Gates | working | rare | Your bats die until one is left. For each, gain 1 Energy and draw 1 card. Exhaust. |
| `we_twin_fangs` | Twin Fangs | deed | common | Deal 4 damage twice. Feed 2. |
| `we_umbrella_of_wings` | Umbrella of Wings | working | uncommon | Gain 5 Block. If two or more enemies intend to attack, gain 5 more. |
| `we_veil_of_shades` | Veil of Shades | working | common | Gain 5 Block, +2 for each Shade. |
| `we_vein_of_the_world` | Vein of the World | rite | rare | Whenever you Feed, deal that much damage to a random enemy. |
| `we_vengeful_clay` | Vengeful Clay | deed | uncommon | Deal 4 damage, +2 for each HP you lost this turn (max +16). |
| `we_wall_of_wings` | Wall of Wings | working | uncommon | Gain 3 Block for each bat. |
| `we_warm_wings` | Warm Wings | working | common | Gain 6 Block. If your HP is full, draw 1 card. |
| `we_wet_clay` | Wet Clay | working | common | Gain 5 Block. If you lost HP this turn, gain 5 more. |
| `we_wingbeat` | Wingbeat | working | common | Gain 4 Block. Draw 1 card for each missing bat (max 3). |
| `we_wings_of_the_dead` | Wings of the Dead | working | uncommon | Gain 4 Block. Spend all Shades: gain 4 more for each. |

### Given in play — 56

Handed over by a boss, a door or an event rather than offered; never in a reward pool.

| code | title | what it does |
|---|---|---|
| `ask_at_the_desk` | Ask at the Desk | Get the card behind the desk back now. It costs 1 more this time. |
| `ask_for_expedited_service` | Express Service | This Service Window opens him 15% instead of 25%, but you stay at Position 1 after. |
| `atrahasis_boat` | Atrahasis' Boat | Retain. This round the flood deals you half. Returns to your hand. |
| `better_chair_cushion_action` | The Better Chair | Gain 14 Block. End the turn holding a real card, or lose 6 HP. |
| `black_flood_vessel_action` | Empty the Vessel | Discard your hand, draw 7, and gain 2 Energy. Once a combat. |
| `borrowed_hour` | Borrowed Hour | Gain 1 Energy. The Curator's next attack deals 6 more. Each Energy you leave unspent at the end of your turn returns 3 of it. |
| `borrowed_lace` | Borrowed Lace | Gain 6 Block. Lent by the Bride: gone at the end of the turn. |
| `borrowers_claim` | Borrower's Claim | Retain. Exhaust. Put a card from hand under your draw pile, draw 1. Held at turn end: 1 Paperwork. |
| `cauldron_add` | Into the Pot | Put a card from your hand into the pot instead of playing it. The first each turn is free. A full pot boils. |
| `correction_reed_action` | A Small Correction | Once a turn: discard a card, return one from discard costing 1 less. None there: draw 1. |
| `counter_petition_twine_action` | Counter-Petition | Discard a card, draw a card, gain 1 Energy. Once a turn. |
| `drink_from_the_cup` | Drink from the Cup | Gain 1 Energy. The Cup gains 2 Claims. Unplayed, it is gone at the end of the turn. |
| `edict_of_the_open_audience_action` | Open the Audience | Once a combat: cards in your hand cost 0 this turn. |
| `erasure_tablet_action` | Erase the Line | Once a combat: every enemy's next action deals no damage; they gain 20 Block instead. |
| `file_the_request` | File the Request | Retain. Resolve the Request for Additional Review. |
| `fine_print` | Fine Print | Unplayable. While in hand, your first card each turn costs 1 more. |
| `heavy_pie` | Heavy Pie | Gain 2 Energy. Gain 2 Doubt. Grandmother loses 6 HP. |
| `heavy_pie_dear` | Heavy Pie | Gain 2 Energy. Gain 2 Doubt. Grandmother loses 6 HP. |
| `his_name` | His Name | Gain 6 Block. The Pharaoh's name, borne for this fight. |
| `honey_spoon_action` | A Little Honey | Gain 2 Energy. End the turn with 1+ Energy, or lose 6 HP. |
| `last_slice_tin_action` | Take Another Slice | Draw 2. Play at most 4 real cards this turn, or lose 6 HP. |
| `lavender_sachet` | Lavender Sachet | Gain 12 Block. Discard 2 cards. Grandmother loses 6 HP. |
| `lavender_sachet_dear` | Lavender Sachet | Gain 12 Block. Discard 2 cards. Grandmother loses 6 HP. |
| `missing_signature` | Missing Signature | Exhaust. Still in hand at turn end: 1 Paperwork on you. |
| `moonless` | Moonless | Unplayable. Ethereal: at the end of your turn it is exhausted. |
| `notice_of_delay` | Notice of Delay | Retain. Exhaust. Still in hand at turn end: 1 Fatigue. |
| `pay_the_fee` | Pay the Fee | Pay 15 Gold after the fight; the Dragon hoards one more Permit. |
| `petition_for_priority` | Petition for Priority | Move one place closer to the Counter. Take 1 Paperwork. One queue choice a turn. |
| `pharaohs_tribute` | Tribute | Pay the Pharaoh his tribute. It does nothing else. |
| `redacted_leaf` | Redacted Leaf | Unplayable. Retain. Turn start: a card in your hand is Redacted, and this is spent. |
| `renenutets_bounty` | Her Bounty | Lose 7 HP. Draw 4 cards. Gain 1 Energy. She stores 1 Grain. |
| `renenutets_bounty_seventh_year` | Her Bounty | Lose 7 HP. Draw 7 cards. She stores 2 Grain. |
| `requisition_slip` | Requisition Slip | Take the card the Second-Person Entry cited back from your discard pile into your hand. |
| `return_slip` | Return Slip | Put a card from your hand on top of your draw pile: 1 less Overdue. While an Ouroboros stands, that card costs 1 more. |
| `royal_grace_cup_action` | Royal Grace | Once a turn: gain 1 Energy, a card, or 10 Block. Every enemy gains 6 Block. |
| `silver_name_tally_action` | Silver Name | Once a combat: remove an enemy's Block, gain 10 Block, refund your next card this turn. |
| `sluice_gate_of_the_two_lands_action` | Work the Two Lands | Once a turn: lose 12 Block for 1 Energy, or spend 1 Energy for 12 Block. |
| `strike_down_the_article` | Strike Down the Article | Strike the Article for the next one. The Charter gains 8 Block. |
| `summons_to_appear` | Summons to Appear | Retain. Exhaust. Still in hand at turn end: take 5 damage. |
| `swear_by_the_sun_20` | Swear by the Sun: 20 | Ethereal. Gain 10 Block now. Swear to deal Utu 20 damage this turn, or he gains a Witness. The other oaths are gone. |
| `swear_by_the_sun_40` | Swear by the Sun: 40 | Ethereal. Gain 20 Block now. Swear to deal Utu 40 damage this turn, or he gains a Witness. The other oaths are gone. |
| `swear_by_the_sun_60` | Swear by the Sun: 60 | Ethereal. Gain 30 Block now. Swear to deal Utu 60 damage this turn, or he gains a Witness. The other oaths are gone. |
| `take_from_tomorrow` | Take From Tomorrow | Retain. Gain 1 Energy and draw 1 card. Write 1 Debt: it comes off tomorrow's portion. Returns to your hand. |
| `the_frogs_fare` | The Frog's Fare | Pay 10 Gold after the fight. The Frog lets the card it eyed be this turn. |
| `thorned_shawl` | Thorned Shawl | Lose 5 HP. Draw 2 cards. Grandmother loses 6 HP. |
| `thorned_shawl_dear` | Thorned Shawl | Lose 5 HP. Draw 2 cards. Grandmother loses 6 HP. |
| `toll_in_blood` | Toll in Blood | Lose 5 HP. The Ford's next attack is halved. Pay one toll each turn, or you break its law. |
| `toll_in_kind` | Toll in Kind | Discard a card. The Ford's next attack is halved. Pay one toll each turn, or you break its law. |
| `tomb_curse` | Tomb Curse | Unplayable. Still in hand at the end of your turn: 1 Entombed. |
| `tomb_gold` | Tomb Gold | Gain 25 Gold (paid after the fight). |
| `unfinished_citation` | Unfinished Citation | Retain. Exhaust. Clear a Reference from a card in hand. Still in hand at turn end: 1 Paperwork. |
| `uphold_the_article` | Uphold the Article | The Article stands. Gain 6 Block. |
| `we_take_wing` | Take Wing | Pay 10 Surplus (10 more each further time this fight): until your next turn, enemies can't make you lose HP. |
| `wheel_chock` | Wheel Chock | Exhaust a card from your hand. The Rolling Stacks Colossus rolls back 1 (up to 3). |
| `wrong_form` | Wrong Form | Exhaust. Discard another card. |
| `yield_your_place` | Yield Your Place | Move one place away from the Counter. Gain 6 Block. One queue choice a turn. |

