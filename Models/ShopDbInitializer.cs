using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using NovaShop.Services;

namespace NovaShop.Models
{
    public class ShopDbInitializer : CreateDatabaseIfNotExists<ShopDbContext>
    {
        private sealed class CatalogProductDef
        {
            public string CategorySlug { get; set; }
            public string ProductName { get; set; }
            public decimal Price { get; set; }
            public decimal? SalePrice { get; set; }
            public string Thumbnail { get; set; }
            public string OriginalThumbnail { get; set; }
            public string OriginalGalleryImage { get; set; }
            public string[] Sizes { get; set; }
            public string[] GalleryUrls { get; set; }
            public string[] Colors { get; set; }
            public string Description { get; set; }
            public bool IsFeatured { get; set; }
            public int DefaultStock { get; set; }
        }

        protected override void Seed(ShopDbContext context)
        {
            // 1. Tạo tài khoản Admin & Khách hàng mẫu (mật khẩu chung: 123456)
            string defaultHash = AuthService.HashPassword("123456");

            var adminUser = new User
            {
                FullName = "Quản Trị Viên NOVA",
                Email = "admin@nova.vn",
                PasswordHash = defaultHash,
                Phone = "0909123456",
                Address = "770F Sư Vạn Hạnh, Quận 10, TP.HCM",
                Role = "Admin",
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            var customerUser = new User
            {
                FullName = "Nguyễn Văn Khách",
                Email = "khach@gmail.com",
                PasswordHash = defaultHash,
                Phone = "0988777666",
                Address = "123 Cầu Giấy, Quận Cầu Giấy, Hà Nội",
                Role = "Customer",
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            context.Users.Add(adminUser);
            context.Users.Add(customerUser);
            context.SaveChanges();

            // 2. Tạo 8 Danh mục chuẩn thanh Menu NOVA.VN
            context.Categories.AddRange(new[]
            {
                new Category { CategoryName = "ÁO THUN", Slug = "ao-thun", DisplayOrder = 1, IsActive = true },
                new Category { CategoryName = "ÁO SƠ MI", Slug = "ao-so-mi", DisplayOrder = 2, IsActive = true },
                new Category { CategoryName = "ÁO KHOÁC", Slug = "ao-khoac", DisplayOrder = 3, IsActive = true },
                new Category { CategoryName = "QUẦN JEANS", Slug = "quan-jeans", DisplayOrder = 4, IsActive = true },
                new Category { CategoryName = "QUẦN DÀI", Slug = "quan-dai", DisplayOrder = 5, IsActive = true },
                new Category { CategoryName = "QUẦN TÂY", Slug = "quan-tay", DisplayOrder = 6, IsActive = true },
                new Category { CategoryName = "QUẦN SHORT", Slug = "quan-short", DisplayOrder = 7, IsActive = true },
                new Category { CategoryName = "PHỤ KIỆN", Slug = "phu-kien", DisplayOrder = 8, IsActive = true }
            });
            context.SaveChanges();

            // 3. Nạp trọn bộ sản phẩm thời trang đã kiểm duyệt ảnh & biến thể
            SyncMasterCatalog(context);

            // 4. Tạo 1 đơn hàng mẫu để trang Admin và trang Lịch sử đơn hàng có sẵn dữ liệu demo
            var firstProd = context.Products.Include(p => p.Variants).OrderBy(p => p.ProductID).FirstOrDefault();
            if (firstProd != null && firstProd.Variants != null && firstProd.Variants.Count >= 2)
            {
                var variants = firstProd.Variants.Take(2).ToList();
                var sampleOrder = new Order
                {
                    UserID = customerUser.UserID,
                    CustomerName = customerUser.FullName,
                    CustomerPhone = customerUser.Phone,
                    ShippingAddress = customerUser.Address,
                    Note = "Giao giờ hành chính giúp mình",
                    OrderStatus = "Completed",
                    OrderDate = DateTime.Now.AddDays(-2),
                    TotalAmount = (firstProd.EffectivePrice * 2) + firstProd.EffectivePrice
                };

                context.Orders.Add(sampleOrder);
                context.SaveChanges();

                context.OrderDetails.Add(new OrderDetail
                {
                    OrderID = sampleOrder.OrderID,
                    VariantID = variants[0].VariantID,
                    Quantity = 2,
                    UnitPrice = firstProd.EffectivePrice
                });

                context.OrderDetails.Add(new OrderDetail
                {
                    OrderID = sampleOrder.OrderID,
                    VariantID = variants[1].VariantID,
                    Quantity = 1,
                    UnitPrice = firstProd.EffectivePrice
                });

                context.SaveChanges();
            }

            base.Seed(context);
        }

        /// <summary>
        /// Tự động đồng bộ kho hàng sản phẩm vào CSDL NovaShopDB đang chạy:
        /// - Tự động sửa Thumbnail, CategoryID, ProductImages cho các mẫu hạt giống cũ bị lệch ảnh (giữ nguyên ảnh Admin tự upload).
        /// - Tự động chèn thêm các sản phẩm trend 2024-2026 mới kèm đủ biến thể Size/Màu và ảnh phụ.
        /// - TUYỆT ĐỐI KHÔNG xóa hay ghi đè tài khoản (Users), đơn hàng (Orders) hay sản phẩm tự tạo của Admin.
        /// </summary>
        public static void EnsureExpandedCatalog()
        {
            using (var db = new ShopDbContext())
            {
                db.Database.Initialize(false);
                if (!db.Categories.Any())
                {
                    return;
                }

                using (var transaction = db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable))
                {
                    SyncMasterCatalog(db);
                    transaction.Commit();
                }
            }
        }

        private static void SyncMasterCatalog(ShopDbContext db)
        {
            var categoryMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var c in db.Categories.ToList())
            {
                string slugKey = (c.Slug ?? string.Empty).Trim().ToLowerInvariant();
                if (!string.IsNullOrEmpty(slugKey) && !categoryMap.ContainsKey(slugKey))
                {
                    categoryMap[slugKey] = c.CategoryID;
                }
            }

            if (categoryMap.Count == 0)
            {
                return;
            }

            var existingByName = new Dictionary<string, Product>(StringComparer.OrdinalIgnoreCase);
            foreach (var prod in db.Products.Include(p => p.Images).ToList())
            {
                string key = (prod.ProductName ?? string.Empty).Trim();
                if (!string.IsNullOrEmpty(key) && !existingByName.ContainsKey(key))
                {
                    existingByName[key] = prod;
                }
            }

            // Hỗ trợ sửa tên gõ lỗi ký tự Cyrillic cũ ("Парka") nếu DB cũ còn lưu
            Product legacyParka;
            if (existingByName.TryGetValue("Áo Khoác Gió Парka Phối Màu Outdoor Trượt Nước", out legacyParka))
            {
                legacyParka.ProductName = "Áo Khoác Gió Parka Phối Màu Outdoor Trượt Nước";
                existingByName.Remove("Áo Khoác Gió Парka Phối Màu Outdoor Trượt Nước");
                existingByName[legacyParka.ProductName] = legacyParka;
            }

            var existingSkus = new HashSet<string>(
                db.ProductVariants.Select(v => v.SKU).ToList(),
                StringComparer.OrdinalIgnoreCase);

            string[] sizes = { "S", "M", "L", "XL" };
            var masterDefs = BuildMasterCatalogDefinitions();
            int offsetMinutes = 0;
            bool hasExistingUpdates = false;

            foreach (var def in masterDefs)
            {
                int catId;
                if (!categoryMap.TryGetValue(def.CategorySlug, out catId))
                {
                    continue;
                }

                Product existing;
                if (existingByName.TryGetValue(def.ProductName, out existing))
                {
                    // Only migrate the original stock photos. Keep admin edits and uploaded galleries.
                    if (def.OriginalThumbnail != null)
                    {
                        if (existing.Thumbnail == def.OriginalThumbnail)
                        {
                            existing.Thumbnail = def.Thumbnail;
                            db.ProductImages.RemoveRange(existing.Images.Where(i => i.ImageUrl == def.OriginalGalleryImage).ToList());
                            hasExistingUpdates = true;
                        }
                        continue;
                    }
                    if (def.Thumbnail.StartsWith("~/Assets/images/editorial/", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    bool isCustomUploadedThumb = !string.IsNullOrWhiteSpace(existing.Thumbnail) &&
                                                 existing.Thumbnail.Trim().StartsWith("~/Assets/images/products/", StringComparison.OrdinalIgnoreCase);

                    if (!isCustomUploadedThumb && !string.Equals(existing.Thumbnail, def.Thumbnail, StringComparison.Ordinal))
                    {
                        existing.Thumbnail = def.Thumbnail;
                        hasExistingUpdates = true;
                    }

                    if (existing.CategoryID != catId)
                    {
                        existing.CategoryID = catId;
                        hasExistingUpdates = true;
                    }

                    if (!isCustomUploadedThumb && def.GalleryUrls != null && def.GalleryUrls.Length > 0)
                    {
                        var currentUrls = existing.Images != null
                            ? existing.Images.OrderBy(i => i.SortOrder).Select(i => i.ImageUrl).ToList()
                            : new List<string>();
                        bool sameGallery = currentUrls.Count == def.GalleryUrls.Length &&
                                           !currentUrls.Where((u, idx) => !string.Equals(u, def.GalleryUrls[idx], StringComparison.Ordinal)).Any();

                        if (!sameGallery)
                        {
                            if (existing.Images != null && existing.Images.Count > 0)
                            {
                                db.ProductImages.RemoveRange(existing.Images.ToList());
                            }
                            int sort = 1;
                            foreach (var gUrl in def.GalleryUrls)
                            {
                                if (string.IsNullOrWhiteSpace(gUrl)) continue;
                                db.ProductImages.Add(new ProductImage
                                {
                                    ProductID = existing.ProductID,
                                    ImageUrl = gUrl,
                                    SortOrder = sort
                                });
                                sort++;
                            }
                            hasExistingUpdates = true;
                        }
                    }

                    continue;
                }

                offsetMinutes++;
                var product = new Product
                {
                    CategoryID = catId,
                    ProductName = def.ProductName,
                    Price = def.Price,
                    SalePrice = def.SalePrice,
                    Thumbnail = def.Thumbnail,
                    Description = def.Description,
                    IsFeatured = def.IsFeatured,
                    IsActive = true,
                    CreatedAt = DateTime.Now.AddMinutes(-offsetMinutes)
                };

                db.Products.Add(product);
                db.SaveChanges();
                existingByName[product.ProductName] = product;

                string[] colors = (def.Colors != null && def.Colors.Length > 0)
                    ? def.Colors
                    : new[] { "Đen", "Trắng Kem", "Be Cát" };
                int stockQty = def.DefaultStock > 0 ? def.DefaultStock : 16;

                int variantSeq = 1;
                foreach (var color in colors)
                {
                    foreach (var size in def.Sizes ?? sizes)
                    {
                        string sku;
                        do
                        {
                            sku = "NV-" + product.ProductID + "-" + variantSeq.ToString("000");
                            variantSeq++;
                        } while (existingSkus.Contains(sku));

                        existingSkus.Add(sku);
                        db.ProductVariants.Add(new ProductVariant
                        {
                            ProductID = product.ProductID,
                            SKU = sku,
                            ColorName = color,
                            SizeName = size,
                            StockQuantity = stockQty
                        });
                    }
                }

                if (def.GalleryUrls != null && def.GalleryUrls.Length > 0)
                {
                    int sortOrder = 1;
                    foreach (var imgUrl in def.GalleryUrls)
                    {
                        if (string.IsNullOrWhiteSpace(imgUrl)) continue;
                        db.ProductImages.Add(new ProductImage
                        {
                            ProductID = product.ProductID,
                            ImageUrl = imgUrl,
                            SortOrder = sortOrder
                        });
                        sortOrder++;
                    }
                }

                db.SaveChanges();
            }

            if (hasExistingUpdates)
            {
                db.SaveChanges();
            }
        }

        private static List<CatalogProductDef> BuildMasterCatalogDefinitions()
        {
            return new List<CatalogProductDef>
            {
                // =========================================================================
                // 1. ÁO THUN (ao-thun) — 16 SẢN PHẨM (TREND 2024-2026)
                // =========================================================================
                new CatalogProductDef
                {
                    CategorySlug = "ao-thun",
                    ProductName = "Áo Thun Cổ Tròn CoolTouch Kháng Nhăn Form F1",
                    Price = 250000, SalePrice = 199000, IsFeatured = true, DefaultStock = 20,
                    Thumbnail = "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/6311641/pexels-photo-6311641.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Trắng Kem", "Đen", "Be Cát" },
                    Description = "Chất vải chạm mát CoolTouch, co giãn 4 chiều kháng nhăn, chuẩn hóa phom F1 gọn gàng cho vóc dáng người Việt."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-thun",
                    ProductName = "Áo Thun Polo Dệt Kim Thu Đông Unisex Form F2",
                    Price = 350000, SalePrice = 279000, IsFeatured = true, DefaultStock = 18,
                    Thumbnail = "https://images.unsplash.com/photo-1586363104862-3a5e2ab60d99?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1506794778202-cad84cf45f1d?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Xám Khói", "Đen", "Trắng Kem" },
                    Description = "Áo Polo dệt kim sợi bông tự nhiên mềm mịn, giữ phom cổ đứng lịch sự, nam nữ mặc đều tôn dáng."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-thun",
                    ProductName = "Áo Thun Oversize Streetwear Essential Cotton 250GSM",
                    Price = 290000, SalePrice = null, IsFeatured = true, DefaultStock = 20,
                    Thumbnail = "https://images.unsplash.com/photo-1583743814966-8936f5b7be1a?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/9558567/pexels-photo-9558567.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Đen", "Trắng Kem", "Xám Khói" },
                    Description = "Định lượng vải dày dặn 250GSM 100% Cotton 2 chiều, thấm hút mồ hôi vượt trội, bo cổ dày không dão."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-thun",
                    ProductName = "Áo Thun Boxy Basic Black Friday Special",
                    Price = 190000, SalePrice = 119000, IsFeatured = true, DefaultStock = 22,
                    Thumbnail = "https://images.pexels.com/photos/8532616/pexels-photo-8532616.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/9558583/pexels-photo-9558583.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Đen", "Trắng Kem", "Be Cát" },
                    Description = "Phom Boxy Basic vuông vắn tôn tỷ lệ chân, chất thun cotton mềm nhẹ dễ phối layer cùng sơ mi hoặc áo khoác."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-thun",
                    ProductName = "Áo Thun Cổ Henley Cúc Ngực Minimalist",
                    Price = 279000, SalePrice = 229000, IsFeatured = false, DefaultStock = 18,
                    Thumbnail = "https://images.unsplash.com/photo-1581655353564-df123a1eb820?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1523381294911-8d3cead13475?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Trắng Kem", "Đen", "Xám Khói" },
                    Description = "Áo thun cổ Henley phối hàng cúc ngực tinh giản, chất liệu Cotton Supima mềm mượt dễ mặc đi làm lẫn dạo phố."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-thun",
                    ProductName = "Áo Thun Tank Top Ribbed Thể Thao Form Ôm",
                    Price = 210000, SalePrice = 169000, IsFeatured = false, DefaultStock = 20,
                    Thumbnail = "https://images.unsplash.com/photo-1598554747436-c9293d6a588f?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1529374255404-311a2a4f1fd9?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Trắng Kem", "Đen", "Be Cát" },
                    Description = "Áo Tank Top vải gân Ribbed co giãn 4 chiều ôm gọn bờ vai, thấm hút mồ hôi nhanh, lý tưởng tập gym hoặc layering."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-thun",
                    ProductName = "Áo Thun Dệt Kim Sọc Nổi Knit Tee",
                    Price = 360000, SalePrice = 295000, IsFeatured = true, DefaultStock = 15,
                    Thumbnail = "https://images.unsplash.com/photo-1506794778202-cad84cf45f1d?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1556905055-8f358a7a47b2?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Xám Khói", "Đen", "Be Cát" },
                    Description = "Bề mặt dệt kim sọc nổi tinh xảo tạo chiều sâu sang trọng, sợi len cotton mát tay không gây ngứa khi mặc."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-thun",
                    ProductName = "Áo Thun Graphic Tee Typography Streetwear",
                    Price = 295000, SalePrice = 245000, IsFeatured = true, DefaultStock = 22,
                    Thumbnail = "~/Assets/images/editorial/graphic.jpg",
                    OriginalThumbnail = "https://images.unsplash.com/photo-1503341504253-dff4815485f1?auto=format&fit=crop&w=900&q=85",
                    OriginalGalleryImage = "https://images.unsplash.com/photo-1576566588028-4147f3842f27?auto=format&fit=crop&w=900&q=85",
                    Colors = new[] { "Đen", "Trắng Kem", "Be Cát" },
                    Description = "Graphic Tee in lụa sắc nét chống bong tróc, form rộng trẻ trung mang đậm tinh thần Streetwear thành thị."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-thun",
                    ProductName = "Áo Thun Thể Thao Running Dry-Fit Thoáng Khí",
                    Price = 240000, SalePrice = 189000, IsFeatured = false, DefaultStock = 24,
                    Thumbnail = "https://images.unsplash.com/photo-1571945153237-4929e783af4a?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1527719327859-c6ce80353573?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Trắng Kem", "Đen", "Xanh Navy" },
                    Description = "Công nghệ dệt Dry-Fit siêu nhẹ thoáng khí cho chạy bộ và tập gym, khử mùi nhanh và giữ bề mặt khô ráo."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-thun",
                    ProductName = "Áo Thun Phối Rã Mảng Line Art Hiện Đại",
                    Price = 310000, SalePrice = null, IsFeatured = false, DefaultStock = 16,
                    Thumbnail = "https://images.unsplash.com/photo-1519722417352-7d6959729417?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1527719327859-c6ce80353573?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Đen", "Trắng Kem", "Xám Khói" },
                    Description = "Thiết kế rã mảng cá tính kết hợp họa tiết Line Art tinh tế, vải Cotton Compact 240GSM đứng phom chuẩn editorial."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-thun",
                    ProductName = "Áo Thun Boxy Fit Heavyweight 280GSM Hàn Quốc",
                    Price = 340000, SalePrice = 279000, IsFeatured = true, DefaultStock = 22,
                    Thumbnail = "~/Assets/images/editorial/boxy.jpg",
                    OriginalThumbnail = "https://images.pexels.com/photos/5384423/pexels-photo-5384423.jpeg?auto=compress&cs=tinysrgb&w=900",
                    OriginalGalleryImage = "https://images.pexels.com/photos/5384425/pexels-photo-5384425.jpeg?auto=compress&cs=tinysrgb&w=900",
                    Colors = new[] { "Trắng Kem", "Đen", "Xám Tiêu" },
                    Description = "Mẫu hit 2025-2026: định lượng cực dày 280GSM đứng form vuông vức kiểu Seoul, cổ bo dày 2.8cm không bai dão."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-thun",
                    ProductName = "Áo Polo Zip Cổ Khóa Kéo Old Money Dệt Kim",
                    Price = 395000, SalePrice = 329000, IsFeatured = true, DefaultStock = 16,
                    Thumbnail = "https://images.pexels.com/photos/4066293/pexels-photo-4066293.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/3760610/pexels-photo-3760610.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Đen", "Trắng Kem", "Nâu Espresso" },
                    Description = "Half-Zip Polo phong cách Old Money tinh tế, khóa kéo kim loại ẩn thanh lịch phối cực đẹp cùng quần tây xếp ly."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-thun",
                    ProductName = "Áo Thun Raglan Phối Tay Streetwear Unisex",
                    Price = 285000, SalePrice = 235000, IsFeatured = false, DefaultStock = 18,
                    Thumbnail = "~/Assets/images/editorial/raglan.jpg",
                    OriginalThumbnail = "https://images.pexels.com/photos/1816654/pexels-photo-1816654.jpeg?auto=compress&cs=tinysrgb&w=900",
                    OriginalGalleryImage = "https://images.pexels.com/photos/1192609/pexels-photo-1192609.jpeg?auto=compress&cs=tinysrgb&w=900",
                    Colors = new[] { "Trắng Đen", "Xám Navy", "Kem Nâu" },
                    Description = "Thiết kế tay Raglan 2 tông màu retro thể thao trẻ trung, chất thun cotton co giãn thoáng nhẹ cho outfit dạo phố."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-thun",
                    ProductName = "Áo Thun Washed Acid Vintage Loang Màu 260GSM",
                    Price = 330000, SalePrice = 269000, IsFeatured = true, DefaultStock = 18,
                    Thumbnail = "https://images.pexels.com/photos/9558235/pexels-photo-9558235.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/9558699/pexels-photo-9558699.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Hồng Đất Wash", "Xám Khói Wash", "Nâu Đất" },
                    Description = "Xử lý giặt Acid Wash tạo hiệu ứng màu vintage tự nhiên cực hot, form rộng vai trễ chuẩn xu hướng streetwear."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-thun",
                    ProductName = "Áo Thun Waffle Dệt Tổ Ong Nổi Minimal",
                    Price = 315000, SalePrice = null, IsFeatured = false, DefaultStock = 16,
                    Thumbnail = "https://images.pexels.com/photos/6311585/pexels-photo-6311585.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/6311579/pexels-photo-6311579.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Xám Tiêu", "Nâu Đất", "Trắng Kem" },
                    Description = "Chất vải dệt Waffle tổ ong thoáng khí mềm mại, giữ ấm nhẹ khi trời mát và cực kỳ sang khi mặc đơn hay layering."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-thun",
                    ProductName = "Áo Thun Blockcore Jersey Thể Thao Retro",
                    Price = 320000, SalePrice = 259000, IsFeatured = false, DefaultStock = 20,
                    Thumbnail = "~/Assets/images/editorial/jersey.jpg",
                    OriginalThumbnail = "https://images.pexels.com/photos/5384429/pexels-photo-5384429.jpeg?auto=compress&cs=tinysrgb&w=900",
                    OriginalGalleryImage = "https://images.pexels.com/photos/428340/pexels-photo-428340.jpeg?auto=compress&cs=tinysrgb&w=900",
                    Colors = new[] { "Trắng Kem", "Đen", "Xanh Navy" },
                    Description = "Lấy cảm hứng từ làn sóng Blockcore 2024-2026: chất vải thể thao nhẹ mát, phom rộng năng động phối jorts hoặc baggy jeans."
                },

                // =========================================================================
                // 2. ÁO SƠ MI (ao-so-mi) — 12 SẢN PHẨM
                // =========================================================================
                new CatalogProductDef
                {
                    CategorySlug = "ao-so-mi",
                    ProductName = "Áo Sơ Mi Dài Tay Oxford Minimalist Không Nhăn",
                    Price = 390000, SalePrice = 312000, IsFeatured = true, DefaultStock = 18,
                    Thumbnail = "https://images.unsplash.com/photo-1603252109303-2751441dd157?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1598033129183-c4f50c736f10?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Trắng Kem", "Xanh Nhạt", "Đen" },
                    Description = "Sơ mi Oxford cao cấp xử lý chống nhăn tự nhiên, form Regular vừa vặn lịch lãm cho công sở lẫn dạo phố."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-so-mi",
                    ProductName = "Áo Sơ Mi Tay Ngắn Cuban Collar Linen Thoáng Mát",
                    Price = 340000, SalePrice = null, IsFeatured = true, DefaultStock = 18,
                    Thumbnail = "https://images.pexels.com/photos/2897531/pexels-photo-2897531.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1602810318383-e386cc2a3ccf?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Đen Họa Tiết", "Trắng Kem", "Be Cát" },
                    Description = "Chất liệu Linen pha Bamboo thoáng khí, cổ Cuban mở phóng khoáng cực kỳ hợp mùa hè và các chuyến du lịch biển."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-so-mi",
                    ProductName = "Áo Sơ Mi Flannel Kẻ Caro Layering Unisex",
                    Price = 420000, SalePrice = 349000, IsFeatured = true, DefaultStock = 16,
                    Thumbnail = "~/Assets/images/editorial/flannel.jpg",
                    OriginalThumbnail = "https://images.unsplash.com/photo-1607345366928-199ea26cfe3e?auto=format&fit=crop&w=900&q=85",
                    OriginalGalleryImage = "https://images.pexels.com/photos/769733/pexels-photo-769733.jpeg?auto=compress&cs=tinysrgb&w=900",
                    Colors = new[] { "Caro Kem Đen", "Caro Đỏ Đô", "Caro Xanh" },
                    Description = "Vải dạ Flannel mềm ấm, họa tiết caro cổ điển chuẩn streetwear, mặc khoác ngoài áo thun trắng cực cuốn hút."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-so-mi",
                    ProductName = "Áo Sơ Mi Dài Tay Bamboo Kháng Khuẩn Khử Mùi",
                    Price = 440000, SalePrice = 369000, IsFeatured = true, DefaultStock = 18,
                    Thumbnail = "https://images.unsplash.com/photo-1620012253295-c15cc3e65df4?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1603252109303-2751441dd157?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Xanh Nhạt", "Trắng Kem", "Đen" },
                    Description = "Dệt từ sợi tre Bamboo tự nhiên kháng khuẩn, khử mùi và điều hòa nhiệt độ suốt ngày dài nơi công sở."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-so-mi",
                    ProductName = "Áo Sơ Mi Dệt Sọc Vertical Relaxed Fit",
                    Price = 380000, SalePrice = null, IsFeatured = false, DefaultStock = 16,
                    Thumbnail = "https://images.unsplash.com/photo-1588359348347-9bc6cbbb689e?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/769749/pexels-photo-769749.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Xanh Sọc", "Trắng Kem", "Be Cát" },
                    Description = "Họa tiết dệt sọc dọc thanh thoát giúp tôn chiều cao, phom Relaxed thoải mái phối cùng quần tây hoặc quần jeans."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-so-mi",
                    ProductName = "Áo Sơ Mi Tay Ngắn Tek Black Phom Rộng",
                    Price = 395000, SalePrice = 329000, IsFeatured = true, DefaultStock = 16,
                    Thumbnail = "https://images.unsplash.com/photo-1617127365659-c47fa864d8bc?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1507680434567-5739c80be1ac?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Đen", "Xám Khói", "Xanh Navy" },
                    Description = "Sắc đen Tek Black bền màu qua hơn 50 lần giặt, chất liệu ít nhăn đứng dáng lịch lãm tối giản."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-so-mi",
                    ProductName = "Áo Sơ Mi Tay Dài Seersucker Vân Nhăn Tự Nhiên",
                    Price = 410000, SalePrice = 349000, IsFeatured = false, DefaultStock = 14,
                    Thumbnail = "https://images.unsplash.com/photo-1598033129183-c4f50c736f10?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1603252109303-2751441dd157?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Trắng Kem", "Be Cát", "Xanh Navy" },
                    Description = "Bề mặt vải Seersucker vân nhăn tự nhiên siêu thoáng khí, không cần là ủi cầu kỳ mà vẫn luôn chỉn chu."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-so-mi",
                    ProductName = "Áo Sơ Mi Overshirt Khoác Ngoài Heavy Cotton",
                    Price = 490000, SalePrice = 399000, IsFeatured = true, DefaultStock = 16,
                    Thumbnail = "https://images.unsplash.com/photo-1507680434567-5739c80be1ac?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1617127365659-c47fa864d8bc?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Đen", "Xanh Rêu", "Be Cát" },
                    Description = "Xu hướng Shacket/Overshirt 2024-2026: chất vải kaki cotton dày vừa vặn, vừa mặc đơn vừa làm áo khoác ngoài sang trọng."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-so-mi",
                    ProductName = "Áo Sơ Mi Cổ Tàu Mandarin Collar Linen Tối Giản",
                    Price = 385000, SalePrice = 319000, IsFeatured = false, DefaultStock = 18,
                    Thumbnail = "https://images.pexels.com/photos/5273717/pexels-photo-5273717.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1602810318383-e386cc2a3ccf?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Xanh Rêu Nhạt", "Trắng Kem", "Be Cát" },
                    Description = "Cổ tàu Mandarin tối giản thanh lịch chuẩn Quiet Luxury, vải Linen pha thoáng mát mặc cực kỳ nhẹ nhàng."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-so-mi",
                    ProductName = "Áo Sơ Mi Denim Chambray Wash Nhẹ",
                    Price = 430000, SalePrice = null, IsFeatured = false, DefaultStock = 15,
                    Thumbnail = "https://images.unsplash.com/photo-1596755094514-f87e34085b2c?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1589310243389-96a5483213a8?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Xanh Denim", "Xanh Nhạt", "Xám Wash" },
                    Description = "Vải Chambray mềm nhẹ hơn denim truyền thống nhưng giữ nguyên vẻ nam tính bụi bặm, cực dễ phối quần kaki."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-so-mi",
                    ProductName = "Áo Sơ Mi Kẻ Sọc Oxford Oversize Hàn Quốc",
                    Price = 415000, SalePrice = 339000, IsFeatured = true, DefaultStock = 18,
                    Thumbnail = "https://images.pexels.com/photos/5886041/pexels-photo-5886041.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/769749/pexels-photo-769749.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Sọc Kem Cam", "Sọc Xanh Trắng", "Sọc Xám" },
                    Description = "Phom Oversize chuẩn thời trang Seoul 2025, kẻ sọc tinh tế trẻ trung phù hợp cả nam và nữ."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-so-mi",
                    ProductName = "Áo Sơ Mi Tay Lỡ Drop-Shoulder Minimalist",
                    Price = 375000, SalePrice = 299000, IsFeatured = false, DefaultStock = 16,
                    Thumbnail = "https://images.pexels.com/photos/2896840/pexels-photo-2896840.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/1254502/pexels-photo-1254502.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Tím Khói", "Trắng Kem", "Đen" },
                    Description = "Thiết kế cầu vai rũ Drop-Shoulder hiện đại, bề mặt vải lụa cotton rũ mượt sang trọng cho outfit đi chơi & cafe."
                },

                // =========================================================================
                // 3. ÁO KHOÁC (ao-khoac) — 14 SẢN PHẨM
                // =========================================================================
                new CatalogProductDef
                {
                    CategorySlug = "ao-khoac",
                    ProductName = "Áo Khoác Gió Parka Phối Màu Outdoor Trượt Nước",
                    Price = 550000, SalePrice = 440000, IsFeatured = true, DefaultStock = 16,
                    Thumbnail = "https://images.pexels.com/photos/747470/pexels-photo-747470.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1523398002811-999ca8dec234?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Đỏ Đen", "Đen", "Xanh Rêu" },
                    Description = "Thiết kế Outdoor 2 lớp trượt nước, chống tia UV UPF50+, mũ trùm đầu rộng rãi kèm khóa kéo chống gió."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-khoac",
                    ProductName = "Áo Khoác Hoodie Nỉ Bông Heavyweight Form Rộng",
                    Price = 490000, SalePrice = 392000, IsFeatured = true, DefaultStock = 18,
                    Thumbnail = "https://images.pexels.com/photos/6311600/pexels-photo-6311600.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/6311392/pexels-photo-6311392.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Be Cát", "Xám Tiêu", "Đen" },
                    Description = "Nỉ bông định lượng 380GSM giữ ấm tối ưu, mũ 2 lớp đứng form chuẩn phong cách tối giản Hàn Quốc."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-khoac",
                    ProductName = "Áo Khoác Bomber Da Lộn Suede Lịch Lãm",
                    Price = 650000, SalePrice = null, IsFeatured = false, DefaultStock = 14,
                    Thumbnail = "https://images.unsplash.com/photo-1591047139829-d91aecb6caea?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1512353087810-25dfcd100962?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Nâu Caramel", "Đen", "Xám Khói" },
                    Description = "Chất liệu da lộn nhân tạo cao cấp kèm lớp lót dù mềm mượt, bo tay và gấu áo dệt kim bền bỉ."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-khoac",
                    ProductName = "Áo Khoác Jean Denim Trucker Wash Cổ Điển",
                    Price = 590000, SalePrice = 489000, IsFeatured = true, DefaultStock = 16,
                    Thumbnail = "https://images.unsplash.com/photo-1551537482-f2075a1d41f2?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/1040945/pexels-photo-1040945.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Xanh Wash", "Đen", "Xám Khói" },
                    Description = "Denim 13Oz xử lý wash cổ điển sắc sảo, form Trucker nam tính dễ khoác ngoài áo thun trắng hoặc hoodie."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-khoac",
                    ProductName = "Áo Khoác Kaki & Canvas Workwear Cổ Bẻ",
                    Price = 560000, SalePrice = 459000, IsFeatured = true, DefaultStock = 14,
                    Thumbnail = "https://images.unsplash.com/photo-1544022613-e87ca75a784a?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/1036627/pexels-photo-1036627.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Xanh Rêu", "Be Cát", "Đen" },
                    Description = "Chất liệu Kaki Canvas dày dặn chuẩn phong cách Workwear Nhật Bản, túi hộp tiện dụng và đường may 2 kim bền bỉ."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-khoac",
                    ProductName = "Áo Khoác Gile Phao Siêu Nhẹ Layering Thu Đông",
                    Price = 460000, SalePrice = null, IsFeatured = false, DefaultStock = 15,
                    Thumbnail = "https://images.pexels.com/photos/2896853/pexels-photo-2896853.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1504593811423-6dd665756598?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Vàng Mù Tạt", "Xanh Navy", "Đen" },
                    Description = "Thiết kế Gile gọn nhẹ tôn dáng, giữ ấm phần thân hiệu quả khi phối layer cùng áo sơ mi dài tay hoặc áo thun."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-khoac",
                    ProductName = "Áo Khoác Dù Gió Tek Black Chống Tia UV",
                    Price = 520000, SalePrice = 419000, IsFeatured = false, DefaultStock = 18,
                    Thumbnail = "https://images.unsplash.com/photo-1548126032-079a0fb0099d?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/1689731/pexels-photo-1689731.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Đen", "Xám Khói", "Xanh Navy" },
                    Description = "Vải dù Tek Black siêu nhẹ cản gió, trượt nước nhẹ và chống nắng UPF50+, bảo vệ thời tiết tối ưu mọi mùa."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-khoac",
                    ProductName = "Áo Khoác Da Biker Minimalist Lót Lụa",
                    Price = 790000, SalePrice = 649000, IsFeatured = true, DefaultStock = 12,
                    Thumbnail = "https://images.unsplash.com/photo-1520975954732-35dd22299614?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/1124468/pexels-photo-1124468.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Đen", "Nâu Đậm", "Xám Khói" },
                    Description = "Chất liệu da Microfiber cao cấp mềm mịn chống nổ da, khóa kéo kim loại YKK đen nhám chuẩn Biker sang trọng."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-khoac",
                    ProductName = "Áo Khoác Hoodie Zip 2 Chiều Double-Zip Heavyweight",
                    Price = 540000, SalePrice = 439000, IsFeatured = true, DefaultStock = 20,
                    Thumbnail = "https://images.pexels.com/photos/6311384/pexels-photo-6311384.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/6311449/pexels-photo-6311449.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Đen", "Trắng Kem", "Xám Tiêu" },
                    Description = "Siêu hit streetwear 2025-2026: khóa kéo kim loại 2 chiều dễ tạo kiểu mở gấu, nỉ chân cua 400GSM dày đứng phom."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-khoac",
                    ProductName = "Áo Khoác Harrington Cổ Bẻ Retro Minimal",
                    Price = 610000, SalePrice = 499000, IsFeatured = false, DefaultStock = 14,
                    Thumbnail = "https://images.pexels.com/photos/1036627/pexels-photo-1036627.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1512353087810-25dfcd100962?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Xanh Ô Liu", "Đỏ Đô", "Đen" },
                    Description = "Dáng áo Harrington cổ bẻ cổ điển phong cách Anh Quốc, bo gấu gọn gàng tôn dáng cực đỉnh khi phối áo thun trắng."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-khoac",
                    ProductName = "Áo Khoác Varsity Bóng Chày Phối Tay Da",
                    Price = 690000, SalePrice = 559000, IsFeatured = true, DefaultStock = 14,
                    Thumbnail = "~/Assets/images/editorial/varsity.jpg",
                    OriginalThumbnail = "https://images.pexels.com/photos/3622617/pexels-photo-3622617.jpeg?auto=compress&cs=tinysrgb&w=900",
                    OriginalGalleryImage = "https://images.pexels.com/photos/1192601/pexels-photo-1192601.jpeg?auto=compress&cs=tinysrgb&w=900",
                    Colors = new[] { "Đen Kem", "Xanh Navy Kem", "Đen" },
                    Description = "Varsity Jacket form rộng trẻ trung phối mảng đen–kem sang trọng, cúc bấm kim loại chắc chắn và lớp lót chần bông ấm áp."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-khoac",
                    ProductName = "Áo Khoác Gorpcore Chống Nước 3 Lớp Outdoor",
                    Price = 740000, SalePrice = 599000, IsFeatured = true, DefaultStock = 16,
                    Thumbnail = "~/Assets/images/editorial/shell.jpg",
                    OriginalThumbnail = "https://images.unsplash.com/photo-1523398002811-999ca8dec234?auto=format&fit=crop&w=900&q=85",
                    OriginalGalleryImage = "https://images.pexels.com/photos/6764040/pexels-photo-6764040.jpeg?auto=compress&cs=tinysrgb&w=900",
                    Colors = new[] { "Đen Vàng", "Xanh Denim", "Đen" },
                    Description = "Phong cách Gorpcore thịnh hành: vải 3 lớp trượt nước hoàn toàn, đường ép seam chống thấm và dây rút điều chỉnh gấu."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-khoac",
                    ProductName = "Áo Khoác Cardigan Dệt Kim Quiet Luxury",
                    Price = 580000, SalePrice = null, IsFeatured = false, DefaultStock = 15,
                    Thumbnail = "https://images.pexels.com/photos/842811/pexels-photo-842811.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1539533113208-f6df8cc8b543?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Nâu Camel", "Đen", "Be Cát" },
                    Description = "Chất liệu dệt mềm mịn tinh giản chuẩn thẩm mỹ Quiet Luxury, dễ khoác ngoài áo cổ lọ hoặc sơ mi tối giản."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-khoac",
                    ProductName = "Áo Khoác Blazer Casual Phom Rộng Hàn Quốc",
                    Price = 750000, SalePrice = 619000, IsFeatured = true, DefaultStock = 14,
                    Thumbnail = "https://images.pexels.com/photos/4937226/pexels-photo-4937226.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/7691089/pexels-photo-7691089.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Xám Than", "Xanh Bơ Nhạt", "Đen" },
                    Description = "Blazer độn vai vừa phải phom rộng Seoul hiện đại, vải ít nhăn đứng dáng cho outfit smart-casual cực cuốn hút."
                },

                // =========================================================================
                // 4. QUẦN JEANS (quan-jeans) — 11 SẢN PHẨM
                // =========================================================================
                new CatalogProductDef
                {
                    CategorySlug = "quan-jeans",
                    ProductName = "Quần Jeans Nam Slimfit Denim Co Giãn F3",
                    Price = 480000, SalePrice = 384000, IsFeatured = true, DefaultStock = 18,
                    Thumbnail = "https://images.unsplash.com/photo-1542272604-787c3835535d?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1555689502-c4b22d76c56f?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Xanh Indigo", "Đen", "Xám Khói" },
                    Description = "Vải Denim 12Oz pha 2% Spandex co giãn thoải mái khi vận động, wash màu xanh Indigo hiện đại."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-jeans",
                    ProductName = "Quần Jeans Ống Suông Straight Vintage Unisex",
                    Price = 520000, SalePrice = null, IsFeatured = true, DefaultStock = 18,
                    Thumbnail = "https://images.unsplash.com/photo-1555689502-c4b22d76c56f?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1604176354204-9268737828e4?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Xanh Wash Cổ Điển", "Xanh Indigo", "Đen" },
                    Description = "Phom ống suông Straight che khuyết điểm chân hoàn hảo, wash nhẹ tự nhiên phù hợp cả nam và nữ."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-jeans",
                    ProductName = "Quần Jeans Nguyên Bản Raw Indigo Classic",
                    Price = 540000, SalePrice = null, IsFeatured = false, DefaultStock = 16,
                    Thumbnail = "https://images.unsplash.com/photo-1604176354204-9268737828e4?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1560243563-062bfc001d68?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Xanh Indigo", "Đen", "Xanh Wash" },
                    Description = "Quần Jeans nguyên bản vải Denim 13.5Oz bền chắc, giữ phom ống đứng cổ điển cho tín đồ denim đích thực."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-jeans",
                    ProductName = "Quần Jeans Ống Rộng Baggy Dệt Sọc Hickory",
                    Price = 560000, SalePrice = 459000, IsFeatured = true, DefaultStock = 18,
                    Thumbnail = "https://images.unsplash.com/photo-1516826957135-700dedea698c?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1582552938357-32b906df40cb?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Xanh Nhạt", "Xanh Indigo", "Đen" },
                    Description = "Phom ống rộng Baggy hack dáng che khuyết điểm chân, bề mặt denim dệt sọc tạo điểm nhấn streetwear sành điệu."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-jeans",
                    ProductName = "Quần Jeans Tek Black Co Giãn Lạnh CoolDenim",
                    Price = 520000, SalePrice = 429000, IsFeatured = true, DefaultStock = 20,
                    Thumbnail = "https://images.unsplash.com/photo-1624378439575-d8705ad7ae80?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1520975661595-6453be3f7070?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Đen", "Xám Khói", "Xanh Indigo" },
                    Description = "Công nghệ nhuộm Tek Black sâu màu hạn chế bạc khi giặt, sợi CoolDenim pha Spandex co giãn mát nhẹ cả ngày."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-jeans",
                    ProductName = "Quần Jeans Ống Cong Barrel Fit Hiện Đại",
                    Price = 580000, SalePrice = null, IsFeatured = false, DefaultStock = 14,
                    Thumbnail = "https://images.unsplash.com/photo-1582552938357-32b906df40cb?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/6764007/pexels-photo-6764007.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Xanh Wash", "Đen", "Xám Khói" },
                    Description = "Dáng ống cong Barrel Fit thời thượng thu nhẹ ở cổ chân, phối cùng sneaker tối giản tạo tỷ lệ cơ thể cực đẹp."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-jeans",
                    ProductName = "Quần Jeans Baggy Wash Xám Khói Washed Grey",
                    Price = 595000, SalePrice = 489000, IsFeatured = true, DefaultStock = 18,
                    Thumbnail = "https://images.pexels.com/photos/6764007/pexels-photo-6764007.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/6764033/pexels-photo-6764033.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Xám Khói Wash", "Xanh Bạc", "Đen" },
                    Description = "Tông xám khói Washed Grey dẫn đầu xu hướng 2025-2026, phom Baggy rộng phủ giày chất lừ khi phối áo Boxy."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-jeans",
                    ProductName = "Quần Jeans Wide-Leg Carpenter Túi Hộp Workwear",
                    Price = 610000, SalePrice = 499000, IsFeatured = false, DefaultStock = 16,
                    Thumbnail = "https://images.pexels.com/photos/5325599/pexels-photo-5325599.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1560243563-062bfc001d68?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Xanh Retro", "Đen Wash", "Be Cát" },
                    Description = "Chi tiết túi Carpenter và dây búa Workwear cá tính, ống rộng thẳng đứng phom cực kỳ cá tính."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-jeans",
                    ProductName = "Quần Jeans Selvedge Raw Denim Cạp Cao",
                    Price = 650000, SalePrice = null, IsFeatured = false, DefaultStock = 14,
                    Thumbnail = "https://images.pexels.com/photos/1598507/pexels-photo-1598507.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1604176354204-9268737828e4?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Indigo Đậm", "Đen", "Xanh Cổ Điển" },
                    Description = "Biên vải Selvedge dệt khung cổ điển cao cấp, cạp cao tôn chân dài và lên màu fade độc bản theo thời gian."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-jeans",
                    ProductName = "Quần Jeans Ecru Trắng Kem Tối Giản",
                    Price = 535000, SalePrice = 439000, IsFeatured = true, DefaultStock = 16,
                    Thumbnail = "https://images.unsplash.com/photo-1552374196-1ab2a1c593e8?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1598554747436-c9293d6a588f?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Trắng Kem Ecru", "Be Cát", "Xám Nhạt" },
                    Description = "Màu trắng kem Ecru thanh lịch chuẩn Old Money, vải denim dày dặn không xuyên thấu, dễ phối cùng áo sơ mi hoặc polo."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-jeans",
                    ProductName = "Quần Jeans Ống Loe Nhẹ Bootcut Retro",
                    Price = 570000, SalePrice = 469000, IsFeatured = false, DefaultStock = 15,
                    Thumbnail = "https://images.pexels.com/photos/5325586/pexels-photo-5325586.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1598554747436-c9293d6a588f?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Xanh Mid-Wash", "Đen", "Xanh Nhạt" },
                    Description = "Dáng Bootcut loe nhẹ từ gối xuống tạo hiệu ứng kéo dài đôi chân cực tinh tế khi mang cùng boots hoặc sneaker."
                },

                // =========================================================================
                // 5. QUẦN DÀI (quan-dai) — 11 SẢN PHẨM
                // =========================================================================
                new CatalogProductDef
                {
                    CategorySlug = "quan-dai",
                    ProductName = "Quần Dài Cargo Túi Hộp Dù Gió Outdoor",
                    Price = 420000, SalePrice = 336000, IsFeatured = true, DefaultStock = 18,
                    Thumbnail = "https://images.unsplash.com/photo-1552902865-b72c031ac5ea?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1488161628813-04466f872be2?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Xanh Rêu", "Đen", "Be Cát" },
                    Description = "Quần Cargo 6 túi hộp tiện lợi, chất vải Kaki pha Nylon nhanh khô trượt nước nhẹ, phù hợp dã ngoại và streetwear."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-dai",
                    ProductName = "Quần Jogger Thun Thể Thao Co Giãn 4 Chiều",
                    Price = 350000, SalePrice = 280000, IsFeatured = false, DefaultStock = 20,
                    Thumbnail = "https://images.pexels.com/photos/6311392/pexels-photo-6311392.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/6311600/pexels-photo-6311600.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Xám Tiêu", "Đen", "Be Cát" },
                    Description = "Quần Jogger lưng thun dây rút bo gấu năng động, túi có khóa kéo an toàn khi chạy bộ hoặc mặc hằng ngày."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-dai",
                    ProductName = "Quần Dài Lưng Gài Kaki Chino Smart Fit",
                    Price = 450000, SalePrice = 369000, IsFeatured = true, DefaultStock = 18,
                    Thumbnail = "https://images.unsplash.com/photo-1473966968600-fa801b869a1a?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1584865288642-42078afe6942?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Be Cát", "Đen", "Xanh Navy" },
                    Description = "Quần dài lưng gài Kaki Chino dệt twill mềm mịn, phom gọn thanh lịch phù hợp cả công sở lẫn hẹn hò."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-dai",
                    ProductName = "Quần Dài Vải Linen Thoáng Mát Resort",
                    Price = 460000, SalePrice = 379000, IsFeatured = true, DefaultStock = 16,
                    Thumbnail = "https://images.unsplash.com/photo-1517445312882-bc9910d016b7?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1552374196-1ab2a1c593e8?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Be Kem", "Trắng Kem", "Đen" },
                    Description = "Chất vải Linen tự nhiên thoáng khí vượt trội, vòng eo dễ chịu nhẹ tênh cho những chuyến nghỉ dưỡng và ngày hè."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-dai",
                    ProductName = "Quần Dài Ống Suông Pleated Xếp Ly Hiện Đại",
                    Price = 480000, SalePrice = null, IsFeatured = false, DefaultStock = 16,
                    Thumbnail = "https://images.unsplash.com/photo-1584865288642-42078afe6942?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/4937224/pexels-photo-4937224.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Đen", "Xám Khói", "Be Cát" },
                    Description = "Quần ống suông xếp ly đôi chuẩn phong cách tối giản Hàn Quốc, chất liệu đứng phom chống nhăn suốt cả ngày."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-dai",
                    ProductName = "Quần Dài Lưng Thun Dù Gió Co Giãn Đa Năng",
                    Price = 390000, SalePrice = 319000, IsFeatured = false, DefaultStock = 20,
                    Thumbnail = "https://images.unsplash.com/photo-1488161628813-04466f872be2?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1552902865-b72c031ac5ea?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Nâu Đất", "Đen", "Xám Khói" },
                    Description = "Thiết kế lưng thun dây rút ẩn tiện lợi, vải dù co giãn trượt nước nhẹ cho cảm giác di chuyển cực kỳ thoải mái."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-dai",
                    ProductName = "Quần Dài Parachute Dù Ống Rộng Rút Gấu",
                    Price = 470000, SalePrice = 385000, IsFeatured = true, DefaultStock = 18,
                    Thumbnail = "https://images.pexels.com/photos/9594673/pexels-photo-9594673.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1552902865-b72c031ac5ea?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Be Cát", "Đen", "Xanh Rêu" },
                    Description = "Siêu phẩm Parachute Pants 2024-2026: ống rộng phóng khoáng có dây rút gấu biến tấu 2 dáng suông/bo cực chất."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-dai",
                    ProductName = "Quần Dài Kaki Xếp Ly Đôi Double-Pleated Chino",
                    Price = 490000, SalePrice = 399000, IsFeatured = true, DefaultStock = 16,
                    Thumbnail = "https://images.pexels.com/photos/2896850/pexels-photo-2896850.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1473966968600-fa801b869a1a?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Xám Sọc", "Be Cát", "Đen" },
                    Description = "Hai đường xếp ly sắc nét phía trước tạo độ phồng tinh tế ở đùi, chuẩn phong thái Ivy League & Old Money."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-dai",
                    ProductName = "Quần Dài Track Pants Kẻ Sọc Thể Thao Athleisure",
                    Price = 410000, SalePrice = 329000, IsFeatured = true, DefaultStock = 18,
                    Thumbnail = "https://images.pexels.com/photos/1972115/pexels-photo-1972115.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1515886657613-9f3515b0c78f?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Trắng Sọc Đen", "Đen Sọc Trắng", "Xanh Navy" },
                    Description = "Quần Track Pants phối sọc dọc hông chuẩn xu hướng Athleisure năng động, vải dệt mềm mượt thoáng khí."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-dai",
                    ProductName = "Quần Dài Nhung Tăm Corduroy Ống Suông Thu Đông",
                    Price = 520000, SalePrice = null, IsFeatured = false, DefaultStock = 15,
                    Thumbnail = "https://images.pexels.com/photos/2896845/pexels-photo-2896845.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1488161628813-04466f872be2?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Nâu Cafe", "Xanh Rêu", "Đen" },
                    Description = "Chất nhung tăm Corduroy 11 gân mềm ấm mang nét cổ điển hiện đại, phối cùng hoodie hoặc sơ mi flannel cực hợp."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-dai",
                    ProductName = "Quần Dài Nỉ Bông Baggy Sweatpants Heavyweight",
                    Price = 430000, SalePrice = 349000, IsFeatured = false, DefaultStock = 20,
                    Thumbnail = "https://images.pexels.com/photos/6311600/pexels-photo-6311600.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/6311387/pexels-photo-6311387.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Be Cát", "Xám Tiêu", "Đen" },
                    Description = "Quần nỉ ống rộng Heavyweight 380GSM mềm mại như mây, lưng thun bản to êm ái chuẩn mặc đẹp từ nhà ra phố."
                },

                // =========================================================================
                // 6. QUẦN TÂY (quan-tay) — 10 SẢN PHẨM (ĐÃ SỬA 100% ẢNH QUẦN TÂY CHUẨN)
                // =========================================================================
                new CatalogProductDef
                {
                    CategorySlug = "quan-tay",
                    ProductName = "Quần Tây Smart-Casual Lưng Thun Ẩn Chống Nhăn",
                    Price = 450000, SalePrice = 360000, IsFeatured = true, DefaultStock = 18,
                    Thumbnail = "https://images.pexels.com/photos/1043474/pexels-photo-1043474.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1584865288642-42078afe6942?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Đen", "Xanh Navy", "Xám Khói" },
                    Description = "Thiết kế lưng thun ẩn thông minh tự co giãn 3–4cm vòng bụng, giữ ly quần sắc nét lịch lãm suốt ngày dài công sở."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-tay",
                    ProductName = "Quần Tây Sidetab Classic Tailor Form F4",
                    Price = 490000, SalePrice = null, IsFeatured = true, DefaultStock = 16,
                    Thumbnail = "https://images.pexels.com/photos/4937224/pexels-photo-4937224.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/4937220/pexels-photo-4937220.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Xám Than", "Đen", "Be Cát" },
                    Description = "Quần âu khóa Sidetab hai bên hông tinh giản không cần dùng thắt lưng, chất vải đứng ly sang trọng chuẩn Sartorial."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-tay",
                    ProductName = "Quần Tây Nam Smart Đai Silicon Chống Tuột Sơ Mi",
                    Price = 495000, SalePrice = 399000, IsFeatured = true, DefaultStock = 18,
                    Thumbnail = "https://images.unsplash.com/photo-1617137968427-85924c800a22?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1617137984095-74e4e5e3613f?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Xanh Navy", "Đen", "Xám Khói" },
                    Description = "Tích hợp đai silicon chống tuột áo sơ mi thông minh bên trong cạp quần, giữ phom lịch lãm tuyệt đối khi vận động."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-tay",
                    ProductName = "Quần Tây Ống Suông Straight Fit Hàn Quốc",
                    Price = 510000, SalePrice = null, IsFeatured = false, DefaultStock = 15,
                    Thumbnail = "https://images.unsplash.com/photo-1534030347209-467a5b0ad3e6?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1594938298603-c8148c4dae35?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Đen", "Xám Khói", "Xanh Navy" },
                    Description = "Phom ống suông Straight rũ đẹp kéo dài đôi chân, vải tuyết mưa cao cấp thoáng nhẹ không bám bụi."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-tay",
                    ProductName = "Quần Tây Charcoal Wool-Blend Lịch Lãm Công Sở",
                    Price = 550000, SalePrice = 459000, IsFeatured = true, DefaultStock = 14,
                    Thumbnail = "https://images.unsplash.com/photo-1507679799987-c73779587ccf?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1593032465175-481ac7f401a0?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Xám Than", "Đen", "Xanh Navy" },
                    Description = "Chất liệu pha len Wool-Blend cao cấp sắc xám than sang trọng, thích hợp cho hội họp và các sự kiện trang trọng."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-tay",
                    ProductName = "Quần Tây Ống Rộng Xếp Ly Đôi Wide-Leg Hàn Quốc",
                    Price = 540000, SalePrice = 439000, IsFeatured = true, DefaultStock = 18,
                    Thumbnail = "https://images.pexels.com/photos/4937220/pexels-photo-4937220.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/4937224/pexels-photo-4937224.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Xám Ghi", "Đen", "Nâu Khói" },
                    Description = "Mẫu quần tây Wide-Leg xếp ly đôi cực hit 2025-2026, độ rũ vải tự nhiên hack chiều cao cực ấn tượng."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-tay",
                    ProductName = "Quần Tây Gurkha Cạp Cao Old Money",
                    Price = 590000, SalePrice = 489000, IsFeatured = true, DefaultStock = 15,
                    Thumbnail = "https://images.pexels.com/photos/1300550/pexels-photo-1300550.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/3755706/pexels-photo-3755706.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Đỏ Đô Trầm", "Be Cát", "Đen" },
                    Description = "Thiết kế cạp cao bản rộng khóa đôi Gurkha kinh điển phong cách Old Money, sơ vin cùng polo hay sơ mi đều cực kỳ sang."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-tay",
                    ProductName = "Quần Tây Cropped Ankle Fit Trẻ Trung",
                    Price = 475000, SalePrice = 389000, IsFeatured = false, DefaultStock = 16,
                    Thumbnail = "https://images.pexels.com/photos/2897533/pexels-photo-2897533.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1584865288642-42078afe6942?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Xám Kẻ Nhỏ", "Đen", "Xanh Navy" },
                    Description = "Độ dài ngang mắt cá chân gọn gàng hiện đại, phối hoàn hảo cùng loafer da hoặc sneaker trắng tối giản."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-tay",
                    ProductName = "Quần Tây Travel Pants Co Giãn 4 Chiều Chống Nhăn",
                    Price = 520000, SalePrice = 419000, IsFeatured = false, DefaultStock = 18,
                    Thumbnail = "https://images.pexels.com/photos/1254502/pexels-photo-1254502.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/1043474/pexels-photo-1043474.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Xanh Đen", "Đen", "Xám Khói" },
                    Description = "Vải công nghệ co giãn 4 chiều siêu nhẹ không nhàu khi ngồi máy bay hay di chuyển đường dài, chống bám nước nhẹ."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-tay",
                    ProductName = "Quần Tây Đen Dáng Suông Tailored Minimal",
                    Price = 495000, SalePrice = null, IsFeatured = false, DefaultStock = 20,
                    Thumbnail = "https://images.pexels.com/photos/2955375/pexels-photo-2955375.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1519085360753-af0119f7cbe7?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Đen", "Xám Than", "Xanh Navy" },
                    Description = "Chiếc quần tây đen tối giản must-have trong mọi tủ đồ, đường cắt may tỉ mỉ giữ phom thẳng tắp suốt nhiều năm."
                },

                // =========================================================================
                // 7. QUẦN SHORT (quan-short) — 11 SẢN PHẨM (ĐÃ SỬA 100% ẢNH QUẦN SHORT THẬT)
                // =========================================================================
                new CatalogProductDef
                {
                    CategorySlug = "quan-short",
                    ProductName = "Quần Short Kaki Co Giãn Basic Dạo Phố",
                    Price = 280000, SalePrice = 224000, IsFeatured = true, DefaultStock = 20,
                    Thumbnail = "https://images.pexels.com/photos/4937449/pexels-photo-4937449.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/4937448/pexels-photo-4937448.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Be Cát", "Đen", "Đỏ Đô" },
                    Description = "Quần short ngang gối trẻ trung, chất Kaki cotton co giãn thoáng mát đã qua xử lý mềm vải chống xù."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-short",
                    ProductName = "Quần Short Thể Thao Nhanh Khô AirFlow",
                    Price = 220000, SalePrice = 175000, IsFeatured = true, DefaultStock = 22,
                    Thumbnail = "https://images.pexels.com/photos/2703202/pexels-photo-2703202.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/4937448/pexels-photo-4937448.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Trắng Kem", "Đen", "Xám Khói" },
                    Description = "Trọng lượng siêu nhẹ chỉ 140g, lưng thun co giãn êm ái thoáng khí giúp khô nhanh gấp 3 lần vải thường."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-short",
                    ProductName = "Quần Short Jeans Denim Raw Wash Trẻ Trung",
                    Price = 320000, SalePrice = 259000, IsFeatured = true, DefaultStock = 20,
                    Thumbnail = "https://images.unsplash.com/photo-1591195853828-11db59a44f6b?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1576995853123-5a10305d93c0?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Xanh Wash", "Đen", "Xanh Indigo" },
                    Description = "Quần Short Jeans trẻ trung, vải denim mềm đã qua xử lý wash giảm co rút, cực dễ phối cùng áo thun oversize."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-short",
                    ProductName = "Quần Short Vải Linen Dệt Nổi Thoáng Mát",
                    Price = 295000, SalePrice = 239000, IsFeatured = true, DefaultStock = 18,
                    Thumbnail = "https://images.pexels.com/photos/4937448/pexels-photo-4937448.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/4937449/pexels-photo-4937449.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Be Cát", "Trắng Kem", "Đen" },
                    Description = "Quần short vải Linen dệt nổi mát nhẹ tự nhiên, lưng thoải mái phối áo sơ mi Cuban mang phong thái nghỉ dưỡng."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-short",
                    ProductName = "Quần Short Lưng Gài Túi Hộp Cargo Outdoor",
                    Price = 330000, SalePrice = null, IsFeatured = false, DefaultStock = 16,
                    Thumbnail = "https://images.unsplash.com/photo-1576995853123-5a10305d93c0?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1591195853828-11db59a44f6b?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Be Cát", "Xanh Rêu", "Đen" },
                    Description = "Quần Short lưng gài phối 2 túi hộp Cargo bên đùi tiện lợi, vải Kaki Ripstop chống rách cho các hoạt động ngoài trời."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-short",
                    ProductName = "Quần Short Ống Chữ A Relaxed Dạo Phố",
                    Price = 270000, SalePrice = 215000, IsFeatured = false, DefaultStock = 22,
                    Thumbnail = "https://images.unsplash.com/photo-1503342394128-c104d54dba01?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/2703202/pexels-photo-2703202.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Xám Nhạt", "Đen", "Be Cát" },
                    Description = "Phom ống chữ A rộng thoáng năng động giúp tự do vận động, chất cotton dày vừa phải cực kỳ dễ phối đồ."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-short",
                    ProductName = "Quần Short Jorts Denim Lửng Qua Gối Streetwear",
                    Price = 390000, SalePrice = 319000, IsFeatured = true, DefaultStock = 18,
                    Thumbnail = "https://images.unsplash.com/photo-1591195853828-11db59a44f6b?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1503342394128-c104d54dba01?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Xanh Wash Bạc", "Đen Wash", "Xanh Indigo" },
                    Description = "Trend Jorts lửng qua gối khuấy đảo 2024-2026: ống rộng phóng khoáng phối cùng tất cổ cao và sneaker cực ngầu."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-short",
                    ProductName = "Quần Short Kaki Xếp Ly Old Money",
                    Price = 350000, SalePrice = 289000, IsFeatured = true, DefaultStock = 16,
                    Thumbnail = "https://images.pexels.com/photos/4937449/pexels-photo-4937449.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/4937448/pexels-photo-4937448.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Be Cát", "Xanh Navy", "Trắng Kem" },
                    Description = "Quần short kaki có đường xếp ly thanh lịch ngang gối, cài khuy ẩn sang trọng chuẩn tinh thần resort Old Money."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-short",
                    ProductName = "Quần Short Nỉ Bông French Terry 320GSM",
                    Price = 290000, SalePrice = 235000, IsFeatured = false, DefaultStock = 20,
                    Thumbnail = "https://images.pexels.com/photos/2703202/pexels-photo-2703202.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/6311600/pexels-photo-6311600.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Trắng Kem", "Xám Tiêu", "Đen" },
                    Description = "Chất nỉ French Terry 320GSM mềm mịn đứng ống, dây rút đầu bọc kim loại tinh tế cho outfit dạo phố cuối tuần."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-short",
                    ProductName = "Quần Short Mesh Thể Thao 2 Lớp Running",
                    Price = 260000, SalePrice = 209000, IsFeatured = false, DefaultStock = 24,
                    Thumbnail = "https://images.pexels.com/photos/4937448/pexels-photo-4937448.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/2703202/pexels-photo-2703202.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Đen", "Xám Khói", "Xanh Navy" },
                    Description = "Thiết kế 2 lớp với lưới Mesh thoáng khí ngoài và lớp lót co giãn trong có túi đựng điện thoại chống rung khi chạy."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-short",
                    ProductName = "Quần Short Dù Gió Nhanh Khô Đi Biển",
                    Price = 245000, SalePrice = null, IsFeatured = false, DefaultStock = 22,
                    Thumbnail = "https://images.unsplash.com/photo-1503342394128-c104d54dba01?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/2703202/pexels-photo-2703202.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Xanh Rêu", "Đen", "Be Cát" },
                    Description = "Vải dù nylon siêu nhẹ trượt nước nhanh khô chỉ sau 10 phút, lý tưởng cho du lịch biển và dã ngoại mùa hè."
                },

                // =========================================================================
                // 8. PHỤ KIỆN (phu-kien) — 16 SẢN PHẨM (PHỦ KÍN 3 CỘT + TREND 2024-2026)
                // =========================================================================
                new CatalogProductDef
                {
                    CategorySlug = "phu-kien",
                    ProductName = "Nón Bucket Outdoor Vành Rộng Chống Nắng",
                    Price = 180000, SalePrice = 144000, IsFeatured = true, DefaultStock = 20,
                    Thumbnail = "https://images.unsplash.com/photo-1539571696357-5a69c17a67c6?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1521369909029-2afed882baee?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Đen", "Be Cát", "Xanh Rêu" },
                    Description = "Nón vành rộng chống nắng chuẩn phong cách outdoor tối giản NOVA, dễ gấp gọn mang theo mọi chuyến đi."
                },
                new CatalogProductDef
                {
                    CategorySlug = "phu-kien",
                    ProductName = "Túi Đeo Chéo Canvas Minimalist Chống Thấm",
                    Price = 320000, SalePrice = 256000, IsFeatured = true, DefaultStock = 18,
                    Thumbnail = "https://images.pexels.com/photos/1152077/pexels-photo-1152077.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1544816155-12df9643f363?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Nâu Da Bò", "Đen", "Be Cát" },
                    Description = "Túi đeo chéo tối giản trượt nước, ngăn chứa vừa iPad 11 inch cùng các vật dụng hằng ngày gọn gàng."
                },
                new CatalogProductDef
                {
                    CategorySlug = "phu-kien",
                    ProductName = "Túi Tote Canvas Dày Phối Quai Da Tối Giản",
                    Price = 240000, SalePrice = 189000, IsFeatured = true, DefaultStock = 22,
                    Thumbnail = "https://images.unsplash.com/photo-1544816155-12df9643f363?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/1152077/pexels-photo-1152077.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Be Cát", "Đen", "Trắng Kem" },
                    Description = "Túi Tote vải Canvas 16Oz dày dặn đứng phom, đựng vừa laptop 14 inch và sách vở, khóa bấm nam châm gọn gàng."
                },
                new CatalogProductDef
                {
                    CategorySlug = "phu-kien",
                    ProductName = "Ví Da Bò Saffiano Dáng Ngang Minimal",
                    Price = 350000, SalePrice = 279000, IsFeatured = true, DefaultStock = 18,
                    Thumbnail = "https://images.unsplash.com/photo-1627123424574-724758594e93?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1624222247344-550fb60583dc?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Nâu Bò", "Đen", "Xám Khói" },
                    Description = "Ví da bò vân Saffiano chống trầy xước, thiết kế siêu mỏng với 8 khe thẻ và 2 ngăn tiền mặt thanh lịch."
                },
                new CatalogProductDef
                {
                    CategorySlug = "phu-kien",
                    ProductName = "Thắt Lưng Da Bò Nguyên Tấm Khóa Tự Động",
                    Price = 320000, SalePrice = null, IsFeatured = false, DefaultStock = 20,
                    Thumbnail = "https://images.unsplash.com/photo-1624222247344-550fb60583dc?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1627123424574-724758594e93?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Nâu Đậm", "Đen" },
                    Description = "Dây thắt lưng da bò nguyên tấm bản 3.5cm đi kèm khóa hợp kim chống gỉ tinh giản, hoàn hảo cho quần tây và jeans."
                },
                new CatalogProductDef
                {
                    CategorySlug = "phu-kien",
                    ProductName = "Balo Laptop Urban Commuter Trượt Nước",
                    Price = 590000, SalePrice = 479000, IsFeatured = true, DefaultStock = 15,
                    Thumbnail = "https://images.unsplash.com/photo-1553062407-98eeb64c6a62?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1547949003-9792a18a2601?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Xanh Navy", "Đen", "Xám Khói" },
                    Description = "Balo tối giản ngăn chống sốc laptop 15.6 inch, vải Polyester 900D trượt nước kèm đệm lưng thoáng khí."
                },
                new CatalogProductDef
                {
                    CategorySlug = "phu-kien",
                    ProductName = "Tất Vớ Cổ Cao Cotton Khử Mùi Thể Thao (Set 3 Đôi)",
                    Price = 99000, SalePrice = 79000, IsFeatured = false, DefaultStock = 25,
                    Thumbnail = "https://images.unsplash.com/photo-1582966772680-860e372bb558?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1586350977771-b3b0abd50c82?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Họa Tiết Cổ Điển", "Trắng Kem", "Đen" },
                    Description = "Set 3 đôi tất vớ cổ cao dệt 85% Cotton tự nhiên kết hợp sợi kháng khuẩn khử mùi, bo cổ êm không hằn chân."
                },
                new CatalogProductDef
                {
                    CategorySlug = "phu-kien",
                    ProductName = "Tất Vớ Tàng Hình Đệm Gót Silicon Chống Tuột (Set 3 Đôi)",
                    Price = 89000, SalePrice = null, IsFeatured = false, DefaultStock = 25,
                    Thumbnail = "https://images.unsplash.com/photo-1582966772680-860e372bb558?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1582966772680-860e372bb558?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Đen", "Trắng Kem", "Be Cát" },
                    Description = "Set 3 đôi tất vớ tàng hình đi giày lười và sneaker không lộ cổ, đệm silicon chống tuột gót siêu chắc chắn."
                },
                new CatalogProductDef
                {
                    CategorySlug = "phu-kien",
                    ProductName = "Nón Lưỡi Trai Kaki Thêu Nổi Minimalist",
                    Price = 195000, SalePrice = 149000, IsFeatured = false, DefaultStock = 20,
                    Thumbnail = "https://images.unsplash.com/photo-1521369909029-2afed882baee?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/9558758/pexels-photo-9558758.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Xám Wash", "Đen", "Trắng Kem" },
                    Description = "Nón lưỡi trai Kaki cotton wash mềm phom ôm đầu chuẩn Á Đông, khóa kim loại điều chỉnh linh hoạt phía sau."
                },
                new CatalogProductDef
                {
                    CategorySlug = "phu-kien",
                    ProductName = "Khăn Choàng Cổ Dệt Kim Mềm Ấm Thu Đông",
                    Price = 260000, SalePrice = 199000, IsFeatured = false, DefaultStock = 18,
                    Thumbnail = "https://images.unsplash.com/photo-1520903920243-00d872a2d1c9?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1434389677669-e08b4cac3105?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Nâu Caro", "Đen", "Be Cát" },
                    Description = "Khăn choàng cổ dệt sợi Cashmere pha mềm mại giữ ấm tuyệt vời, nâng tầm set đồ khoác ngoài mùa Thu Đông."
                },
                new CatalogProductDef
                {
                    CategorySlug = "phu-kien",
                    ProductName = "Túi Đeo Vai Crescent Bag Bán Nguyệt Minimalist",
                    Price = 340000, SalePrice = 279000, IsFeatured = true, DefaultStock = 20,
                    Thumbnail = "https://images.unsplash.com/photo-1590874103328-eac38a683ce7?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1544816155-12df9643f363?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Nâu Đan", "Đen", "Be Cát" },
                    Description = "Dáng túi bán nguyệt ôm thân cực kỳ được săn đón 2024-2026, sức chứa đáng kinh ngạc cho ví, điện thoại và phụ kiện."
                },
                new CatalogProductDef
                {
                    CategorySlug = "phu-kien",
                    ProductName = "Túi Messenger Đeo Chéo Đi Học & Công Sở",
                    Price = 420000, SalePrice = 349000, IsFeatured = false, DefaultStock = 16,
                    Thumbnail = "https://images.pexels.com/photos/1152077/pexels-photo-1152077.jpeg?auto=compress&cs=tinysrgb&w=900",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1547949003-9792a18a2601?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Nâu Cổ Điển", "Đen", "Xanh Rêu" },
                    Description = "Túi Messenger nắp gập có ngăn chống sốc 14 inch, dây đeo bản to êm vai chuẩn phong cách năng động đi học và đi làm."
                },
                new CatalogProductDef
                {
                    CategorySlug = "phu-kien",
                    ProductName = "Mắt Kính Râm Gọng Vuông Acetate Minimal",
                    Price = 380000, SalePrice = 299000, IsFeatured = true, DefaultStock = 18,
                    Thumbnail = "https://images.unsplash.com/photo-1572635196237-14b3f281503f?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1511499767150-a48a237f0083?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Đen Bóng", "Đồi Mồi", "Xám Khói" },
                    Description = "Gọng Acetate nhẹ bền phối tròng UV400 chống chói chuẩn xác, điểm nhấn sắc sảo cho mọi set đồ tối giản."
                },
                new CatalogProductDef
                {
                    CategorySlug = "phu-kien",
                    ProductName = "Nón Beanie Dệt Kim Streetwear Thu Đông",
                    Price = 165000, SalePrice = 129000, IsFeatured = false, DefaultStock = 22,
                    Thumbnail = "https://images.unsplash.com/photo-1576871337632-b9aef4c17ab9?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1521369909029-2afed882baee?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Đen", "Xanh Rêu", "Hồng Pastel" },
                    Description = "Mũ len Beanie dệt gân co giãn ôm vừa vặn không gây bí, phụ kiện chốt hạ outfit streetwear & gorpcore cực chất."
                },
                new CatalogProductDef
                {
                    CategorySlug = "phu-kien",
                    ProductName = "Balo Roll-Top Gorpcore Chống Nước 22L",
                    Price = 640000, SalePrice = 529000, IsFeatured = true, DefaultStock = 15,
                    Thumbnail = "https://images.unsplash.com/photo-1547949003-9792a18a2601?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.pexels.com/photos/2081199/pexels-photo-2081199.jpeg?auto=compress&cs=tinysrgb&w=900" },
                    Colors = new[] { "Xám Đen", "Xanh Rêu", "Nâu Da" },
                    Description = "Thiết kế nắp cuộn Roll-Top mở rộng dung tích linh hoạt đến 22L, chất liệu chống nước tuyệt đối chuẩn Gorpcore."
                },
                new CatalogProductDef
                {
                    CategorySlug = "phu-kien",
                    ProductName = "Ví Cardholder Da Bò Siêu Mỏng Minimal",
                    Price = 250000, SalePrice = 199000, IsFeatured = false, DefaultStock = 20,
                    Thumbnail = "https://images.unsplash.com/photo-1627123424574-724758594e93?auto=format&fit=crop&w=900&q=85",
                    GalleryUrls = new[] { "https://images.unsplash.com/photo-1624222247344-550fb60583dc?auto=format&fit=crop&w=900&q=85" },
                    Colors = new[] { "Đen", "Nâu Bò", "Xanh Navy" },
                    Description = "Ví đựng thẻ tối giản siêu mỏng chỉ 5mm dễ bỏ túi quần tây không cộm, da bò thật bền đẹp theo năm tháng."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-khoac",
                    ProductName = "Áo Khoác Da Đen Cổ Bẻ Midtown",
                    Price = 849000, SalePrice = 749000, DefaultStock = 12,
                    Thumbnail = "~/Assets/images/editorial/leather.jpg",
                    Colors = new[] { "Đen" },
                    Description = "Bề mặt da bóng nhẹ, cổ bẻ gọn và khóa kéo trước. Phối cùng áo thun trơn."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-so-mi",
                    ProductName = "Áo Sơ Mi Trắng Tay Ngắn Riviera",
                    Price = 390000, SalePrice = 329000, DefaultStock = 12,
                    Thumbnail = "~/Assets/images/editorial/resort.jpg",
                    GalleryUrls = new[] { "~/Assets/images/editorial/resort-alt.jpg" },
                    Colors = new[] { "Trắng" },
                    Description = "Tay ngắn và cổ mở thoáng, dễ phối với quần kaki sáng màu."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-so-mi",
                    ProductName = "Áo Sơ Mi Đỏ Rượu Nút Gỗ",
                    Price = 429000, SalePrice = null, DefaultStock = 12,
                    Thumbnail = "~/Assets/images/editorial/wine.jpg",
                    GalleryUrls = new[] { "~/Assets/images/editorial/wine-alt.jpg" },
                    Colors = new[] { "Đỏ rượu" },
                    Description = "Hàng nút gỗ tương phản trên nền đỏ rượu, phom suông nhẹ."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-thun",
                    ProductName = "Áo Thun Oversize Nâu Khói Studio",
                    Price = 289000, SalePrice = null, DefaultStock = 12,
                    Thumbnail = "~/Assets/images/editorial/coffee.jpg",
                    GalleryUrls = new[] { "~/Assets/images/editorial/coffee-alt.jpg" },
                    Colors = new[] { "Nâu khói" },
                    Description = "Cổ tròn, vai rơi và tay lỡ rộng tạo phom thoải mái."
                },
                new CatalogProductDef
                {
                    CategorySlug = "phu-kien",
                    ProductName = "Kính Mát Gọng Đen Coast",
                    Price = 259000, SalePrice = 219000, DefaultStock = 12,
                    Thumbnail = "~/Assets/images/editorial/shades.jpg",
                    Sizes = new[] { "One Size" },
                    Colors = new[] { "Đen" },
                    Description = "Gọng tối màu ôm nhẹ, tròng sẫm và dáng kính gọn."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-jeans",
                    ProductName = "Quần Jeans Xanh Nhạt Ống Rộng Tokyo",
                    Price = 590000, SalePrice = 489000, DefaultStock = 12,
                    Thumbnail = "~/Assets/images/editorial/blue.jpg",
                    Colors = new[] { "Xanh nhạt" },
                    Description = "Ống rộng phủ giày, sắc xanh wash nhạt hợp áo thun trắng."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-jeans",
                    ProductName = "Quần Jeans Xám Ống Đứng Metro",
                    Price = 539000, SalePrice = null, DefaultStock = 12,
                    Thumbnail = "~/Assets/images/editorial/grey.jpg",
                    Colors = new[] { "Xám" },
                    Description = "Dáng đứng thoải mái, gam xám dễ phối với áo đen."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-jeans",
                    ProductName = "Quần Jeans Stonewash Cổ Điển",
                    Price = 620000, SalePrice = null, DefaultStock = 12,
                    Thumbnail = "~/Assets/images/editorial/wash.jpg",
                    Colors = new[] { "Xanh wash" },
                    Description = "Hiệu ứng bạc màu trên nền denim xanh, hợp với bốt cổ cao."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-dai",
                    ProductName = "Quần Túi Hộp Nâu Đậm Utility",
                    Price = 540000, SalePrice = 459000, DefaultStock = 12,
                    Thumbnail = "~/Assets/images/editorial/cargo.jpg",
                    Colors = new[] { "Nâu đậm" },
                    Description = "Túi hộp nổi hai bên đùi, dáng rộng cho những chuyến đi."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-dai",
                    ProductName = "Quần Dài Vải Gân Nâu Hạt Dẻ",
                    Price = 495000, SalePrice = null, DefaultStock = 12,
                    Thumbnail = "~/Assets/images/editorial/cord.jpg",
                    Colors = new[] { "Nâu" },
                    Description = "Mặt vải gân dọc nhỏ, tông nâu ấm và túi bên tiện dụng."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-dai",
                    ProductName = "Quần Cargo Xám Đá Dáng Gọn",
                    Price = 559000, SalePrice = null, DefaultStock = 12,
                    Thumbnail = "~/Assets/images/editorial/field.jpg",
                    Colors = new[] { "Xám đá" },
                    Description = "Túi đùi thấp và ống thu gọn ở cổ chân, hợp giày thể thao."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-tay",
                    ProductName = "Quần Tây Xanh Navy City",
                    Price = 520000, SalePrice = 429000, DefaultStock = 12,
                    Thumbnail = "~/Assets/images/editorial/navy.jpg",
                    GalleryUrls = new[] { "~/Assets/images/editorial/navy-alt.jpg" },
                    Colors = new[] { "Xanh navy" },
                    Description = "Dáng ôm vừa, cạp có đỉa thắt lưng, phối cùng sơ mi trắng."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-tay",
                    ProductName = "Quần Tây Xám Dệt Mịn Office",
                    Price = 549000, SalePrice = null, DefaultStock = 12,
                    Thumbnail = "~/Assets/images/editorial/slate.jpg",
                    Colors = new[] { "Xám" },
                    Description = "Sắc xám trung tính, bề mặt dệt mịn phù hợp trang phục công sở."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-tay",
                    ProductName = "Quần Tây Xám Nhạt Classic Suit",
                    Price = 579000, SalePrice = null, DefaultStock = 12,
                    Thumbnail = "~/Assets/images/editorial/suit.jpg",
                    Colors = new[] { "Xám nhạt" },
                    Description = "Ly trước gọn gàng, đường cắt thẳng để mặc cùng blazer sáng màu."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-short",
                    ProductName = "Quần Short Màu Cát Active",
                    Price = 339000, SalePrice = 279000, DefaultStock = 12,
                    Thumbnail = "~/Assets/images/editorial/sand.jpg",
                    Colors = new[] { "Be cát" },
                    Description = "Gấu trên gối, ống thoáng rộng, phù hợp đi dạo và vận động nhẹ."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-short",
                    ProductName = "Quần Short Cam Đất Cuối Tuần",
                    Price = 359000, SalePrice = null, DefaultStock = 12,
                    Thumbnail = "~/Assets/images/editorial/rust.jpg",
                    Colors = new[] { "Cam đất" },
                    Description = "Dáng suông, sắc cam đất nổi bật với áo sơ mi tối màu."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-short",
                    ProductName = "Quần Short Đen Tập Luyện Core",
                    Price = 299000, SalePrice = null, DefaultStock = 12,
                    Thumbnail = "~/Assets/images/editorial/sport.jpg",
                    Colors = new[] { "Đen" },
                    Description = "Ống ngắn rộng vừa, phối cùng áo ba lỗ cho buổi tập."
                },

                // =========================================================================
                // 9. BỘ SƯU TẬP PHONG CÁCH BIỂU TƯỢNG & LOOKBOOK THỜI THƯỢNG (+24 SẢN PHẨM MỚI)
                // =========================================================================
                new CatalogProductDef
                {
                    CategorySlug = "ao-so-mi",
                    ProductName = "Áo Sơ Mi Linen Cổ Mở Phóng Khoáng — Chris Hemsworth",
                    Price = 460000, SalePrice = 389000, IsFeatured = true, DefaultStock = 18,
                    Thumbnail = "~/Assets/images/editorial/star-hemsworth.jpg",
                    Colors = new[] { "Đen Than", "Trắng Kem", "Xanh Olive" },
                    Description = "Lấy cảm hứng phong cách phóng khoáng ngoài trời của Chris Hemsworth: áo sơ mi linen đen mở cổ thoáng nhẹ, tôn phần vai rộng, dễ phối cùng quần jeans xanh cổ điển và kính mát."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-thun",
                    ProductName = "Áo Thun Cotton Ôm Gọn Tôn Vai Classic — Chris Evans",
                    Price = 350000, SalePrice = 289000, IsFeatured = true, DefaultStock = 22,
                    Thumbnail = "~/Assets/images/editorial/star-evans.jpg",
                    Colors = new[] { "Xanh Navy Đậm", "Đen Tuyền", "Trắng Ngà" },
                    Description = "Tinh thần American classic menswear của Chris Evans: chất cotton dày dặn mịn tay, đường cắt vai và tay ôm gọn tôn vóc dáng, mặc cực lịch lãm khi sơ-vin cùng quần tây đen."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-tay",
                    ProductName = "Quần Tây Ống Đứng Cạp Cao Minimal Unisex — Taylor Swift",
                    Price = 560000, SalePrice = 469000, IsFeatured = true, DefaultStock = 18,
                    Thumbnail = "~/Assets/images/editorial/star-taylor.jpg",
                    Colors = new[] { "Đen Cổ Điển", "Xám Than", "Be Sáng" },
                    Description = "Lấy cảm hứng street-style New York thanh lịch của Taylor Swift: cạp cao tôn tỷ lệ chân, dáng ống đứng gọn gàng trên nền vải ít nhăn, dễ phối cùng áo tối giản monochrome."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-thun",
                    ProductName = "Áo Đấu Thể Thao Real Madrid #7 — Cristiano Ronaldo",
                    Price = 520000, SalePrice = 419000, IsFeatured = true, DefaultStock = 22,
                    Thumbnail = "~/Assets/images/editorial/star-ronaldo.jpg",
                    GalleryUrls = new[] { "~/Assets/images/editorial/star-ronaldo-alt.jpg" },
                    Colors = new[] { "Trắng Hoàng Gia #7", "Trắng Tay Dài #7", "Đen Viền Vàng" },
                    Description = "Lấy cảm hứng áo đấu huyền thoại thời đỉnh cao của Cristiano Ronaldo tại Real Madrid: thiết kế trắng tinh khôi tay dài chuẩn phong cách Blokecore, chất vải thể thao thoáng khí nhanh khô, mặc cực chất khi chơi bóng hoặc phối streetwear."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-khoac",
                    ProductName = "Áo Khoác Track Bomber Phối Viền Kem — BLACKPINK Lisa",
                    Price = 740000, SalePrice = 599000, IsFeatured = false, DefaultStock = 18,
                    Thumbnail = "~/Assets/images/editorial/star-lisa.jpg",
                    GalleryUrls = new[] { "~/Assets/images/editorial/star-lisa-alt.jpg" },
                    Colors = new[] { "Đen Phối Kem", "Xanh Navy", "Nâu Espresso" },
                    Description = "Lấy cảm hứng sân bay & streetwear Seoul của BLACKPINK Lisa: khóa kéo cổ cao phối viền kem tương phản tinh tế, phom gọn năng động dễ kết hợp quần jeans ống rộng và túi đeo vai."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-khoac",
                    ProductName = "Áo Khoác Varsity Streetwear Seoul — BLACKPINK Jennie",
                    Price = 760000, SalePrice = 619000, IsFeatured = false, DefaultStock = 16,
                    Thumbnail = "~/Assets/images/editorial/star-jennie.jpg",
                    Colors = new[] { "Đen Phối Tay Trắng", "Đen Tuyền", "Xanh Navy" },
                    Description = "Cảm hứng streetwear nổi bật của BLACKPINK Jennie: thân đen phối tay trắng tương phản sắc nét, bo cổ và bo tay chắc chắn tạo dáng gọn gàng đầy cá tính."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-khoac",
                    ProductName = "Áo Khoác Dạ Trench Dáng Dài Unisex — Editorial Classic",
                    Price = 1250000, SalePrice = 989000, IsFeatured = true, DefaultStock = 12,
                    Thumbnail = "~/Assets/images/editorial/look-overcoat.jpg",
                    Colors = new[] { "Kem Đá", "Be Cổ Điển", "Đen" },
                    Description = "Áo khoác dáng dài tối giản thanh lịch, bề mặt vải dạ pha mềm rũ tự nhiên dễ khoác ngoài áo len cổ tròn và quần jeans cho những ngày se lạnh."
                },

                // Các mẫu bổ sung chuẩn đúng loại trang phục phủ dày đều cả 8 danh mục
                new CatalogProductDef
                {
                    CategorySlug = "ao-thun",
                    ProductName = "Áo Thun Tay Dài Cotton Gân Tôn Vai — Byron Cut",
                    Price = 340000, SalePrice = 279000, IsFeatured = false, DefaultStock = 22,
                    Thumbnail = "~/Assets/images/editorial/look-casual-men.jpg",
                    Colors = new[] { "Xám Tiêu", "Đen", "Trắng Kem" },
                    Description = "Phom regular tôn vai và cánh tay, chất cotton gân thoáng khí co giãn tốt, cực hợp mặc đơn dạo phố thu đông hoặc phối layer cùng áo khoác."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-thun",
                    ProductName = "Áo Thun Trắng Slim Fit Tối Giản — Urban Brick",
                    Price = 280000, SalePrice = 229000, IsFeatured = false, DefaultStock = 24,
                    Thumbnail = "~/Assets/images/editorial/look-white-brick.jpg",
                    Colors = new[] { "Trắng Tinh Khôi", "Đen", "Xám Nhạt" },
                    Description = "Áo thun cổ tròn vải cotton 240GSM ít nhăn không lộ da, phom slim gọn gàng dễ phối cùng quần tây đen hoặc quần jeans hằng ngày."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-so-mi",
                    ProductName = "Áo Sơ Mi Oxford Dệt Dày Cổ Điển — Boston Heritage",
                    Price = 440000, SalePrice = null, IsFeatured = false, DefaultStock = 20,
                    Thumbnail = "~/Assets/images/editorial/look-tucked-shirt.jpg",
                    Colors = new[] { "Xanh Oxford", "Trắng Kem", "Xám Xanh" },
                    Description = "Vải Oxford cotton 100% dệt dày dặn đứng phom, cổ button-down chỉn chu phù hợp từ giảng đường đến môi trường công sở smart-casual."
                },
                new CatalogProductDef
                {
                    CategorySlug = "ao-khoac",
                    ProductName = "Áo Khoác Hoodie Zip Smart Athleisure — Cristiano Ronaldo Fit",
                    Price = 680000, SalePrice = 559000, IsFeatured = false, DefaultStock = 18,
                    Thumbnail = "~/Assets/images/editorial/star-ronaldo-hoodie.jpg",
                    Colors = new[] { "Xanh Petrol", "Đen Tuyền", "Xám Than" },
                    Description = "Tinh thần Smart Athleisure năng động của Cristiano Ronaldo: khóa kéo toàn thân tiện lợi, chất nỉ pha co giãn nhẹ giữ phom tốt khi di chuyển, đi tập hay dạo phố."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-jeans",
                    ProductName = "Quần Jeans Straight Selvedge Xanh Chàm — Classic Americana",
                    Price = 640000, SalePrice = 529000, IsFeatured = false, DefaultStock = 18,
                    Thumbnail = "~/Assets/images/editorial/look-shirt-jeans.jpg",
                    Colors = new[] { "Xanh Chàm Raw", "Xanh Indigo" },
                    Description = "Denim biên đỏ Selvedge 13.5Oz bền màu chuẩn cổ điển, dáng ống đứng gọn gàng dễ xắn gấu phối cùng áo sơ mi hoặc boots da."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-jeans",
                    ProductName = "Quần Jeans Rách Patchwork Cá Tính — Seoul Street Denim",
                    Price = 620000, SalePrice = 499000, IsFeatured = true, DefaultStock = 18,
                    Thumbnail = "~/Assets/images/editorial/look-jeans-baggy.jpg",
                    Colors = new[] { "Xanh Wash Patch", "Xám Khói Wash" },
                    Description = "Thiết kế denim wash rách nhẹ kèm điểm nhấn patchwork đường phố nổi bật, phom suông thoải mái tôn sneaker cho phong cách streetwear hiện đại."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-jeans",
                    ProductName = "Quần Jeans Đen Tuyền Straight Minimal — Hongdae Dark",
                    Price = 550000, SalePrice = null, IsFeatured = false, DefaultStock = 20,
                    Thumbnail = "~/Assets/images/editorial/look-sitting-city.jpg",
                    Colors = new[] { "Đen Tuyền", "Xám Than" },
                    Description = "Màu đen nhuộm sâu ít phai, phom ống đứng chuẩn streetwear Hongdae kết hợp co giãn nhẹ 2%, cân mọi kiểu áo từ áo thun đến áo khoác da."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-jeans",
                    ProductName = "Quần Jeans Denim Cổ Điển 3 Tông — Indigo Archive",
                    Price = 590000, SalePrice = 479000, IsFeatured = false, DefaultStock = 20,
                    Thumbnail = "~/Assets/images/editorial/look-jeans-wide.jpg",
                    Colors = new[] { "Xanh Indigo", "Đen Wash", "Xanh Nhạt" },
                    Description = "Dòng denim 13Oz dệt twill sắc nét với 3 gam màu kinh điển dễ phối nhất trong tủ đồ, đường may gia cố chắc chắn và giữ phom sau nhiều lần giặt."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-dai",
                    ProductName = "Quần Cargo Túi Hộp Cạp Cao Xanh Rêu — Street Utility",
                    Price = 580000, SalePrice = 469000, IsFeatured = true, DefaultStock = 18,
                    Thumbnail = "~/Assets/images/editorial/look-cargo-olive.jpg",
                    Colors = new[] { "Xanh Rêu", "Đen", "Be Cát" },
                    Description = "Quần cargo cạp cao tôn eo với túi hộp bản lớn hai bên đùi chuẩn streetwear, vải kaki cotton đứng phom hợp phối hoodie hoặc áo thun boxy."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-dai",
                    ProductName = "Quần Kaki Ống Suông Trắng Kem Quiet Luxury — Seongsu Atelier",
                    Price = 540000, SalePrice = 449000, IsFeatured = false, DefaultStock = 18,
                    Thumbnail = "~/Assets/images/editorial/look-model-outdoor.jpg",
                    Colors = new[] { "Trắng Kem", "Be Cát", "Nâu Nhạt" },
                    Description = "Chất kaki cotton chải kỹ mịn bề mặt, phom ống suông thanh lịch chuẩn Quiet Luxury Seongsu, tôn dáng khi kết hợp blazer tối màu hoặc sơ mi linen."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-dai",
                    ProductName = "Quần Nỉ Jogger Ống Đứng Heavyweight — Seoul Studio",
                    Price = 420000, SalePrice = null, IsFeatured = false, DefaultStock = 22,
                    Thumbnail = "~/Assets/images/editorial/look-urban-casual.jpg",
                    Colors = new[] { "Xám Tiêu", "Đen", "Trắng Ngà" },
                    Description = "Nỉ French Terry 360GSM dày dặn không bai gối, phom ống gọn sạch sẽ dễ mặc đi học, tập luyện nhẹ hay ra sân bay."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-tay",
                    ProductName = "Quần Tây Cropped Ống Đứng Tối Giản — Savile Young",
                    Price = 520000, SalePrice = 439000, IsFeatured = false, DefaultStock = 18,
                    Thumbnail = "~/Assets/images/editorial/look-green-blazer.jpg",
                    Colors = new[] { "Đen", "Xám Than", "Xanh Navy" },
                    Description = "Chiều dài chạm mắt cá chuẩn smart-casual trẻ trung, giúp tổng thể gọn gàng và tôn giày sneaker hoặc loafer tối giản mà không cần cắt gấu."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-short",
                    ProductName = "Quần Short Linen Trắng Kem Old Money — Riviera Club",
                    Price = 360000, SalePrice = 299000, IsFeatured = true, DefaultStock = 22,
                    Thumbnail = "~/Assets/images/editorial/look-short-oldmoney.jpg",
                    Colors = new[] { "Trắng Kem", "Be Cát", "Xanh Navy" },
                    Description = "Dáng short trên gối thanh lịch chuẩn Old Money mùa hè, chất linen pha cotton mát thoáng cực hợp phối cùng áo sơ mi mở cổ và túi đeo chéo sáng màu."
                },
                new CatalogProductDef
                {
                    CategorySlug = "quan-short",
                    ProductName = "Quần Short Thể Thao Streetwear Runway — Urban Court",
                    Price = 340000, SalePrice = 279000, IsFeatured = false, DefaultStock = 20,
                    Thumbnail = "~/Assets/images/editorial/look-short-runway.jpg",
                    Colors = new[] { "Xanh Navy", "Đen", "Xám Khói" },
                    Description = "Dáng short rộng chạm gối phong cách streetwear bóng rổ hiện đại, chất vải thoáng đứng ống dễ phối cùng áo thun raglan và sneaker trắng."
                },
                new CatalogProductDef
                {
                    CategorySlug = "phu-kien",
                    ProductName = "Kính Mát Gọng Acetate Cổ Điển — Red Era Minimal",
                    Price = 360000, SalePrice = 289000, IsFeatured = false, DefaultStock = 20,
                    Sizes = new[] { "One Size" },
                    Thumbnail = "~/Assets/images/editorial/look-sunglasses.jpg",
                    Colors = new[] { "Đen Viền Vàng", "Đồi Mồi", "Đen Tuyền" },
                    Description = "Gọng mảnh thanh thoát phối tròng UV400 chống chói chuẩn xác, điểm nhấn cổ điển sắc sảo tôn đường nét khuôn mặt cho mọi set đồ."
                },
                new CatalogProductDef
                {
                    CategorySlug = "phu-kien",
                    ProductName = "Túi Trống Du Lịch Da Microfiber Tối Giản — Madeira Weekender",
                    Price = 890000, SalePrice = 729000, IsFeatured = true, DefaultStock = 14,
                    Sizes = new[] { "One Size" },
                    Thumbnail = "~/Assets/images/editorial/look-duffle-man.jpg",
                    Colors = new[] { "Đen Tuyền", "Nâu Da Đậm" },
                    Description = "Thiết kế túi trống du lịch tối giản cao cấp với chất da microfiber chống thấm bền bỉ, sức chứa gọn gàng cho chuyến công tác hoặc du lịch cuối tuần."
                },
                new CatalogProductDef
                {
                    CategorySlug = "phu-kien",
                    ProductName = "Túi Đeo Vai Da Mềm Mini Minimal — BLACKPINK Chic",
                    Price = 520000, SalePrice = 419000, IsFeatured = false, DefaultStock = 18,
                    Sizes = new[] { "One Size" },
                    Thumbnail = "~/Assets/images/editorial/look-mini-bag.jpg",
                    Colors = new[] { "Nâu Caramel", "Đen Bóng", "Trắng Ngà" },
                    Description = "Thiết kế túi da mềm dáng gọn tối giản lấy cảm hứng thời trang Seoul, dễ kết hợp từ outfit monochrome tối giản đến tiệc tối."
                }
            };
        }
    }
}
