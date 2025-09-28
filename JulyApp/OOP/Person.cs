using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JulyApp.OOP
{
    public abstract class Person
    {
        // common prop and methods -> implement
        // you can't create an object
        // abstract method -> you must implement this function when you use this abstract
        // you can add functions with immplementation 

        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public abstract void fulname();
        
        public void login()
        {

        }
        public void register()
        {
            // knfkgfkg
        }

        public void logout()
        {

        }
    }

    
}
