window.NOVA_DATA = {
  phases: [
    { code: "GĐ 1", name: "Phân tích yêu cầu", pct: 100 },
    { code: "GĐ 2", name: "CSDL & EF6", pct: 100 },
    { code: "GĐ 3", name: "Khung Tailwind", pct: 100 },
    { code: "GĐ 4", name: "Services & Git", pct: 100 },
    { code: "GĐ 5", name: "UI Người dùng", pct: 100 },
    { code: "GĐ 6", name: "UI Admin", pct: 100 },
    { code: "GĐ 7", name: "Kiểm thử E2E", pct: 25 },
    { code: "GĐ 8", name: "Báo cáo & Bảo vệ", pct: 0 }
  ],

  members: [
    {
      id: "Khoa",
      name: "Khoa · Lead",
      branch: "feature/lead-core-checkout",
      files: ["Site.Master", "Admin.Master", "Cart.aspx", "Checkout.aspx", "Models/*", "OrderService.cs"]
    },
    {
      id: "Thái",
      name: "Thái · Storefront",
      branch: "feature/mem2-storefront-catalog",
      files: ["Default.aspx", "Products.aspx", "ProductDetail.aspx", "CatalogService.cs", "custom.css"]
    },
    {
      id: "Kiệt",
      name: "Kiệt · Auth",
      branch: "feature/mem3-auth-myorders",
      files: ["Login.aspx", "Register.aspx", "MyOrders.aspx", "AuthService.cs"]
    },
    {
      id: "Kiên",
      name: "Kiên · Admin",
      branch: "feature/mem4-admin-panel",
      files: ["Admin/Default.aspx", "Admin/Categories.aspx", "Admin/Products.aspx", "Admin/ProductVariants.aspx", "Admin/Orders.aspx"]
    }
  ],

  defaultTodos: [
    { id: "t1",  text: "CSDL 7 bảng + Seed 20 SP / 240 biến thể", owner: "Khoa", done: true },
    { id: "t2",  text: "4 lớp Service (Auth, Catalog, Cart, Order)", owner: "Khoa", done: true },
    { id: "t3",  text: "Site.Master: menu động + badge giỏ hàng + user", owner: "Khoa", done: true },
    { id: "t4",  text: "Admin.Master: chặn phân quyền + đăng xuất", owner: "Khoa", done: true },
    { id: "t5",  text: "Cart.aspx: danh sách, sửa SL, xóa món", owner: "Khoa", done: true },
    { id: "t6",  text: "Checkout.aspx: form đặt hàng + Transaction", owner: "Khoa", done: true },

    { id: "t7",  text: "Default.aspx: Hero, 3 banner, SP nổi bật & mới", owner: "Thái", done: true },
    { id: "t8",  text: "Products.aspx: lọc danh mục, sale, tìm kiếm, phân trang", owner: "Thái", done: true },
    { id: "t9",  text: "ProductDetail.aspx: chọn màu/size, thêm giỏ, SP liên quan", owner: "Thái", done: true },

    { id: "t10", text: "Login.aspx: form đăng nhập + điều hướng Role", owner: "Kiệt", done: true },
    { id: "t11", text: "Register.aspx: form đăng ký + validate mật khẩu", owner: "Kiệt", done: true },
    { id: "t12", text: "MyOrders.aspx: lịch sử đơn + hủy đơn Pending", owner: "Kiệt", done: true },

    { id: "t13", text: "Admin/Default.aspx: 4 KPI + cảnh báo sắp hết hàng", owner: "Kiên", done: true },
    { id: "t14", text: "Admin/Categories.aspx: CRUD danh mục", owner: "Kiên", done: true },
    { id: "t15", text: "Admin/Products.aspx: CRUD sản phẩm + upload ảnh", owner: "Kiên", done: true },
    { id: "t16", text: "Admin/ProductVariants.aspx: quản lý màu/size/tồn kho", owner: "Kiên", done: true },
    { id: "t17", text: "Admin/Orders.aspx: lọc & đổi trạng thái đơn", owner: "Kiên", done: true },
    { id: "t18", text: "Merge 5 nhánh vào master + verify MSBuild", owner: "Khoa", done: true },

    { id: "t19", text: "E2E: Giỏ hàng → Đặt hàng Transaction → Trừ kho & Hủy hoàn kho", owner: "Khoa", done: false },
    { id: "t20", text: "E2E: Test responsive mobile + lọc/tìm kiếm/chọn biến thể hết hàng", owner: "Thái", done: false },
    { id: "t21", text: "E2E: Test Đăng ký/Đăng nhập/returnUrl & chặn khách vào /Admin/*", owner: "Kiệt", done: false },
    { id: "t22", text: "E2E: Test CRUD Admin, upload ảnh, cảnh báo tồn kho & KPI Dashboard", owner: "Kiên", done: false },

    { id: "t23", text: "Báo cáo Word: Tổng quan, Kiến trúc EF6/ERD, Git Flow & tổng hợp file", owner: "Khoa", done: false },
    { id: "t24", text: "Slide + chụp ảnh màn hình Storefront (Trang chủ, Lọc, Chi tiết SP)", owner: "Thái", done: false },
    { id: "t25", text: "Báo cáo phần Auth/Bảo mật SHA-256 + kịch bản demo tài khoản & đơn hàng", owner: "Kiệt", done: false },
    { id: "t26", text: "Báo cáo & ảnh màn hình phân hệ Admin (Dashboard, CRUD, Đơn hàng)", owner: "Kiên", done: false }
  ],

  graph: {
    nodes: 483,
    edges: 1050,
    communities: 32,
    htmlPath: "../graphify-out/graph.html"
  }
};

