using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JulyApp
{
    public class ProductDTO
    {
        public int Id { get; set; }
        public string Title { get; set; }
    }
    public class User<T>
    {
        // How to write a function
        // definition[name - params ]
        // business logic 
        // call 
        public int Status { get; set; }
        public int Gender { get; set; }
        public T phone { get; set; }


        // fixed = email string
        // dynamic = email T
        // List<T> = Add(T item)
        // ICollection
        // IEnumerable<>
        // IQueryable<>
        public T Add(T item)
        {
            return item;
        }
        public static void Register(string email , string password)
        {
            Console.WriteLine(email);
            Console.WriteLine(password);

        }
        public void create(string name , int age) 
        {
            User<string> user1 = new User<string>();
            if (user1 != null)
            {
                ApiResponse<User<string>> response =
                    new ApiResponse<User<string>>(user1 , "successfully");

            }
            else
            {
                List<string> Errors = new List<string>();
                ApiResponse<User<string>> response =
                   new ApiResponse<User<string>>("Error", Errors);
            }
            
        }

        public void insert(string name, int age)
        {
            
            // buisness logic
            Console.WriteLine(name);
            Console.WriteLine(age);

        }
        public void add(string name, int age)
        {
            // buisness logic
            Console.WriteLine(name);
            Console.WriteLine(age);

        }

        public string fullname(string fname , string lname)
        {
           
            return fname + " " + lname;

        }

        public int calacAge(int year)
        {
            int age = DateTime.Now.Year - year;
            return age;
        }
    }
}
