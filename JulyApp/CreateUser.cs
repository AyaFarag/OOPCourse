using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JulyApp
{
    public record CreateUser
    {
        // by ref
        // immutable
        // meaning two records with the same values are considered equal

        public string Name { get; set; }
        public string Email { get; set; }
    }

    public partial class Category
    {
        public string code { get; set; }
    }
}
