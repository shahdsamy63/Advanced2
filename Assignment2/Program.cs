namespace Assignment2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product> catalog = new()
            {
                new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200, Stock = 10 },
                new Product { Id = 2, Name = "Phone", Category = "Electronics", Price = 800, Stock = 25 },
                new Product { Id = 3, Name = "T-Shirt", Category = "Clothing", Price = 30, Stock = 100 },
                new Product { Id = 4, Name = "Jeans", Category = "Clothing", Price = 60, Stock = 50 },
                new Product { Id = 5, Name = "Chocolate", Category = "Food", Price = 5, Stock = 200 },
                new Product { Id = 6, Name = "Coffee Beans", Category = "Food", Price = 15, Stock = 80 },
                new Product { Id = 7, Name = "C# Book", Category = "Books", Price = 45, Stock = 30 },
                new Product { Id = 8, Name = "Novel", Category = "Books", Price = 20, Stock = 60 },
                new Product { Id = 9, Name = "Headphones", Category = "Electronics", Price = 150, Stock = 40 },
                new Product { Id = 10, Name = "Jacket", Category = "Clothing", Price = 120, Stock = 15 }
            };



            List<Product> SearchProducts(List<Product> product, Func<Product, bool> f1)
            {
                List<Product> filterList = new();
                for (int i = 0; i < product.Count; ++i)
                {
                    bool flag = f1(product[i]);
                    if (flag) filterList.Add(product[i]);

                }
                return filterList;
            }

            List<Product> result = SearchProducts(catalog, (product) => product.Category == "Electronics");
            Console.WriteLine("---Electronics---");
            foreach (Product item in result) { Console.WriteLine($"{item.Name}- ${item.Price}, (Stock: {item.Stock})"); }
            Console.WriteLine();

            result = SearchProducts(catalog, (product) => product.Price < 50);
            Console.WriteLine("---Under $50---");
            foreach (Product item in result) { Console.WriteLine($"{item.Name}- ${item.Price}, (Stock: {item.Stock})"); }
            Console.WriteLine();

            result = SearchProducts(catalog, (product) => product.Stock > 0);
            Console.WriteLine("---In Stock---");
            foreach (Product item in result) { Console.WriteLine($"{item.Name}- ${item.Price}, (Stock: {item.Stock})"); }
            Console.WriteLine();

            result = SearchProducts(catalog, (product) => (product.Category == "Clothing" && product.Price < 100));
            Console.WriteLine("Clothing Under $100");
            foreach (Product item in result) { Console.WriteLine($"{item.Name}- ${item.Price}, (Stock: {item.Stock})"); }
            Console.WriteLine();


            void PrintReport(List<Product> product, Action<Product> a1)
            {
                for (int i = 0; i < product.Count; ++i)
                {
                    a1(product[i]);
                }
            }

            Console.WriteLine("---Short Report---");
            PrintReport(catalog,(product) => Console.WriteLine($"{product.Name}- ${product.Price}"));
            Console.WriteLine();

            Console.WriteLine("---Detailed Report---");
            PrintReport(catalog, (product) => Console.WriteLine($"{product.Category} {product.Name} | Price: ${product.Price} | Stock: {product.Stock}"));
            Console.WriteLine();



            List<string> TransformProducts(List<Product> product, Func<Product,string> f1)
            {
                List<string> filterList = new();
                for (int i = 0; i < product.Count; ++i)
                {
                    string  st = f1(product[i]);
                    filterList.Add(st);

                }
                return filterList;
            }



            Console.WriteLine("---Summary List---");
            List<string>result2 =TransformProducts(catalog, (product) => product.Name + " $"+product.Price);
            foreach (string item in result2) { Console.WriteLine($"{item}"); }
            Console.WriteLine();

            Console.WriteLine("---Price Label---");
            result2 = TransformProducts(catalog, (product) => product.Name + (product.Price > 100?" Expensive!":" Affordable"));
            foreach (string item in result2) { Console.WriteLine($"{item}"); }
            Console.WriteLine();


            List<string> FilterProducts(List<Product> product, Predicate<Product> p1)
            {
                List<string> filterList = new();
                for (int i = 0; i < product.Count; ++i)
                {
                    bool flag = p1(product[i]);

                   if(flag) filterList.Add("[LOW STOCK]" + product[i].Name + ": only " + product[i].Stock + "left!");

                }
                return filterList;
            }


            Console.WriteLine("---Low-Stock Alert---");
            result2 = FilterProducts(catalog, (product) => product.Stock < 20);
            foreach (string item in result2) { Console.WriteLine($"{item}"); }
            Console.WriteLine();

          



        }
    }
}
