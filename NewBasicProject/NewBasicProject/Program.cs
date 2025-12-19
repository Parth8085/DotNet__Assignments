namespace NewBasicProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region predefined
            //Console.WriteLine("Hello, World!"); 
            #endregion


            #region MyNameProg
            //Console.WriteLine("Hello please eneter your name: ");
            //String str = Console.ReadLine();
            //Console.WriteLine("My name is " + str); 
            #endregion


            #region AtmProject
            //LoginManager m = new LoginManager();
            //bool success = m.Authneticate();
            //if (success)
            //{
            //    Console.WriteLine("SuccessFully Logged-In");
            //}
            //else
            //{
            //    Console.WriteLine("Too many attempts- Locked for 24 hours");
            //}
            #endregion

            #region BankProject
            LoginManager m = new LoginManager();
            bool success = m.Authneticate();
            if (success)
            {
                Console.WriteLine("SuccessFully Logged-In");
                Account acc = new Account(1000.00);
                ATMController controller = new ATMController(acc);
                controller.showMenu();
            }
            else
            {
                Console.WriteLine("Too many attempts- Locked for 24 hours");
            }


            #endregion
        }

    }
}
