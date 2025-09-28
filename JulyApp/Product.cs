using JulyApp.OOP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JulyApp
{
    public class Product
    {
        protected internal int Id { get; set; }
        public string Title { get; set; }
        public double Price { get; set; }
        public int QTY { get; set; }

        // Delegate => pointer for the function
        // pointer - function - call -> invoke

        // Custom Delegate

        public delegate void createProduct();


        public void create()
        {
            Console.WriteLine("create Void Delegate");
        }

        public void update()
        {
            Console.WriteLine("update Void Delegate");
        }

        public delegate int getQTY();
        public int Quantity() 
        {
            TestFunc();
            return 0;
        }

        public delegate int Createqty(int qty);
        public int Quantity(int qty)
        {
            Customer c1 = new Customer();
            c1.Id = 1;
            if (c1.Id > 0)
            {
                c1.Id = 5;

            }
            else
            {
                c1.Id = 1;
            }
            return qty;
        }

        public void test2 ()  
        {
            var x = 10;
                Console.WriteLine(x);
            Console.WriteLine();
        }

        public int Age(int qty)
        {
            Customer c1 = new Customer();

            if (c1.Id > 0)
            {
                c1.Id = 5;

            }
            else 
            {
                c1.Id = 1;
            }
            Console.WriteLine(c1.Id);
            return 0;
        }

        private string TestFunc()
        {
            return "hello";
        }

        // Action delegate for void function only
        // Callback function
        //public delegate void action();
        //public delegate void action(T c);
        //public delegate void action(T s);
        //public delegate void action();
        //public delegate void action();
        //public delegate void action();
        //public delegate void action();
        //public delegate void action();
        //public delegate void action();
        //public delegate void action();
        //public delegate void action();
        //public delegate void action();
        //public delegate void action();
        //public delegate void action();
        //public delegate void action();
        //public delegate void action();
        //public delegate void action();
        //public delegate void action();
        //public delegate void action();
        //public delegate void action();
        //public delegate void action();
        //public delegate void action();
        //public delegate void action();
        //public delegate void action();

        // Func 
        // retrun type function -> 0:16 params

        //public delegate T func();
        //public delegate T func(T1 x);
        //public delegate T func(1 x , T2 y);
        //public delegate T func();
        //public delegate T func();
        //public delegate T func();
        //public delegate T func();
        //public delegate T func();
        //public delegate T func();
        //public delegate T func();
        //public delegate T func();
        //public delegate T func();
        //public delegate T func();
        //public delegate T func();
        //public delegate T func();
        //public delegate T func();
        //public delegate T func();
        //public delegate T func();
        //public delegate T func();
        //public delegate T func();
        //public delegate T func();
        //public delegate T func();
        //public delegate T func();

        // Predicate - function bool
        // 0:16
        //public delegate bool MyPredicate(T x);

    }
}
