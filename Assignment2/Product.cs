using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment2
{
    internal class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public double Price { get; set; }
        public int Stock { get; set; }
        public Product()
        {
            Id = 0;
            Name = "";
            Category = "";
            Price = 0;
            Stock = 0;
        }
        
       
    }
}
