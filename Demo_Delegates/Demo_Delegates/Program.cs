namespace Demo_Delegates
    
{
    public delegate void MyDelegate();
    public delegate  void MyDelegate2(String str);
    
    internal class Program
    {
        static void SayHi()
        {
            Console.WriteLine("Hello my name is Parth");
        }
     
       
        static void Main(string[] args)
        {
            #region OldSyntax
            //MyClass myclass = new MyClass();
            //myclass.sayHello(); 
            #endregion
            MyDelegate del1 = new MyDelegate(Program.SayHi);
            del1.Invoke();
            MyClass c1 = new MyClass();
            MyDelegate2 del2= new MyDelegate2(c1.Greet);
            del2.Invoke("Parth");
            

        }

        #region Maths
        //public class cMath
        //{
        //    public int add(int num1, int num2)
        //    {
        //        return num1+ num2;
        //    }
        //    public int subtract(int num1, int num2)
        //    {
        //        return num1-num2;
        //    }


        //} 
#endregion

        public class MyClass { 
            public void sayHello()
            {
                Console.WriteLine("Hello everyone");
            }
            public void Greet(String str)
            {
                Console.WriteLine("This is the greeting from Greet() method  " +str);
            }


        }


    }
}
