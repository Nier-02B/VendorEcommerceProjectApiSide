namespace VendorEcommerceProject.Dtos.PublicCatalog
{
    public class PublicProductListDto
    {
        public long ProductId { get; set; }
        public string ProductsName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string? FirstImageUrl { get; set; }
        public string VendorName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
    }
}
