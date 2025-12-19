using MywebApp2;

namespace MywebApp2
{
    public interface ISpellChecker
    {
        void DoSpellCheck();
    }
    
    }
    public class EnglishSpellChecker : ISpellChecker
    {
        public void DoSpellCheck()
        {
            // Large functionality-- lots of code
            // Min-project
            Console.WriteLine("Speck Check done for English Text");
        }
    }
    public class GermanSpellChecker : ISpellChecker
    {
        public void DoSpellCheck()
        {
            // Large functionality-- lots of code
            // Min-project
            Console.WriteLine("Speck Check done for German Text");
        }
    }
    public class SpanishSpellChecker : ISpellChecker
    {
        public void DoSpellCheck()
        {
            // Large functionality-- lots of code
            // Min-project
            Console.WriteLine("Speck Check done for Spanish Text");
        }
    }
    public class HindiSpellChecker : ISpellChecker
    {
        public void DoSpellCheck()
        {
            // Large functionality-- lots of code
            // Min-project
            Console.WriteLine("Speck Check done for Hindi Text");
        }
    }
    public class KlingonSpellChecker : ISpellChecker
    {
        public void DoSpellCheck()
        {
            // Large functionality-- lots of code
            // Min-project
            Console.WriteLine("Speck Check done for Klingon Text");
        }
    }

