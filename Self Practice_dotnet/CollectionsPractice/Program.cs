using System.Collections;
using static CollectionsPractice.Program;

namespace CollectionsPractice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region The region is only dedicated for ArrayList 
            ////This demo is specifically for array list type 
            //List<Employee> Emp = new List<Employee>();
            //Emp.Add(new Employee { Eid = 10, Ename = "Parth Saxena", Eaddress = "Indore" });
            //Emp.Add(new Employee { Eid = 11, Ename = "Arshpreet", Eaddress = "Indore" });
            //Emp.Add(new Employee { Eid = 12, Ename = "Anmol", Eaddress = "Indore" });

            //foreach (Employee e in Emp)
            //{
            //    Console.WriteLine($"{e.Eid} {e.Ename} {e.Eaddress}");
            //} 
            #endregion

            #region Region for HashTable We can only add all these in the KeyValue Pairs


            Hashtable Emp = new Hashtable();
            Emp.Add(101, new Employee
            { Eid = 101, Ename = "Parth",Eaddress = "Indore" });
            Emp.Add(102, new Employee { Eid = 102, Ename = "Arshpreet", Eaddress = "Chhatarpur" });
            Emp.Add(103, new Employee { Eid = 103, Ename = "Anmol Chaturvedi", Eaddress = "Chhatarpur" });

            foreach(object key in Emp.Keys)
            {
                Employee emp=(Employee)Emp[key];   // here object emp is converting back---------> into the emp type 
                Console.WriteLine($"{emp.Eid} {emp.Ename} {emp.Eaddress}");
            }






            #endregion

        }
        public class Employee
        {
            private int _Eid;
            private string _Ename;
            private string _Eaddress;

            public int Eid
            {
                get { return _Eid; }
                set { _Eid = value; }
            }
            public string Ename
            {
                get { return _Ename; }     
                set { _Ename = value; }
            }
            public string Eaddress
            {
                get { return _Eaddress; }
                set { _Eaddress = value; }
            }


        }
    }
}
