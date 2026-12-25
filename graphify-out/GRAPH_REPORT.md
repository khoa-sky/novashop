# Graph Report - novashop  (2026-12-25)

## Corpus Check
- 55 files · ~35,486 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 21 file(s) not represented in the graph (top: .aspx 13, (none) 2, .Master 2)
- WARNING: 21 of 78 files seen (27%) have no supported extractor and are missing from this graph entirely. It may look complete while representing only part of the codebase.

## Summary
- 609 nodes · 1291 edges · 30 communities (19 shown, 11 thin omitted)
- Extraction: 90% EXTRACTED · 10% INFERRED · 0% AMBIGUOUS · INFERRED: 128 edges (avg confidence: 0.89)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `e4d6d242`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- Checkout
- ShopDbContext
- Product
- EventArgs
- Rules
- Order
- NovaShop.Models
- 🛍️ NOVA.VN (NovaShop) — Website Bán Quần Áo Thời Trang Hiện Đại
- store.js
- Products
- mssql
- Register
- Frontend Design
- initVariantSelector
- NovaShop
- ProductDetail
- ProductVariant
- MyOrders
- ProductImage
- List
- app.js
- Products
- Category

## God Nodes (most connected - your core abstractions)
1. `ShopDbContext` - 55 edges
2. `Products` - 44 edges
3. `ProductDetail` - 38 edges
4. `ProductVariants` - 36 edges
5. `Product` - 35 edges
6. `Products` - 30 edges
7. `Categories` - 29 edges
8. `Orders` - 29 edges
9. `Order` - 27 edges
10. `NovaShop.Models` - 25 edges

## Surprising Connections (you probably didn't know these)
- `Sơ đồ Tổng quan Tiến độ 8 Giai đoạn` --references--> `ShopDbContext`  [INFERRED]
  docs/02_CAC_GIAI_DOAN_DU_AN.md → Models/ShopDbContext.cs
- `4. Quy chuẩn Code chung` --references--> `ShopDbContext`  [INFERRED]
  docs/03_PHAN_CONG_VA_QUY_TAC_GIT.md → Models/ShopDbContext.cs
- `Các bước chạy dự án` --references--> `ShopDbInitializer`  [INFERRED]
  README.md → Models/ShopDbInitializer.cs
- `6. Định hướng Giao diện Tailwind CSS theo mẫu NOVA.VN` --references--> `Categories`  [INFERRED]
  docs/01_TONG_QUAN_DU_AN.md → Admin/Categories.aspx.cs
- `A. Điểm nhấn thiết kế CSDL cho Shop Quần Áo` --references--> `ProductVariants`  [INFERRED]
  docs/01_TONG_QUAN_DU_AN.md → Admin/ProductVariants.aspx.cs

## Import Cycles
- None detected.

## Communities (30 total, 11 thin omitted)

### Community 0 - "Checkout"
Cohesion: 0.08
Nodes (24): 1. Visual Design System (NOVA.VN Editorial Minimalist Fashion), 2. ASP.NET Web Forms + Tailwind CSS Integration Rules, 3. Calling the Pre-Built `NovaShop.Services` Layer, 4. Helpful Calculated Properties on EF6 Models, ASP.NET Web Forms + Entity Framework 6 + Tailwind CSS (NovaShop Skill), Cart, Checkout, 03. PHÂN CÔNG CÔNG VIỆC (4 THÀNH VIÊN) & QUY TẮC GIT (+16 more)

### Community 1 - "ShopDbContext"
Cohesion: 0.08
Nodes (17): Categories, CategoryListItem, CategoryID, CategoryName, DisplayOrder, IsActive, ProductCount, Slug (+9 more)

### Community 2 - "Product"
Cohesion: 0.12
Nodes (17): Product, Category, CategoryID, CreatedAt, Description, DiscountPercent, EffectivePrice, HasSale (+9 more)

### Community 3 - "EventArgs"
Cohesion: 0.09
Nodes (4): AdminMaster, Orders, CurrentPage, SiteMaster

### Community 4 - "Rules"
Cohesion: 0.07
Nodes (25): Accessibility, Animation, Anti-patterns (flag these), Content & Copy, Content Handling, Dark Mode & Theming, Focus States, Forms (+17 more)

### Community 5 - "Order"
Cohesion: 0.05
Nodes (36): Global, Order, CustomerName, CustomerPhone, Note, OrderDate, OrderDetails, OrderID (+28 more)

### Community 6 - "NovaShop.Models"
Cohesion: 0.16
Nodes (4): NovaShop.Models, NovaShop.Services, NovaShop, NovaShop.Admin

### Community 7 - "🛍️ NOVA.VN (NovaShop) — Website Bán Quần Áo Thời Trang Hiện Đại"
Cohesion: 0.08
Nodes (24): 1. BẮT BUỘC ĐỌC VÀ ÁP DỤNG CÁC SKILL TRONG `.agents/skills/`, 2. BẮT BUỘC TUÂN THỦ PHẠM VI FILE CỦA TỪNG THÀNH VIÊN (CHỐNG XUNG ĐỘT GIT), graphify, 🤖 QUY TẮC BẮT BUỘC CHO AI AGENT TRONG DỰ ÁN NOVA.VN (`AGENTS.md`), 1️⃣ Khách vãng lai (`Guest`), 2️⃣ Khách hàng thành viên (`Customer`), 🛠 2. Kiến trúc Kỹ thuật & Công nghệ sử dụng, 👥 3. Chức năng hệ thống theo 3 Vai trò (+16 more)

### Community 8 - "store.js"
Cohesion: 0.25
Nodes (5): add(), remove(), reset(), save(), toggle()

### Community 9 - "Products"
Cohesion: 0.08
Nodes (15): Products, CurrentPage, ProductListItem, CategoryName, DiscountPercent, EffectivePrice, HasSale, IsActive (+7 more)

### Community 10 - "mssql"
Cohesion: 0.06
Nodes (32): container_name, depends_on, image, ports, profiles, restart, volumes, mssql (+24 more)

### Community 11 - "Register"
Cohesion: 0.14
Nodes (3): Login, Register, AuthService

### Community 12 - "Frontend Design"
Cohesion: 0.29
Nodes (6): Design principles, Frontend Design, Ground your designs in the subject matter, More on writing in design, Process: plan, review against the brief, build, critique, Restraint and self-critique

### Community 14 - "initVariantSelector"
Cohesion: 0.16
Nodes (10): initBackToTop(), initGallerySwitcher(), initSizeGuideModal(), initVariantSelector(), clampQty(), colorHasStock(), getVariantsByColor(), renderColors() (+2 more)

### Community 16 - "ProductDetail"
Cohesion: 0.11
Nodes (14): ProductDetail, CategoryName, CategoryUrl, DiscountPercent, EffectivePrice, HtmlDescription, MainImageUrl, OriginalPrice (+6 more)

### Community 17 - "ProductVariant"
Cohesion: 0.06
Nodes (32): 01. TỔNG QUAN DỰ ÁN & KIẾN TRÚC KỸ THUẬT, 1. Công nghệ sử dụng (Tech Stack đã chốt), 2. Vai trò người dùng & Ma trận Chức năng (MVP vs. Mở rộng), 3. Sơ đồ Use Case Tổng quát, 4. Thiết kế Cơ sở dữ liệu (ERD) & Mô hình Entity Framework 6, 5. Cấu trúc Thư mục Codebase (ASP.NET Web Forms + EF6 + Tailwind), 6. Định hướng Giao diện Tailwind CSS theo mẫu NOVA.VN, A. Ba vai trò trong hệ thống (+24 more)

### Community 19 - "ProductImage"
Cohesion: 0.33
Nodes (6): ProductImage, ImageID, ImageUrl, Product, ProductID, SortOrder

### Community 28 - "Products"
Cohesion: 0.07
Nodes (19): Default, CategoryRevenueItem, BarWidthPercent, CategoryName, Revenue, SharePercent, OrderStatusChartItem, BadgeCss (+11 more)

### Community 29 - "Category"
Cohesion: 0.20
Nodes (9): Category, CategoryID, CategoryName, DisplayOrder, IsActive, ParentCategory, ParentID, Products (+1 more)

## Knowledge Gaps
- **133 isolated node(s):** `VariantID`, `ProductID`, `ProductName`, `Thumbnail`, `ColorName` (+128 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 264 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **11 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `ShopDbContext` connect `ShopDbContext` to `Checkout`, `Product`, `EventArgs`, `Order`, `NovaShop.Models`, `🛍️ NOVA.VN (NovaShop) — Website Bán Quần Áo Thời Trang Hiện Đại`, `Products`, `Register`, `ProductDetail`, `ProductVariant`, `MyOrders`, `ProductImage`, `List`, `Products`, `Category`?**
  _High betweenness centrality (0.145) - this node is a cross-community bridge._
- **Are the 32 inferred relationships involving `ShopDbContext` (e.g. with `Categories.BindCategories()` and `Categories.btnSaveCategory_Click()`) actually correct?**
  _`ShopDbContext` has 32 INFERRED edges - model-reasoned connections that need verification._
- **What connects `VariantID`, `ProductID`, `ProductName` to the rest of the system?**
  _133 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Checkout` be split into smaller, more focused modules?**
  _Cohesion score 0.07878787878787878 - nodes in this community are weakly interconnected._
- **Why does `ProductDetail` connect `ProductDetail` to `Checkout`, `ShopDbContext`, `Product`, `EventArgs`, `NovaShop.Models`, `Register`, `ProductVariant`, `MyOrders`, `List`, `CatalogService.ResolveImageUrl`, `Products`?**
  _High betweenness centrality (0.081) - this node is a cross-community bridge._
- **Are the 6 inferred relationships involving `ProductVariants` (e.g. with `A. Điểm nhấn thiết kế CSDL cho Shop Quần Áo` and `B. Danh sách chức năng chi tiết`) actually correct?**
  _`ProductVariants` has 6 INFERRED edges - model-reasoned connections that need verification._
- **Should `ShopDbContext` be split into smaller, more focused modules?**
  _Cohesion score 0.07918552036199095 - nodes in this community are weakly interconnected._