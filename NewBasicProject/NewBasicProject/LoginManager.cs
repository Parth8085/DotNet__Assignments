using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace NewBasicProject
{
    internal class LoginManager
    {
        String pin = "27042002";
        int max_attempts = 3;

        public bool Authneticate()
        {
            int attempts = 0;
            while(attempts<max_attempts)
            {
                Console.WriteLine("Enter the Pin");
                String entered = Console.ReadLine();
                attempts++;
               
                if(entered==pin)
                {
                    Console.WriteLine("Login is successful");
                    return true;
                }
                else
                {
                    Console.WriteLine("Session Invalid");
                }
            }
            
            return false;
        }

    }
}
