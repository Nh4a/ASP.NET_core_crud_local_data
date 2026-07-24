namespace api_1.models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Qty { get; set; }
        public double Price {  get; set; }
        public double Total { get => this.Qty * this.Price; }

    }
}
