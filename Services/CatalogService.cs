using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using NovaShop.Models;

namespace NovaShop.Services
{
    public static class CatalogService
    {
        public static List<Category> GetActiveCategories()
        {
            using (var db = new ShopDbContext())
            {
                return db.Categories
                         .Where(c => c.IsActive)
                         .OrderBy(c => c.DisplayOrder)
                         .ThenBy(c => c.CategoryName)
                         .ToList();
            }
        }

        public static List<Product> GetFeaturedProducts(int count = 8)
        {
            using (var db = new ShopDbContext())
            {
                return db.Products
                         .Include(p => p.Category)
                         .Where(p => p.IsActive && p.IsFeatured)
                         .OrderByDescending(p => p.CreatedAt)
                         .Take(count)
                         .ToList();
            }
        }

        public static List<Product> GetLatestProducts(int count = 8)
        {
            using (var db = new ShopDbContext())
            {
                return db.Products
                         .Include(p => p.Category)
                         .Where(p => p.IsActive)
                         .OrderByDescending(p => p.CreatedAt)
                         .Take(count)
                         .ToList();
            }
        }

        public static List<Product> SearchProducts(int? categoryId, string keyword, bool onlySale, string sortBy, int page, int pageSize, out int totalCount)
        {
            return SearchProducts(categoryId, keyword, onlySale, sortBy, page, pageSize, out totalCount, null, null);
        }

        public static List<Product> SearchProducts(int? categoryId, string keyword, bool onlySale, string sortBy, int page, int pageSize, out int totalCount, decimal? minPrice, decimal? maxPrice)
        {
            using (var db = new ShopDbContext())
            {
                var query = db.Products
                              .Include(p => p.Category)
                              .Where(p => p.IsActive);

                if (categoryId.HasValue && categoryId.Value > 0)
                {
                    query = query.Where(p => p.CategoryID == categoryId.Value);
                }

                if (onlySale)
                {
                    query = query.Where(p => p.SalePrice.HasValue && p.SalePrice.Value > 0 && p.SalePrice.Value < p.Price);
                }

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    string kw = keyword.Trim();
                    query = query.Where(p => p.ProductName.Contains(kw) || p.Description.Contains(kw));
                }

                if (minPrice.HasValue && minPrice.Value > 0)
                {
                    decimal min = minPrice.Value;
                    query = query.Where(p => ((p.SalePrice.HasValue && p.SalePrice.Value > 0 && p.SalePrice.Value < p.Price) ? p.SalePrice.Value : p.Price) >= min);
                }

                if (maxPrice.HasValue && maxPrice.Value > 0)
                {
                    decimal max = maxPrice.Value;
                    query = query.Where(p => ((p.SalePrice.HasValue && p.SalePrice.Value > 0 && p.SalePrice.Value < p.Price) ? p.SalePrice.Value : p.Price) <= max);
                }

                totalCount = query.Count();

                switch (sortBy)
                {
                    case "price_asc":
                        query = query.OrderBy(p => (p.SalePrice.HasValue && p.SalePrice.Value > 0 && p.SalePrice.Value < p.Price) ? p.SalePrice.Value : p.Price);
                        break;
                    case "price_desc":
                        query = query.OrderByDescending(p => (p.SalePrice.HasValue && p.SalePrice.Value > 0 && p.SalePrice.Value < p.Price) ? p.SalePrice.Value : p.Price);
                        break;
                    case "name_asc":
                        query = query.OrderBy(p => p.ProductName);
                        break;
                    default:
                        query = query.OrderByDescending(p => p.CreatedAt);
                        break;
                }

                int skip = Math.Max(0, (page - 1) * pageSize);
                return query.Skip(skip).Take(pageSize).ToList();
            }
        }

        public static Product GetProductWithVariants(int productId)
        {
            using (var db = new ShopDbContext())
            {
                return db.Products
                         .Include(p => p.Category)
                         .Include(p => p.Variants)
                         .Include(p => p.Images)
                         .FirstOrDefault(p => p.ProductID == productId && p.IsActive);
            }
        }

        public static List<Product> GetRelatedProducts(int categoryId, int excludeProductId, int count = 4)
        {
            using (var db = new ShopDbContext())
            {
                return db.Products
                         .Include(p => p.Category)
                         .Where(p => p.IsActive && p.CategoryID == categoryId && p.ProductID != excludeProductId)
                         .OrderByDescending(p => p.CreatedAt)
                         .Take(count)
                         .ToList();
            }
        }

        public const string PlaceholderImageDataUri =
            "data:image/svg+xml;charset=UTF-8,%3Csvg%20xmlns%3D%27http%3A%2F%2Fwww.w3.org%2F2000%2Fsvg%27%20viewBox%3D%270%200%20600%20800%27%3E%3Crect%20width%3D%27600%27%20height%3D%27800%27%20fill%3D%27%23f5f5f5%27%2F%3E%3Crect%20x%3D%2724%27%20y%3D%2724%27%20width%3D%27552%27%20height%3D%27752%27%20fill%3D%27none%27%20stroke%3D%27%23e5e5e5%27%20stroke-width%3D%272%27%2F%3E%3Ctext%20x%3D%27300%27%20y%3D%27392%27%20text-anchor%3D%27middle%27%20font-family%3D%27Georgia%2Cserif%27%20font-size%3D%2730%27%20letter-spacing%3D%276%27%20fill%3D%27%23737373%27%3ENOVA.VN%3C%2Ftext%3E%3Ctext%20x%3D%27300%27%20y%3D%27430%27%20text-anchor%3D%27middle%27%20font-family%3D%27sans-serif%27%20font-size%3D%2713%27%20letter-spacing%3D%272%27%20fill%3D%27%23a3a3a3%27%3EH%C3%8CNH%20%E1%BA%A2NH%20%C4%90ANG%20C%E1%BA%ACP%20NH%E1%BA%ACT%3C%2Ftext%3E%3C%2Fsvg%3E";

        public static string ResolveImageUrl(string rawUrl, Func<string, string> resolveVirtualPath)
        {
            if (string.IsNullOrWhiteSpace(rawUrl))
            {
                return PlaceholderImageDataUri;
            }

            string url = rawUrl.Trim();
            if (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                url.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
                url.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
            {
                return url;
            }

            if (url.StartsWith("~/", StringComparison.Ordinal))
            {
                return resolveVirtualPath != null ? resolveVirtualPath(url) : url.Substring(1);
            }

            if (url.StartsWith("/", StringComparison.Ordinal))
            {
                return url;
            }

            string normalized = "~/" + url.TrimStart('/');
            return resolveVirtualPath != null ? resolveVirtualPath(normalized) : "/" + url.TrimStart('/');
        }
    }
}
