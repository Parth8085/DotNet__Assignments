
namespace MywebApp2

{
    public class SpellCheckerFactory
    {
        ISpellChecker _someChecker = null;
        public ISpellChecker GetSomeSpellChcker(string lang)
        {
            switch (lang)
            {
                case "en":
                    _someChecker = new EnglishSpellChecker();
                    break;
                case "gr":
                    _someChecker = new GermanSpellChecker();
                    break;
                case "sp":
                    _someChecker = new SpanishSpellChecker();
                    break;
                default:
                    _someChecker = new EnglishSpellChecker();
                    break;
            }
            return _someChecker;
        }
    }
}