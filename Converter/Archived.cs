namespace BnbContent.Converter;

// THE SHELF: content that stays in the code but is out of the game. Nothing on the shelf is compiled into the game
// document, so nothing of it can be offered, unlocked, shown in the archive or the compendium, or taught.
//
// The Sorcerer's Apprentice went on the shelf on 2026-12-01 (user: "completely archive the sorcerers apprentice,
// all his cards and his relics ... in case i want them back later"), ahead of a new character in his place.
// Converter/Apprentice/ still compiles, so the code does not rot. While he is shelved:
//   - his cards, his five wand actions, his keywords and the wand's rules are left out of the document;
//   - his 18 relics leave every pool (FinalRelics), and his card and relic entries leave every reward and shop;
//   - the general cards lose their "Wand:" line (ApprenticeProxies);
//   - his tutorial steps, compendium entries and ART_SLOTS section are left out;
//   - the Hedge Witch takes his place in the unlock chain (CharacterUnlocks).
// To bring him back, set Apprentice to false and put his tests back into Tests/BnbContent.Tests.csproj.
public static class Archived
{
    public static bool Apprentice => true;

    // What the Apprentice adds to a list, or nothing while he is shelved.
    public static IEnumerable<T> WithApprentice<T>(Func<IEnumerable<T>> his) => Apprentice ? [] : his();
}
