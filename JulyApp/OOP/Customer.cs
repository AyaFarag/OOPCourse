using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JulyApp.OOP
{
    public class Customer
    {
        // attribute : field - property
        // members : props - methods

        private int _id;
        private string _name;
        private int _age;
        public int Id { 
            get 
            {
                
                return _id;
            }
            set 
            {
                if(value > 0)
                {
                    _id = value;
                }
                else
                {
                    _id = 222;
                }
            } 
        }
        public string Name { 
            get 
            { 
                return _name;
            } 
            set 
            {
                value = _name;
            } 
        }
        public int Age { get; set; }
    
        
        public void create()
        {
            createPassword();
        }

        private void createPassword()
        {

        }
    
    }
}
