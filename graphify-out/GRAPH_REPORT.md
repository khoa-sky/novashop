# Graph Report - 8_BTL_ASPX  (2026-12-08)

## Corpus Check
- 54 files · ~28,995 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 20 file(s) not represented in the graph (top: .aspx 13, (none) 2, .Master 2)
- WARNING: 20 of 76 files seen (26%) have no supported extractor and are missing from this graph entirely. It may look complete while representing only part of the codebase.

## Summary
- 483 nodes · 1050 edges · 32 communities (21 shown, 11 thin omitted)
- Extraction: 88% EXTRACTED · 12% INFERRED · 0% AMBIGUOUS · INFERRED: 122 edges (avg confidence: 0.89)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `a5744d3e`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- Checkout
- ShopDbContext
- Product
- Orders
- Rules
- Order
- system
- 🛍️ NOVA.VN (NovaShop) — Website Bán Quần Áo Thời Trang Hiện Đại
- store.js
- EventArgs
- CartItem
- 4. Nội quy Làm việc với Git (Bắt buộc cả 4 người tuân thủ)
- Frontend Design
- NovaShop
- ProductDetail
- Chi tiết từng Giai đoạn
- Categories
- ProductImage
- User
- OrderDetail
- app.js
- Products
- Category
- ProductVariant
- ShopDbInitializer.Seed

## God Nodes (most connected - your core abstractions)
1. `ShopDbContext` - 56 edges
2. `Products` - 34 edges
3. `Product` - 34 edges
4. `ProductVariants` - 31 edges
5. `ProductDetail` - 31 edges
6. `Order` - 27 edges
7. `Categories` - 26 edges
8. `NovaShop.Models` - 24 edges
9. `Orders` - 23 edges
10. `Products` - 21 edges

## Surprising Connections (you probably didn't know these)
- `6. Định hướng Giao diện Tailwind CSS theo mẫu NOVA.VN` --references--> `Categories`  [INFERRED]
  docs/01_TONG_QUAN_DU_AN.md → Admin/Categories.aspx.cs
- `A. Điểm nhấn thiết kế CSDL cho Shop Quần Áo` --references--> `ProductVariants`  [INFERRED]
  docs/01_TONG_QUAN_DU_AN.md → Admin/ProductVariants.aspx.cs
- `Sơ đồ Tổng quan Tiến độ 8 Giai đoạn` --references--> `ShopDbContext`  [INFERRED]
  docs/02_CAC_GIAI_DOAN_DU_AN.md → Models/ShopDbContext.cs
- `Các bước chạy dự án` --references--> `ShopDbInitializer`  [INFERRED]
  README.md → Models/ShopDbInitializer.cs
- `Giai đoạn 2: Thiết kế Cơ sở dữ liệu & Entity Framework 6 (2 - 3 ngày)` --references--> `Categories`  [INFERRED]
  docs/02_CAC_GIAI_DOAN_DU_AN.md → Admin/Categories.aspx.cs

## Import Cycles
- None detected.

## Communities (32 total, 11 thin omitted)

### Community 0 - "Checkout"
Cohesion: 0.08
Nodes (11): AdminMaster, 1. BẮT BUỘC ĐỌC VÀ ÁP DỤNG CÁC SKILL TRONG `.agents/skills/`, 2. BẮT BUỘC TUÂN THỦ PHẠM VI FILE CỦA TỪNG THÀNH VIÊN (CHỐNG XUNG ĐỘT GIT), graphify, 🤖 QUY TẮC BẮT BUỘC CHO AI AGENT TRONG DỰ ÁN NOVA.VN (`AGENTS.md`), 3. Calling the Pre-Built `NovaShop.Services` Layer, Cart, Checkout (+3 more)

### Community 1 - "ShopDbContext"
Cohesion: 0.09
Nodes (18): ProductVariants, 03. PHÂN CÔNG CÔNG VIỆC (4 NGƯỜI) & NGUYÊN TẮC LÀM VIỆC VỚI GIT, 1. Nguyên tắc Chia việc để Không Giẫm Chân Lên Nhau trên Git, 2. Bảng Phân Công Chi Tiết Cho 4 Thành Viên, 3. Sơ đồ Luồng Phối Hợp & Nhánh Git (Git Branching Workflow), 5. Quy chuẩn Code chung cho Cả Nhóm (Coding Conventions), ShopDbContext, Categories (+10 more)

### Community 2 - "Product"
Cohesion: 0.12
Nodes (17): Product, Category, CategoryID, CreatedAt, Description, DiscountPercent, EffectivePrice, HasSale (+9 more)

### Community 3 - "Orders"
Cohesion: 0.10
Nodes (4): Default, Orders, Default, MyOrders

### Community 4 - "Rules"
Cohesion: 0.07
Nodes (25): Accessibility, Animation, Anti-patterns (flag these), Content & Copy, Content Handling, Dark Mode & Theming, Focus States, Forms (+17 more)

### Community 5 - "Order"
Cohesion: 0.14
Nodes (14): Order, CustomerName, CustomerPhone, Note, OrderDate, OrderDetails, OrderID, OrderStatus (+6 more)

### Community 6 - "system"
Cohesion: 0.16
Nodes (4): NovaShop.Models, NovaShop.Services, NovaShop, NovaShop.Admin

### Community 7 - "🛍️ NOVA.VN (NovaShop) — Website Bán Quần Áo Thời Trang Hiện Đại"
Cohesion: 0.12
Nodes (16): 1️⃣ Khách vãng lai (`Guest`), 2️⃣ Khách hàng thành viên (`Customer`), 👥 3. Chức năng hệ thống theo 3 Vai trò, 3️⃣ Quản trị viên (`Admin`), 🗄 4. Thiết kế Cơ sở dữ liệu (Chuẩn 3NF - 7 Bảng), 📂 5. Cấu trúc Thư mục Codebase, 🚀 6. Hướng dẫn Cài đặt & Chạy Dự án (Quick Start), 🌿 8. Hướng dẫn Chia nhánh Git & Quy trình làm việc nhóm (+8 more)

### Community 8 - "store.js"
Cohesion: 0.25
Nodes (5): add(), remove(), reset(), save(), toggle()

### Community 9 - "EventArgs"
Cohesion: 0.11
Nodes (5): Products, Login, ErrorMessage, Register, ErrorMessage

### Community 10 - "CartItem"
Cohesion: 0.12
Nodes (15): 1. Visual Design System (NOVA.VN Editorial Minimalist Fashion), 2. ASP.NET Web Forms + Tailwind CSS Integration Rules, 4. Helpful Calculated Properties on EF6 Models, ASP.NET Web Forms + Entity Framework 6 + Tailwind CSS (NovaShop Skill), CartItem, ColorName, LineTotal, MaxStock (+7 more)

### Community 11 - "4. Nội quy Làm việc với Git (Bắt buộc cả 4 người tuân thủ)"
Cohesion: 0.40
Nodes (5): 4. Nội quy Làm việc với Git (Bắt buộc cả 4 người tuân thủ), Quy tắc 1: Cấu trúc Nhánh (Branches), Quy tắc 2: Ranh giới File ("Ai được sửa cái gì?"), Quy tắc 3: File `.gitignore` bắt buộc phải có, Quy tắc 4: Quy trình 5 bước mỗi ngày khi ngồi vào code

### Community 12 - "Frontend Design"
Cohesion: 0.29
Nodes (6): Design principles, Frontend Design, Ground your designs in the subject matter, More on writing in design, Process: plan, review against the brief, build, critique, Restraint and self-critique

### Community 16 - "ProductDetail"
Cohesion: 0.12
Nodes (10): ProductDetail, CategoryName, CategoryUrl, DiscountPercent, EffectivePrice, HtmlDescription, MainImageUrl, OriginalPrice (+2 more)

### Community 17 - "Chi tiết từng Giai đoạn"
Cohesion: 0.08
Nodes (22): 01. TỔNG QUAN DỰ ÁN & KIẾN TRÚC KỸ THUẬT, 1. Công nghệ sử dụng (Tech Stack đã chốt), 2. Vai trò người dùng & Ma trận Chức năng (MVP vs. Mở rộng), 3. Sơ đồ Use Case Tổng quát, 4. Thiết kế Cơ sở dữ liệu (ERD) & Mô hình Entity Framework 6, 5. Cấu trúc Thư mục Codebase (ASP.NET Web Forms + EF6 + Tailwind), 6. Định hướng Giao diện Tailwind CSS theo mẫu NOVA.VN, A. Ba vai trò trong hệ thống (+14 more)

### Community 18 - "Categories"
Cohesion: 0.13
Nodes (8): Categories, CategoryListItem, CategoryID, CategoryName, DisplayOrder, IsActive, ProductCount, Slug

### Community 19 - "ProductImage"
Cohesion: 0.33
Nodes (6): ProductImage, ImageID, ImageUrl, Product, ProductID, SortOrder

### Community 20 - "User"
Cohesion: 0.17
Nodes (11): User, Address, CreatedAt, Email, FullName, IsActive, Orders, PasswordHash (+3 more)

### Community 21 - "OrderDetail"
Cohesion: 0.18
Nodes (9): OrderDetail, LineTotal, Order, OrderDetailID, OrderID, Quantity, UnitPrice, Variant (+1 more)

### Community 29 - "Category"
Cohesion: 0.20
Nodes (9): Category, CategoryID, CategoryName, DisplayOrder, IsActive, ParentCategory, ParentID, Products (+1 more)

### Community 30 - "ProductVariant"
Cohesion: 0.20
Nodes (10): ProductVariant, ColorName, DisplayLabel, OrderDetails, Product, ProductID, SizeName, SKU (+2 more)

## Knowledge Gaps
- **103 isolated node(s):** `CategoryID`, `CategoryName`, `Slug`, `DisplayOrder`, `IsActive` (+98 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 198 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **11 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `ShopDbContext` connect `ShopDbContext` to `Checkout`, `Product`, `Orders`, `Order`, `system`, `EventArgs`, `ProductDetail`, `Chi tiết từng Giai đoạn`, `Categories`, `ProductImage`, `User`, `OrderDetail`, `Category`, `ProductVariant`, `ShopDbInitializer.Seed`?**
  _High betweenness centrality (0.188) - this node is a cross-community bridge._
- **Are the 34 inferred relationships involving `ShopDbContext` (e.g. with `Categories.BindCategories()` and `Categories.btnSaveCategory_Click()`) actually correct?**
  _`ShopDbContext` has 34 INFERRED edges - model-reasoned connections that need verification._
- **What connects `CategoryID`, `CategoryName`, `Slug` to the rest of the system?**
  _103 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Checkout` be split into smaller, more focused modules?**
  _Cohesion score 0.0783744557329463 - nodes in this community are weakly interconnected._
- **Why does `Product` connect `Product` to `ShopDbContext`, `Order`, `system`, `EventArgs`, `CartItem`, `ProductDetail`, `ProductImage`, `User`, `OrderDetail`, `Category`, `ProductVariant`, `ShopDbInitializer.Seed`?**
  _High betweenness centrality (0.093) - this node is a cross-community bridge._
- **Are the 4 inferred relationships involving `Product` (e.g. with `Products.btnSaveProduct_Click()` and `4. Helpful Calculated Properties on EF6 Models`) actually correct?**
  _`Product` has 4 INFERRED edges - model-reasoned connections that need verification._
- **Should `ShopDbContext` be split into smaller, more focused modules?**
  _Cohesion score 0.09061224489795919 - nodes in this community are weakly interconnected._