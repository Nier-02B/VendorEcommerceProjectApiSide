namespace VendorEcommerceProject.Dtos.PublicCatalog
{
    public class PublicCategoryTreeDto
    {
        public long ProductCategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<PublicCategoryTreeDto> Children { get; set; } = new();
    }
}
