using api_1.models;

namespace api_1.db
{
    public class DB
    {
        public static List<Product> productList = new List<Product>()
        {
            new Product() { Id = 1, Name = "Angkor Beer", Price = 1.00, Qty = 100 },
            new Product() { Id = 2, Name = "Cambodia Beer", Price = 1.00, Qty = 80 },
            new Product() { Id = 3, Name = "Anchor Beer", Price = 1.20, Qty = 60 },
            new Product() { Id = 4, Name = "Ganzberg Beer", Price = 1.10, Qty = 70 },
            new Product() { Id = 5, Name = "Krud Energy Drink", Price = 0.80, Qty = 120 },
            new Product() { Id = 6, Name = "Vital Premium Water", Price = 0.50, Qty = 200 },
            new Product() { Id = 7, Name = "Aqua Water", Price = 0.45, Qty = 150 },
            new Product() { Id = 8, Name = "Pocari Sweat", Price = 1.00, Qty = 90 },
            new Product() { Id = 9, Name = "Highland Soy Milk", Price = 0.90, Qty = 100 },
            new Product() { Id = 10, Name = "Kulara Cooking Oil", Price = 4.50, Qty = 40 }
        };

    }
}
