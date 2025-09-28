using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JulyApp
{
    public static class Person
    {
        // type extention methods only

        public static void FullName(this string firstname , string lastName)
        {
            Console.WriteLine(firstname + " " + lastName);
        }

        public static int YourAge(this int age)
        {
            return age;
        }

        
        public static int CalacAge(this string birthyear  , string currentYear)
        {
            int age =  Convert.ToInt32(currentYear)  - Convert.ToInt32(birthyear);
            return age;
        }

        public static void CountList(this List<string> Students) 
        {
            Console.WriteLine("List of Students");
        }

        public static void CopyArray(this ArrayList Arr)
        {

        }

        public static void Test(this bool Arr, int tt , bool isOk)
        {

        }

        public static void readMore(this string text)
        {
            if(text.Length > 300)
            {
                Console.WriteLine("Read more ....");
            }
        }
    }
}
