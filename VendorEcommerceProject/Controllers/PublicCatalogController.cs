using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VendorEcommerceProject.Dtos.PublicCatalog;

namespace VendorEcommerceProject.Controllers
{
    [ApiController]
    [Route("api/catalog")]
    public class PublicCatalogController : ControllerBase
    {
        private readonly AppDbContext _db;

        public PublicCatalogController(AppDbContext db)
        {
            _db = db;
        }

        // ------------------------------------
        // GET: Public category tree
        // ------------------------------------
        [HttpGet("categories/tree")]
        public IActionResult GetCategoryTree()
        {
            var categories = _db.ProductCategories
                .Select(c => new
                {
                    c.ProductCategoryId,
                    c.Name,
                    c.ParentId
                })
                .ToList();

            var lookup = categories.ToLookup(c => c.ParentId);

            List<PublicCategoryTreeDto> BuildTree(long? parentId)
            {
                return lookup[parentId]
                    .Select(c => new PublicCategoryTreeDto
                    {
                        ProductCategoryId = c.ProductCategoryId,
                        Name = c.Name,
                        Children = BuildTree(c.ProductCategoryId)
                    })
                    .ToList();
            }

            var tree = BuildTree(null);
            return Ok(tree);
        }

        // ------------------------------------
        // GET: Product tags
        // ------------------------------------
        [HttpGet("product-tags")]
        public async Task<IActionResult> GetProductTags()
        {
            var tags = await _db.ProductTags
                .OrderBy(t => t.Name)
                .Select(t => new PublicProductTagDto
                {
                    ProductTagId = t.ProductTagId,
                    Name = t.Name
                })
                .ToListAsync();

            return Ok(tags);
        }

        // ------------------------------------
        // GET: Product list (approved only)
        // ------------------------------------
        [HttpGet("products")]
        public async Task<IActionResult> GetProducts(
            [FromQuery] long? categoryId,
            [FromQuery] long? tagId,
            [FromQuery] string? search,
            [FromQuery] decimal? minPrice,
            [FromQuery] decimal? maxPrice,
            [FromQuery] string? sort)
        {
            var productsQuery = _db.Products
                .Where(p => p.DeletedAt == null && p.Status.Name == "Approved");

            if (categoryId.HasValue)
                productsQuery = productsQuery.Where(p => p.CategoryId == categoryId.Value);

            if (tagId.HasValue)
                productsQuery = productsQuery.Where(p => p.ProductTags.Any(t => t.ProductTagId == tagId.Value));

            if (!string.IsNullOrWhiteSpace(search))
            {
                var normalized = search.Trim();
                productsQuery = productsQuery.Where(p =>
                    p.ProductsName.Contains(normalized) ||
                    p.Description.Contains(normalized));
            }

            if (minPrice.HasValue)
                productsQuery = productsQuery.Where(p => p.Price >= minPrice.Value);

            if (maxPrice.HasValue)
                productsQuery = productsQuery.Where(p => p.Price <= maxPrice.Value);

            productsQuery = sort switch
            {
                "price-asc" => productsQuery.OrderBy(p => p.Price),
                "price-desc" => productsQuery.OrderByDescending(p => p.Price),
                "name" => productsQuery.OrderBy(p => p.ProductsName),
                _ => productsQuery.OrderByDescending(p => p.CreatedAt)
            };

            var products = await productsQuery
                .Select(p => new PublicProductListDto
                {
                    ProductId = p.ProductId,
                    ProductsName = p.ProductsName,
                    Price = p.Price,
                    Quantity = p.Quantity,
                    VendorName = p.Vendor.Name,
                    CategoryName = p.Category.Name,
                    FirstImageUrl = p.ProductImages
                        .OrderBy(i => i.ProductImageId)
                        .Select(i => i.ImageUrl)
                        .FirstOrDefault(),
                    ReviewCount = p.CustomerReviews.Count,
                    AverageRating = p.CustomerReviews.Any()
                        ? p.CustomerReviews.Average(r => (double)r.Rating)
                        : 0
                })
                .ToListAsync();

            return Ok(products);
        }

        // ------------------------------------
        // GET: Product details (approved only)
        // ------------------------------------
        [HttpGet("products/{id:long}")]
        public async Task<IActionResult> GetProductDetail(long id)
        {
            var product = await _db.Products
                .Include(p => p.Vendor)
                .Include(p => p.Category)
                .Include(p => p.ProductImages)
                .Include(p => p.ProductTags)
                .Include(p => p.Variants)
                    .ThenInclude(v => v.Attribute)
                .Include(p => p.CustomerReviews)
                .FirstOrDefaultAsync(p =>
                    p.ProductId == id &&
                    p.DeletedAt == null &&
                    p.Status.Name == "Approved");

            if (product == null)
                return NotFound("Product not found");

            var dto = new PublicProductDetailDto
            {
                ProductId = product.ProductId,
                ProductsName = product.ProductsName,
                Description = product.Description,
                Price = product.Price,
                Quantity = product.Quantity,
                Sku = product.Sku,
                VendorId = product.VendorId,
                VendorName = product.Vendor.Name,
                CategoryId = product.CategoryId,
                CategoryName = product.Category.Name,
                ReviewCount = product.CustomerReviews.Count,
                AverageRating = product.CustomerReviews.Any()
                    ? product.CustomerReviews.Average(r => (double)r.Rating)
                    : 0,
                Images = product.ProductImages
                    .Select(i => new PublicProductImageDto
                    {
                        ProductImageId = i.ProductImageId,
                        ImageUrl = i.ImageUrl
                    })
                    .ToList(),
                Variants = product.Variants
                    .Select(v => new PublicProductVariantDto
                    {
                        ProductVariantId = v.ProductVariantId,
                        AttributeName = v.Attribute.Name,
                        Value = v.Value,
                        AdditionalPrice = v.AdditionalPrice,
                        Quantity = v.Quantity
                    })
                    .ToList(),
                Tags = product.ProductTags
                    .Select(t => new PublicProductTagDto
                    {
                        ProductTagId = t.ProductTagId,
                        Name = t.Name
                    })
                    .ToList()
            };

            return Ok(dto);
        }
    }
}
