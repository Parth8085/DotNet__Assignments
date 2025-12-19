using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewBasicProject
{
    internal class Account
    {
        double balance=0;
        public Account()
        {
        }
        public Account(double balance)
        {
            this.balance = balance;

        }
        public double getBalance()
        {
            return balance;

        }
        public bool deposit(double amount)
        {
            balance+=amount;
            Console.WriteLine("Amount "  +amount+  " successfully deposited");
            return true;
         
        }
        public bool withdraw(double amount)
        {
            if(balance==0)
            {
                Console.WriteLine("You are already poor......#moka h ab b sudhar jao#");
                return false;
            }else if(balance<amount)
            {
                Console.WriteLine("Low balance alert");
                return false;
            }
            else
            {
                balance -= amount;
                Console.WriteLine("Amount " + amount + " Successfully Withdrawn");
               
            }
            return true;
              
        }
    }
}
