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
//   - his tutorial steps, compendium entries and ART_SLOTS section are left out.
// His place is held by the rebuilt Apprentice (Zauberlehrling/, 2026-12-02), under the same id, with his own cards,
// broom rules, tutorial steps and compendium entries (WithZauberlehrling): exactly one of the two is ever in the game.
// To bring the old one back, set Apprentice to false (which takes the rebuilt one out) and put his tests back into
// Tests/BnbContent.Tests.csproj.
public static class Archived
{
    public static bool Apprentice => true;

    // What the Apprentice adds to a list, or nothing while he is shelved.
    public static IEnumerable<T> WithApprentice<T>(Func<IEnumerable<T>> his) => Apprentice ? [] : his();

    // What the rebuilt Apprentice (Zauberlehrling/, zauberlehrling_master.md) adds to a list. He has the shelved one's
    // id and takes his place, so exactly one of the two is ever in the game: the new one while the old one is shelved.
    public static IEnumerable<T> WithZauberlehrling<T>(Func<IEnumerable<T>> his) => Apprentice ? his() : [];

    // The Bureaucrat went on the shelf on 2026-12-04 (user: "redesign him", the form deck, bureaucrat_master.md v2). His
    // old reward cards (Cards/Bureaucrat*.cs, ActIVCards.Bureaucrat) and his 18 old relics leave the game; the old starters
    // and the Junk stay, because events and enemies still name them. The rebuilt one (Bureaucrat/) holds his id. To bring
    // the old one back, set Bureaucrat to false and put his tests back into Tests/BnbContent.Tests.csproj.
    public static bool Bureaucrat => true;

    public static IEnumerable<T> WithBureaucrat<T>(Func<IEnumerable<T>> his) => Bureaucrat ? [] : his();

    public static IEnumerable<T> WithNewBureaucrat<T>(Func<IEnumerable<T>> his) => Bureaucrat ? his() : [];
}
