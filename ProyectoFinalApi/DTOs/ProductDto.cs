namespace ProyectoFinalApi.DTOs
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public bool IsFavorite { get; set; }
        public decimal DiscountPercentage { get; set; }
        public bool HasHappyHour { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int RestaurantId { get; set; }
    }
}
