using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JulyApp
{
    public partial class Category
    {
        // fields
        // properties
        // methods

        // field
        private int id;
        private string name;

        // properties
        public int Id { get; set; }
        public string Name { get; set; }


        // methods
        public void createCategory()
        {
            Category cat1 = new Category();
       
            if (cat1 != null)
            {
                ApiResponse<Category> response = 
                    new ApiResponse<Category>(cat1  , "category added successfullt");

            }
            else
            {
                List<string> errors = new List<string>();
                ApiResponse<Category> response = 
                    new ApiResponse<Category>("category added successfullt",errors );

            }
        }
        public void updateCategory() 
        {
            Category cat1 = new Category();
            ApiResponse<Category> response = new ApiResponse<Category>(cat1, "category added successfullt");
        }
        public void deleteCategory()
        { 
        }
    }
}
