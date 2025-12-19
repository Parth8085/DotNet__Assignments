

namespace MywebApp2
{
    public class Notepad
    {
        private ISpellChecker _checker;
        // Notepad has dependency based on some Interface/ Abstract class in constructors. : Constructor level Dependency Injection Design Pattern
        public Notepad(ISpellChecker checker)
        {
            SpellCheckerFactory factory = new SpellCheckerFactory();
            if (checker == null)
            {
                _checker = factory.GetSomeSpellChcker("en");
            }
            else
            {
                _checker = checker;
            }
        }
        //public Notepad(string lang)
        //{
        //    SpellCheckerFactory factory = new SpellCheckerFactory();
        //    if (lang == null)
        //    {
        //        _checker = factory.GetSomeSpellChcker("en");
        //    }
        //    else 
        //    {
        //        _checker = factory.GetSomeSpellChcker(lang);
        //    }
        //}
        public void Cut()
        {
            Console.WriteLine("Text Cut functionality done");
        }
        public void Copy()
        {
            Console.WriteLine("Text Copy functionality done");
        }
        public void Paste()
        {
            Console.WriteLine("Text Paste functionality done");
        }

        public void SpellCheck()
        {
            _checker.DoSpellCheck();
        }

    }
}