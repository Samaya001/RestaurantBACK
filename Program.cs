
namespace ConsoleApp15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Category cat1 = new Category(1, "Pizza");

            Dish dish1 = new Dish(1, "margarita", 10);
            Dish dish2 = new Dish(2, "peporoni", 12);

           
            dish1.Category = cat1;
            dish2.Category = cat1;

            Restaurant restaurant = new Restaurant();
            restaurant.AddDishToMenu(dish1);
            restaurant.AddDishToMenu(dish2);

            Dish[] orderDishes = { dish1, dish2 };

            Order order1 = new Order(1);
            order1.Dishes = orderDishes;
            order1.CalculateTotal();
            restaurant.PlaceOrder(order1);

            Console.WriteLine($"Sifarişin ümumi meblegi: {order1.TotalAmount}");

            Dish[] all = { dish1, dish2 };
            Dish.FindDishesByCategory(all, cat1);
            Console.WriteLine($"'{cat1.Name}' kateqoriyasinda yemekler tapildi.");
        }
    }

    class Dish
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public Category Category { get; set; }

        public Dish(int id, string name, double price)
        {
            Id = id;
            Name = name;
            Price = price;
        }

        public static void FindDishesByCategory(Dish[] allDishes, Category category)
        {
            for (int i = 0; i < allDishes.Length; i++)
            {
                if (allDishes[i].Category == category)
                {
                    Console.WriteLine(allDishes[i].Name);
                }
            }
        }
    }

    class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public Category(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }

    class Order
    {
        public int Id { get; set; }
        public Dish[] Dishes { get; set; }
        public double TotalAmount { get; set; }

        public Order(int id)
        {
            Id = id;
            Dishes = new Dish[0]; 
        }

        public void CalculateTotal()
        {
            double sum = 0;
            for (int i = 0; i < Dishes.Length; i++)
            {
                sum += Dishes[i].Price;
            }

            TotalAmount = sum;
        }
    }

    class Restaurant
    {
        public string Name { get; set; }
        public string Address { get; set; }

        public Dish[] Menu { get; set; }
        public Order[] Orders { get; set; }

        public Restaurant()
        {
            Menu = new Dish[]
            {
                new Dish(1, "Et", 7),
                new Dish(2, "Toyuq", 6)
            };
            Orders = new Order[0]; 
        }

        public void AddDishToMenu(Dish dish)
        {
            Dish[] newMenu = new Dish[Menu.Length + 1];
            for (int i = 0; i < Menu.Length; i++)
            {
                newMenu[i] = Menu[i];
            }
            newMenu[Menu.Length] = dish;
            Menu = newMenu;
        }

        public void PlaceOrder(Order order)
        {
            Order[] newOrders = new Order[Orders.Length + 1];
            for (int i = 0; i < Orders.Length; i++)
            {
                newOrders[i] = Orders[i];
            }
            newOrders[Orders.Length] = order;
            Orders = newOrders;
        }
    }
}
