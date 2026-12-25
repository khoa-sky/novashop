# 03. PHÂN CÔNG CÔNG VIỆC (4 THÀNH VIÊN) & QUY TẮC GIT

**Dự án:** Website Bán Quần Áo Thời Trang — **NOVA.VN (`NovaShop`)**  
**Công nghệ:** ASP.NET Web Forms (`.NET Framework 4.7.2`) · Entity Framework 6 · SQL Server (Docker / LocalDB) · Tailwind CSS  
**Nhóm thực hiện (4 người):** **Khoa (Team Lead)** · **Thái** · **Kiệt** · **Kiên**

---

## 1. Bảng Phân Công Toàn Dự Án (Code + Kiểm thử + Báo cáo)

| Thành viên | Vai trò & Nhánh Git | Phần Code phụ trách *(Đã hoàn thành & merge vào `master`)* | Việc tiếp theo (GĐ 7: Test E2E & GĐ 8: Báo cáo) | File sở hữu (File Ownership) |
| :--- | :--- | :--- | :--- | :--- |
| **Khoa**<br>*(Team Lead)* | **Architect & Core/Checkout**<br>`feature/lead-core-checkout` | - CSDL 7 bảng, `Models/*`, `ShopDbInitializer`, `InitShopDB.sql`<br>- `Site.Master`, `Admin/Admin.Master`<br>- `CartService`, `OrderService`<br>- `Cart.aspx`, `Checkout.aspx` (Transaction trừ kho)<br>- Review PR, Merge `master`, tích hợp Graphify & Tracker | - **Test E2E:** Giỏ hàng → Đặt hàng (Transaction trừ kho) → Hủy đơn hoàn kho; fix bug phát sinh ở `Site.Master`, `Cart`, `Checkout`.<br>- **Báo cáo:** Viết phần Tổng quan, Kiến trúc EF6/ERD, Git Flow & tổng hợp bản Word hoàn chỉnh. | `Web.config`, `docker-compose.yml`, `.env.example`, `Global.asax`, `NovaShop.csproj`, `Database/*`, `Models/*`, `Site.Master(.cs)`, `Admin/Admin.Master(.cs)`, `Services/CartService.cs`, `Services/OrderService.cs`, `Cart.aspx(.cs)`, `Checkout.aspx(.cs)` |
| **Thái** | **Storefront & Catalog Dev**<br>`feature/mem2-storefront-catalog` | - `Default.aspx` (Hero, 3 banner, SP nổi bật & mới)<br>- `Products.aspx` (lọc danh mục, sale, tìm kiếm, sắp xếp, phân trang)<br>- `ProductDetail.aspx` (ảnh, chọn Màu/Size, tồn kho, thêm giỏ, SP liên quan)<br>- `Services/CatalogService.cs` | - **Test E2E:** Responsive Mobile/Desktop, lọc danh mục/sale/tìm kiếm/phân trang, xử lý biến thể hết hàng trên `ProductDetail`.<br>- **Báo cáo:** Làm Slide trình chiếu + chụp ảnh màn hình giao diện **Storefront**. | `Services/CatalogService.cs`, `Default.aspx(.cs)`, `Products.aspx(.cs)`, `ProductDetail.aspx(.cs)`, `Assets/css/custom.css`, `Assets/js/main.js` |
| **Kiệt** | **Auth & Customer Portal Dev**<br>`feature/mem3-auth-myorders` | - `Register.aspx` (form, validate trùng email/mật khẩu, băm `SHA-256`)<br>- `Login.aspx` (đăng nhập, `Session["User"]`, điều hướng `returnUrl`/Admin)<br>- `MyOrders.aspx` (lịch sử đơn, chi tiết món, hủy đơn `Pending`)<br>- `Services/AuthService.cs` | - **Test E2E:** Đăng ký trùng email, Đăng nhập, `returnUrl`, chặn tài khoản khách vào `/Admin/*`, xem & hủy đơn `MyOrders`.<br>- **Báo cáo:** Viết phần **Bảo mật (SHA-256, Session, Phân quyền)** + kịch bản demo tài khoản & đơn hàng. | `Services/AuthService.cs`, `Login.aspx(.cs)`, `Register.aspx(.cs)`, `MyOrders.aspx(.cs)` |
| **Kiên** | **Admin Panel & Dashboard Dev**<br>`feature/mem4-admin-panel` | - `Admin/Default.aspx` (4 KPI, cảnh báo sắp hết hàng, 5 đơn mới)<br>- `Admin/Categories.aspx` (CRUD danh mục)<br>- `Admin/Products.aspx` (CRUD SP + upload ảnh)<br>- `Admin/ProductVariants.aspx` (quản lý Màu/Size/tồn kho)<br>- `Admin/Orders.aspx` (lọc & đổi trạng thái đơn) | - **Test E2E:** CRUD Danh mục/SP/Biến thể, upload ảnh vào `Assets/images/products/`, đổi trạng thái đơn & đối chiếu 4 KPI Dashboard.<br>- **Báo cáo:** Viết phần **Phân hệ Quản trị** + chụp ảnh màn hình Dashboard, CRUD & Đơn hàng. | `Admin/Default.aspx(.cs)`, `Admin/Categories.aspx(.cs)`, `Admin/Products.aspx(.cs)`, `Admin/ProductVariants.aspx(.cs)`, `Admin/Orders.aspx(.cs)` |

---

## 2. Sơ đồ Nhánh Git (Git Branching Workflow)

```mermaid
flowchart TD
    Master["master\n(Nhánh trục chính - Khoa kiểm soát & Merge)"]

    B1["feature/lead-core-checkout\n(Khoa - Lead)"]
    B2["feature/mem2-storefront-catalog\n(Thái - Storefront)"]
    B3["feature/mem3-auth-myorders\n(Kiệt - Auth & Đơn hàng)"]
    B4["feature/mem4-admin-panel\n(Kiên - Admin Panel)"]

    Master -->|Tách nhánh| B1
    Master -->|Tách nhánh| B2
    Master -->|Tách nhánh| B3
    Master -->|Tách nhánh| B4

    B1 -->|PR / Merge| Master
    B2 -->|PR / Merge| Master
    B3 -->|PR / Merge| Master
    B4 -->|PR / Merge| Master
```

---

## 3. Quy tắc Git Chống Xung Đột

1. **Ranh giới file tuyệt đối:** Mỗi thành viên chỉ sửa các file thuộc cột *File sở hữu* của mình.
2. **Các file chỉ Khoa (Lead) được sửa:** `Web.config`, `docker-compose.yml`, `NovaShop.sln`, `NovaShop.csproj`, `Models/*`, `Site.Master`, `Admin/Admin.Master`. Nếu Thái / Kiệt / Kiên cần thay đổi, báo Khoa xử lý trên `master` rồi cả nhóm `git pull origin master`.
3. **Quy trình làm việc khi sửa lỗi (GĐ 7):**
   ```powershell
   git checkout <nhanh-cua-minh>
   git pull origin master
   # Code / fix bug -> Build thành công (Ctrl + Shift + B) mới commit
   git status
   git add <cac-file-cua-minh>
   git commit -m "fix(scope): mo ta ngan gon"
   git push origin <nhanh-cua-minh>
   ```
4. **Không đẩy file rác:** `.gitignore` đã chặn `bin/`, `obj/`, `.vs/`, `packages/`, `*.user`.

---

## 4. Quy chuẩn Code chung

- **EF6 (`ShopDbContext`):** Luôn bọc trong khối `using (var db = new ShopDbContext()) { ... }` và ưu tiên gọi hàm trong `Services/*`.
- **UI Tailwind CSS:** Không dùng Bootstrap; giữ thống nhất khung `max-w-7xl mx-auto px-4 sm:px-6 lg:px-8`, nút chính `bg-neutral-900 text-white hover:bg-neutral-700`, nút phụ `border border-neutral-900 text-neutral-900`.
- **Đặt tên Server Controls:** `rpt...` (Repeater), `txt...` (TextBox), `ddl...` (DropDownList), `btn...` (Button/LinkButton), `lbl...` / `lit...` (Label/Literal).
