namespace ToyVerse.Data.DTOs
{
    public class ProductDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }
        public int ImageId { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
