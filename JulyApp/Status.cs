using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JulyApp
{
    public class order
    {
        public int id;
        public string name;
    }
    public struct Payment
    {
        public int total;
    }
    public enum Status
    {
        Pendding = 1,
        Approved = 2,
        Rejected = 3
    }

    public enum Gender
    {
        Male = 0,
        Female = 1
    }
}
