
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JulyApp
{
    internal class Brand<T1 , T2, T3>
    {
        public int Id { get; set; }
        public T1 Name { get; set; }
        public T2 Logo { get; set; }


        // properties  T1
        // methods T1

        public T1 create(T1 u) 
        {
            return u;
        }

        public T3 edit(T3 id)
        {
            return id;
        }

        //public static void BrandName()
        //{

        //}
        //public int Age(int age)
        //{
        //    return age;
        //}
        //public void create()
        //{
        //    Console.WriteLine();
        //}
    }
}
