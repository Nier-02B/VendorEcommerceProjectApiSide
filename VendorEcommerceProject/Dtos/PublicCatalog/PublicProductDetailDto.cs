namespace VendorEcommerceProject.Dtos.PublicCatalog
{
    public class PublicProductDetailDto
    {
        public long ProductId { get; set; }
        public string ProductsName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string Sku { get; set; } = string.Empty;
        public long VendorId { get; set; }
        public string VendorName { get; set; } = string.Empty;
        public long CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
        public List<PublicProductImageDto> Images { get; set; } = new();
        public List<PublicProductVariantDto> Variants { get; set; } = new();
        public List<PublicProductTagDto> Tags { get; set; } = new();
    }
}
