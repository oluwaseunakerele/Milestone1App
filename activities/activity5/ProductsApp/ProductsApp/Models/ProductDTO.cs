namespace ProductsApp.Models
{
    public class ProductDTO
    {
        public string? Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? ImageURL { get; set; }
    }
}
