namespace api2_sql_server.dto.request
{
    public class ProductRequest
    {

        public string Name { get; set; }
        public int Stock { get; set; }

        public decimal Price { get; set; }
        public string Description { get; set; }

        public IFormFile Image { get; set; }

    }
}
