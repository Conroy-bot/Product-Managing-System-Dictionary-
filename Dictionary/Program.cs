using System.Transactions;

namespace Dictionary
{
    internal class Program
    {
        class Product
        {


            public string Name { get; set; }
            public string Description { get; set; }

            public double Price { get; set; }

            public Product(string name, string description, double price)
            {

                this.Name = name;
                this.Description = description;
                this.Price = price;
            }
        }
        static void Main(string[] args)
        { 
            Dictionary<string, Product> products = new Dictionary<string, Product>();
            Product p1 = new("Simba", "The popular chips loved by many South Africans ", 25);
            products[p1.Name.ToLower()] = p1;
            Product p2 = new("Coke", "The drink that is very well known worldwide", 20);
            products[p2.Name.ToLower()] = p2;
            Product p3 = new("Clover", "Milk, yogurt and many types cheese for you.", 30);
            products[p3.Name.ToLower()] = p3;

            while (true)
            {
                Console.WriteLine("""
                    Product manager
                    1. Add Product
                    2. Search Product
                    3. Delete Product
                    4. View All Products
                    
                    """);

                try
                {
                    int option = Convert.ToInt32(Console.ReadLine());

                    switch (option)
                    {
                        case 1:
                            AddProduct(products);
                            ShowProducts(products);

                            break;

                        case 2:
                            Console.Clear();    
                            SearchProduct(products);
                            break;

                        case 3:
                            Console.Clear();
                            DeleteProduct(products);

                            break;

                        case 4:
                            
                            ShowProducts(products);
                            break;

                        case 5:
                            Console.Write("Thank you for using this system, Goodbye");
                            Thread.Sleep(1000);
                            Environment.Exit(0);
                            break;

                        default: 
                            Console.WriteLine("Invalid input");
                            break;
                    }

                }
                catch (FormatException ex)
                {
                    Console.WriteLine(ex.ToString());
                }
            }


        }

        private static void AddProduct(Dictionary<string, Product> dictionary)
        {
            Console.Clear();
            try
            {
                Console.WriteLine("Enter product name");
                string name = Console.ReadLine();
              

                if (!dictionary.ContainsKey(name.ToLower()))
                    {
                    Console.WriteLine("Enter product description");
                    string description = Console.ReadLine();
                    Console.WriteLine("Enter price");
                    double price = Convert.ToDouble(Console.ReadLine());
                    Product product = new Product(name, description, price);
                    dictionary[name.ToLower()] = product;

                    Console.WriteLine($"Added product {name} "); 
                    }
                else
                {
                    Console.WriteLine($"{name} is already in the system");
                }
            }
            catch (FormatException ex)
            {
                Console.WriteLine(ex.ToString());
            }



        }

        private static void ShowProducts(Dictionary<string, Product> dictionary)
        {
            Console.Clear();
            int i = 1;
            foreach (var product in dictionary)
            {
                Console.WriteLine($"""
                    Product name: {product.Value.Name}
                    Product description:
                    {product.Value.Description}
                    Product price: R{product.Value.Price}


                    """);
            }

        }

        private static void SearchProduct(Dictionary<string, Product> dictionary)
        {


            Console.WriteLine("What product are you looking for:");
            string search = Console.ReadLine().ToLower();

            if (dictionary.ContainsKey(search))
            {

                Console.WriteLine($"""
                    Found Product:
                    ------------
                    Product: {dictionary[search].Name}
                    Description {dictionary[search].Description}
                    Price: {dictionary[search].Price}

                    """);
            }
            else
            {
                Console.WriteLine("Could not find product in system");



            }

        }

        private static void DeleteProduct(Dictionary<string, Product> dictionary)
        {
            
            Console.WriteLine($"Which product would you like to delete?\n");
            foreach (var product in dictionary)
            {
                Console.WriteLine($"{product.Value.Name}");
            }
            Console.WriteLine($"\nPlease write the name of the product:");
            string answer= Console.ReadLine().ToLower();

            if (dictionary.ContainsKey(answer))
            {
                dictionary.Remove(answer);
                Console.WriteLine($"{answer} has been deleted");
            }
            else
            {
                Console.WriteLine("This product is not in the system");
            }

        }

    }
}
