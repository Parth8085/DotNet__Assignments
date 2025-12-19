

namespace MywebApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Notepad notepad = new Notepad(null);
            //Notepad notepad = new Notepad("gr");
            //Notepad notepad = new Notepad("en");
            //Notepad notepad = new Notepad("sp");
            //notepad.Cut();
            //notepad.SpellCheck();

            //---------------------
            SpellCheckerFactory factory = new SpellCheckerFactory();
            ISpellChecker somechecker = factory.GetSomeSpellChcker("sp");
            Notepad notepad = new Notepad(somechecker);
            notepad.Cut();
            notepad.SpellCheck();

            HindiSpellChecker hindiChecker = new HindiSpellChecker();
            Notepad forhindi = new Notepad(hindiChecker);
            forhindi.Cut();
            forhindi.SpellCheck();

            KlingonSpellChecker klingonSpellChecker = new KlingonSpellChecker();
            Notepad klingonLang = new Notepad(klingonSpellChecker);
            klingonLang.SpellCheck();
        }
    }
}
