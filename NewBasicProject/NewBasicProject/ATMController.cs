using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewBasicProject
{
    internal class ATMController
    {
        private Account _account;
        public ATMController(Account account)
        {
            this._account = account;
        }
        
       public void showMenu()
        {
            while (true)
            {
                Console.WriteLine("Menu");
                Console.WriteLine("1. Check Balance");
                Console.WriteLine("2. Withdraw");
                Console.WriteLine("3. Deposite");
                Console.WriteLine("4. Exit");

                Console.WriteLine("Enter your choice: ");
                String choice = Console.ReadLine();
                int ch= Convert.ToInt32(choice);
                String amount;
                double amt=0;
                switch (ch)
                {
                    case 1:
                        Console.WriteLine(_account.getBalance());
                        break;
                    case 2:
                        Console.WriteLine("Enter the amount you want to withdraw");
                        amount = Console.ReadLine();
                        amt=Convert.ToDouble(amount);
                        Console.WriteLine(_account.withdraw(amt));

                        break;
                    case 3:
                        Console.WriteLine("Enter the amount you want to add:");
                        amount = Console.ReadLine();
                        amt = Convert.ToDouble(amount);
                        Console.WriteLine(_account.deposit(amt));
                        break;
                    case 4:
                        Console.WriteLine();
                        break;
                }

                }

            }

    }
}
