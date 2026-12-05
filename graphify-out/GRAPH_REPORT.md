# Graph Report - 8_BTL_ASPX  (2026-12-05)

## Corpus Check
- 56 files · ~25,102 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 20 file(s) not represented in the graph (top: .aspx 13, (none) 2, .Master 2)
- WARNING: 20 of 78 files seen (26%) have no supported extractor and are missing from this graph entirely. It may look complete while representing only part of the codebase.

## Summary
- 350 nodes · 609 edges · 28 communities (17 shown, 11 thin omitted)
- Extraction: 80% EXTRACTED · 20% INFERRED · 0% AMBIGUOUS · INFERRED: 120 edges (avg confidence: 0.92)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `764f9ff0`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- system
- ShopDbContext
- Product
- Categories
- Rules
- Order
- NovaShop.Models
- 🛍️ NOVA.VN (NovaShop) — Website Bán Quần Áo Thời Trang Hiện Đại
- store.js
- ProductVariants
- CartItem
- 03. PHÂN CÔNG CÔNG VIỆC (4 NGƯỜI) & NGUYÊN TẮC LÀM VIỆC VỚI GIT
- Frontend Design
- NovaShop
- README.md
- 01. TỔNG QUAN DỰ ÁN & KIẾN TRÚC KỸ THUẬT
- Chi tiết từng Giai đoạn
- ProductImage
- 🤖 QUY TẮC BẮT BUỘC CHO AI AGENT TRONG DỰ ÁN NOVA.VN (`AGENTS.md`)
- 🚀 6. Hướng dẫn Cài đặt & Chạy Dự án (Quick Start)
- app.js

## God Nodes (most connected - your core abstractions)
1. `ShopDbContext` - 42 edges
2. `Product` - 32 edges
3. `Order` - 28 edges
4. `User` - 20 edges
5. `Rules` - 18 edges
6. `ProductVariant` - 16 edges
7. `CartItem` - 15 edges
8. `OrderDetail` - 15 edges
9. `NovaShop.Models` - 15 edges
10. `Category` - 14 edges

## Surprising Connections (you probably didn't know these)
- `Sơ đồ Tổng quan Tiến độ 8 Giai đoạn` --references--> `ShopDbContext`  [INFERRED]
  docs/02_CAC_GIAI_DOAN_DU_AN.md → Models/ShopDbContext.cs
- `1. Nguyên tắc Chia việc để Không Giẫm Chân Lên Nhau trên Git` --references--> `ShopDbContext`  [INFERRED]
  docs/03_PHAN_CONG_VA_QUY_TAC_GIT.md → Models/ShopDbContext.cs
- `5. Quy chuẩn Code chung cho Cả Nhóm (Coding Conventions)` --references--> `ShopDbContext`  [INFERRED]
  docs/03_PHAN_CONG_VA_QUY_TAC_GIT.md → Models/ShopDbContext.cs
- `2.1. Hạ tầng Solution, Cấu hình & Kho Git (`100%`)` --references--> `ShopDbContext`  [INFERRED]
  docs/04_HIEN_TRANG_DU_AN.md → Models/ShopDbContext.cs
- `Các bước chạy dự án` --references--> `ShopDbInitializer`  [INFERRED]
  README.md → Models/ShopDbInitializer.cs

## Import Cycles
- None detected.

## Communities (28 total, 11 thin omitted)

### Community 0 - "system"
Cohesion: 0.08
Nodes (15): AdminMaster, Default, Products, Cart, Checkout, NovaShop, NovaShop.Admin, Default (+7 more)

### Community 1 - "ShopDbContext"
Cohesion: 0.10
Nodes (25): 1. BẮT BUỘC ĐỌC VÀ ÁP DỤNG CÁC SKILL TRONG `.agents/skills/`, 3. Calling the Pre-Built `NovaShop.Services` Layer, 04. BÁO CÁO HIỆN TRẠNG DỰ ÁN — NOVA.VN (`NovaShop`), 📊 1. Bảng Tổng Hợp Tiến Độ Theo Giai Đoạn (Roadmap Status), 2.3. Tầng Nghiệp vụ (`Services/*` — `100%`), 👤 3.1. Thành viên 1 — Team Lead / Architect (Nhánh: `feature/lead-core-checkout`), 👤 3.2. Thành viên 2 — Storefront & Catalog Dev (Nhánh: `feature/mem2-storefront-catalog`), 👤 3.3. Thành viên 3 — Auth & Customer Portal Dev (Nhánh: `feature/mem3-auth-myorders`) (+17 more)

### Community 2 - "Product"
Cohesion: 0.06
Nodes (37): Category, CategoryID, CategoryName, DisplayOrder, IsActive, ParentCategory, ParentID, Products (+29 more)

### Community 3 - "Categories"
Cohesion: 0.24
Nodes (8): Categories, Orders, 6. Định hướng Giao diện Tailwind CSS theo mẫu NOVA.VN, Giai đoạn 2: Thiết kế Cơ sở dữ liệu & Entity Framework 6 (2 - 3 ngày), 2.1. Hạ tầng Solution, Cấu hình & Kho Git (`100%`), 2.2. Tầng Dữ liệu & Entity Framework 6 (`Models/*` & `Database/*` — `100%`), ✅ 2. Những Hạng Mục ĐÃ HOÀN THÀNH 100% (Sẵn sàng sử dụng ngay), 🗄 4. Thiết kế Cơ sở dữ liệu (Chuẩn 3NF - 7 Bảng)

### Community 4 - "Rules"
Cohesion: 0.07
Nodes (25): Accessibility, Animation, Anti-patterns (flag these), Content & Copy, Content Handling, Dark Mode & Theming, Focus States, Forms (+17 more)

### Community 5 - "Order"
Cohesion: 0.06
Nodes (33): Order, CustomerName, CustomerPhone, Note, OrderDate, OrderDetails, OrderID, OrderStatus (+25 more)

### Community 7 - "🛍️ NOVA.VN (NovaShop) — Website Bán Quần Áo Thời Trang Hiện Đại"
Cohesion: 0.18
Nodes (11): 1️⃣ Khách vãng lai (`Guest`), 2️⃣ Khách hàng thành viên (`Customer`), 👥 3. Chức năng hệ thống theo 3 Vai trò, 3️⃣ Quản trị viên (`Admin`), 📂 5. Cấu trúc Thư mục Codebase, 🌿 8. Hướng dẫn Chia nhánh Git & Quy trình làm việc nhóm, 📚 9. Tài liệu Chi tiết trong thư mục `docs/`, A. Sơ đồ Nhánh (Branches) đã được tạo sẵn trên Repository (+3 more)

### Community 8 - "store.js"
Cohesion: 0.25
Nodes (5): add(), remove(), reset(), save(), toggle()

### Community 9 - "ProductVariants"
Cohesion: 0.29
Nodes (6): ProductVariants, 4. Thiết kế Cơ sở dữ liệu (ERD) & Mô hình Entity Framework 6, A. Điểm nhấn thiết kế CSDL cho Shop Quần Áo, B. Sơ đồ ERD (Chuẩn 3NF), Giai đoạn 5: Phát triển Phân hệ Người dùng (1 - 1.5 tuần), ✨ 1. Giới thiệu hệ thống & Điểm nổi bật

### Community 10 - "CartItem"
Cohesion: 0.12
Nodes (15): 1. Visual Design System (NOVA.VN Editorial Minimalist Fashion), 2. ASP.NET Web Forms + Tailwind CSS Integration Rules, 4. Helpful Calculated Properties on EF6 Models, ASP.NET Web Forms + Entity Framework 6 + Tailwind CSS (NovaShop Skill), CartItem, ColorName, LineTotal, MaxStock (+7 more)

### Community 11 - "03. PHÂN CÔNG CÔNG VIỆC (4 NGƯỜI) & NGUYÊN TẮC LÀM VIỆC VỚI GIT"
Cohesion: 0.20
Nodes (10): 03. PHÂN CÔNG CÔNG VIỆC (4 NGƯỜI) & NGUYÊN TẮC LÀM VIỆC VỚI GIT, 1. Nguyên tắc Chia việc để Không Giẫm Chân Lên Nhau trên Git, 2. Bảng Phân Công Chi Tiết Cho 4 Thành Viên, 3. Sơ đồ Luồng Phối Hợp & Nhánh Git (Git Branching Workflow), 4. Nội quy Làm việc với Git (Bắt buộc cả 4 người tuân thủ), 5. Quy chuẩn Code chung cho Cả Nhóm (Coding Conventions), Quy tắc 1: Cấu trúc Nhánh (Branches), Quy tắc 2: Ranh giới File ("Ai được sửa cái gì?") (+2 more)

### Community 12 - "Frontend Design"
Cohesion: 0.29
Nodes (6): Design principles, Frontend Design, Ground your designs in the subject matter, More on writing in design, Process: plan, review against the brief, build, critique, Restraint and self-critique

### Community 17 - "01. TỔNG QUAN DỰ ÁN & KIẾN TRÚC KỸ THUẬT"
Cohesion: 0.29
Nodes (7): 01. TỔNG QUAN DỰ ÁN & KIẾN TRÚC KỸ THUẬT, 1. Công nghệ sử dụng (Tech Stack đã chốt), 2. Vai trò người dùng & Ma trận Chức năng (MVP vs. Mở rộng), 3. Sơ đồ Use Case Tổng quát, 5. Cấu trúc Thư mục Codebase (ASP.NET Web Forms + EF6 + Tailwind), A. Ba vai trò trong hệ thống, B. Danh sách chức năng chi tiết

### Community 18 - "Chi tiết từng Giai đoạn"
Cohesion: 0.29
Nodes (7): Chi tiết từng Giai đoạn, Giai đoạn 1: Phân tích yêu cầu và phạm vi (2 - 3 ngày), Giai đoạn 3: Thiết kế Giao diện với Tailwind CSS (3 - 4 ngày), Giai đoạn 4: Dựng Khung Dự án (Base Project) & Đẩy lên Git (1 - 2 ngày), Giai đoạn 6: Phát triển Phân hệ Admin (4 - 6 ngày, chạy song song GĐ 5), Giai đoạn 7: Kiểm thử tích hợp & Sửa lỗi (3 - 4 ngày), Giai đoạn 8: Hoàn thiện Báo cáo, Slide & Bảo vệ (3 - 5 ngày)

### Community 19 - "ProductImage"
Cohesion: 0.33
Nodes (6): ProductImage, ImageID, ImageUrl, Product, ProductID, SortOrder

### Community 20 - "🤖 QUY TẮC BẮT BUỘC CHO AI AGENT TRONG DỰ ÁN NOVA.VN (`AGENTS.md`)"
Cohesion: 0.50
Nodes (3): 2. BẮT BUỘC TUÂN THỦ PHẠM VI FILE CỦA TỪNG THÀNH VIÊN (CHỐNG XUNG ĐỘT GIT), graphify, 🤖 QUY TẮC BẮT BUỘC CHO AI AGENT TRONG DỰ ÁN NOVA.VN (`AGENTS.md`)

### Community 21 - "🚀 6. Hướng dẫn Cài đặt & Chạy Dự án (Quick Start)"
Cohesion: 0.50
Nodes (4): 🚀 6. Hướng dẫn Cài đặt & Chạy Dự án (Quick Start), Các bước chạy dự án, 🔑 Tài khoản mẫu có sẵn (Seed Data), Yêu cầu môi trường

## Knowledge Gaps
- **86 isolated node(s):** `Categories`, `OrderDetails`, `Orders`, `ProductImages`, `Products` (+81 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 168 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **11 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `ShopDbContext` connect `ShopDbContext` to `Product`, `Categories`, `Order`, `NovaShop.Models`, `03. PHÂN CÔNG CÔNG VIỆC (4 NGƯỜI) & NGUYÊN TẮC LÀM VIỆC VỚI GIT`, `README.md`, `ProductImage`?**
  _High betweenness centrality (0.183) - this node is a cross-community bridge._
- **Are the 21 inferred relationships involving `ShopDbContext` (e.g. with `Sơ đồ Tổng quan Tiến độ 8 Giai đoạn` and `1. Nguyên tắc Chia việc để Không Giẫm Chân Lên Nhau trên Git`) actually correct?**
  _`ShopDbContext` has 21 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Categories`, `OrderDetails`, `Orders` to the rest of the system?**
  _86 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `system` be split into smaller, more focused modules?**
  _Cohesion score 0.08081632653061224 - nodes in this community are weakly interconnected._
- **Why does `Order` connect `Order` to `ShopDbContext`, `Product`, `NovaShop.Models`, `ProductVariants`, `CartItem`, `03. PHÂN CÔNG CÔNG VIỆC (4 NGƯỜI) & NGUYÊN TẮC LÀM VIỆC VỚI GIT`, `01. TỔNG QUAN DỰ ÁN & KIẾN TRÚC KỸ THUẬT`?**
  _High betweenness centrality (0.121) - this node is a cross-community bridge._
- **Are the 3 inferred relationships involving `Product` (e.g. with `4. Helpful Calculated Properties on EF6 Models` and `ShopDbInitializer.Seed()`) actually correct?**
  _`Product` has 3 INFERRED edges - model-reasoned connections that need verification._
- **Should `ShopDbContext` be split into smaller, more focused modules?**
  _Cohesion score 0.09502262443438914 - nodes in this community are weakly interconnected._