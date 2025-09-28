using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JulyApp
{
    public struct Cart
    {
        public int Id;
        public decimal Total;
    
        public void AddToCart()
        {
            // logic add to cart
            Cart c1 = new Cart();
            ApiResponse<Cart> response = 
                new ApiResponse<Cart>(c1, "Item added successfullt");


        }
    }
}
