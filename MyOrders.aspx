<%@ Page Title="Tài khoản &amp; Đơn hàng của tôi" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MyOrders.aspx.cs" Inherits="NovaShop.MyOrders" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="max-w-5xl mx-auto px-4 sm:px-6 lg:px-8 py-10 lg:py-12">

        <!-- THẺ HỒ SƠ THÀNH VIÊN & THỐNG KÊ MUA SẮM -->
        <section aria-label="Tổng quan tài khoản" class="border border-neutral-200 bg-white mb-8">
            <div class="p-6 sm:p-8 flex flex-col gap-6 lg:flex-row lg:items-center lg:justify-between border-b border-neutral-200">
                <div class="flex items-start sm:items-center gap-4 sm:gap-5">
                    <div class="w-14 h-14 sm:w-16 sm:h-16 shrink-0 bg-neutral-900 text-white flex items-center justify-center font-serif text-xl sm:text-2xl tracking-wider select-none" aria-hidden="true">
                        <asp:Literal ID="litAvatarInitials" runat="server" />
                    </div>
                    <div class="min-w-0">
                        <p class="text-[11px] uppercase tracking-[0.2em] font-medium text-neutral-500">NOVA.VN &middot; Tài khoản khách hàng</p>
                        <div class="mt-1 flex flex-wrap items-center gap-2.5">
                            <h1 class="font-serif text-2xl sm:text-3xl tracking-wide text-neutral-900 truncate">
                                <asp:Literal ID="litAccountFullName" runat="server" />
                            </h1>
                            <asp:Literal ID="litTierBadge" runat="server" />
                        </div>
                        <p class="mt-1.5 text-xs sm:text-sm text-neutral-600 flex flex-wrap items-center gap-x-3 gap-y-1">
                            <span class="truncate"><asp:Literal ID="litAccountEmail" runat="server" /></span>
                            <span class="text-neutral-300" aria-hidden="true">&bull;</span>
                            <span class="tabular-nums">Tham gia từ <asp:Literal ID="litAccountJoinDate" runat="server" /></span>
                        </p>
                    </div>
                </div>

                <div class="flex flex-col sm:items-end gap-2 lg:max-w-xs w-full">
                    <div class="w-full">
                        <p class="text-xs text-neutral-600 sm:text-right"><asp:Literal ID="litTierProgressNote" runat="server" /></p>
                        <div class="mt-1.5 h-1.5 w-full bg-neutral-100 overflow-hidden">
                            <asp:Literal ID="litTierProgressBar" runat="server" />
                        </div>
                    </div>
                    <a href="<%: ResolveUrl("~/Products.aspx") %>"
                        class="mt-1 inline-flex items-center justify-center border border-neutral-900 text-neutral-900 hover:bg-neutral-900 hover:text-white px-5 py-2 text-[11px] font-semibold uppercase tracking-widest transition focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2">
                        Tiếp tục mua sắm
                    </a>
                </div>
            </div>

            <!-- 4 CHỈ SỐ CÁ NHÂN -->
            <div class="grid grid-cols-2 lg:grid-cols-4 divide-y lg:divide-y-0 divide-x divide-neutral-200 bg-neutral-50/50">
                <div class="px-5 py-4">
                    <p class="text-[11px] uppercase tracking-wider text-neutral-500">Tổng đơn đã đặt</p>
                    <p class="mt-1 text-xl font-semibold text-neutral-900 tabular-nums"><asp:Literal ID="litStatTotalOrders" runat="server" /></p>
                </div>
                <div class="px-5 py-4">
                    <p class="text-[11px] uppercase tracking-wider text-neutral-500">Đang xử lý / Giao</p>
                    <p class="mt-1 text-xl font-semibold text-neutral-900 tabular-nums"><asp:Literal ID="litStatActiveOrders" runat="server" /></p>
                </div>
                <div class="px-5 py-4">
                    <p class="text-[11px] uppercase tracking-wider text-neutral-500">Đơn hoàn thành</p>
                    <p class="mt-1 text-xl font-semibold text-neutral-900 tabular-nums"><asp:Literal ID="litStatCompletedOrders" runat="server" /></p>
                </div>
                <div class="px-5 py-4">
                    <p class="text-[11px] uppercase tracking-wider text-neutral-500">Chi tiêu tích lũy</p>
                    <p class="mt-1 text-xl font-semibold text-neutral-900 tabular-nums"><asp:Literal ID="litStatTotalSpend" runat="server" /></p>
                </div>
            </div>
        </section>

        <!-- THANH ĐIỀU HƯỚNG 3 KHU VỰC TÀI KHOẢN -->
        <nav aria-label="Điều hướng tài khoản" class="mb-8 border-b border-neutral-200 flex items-center gap-6 sm:gap-8 overflow-x-auto whitespace-nowrap">
            <asp:Literal ID="litAccountTabs" runat="server" />
        </nav>

        <!-- ================================================================ -->
        <!-- KHU VỰC 1: LỊCH SỬ MUA HÀNG (?tab=orders)                        -->
        <!-- ================================================================ -->
        <asp:Panel ID="pnlTabOrders" runat="server">
            <!-- BỘ LỌC TRẠNG THÁI + TÌM KIẾM NHANH TRONG ĐƠN -->
            <div class="mb-6 flex flex-col gap-4 lg:flex-row lg:items-end lg:justify-between border-b border-neutral-200 pb-4">
                <nav aria-label="Lọc đơn hàng theo trạng thái" class="flex items-center gap-5 overflow-x-auto whitespace-nowrap">
                    <asp:Literal ID="litStatusTabs" runat="server" />
                </nav>

                <asp:Panel ID="pnlOrderSearch" runat="server" DefaultButton="btnSearchOrders" CssClass="flex items-center gap-2 shrink-0">
                    <label for="<%: txtOrderSearch.ClientID %>" class="sr-only">Tìm theo mã đơn hoặc tên sản phẩm</label>
                    <asp:TextBox ID="txtOrderSearch" runat="server" MaxLength="80"
                        placeholder="Tìm mã đơn (#1) hoặc tên SP…"
                        CssClass="w-full sm:w-60 border border-neutral-300 bg-white px-3 py-2 text-xs text-neutral-900 placeholder:text-neutral-400 focus:border-neutral-900 focus:outline-none" />
                    <asp:Button ID="btnSearchOrders" runat="server" Text="Tìm" OnClick="btnSearchOrders_Click" CausesValidation="false"
                        CssClass="cursor-pointer bg-neutral-900 text-white hover:bg-neutral-800 px-4 py-2 text-xs font-semibold uppercase tracking-wider transition focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2" />
                    <asp:LinkButton ID="btnClearOrderSearch" runat="server" Visible="false" OnClick="btnClearOrderSearch_Click" CausesValidation="false"
                        CssClass="cursor-pointer border border-neutral-300 text-neutral-700 hover:border-neutral-900 hover:text-neutral-900 px-3 py-2 text-xs font-medium transition focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900">
                        Xóa lọc
                    </asp:LinkButton>
                </asp:Panel>
            </div>

            <!-- THÔNG BÁO KẾT QUẢ HỦY ĐƠN / MUA LẠI -->
            <asp:Panel ID="pnlFeedback" runat="server" Visible="false" aria-live="polite" CssClass="mb-6 border px-4 py-3.5 text-sm">
                <asp:Literal ID="litFeedback" runat="server" />
            </asp:Panel>

            <!-- TRẠNG THÁI TRỐNG -->
            <asp:Panel ID="pnlEmptyOrders" runat="server" Visible="false" CssClass="border border-dashed border-neutral-300 bg-neutral-50/60 py-16 px-6 text-center">
                <p class="font-serif text-2xl text-neutral-900"><asp:Literal ID="litEmptyTitle" runat="server" /></p>
                <p class="text-sm text-neutral-600 mt-2 max-w-md mx-auto"><asp:Literal ID="litEmptyDesc" runat="server" /></p>
                <asp:HyperLink ID="lnkEmptyAction" runat="server" NavigateUrl="~/Products.aspx"
                    CssClass="inline-block mt-6 bg-neutral-900 text-white hover:bg-neutral-800 px-6 py-3 text-xs font-semibold uppercase tracking-widest transition focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2">
                    Khám phá sản phẩm
                </asp:HyperLink>
            </asp:Panel>

            <!-- DANH SÁCH ĐƠN HÀNG -->
            <div class="space-y-6">
                <asp:Repeater ID="rptOrders" runat="server" OnItemDataBound="rptOrders_ItemDataBound" OnItemCommand="rptOrders_ItemCommand">
                    <ItemTemplate>
                        <article class="border border-neutral-200 bg-white">
                            <!-- TIÊU ĐỀ ĐƠN -->
                            <div class="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between border-b border-neutral-200 bg-neutral-50 px-5 py-4">
                                <div class="flex flex-wrap items-center gap-x-4 gap-y-1">
                                    <h2 class="text-base font-semibold text-neutral-900 tabular-nums">Đơn hàng #<%# Eval("OrderID") %></h2>
                                    <span class="text-xs text-neutral-500 tabular-nums">Ngày đặt: <%# FormatDateTime(Eval("OrderDate")) %></span>
                                </div>
                                <div class="flex flex-wrap items-center gap-3">
                                    <span class="<%# OrderStatusBadgeClass(Eval("OrderStatus")) %>">
                                        <%# Encode(Eval("StatusVietnamese")) %>
                                    </span>
                                    <span class="text-base font-semibold text-neutral-900 tabular-nums">
                                        <%# FormatMoney(Eval("TotalAmount")) %>
                                    </span>
                                </div>
                            </div>

                            <!-- THANH TIẾN TRÌNH ĐƠN HÀNG TRỰC QUAN 3 BƯỚC -->
                            <div class="px-5 py-3.5 border-b border-neutral-100 bg-white">
                                <%# RenderOrderProgress(Eval("OrderStatus")) %>
                            </div>

                            <!-- THÔNG TIN NGƯỜI NHẬN -->
                            <div class="px-5 py-3.5 border-b border-neutral-100 text-xs sm:text-sm text-neutral-600 flex flex-col gap-1 sm:flex-row sm:flex-wrap sm:items-center sm:gap-x-6">
                                <span><strong class="font-medium text-neutral-900">Người nhận:</strong> <%# Encode(Eval("CustomerName")) %></span>
                                <span class="tabular-nums"><strong class="font-medium text-neutral-900">SĐT:</strong> <%# Encode(Eval("CustomerPhone")) %></span>
                                <span class="break-words"><strong class="font-medium text-neutral-900">Địa chỉ:</strong> <%# Encode(Eval("ShippingAddress")) %></span>
                            </div>

                            <!-- CHI TIẾT SẢN PHẨM TRONG ĐƠN -->
                            <div class="divide-y divide-neutral-100 px-5">
                                <asp:Repeater ID="rptDetails" runat="server">
                                    <ItemTemplate>
                                        <div class="py-4 flex items-center gap-4">
                                            <a href='<%# ResolveUrl("~/ProductDetail.aspx?id=" + Eval("Variant.ProductID")) %>' class="block w-16 shrink-0 bg-neutral-100 overflow-hidden border border-neutral-200">
                                                <img src='<%# ResolveProductImage(Eval("Variant.Product.Thumbnail")) %>'
                                                    alt='<%# Encode(Eval("Variant.Product.ProductName")) %>'
                                                    width="64" height="85" loading="lazy" data-nova-img="1"
                                                    class="w-16 aspect-[3/4] object-cover bg-neutral-100" />
                                            </a>
                                            <div class="min-w-0 flex-1">
                                                <a href='<%# ResolveUrl("~/ProductDetail.aspx?id=" + Eval("Variant.ProductID")) %>'
                                                    class="block text-sm font-medium text-neutral-900 hover:underline line-clamp-2">
                                                    <%# Encode(Eval("Variant.Product.ProductName")) %>
                                                </a>
                                                <p class="mt-1 text-xs text-neutral-500">
                                                    Màu: <%# Encode(Eval("Variant.ColorName")) %> &middot; Size: <%# Encode(Eval("Variant.SizeName")) %>
                                                </p>
                                                <p class="mt-1 text-xs text-neutral-600 tabular-nums">
                                                    <%# FormatMoney(Eval("UnitPrice")) %> &times; <%# Eval("Quantity") %>
                                                </p>
                                            </div>
                                            <div class="text-right shrink-0">
                                                <p class="text-sm font-semibold text-neutral-900 tabular-nums"><%# FormatMoney(Eval("LineTotal")) %></p>
                                            </div>
                                        </div>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>

                            <!-- GHI CHÚ & HÀNH ĐỘNG -->
                            <div class="px-5 py-4 border-t border-neutral-200 bg-neutral-50/50 flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
                                <div class="text-xs text-neutral-600 break-words">
                                    <asp:Panel ID="pnlOrderNote" runat="server" Visible='<%# !string.IsNullOrWhiteSpace(Convert.ToString(Eval("Note"))) %>'>
                                        <span class="font-medium text-neutral-800">Ghi chú:</span> <%# Encode(Eval("Note")) %>
                                    </asp:Panel>
                                </div>
                                <div class="flex flex-wrap items-center justify-between sm:justify-end gap-3">
                                    <div class="text-sm text-neutral-700 tabular-nums mr-1">
                                        Tổng thanh toán: <strong class="text-base font-semibold text-neutral-900"><%# FormatMoney(Eval("TotalAmount")) %></strong>
                                    </div>
                                    <asp:LinkButton ID="btnReorder" runat="server"
                                        CommandName="Reorder"
                                        CommandArgument='<%# Eval("OrderID") %>'
                                        CausesValidation="false"
                                        CssClass="inline-flex items-center justify-center border border-neutral-900 bg-white text-neutral-900 hover:bg-neutral-900 hover:text-white px-4 py-2 text-xs font-semibold uppercase tracking-wider transition focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2">
                                        Mua lại đơn này
                                    </asp:LinkButton>
                                    <asp:LinkButton ID="btnCancel" runat="server"
                                        CommandName="Cancel"
                                        CommandArgument='<%# Eval("OrderID") %>'
                                        CausesValidation="false"
                                        OnClientClick="return confirm('Bạn có chắc chắn muốn hủy đơn hàng này? Số lượng sản phẩm sẽ được hoàn lại kho.');"
                                        CssClass="inline-flex items-center justify-center border border-red-300 bg-red-50 text-red-700 hover:bg-red-600 hover:text-white hover:border-red-600 px-4 py-2 text-xs font-semibold uppercase tracking-wider transition focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-red-600 focus-visible:ring-offset-2">
                                        Hủy đơn hàng
                                    </asp:LinkButton>
                                </div>
                            </div>
                        </article>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </asp:Panel>

        <!-- ================================================================ -->
        <!-- KHU VỰC 2: THÔNG TIN CÁ NHÂN & ĐỊA CHỈ MẶC ĐỊNH (?tab=profile)   -->
        <!-- ================================================================ -->
        <asp:Panel ID="pnlTabProfile" runat="server" Visible="false">
            <asp:Panel ID="pnlProfileFeedback" runat="server" Visible="false" aria-live="polite" CssClass="mb-6 border px-4 py-3.5 text-sm">
                <asp:Label ID="lblProfileMessage" runat="server" />
            </asp:Panel>

            <div class="grid grid-cols-1 lg:grid-cols-12 gap-8 items-start">
                <!-- CỘT TRÁI: THÔNG TIN ĐỊNH DANH (CHỈ ĐỌC) -->
                <aside class="lg:col-span-4 border border-neutral-200 bg-neutral-50/70 p-6 space-y-5">
                    <div>
                        <p class="text-[11px] uppercase tracking-[0.18em] font-semibold text-neutral-500">Định danh tài khoản</p>
                        <h2 class="font-serif text-xl text-neutral-900 mt-1">Hồ sơ NOVA.VN</h2>
                    </div>

                    <dl class="space-y-4 text-sm border-t border-neutral-200 pt-4">
                        <div>
                            <dt class="text-[11px] uppercase tracking-wider text-neutral-500">Email đăng nhập</dt>
                            <dd class="mt-1 font-medium text-neutral-900 break-all"><asp:Literal ID="litProfileEmail" runat="server" /></dd>
                            <dd class="mt-0.5 text-xs text-neutral-500">Email định danh đăng nhập được bảo vệ và không thể tự thay đổi.</dd>
                        </div>
                        <div>
                            <dt class="text-[11px] uppercase tracking-wider text-neutral-500">Vai trò tài khoản</dt>
                            <dd class="mt-1 font-medium text-neutral-900"><asp:Literal ID="litProfileRole" runat="server" /></dd>
                        </div>
                        <div>
                            <dt class="text-[11px] uppercase tracking-wider text-neutral-500">Ngày đăng ký</dt>
                            <dd class="mt-1 font-medium text-neutral-900 tabular-nums"><asp:Literal ID="litProfileCreatedAt" runat="server" /></dd>
                        </div>
                    </dl>
                </aside>

                <!-- CỘT PHẢI: FORM CẬP NHẬT HỒ SƠ & SỔ ĐỊA CHỈ MẶC ĐỊNH -->
                <div class="lg:col-span-8 border border-neutral-200 bg-white p-6 sm:p-8">
                    <div class="border-b border-neutral-100 pb-4 mb-6">
                        <h2 class="font-serif text-2xl text-neutral-900">Thông tin cá nhân &amp; Địa chỉ nhận hàng</h2>
                        <p class="mt-1 text-xs sm:text-sm text-neutral-500">Cập nhật thông tin liên hệ và địa chỉ giao hàng mặc định cho các lần mua sắm tiếp theo.</p>
                    </div>

                    <asp:Panel ID="pnlProfileForm" runat="server" DefaultButton="btnSaveProfile" CssClass="space-y-5">
                        <div>
                            <label for="<%: txtProfileFullName.ClientID %>" class="block text-xs font-semibold uppercase tracking-wider text-neutral-700 mb-2">
                                Họ và tên <span class="text-red-600">*</span>
                            </label>
                            <asp:TextBox ID="txtProfileFullName" runat="server" MaxLength="100" autocomplete="name"
                                placeholder="Nhập họ và tên của bạn"
                                CssClass="w-full border border-neutral-300 bg-white px-4 py-2.5 text-sm text-neutral-900 placeholder:text-neutral-400 focus:border-neutral-900 focus:outline-none" />
                        </div>

                        <div>
                            <label for="<%: txtProfilePhone.ClientID %>" class="block text-xs font-semibold uppercase tracking-wider text-neutral-700 mb-2">
                                Số điện thoại nhận hàng
                            </label>
                            <asp:TextBox ID="txtProfilePhone" runat="server" MaxLength="20" autocomplete="tel"
                                placeholder="VD: 0909 123 456"
                                CssClass="w-full border border-neutral-300 bg-white px-4 py-2.5 text-sm text-neutral-900 placeholder:text-neutral-400 tabular-nums focus:border-neutral-900 focus:outline-none" />
                            <p class="mt-1.5 text-xs text-neutral-500">Nhập từ 9 đến 15 chữ số để nhân viên giao hàng dễ liên hệ.</p>
                        </div>

                        <!-- BẢN ĐỒ GOOGLE MAPS ĐỊNH VỊ VỊ TRÍ GIAO HÀNG -->
                        <div id="novaProfileMapBox" class="border border-neutral-200 bg-neutral-50/60">
                            <div class="px-4 py-3 border-b border-neutral-200 bg-white flex flex-col gap-2.5 sm:flex-row sm:items-center sm:justify-between">
                                <div class="flex items-center gap-2">
                                    <svg xmlns="http://www.w3.org/2000/svg" class="w-4 h-4 text-neutral-900 shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.8" aria-hidden="true">
                                        <path stroke-linecap="round" stroke-linejoin="round" d="M15 10.5a3 3 0 1 1-6 0 3 3 0 0 1 6 0Z" />
                                        <path stroke-linecap="round" stroke-linejoin="round" d="M19.5 10.5c0 7.142-7.5 11.25-7.5 11.25S4.5 17.642 4.5 10.5a7.5 7.5 0 1 1 15 0Z" />
                                    </svg>
                                    <span class="text-xs font-semibold uppercase tracking-wider text-neutral-800">Bản đồ vị trí giao hàng (Google Maps)</span>
                                </div>
                                <div class="flex flex-wrap items-center gap-2">
                                    <button type="button" id="novaBtnLocateMe"
                                        class="inline-flex items-center gap-1.5 bg-neutral-900 text-white hover:bg-neutral-800 px-3 py-1.5 text-[11px] font-semibold uppercase tracking-wider cursor-pointer transition focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-1">
                                        <svg xmlns="http://www.w3.org/2000/svg" class="w-3.5 h-3.5" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2" aria-hidden="true">
                                            <path stroke-linecap="round" stroke-linejoin="round" d="M12 3v2.25M12 18.75V21M3 12h2.25M18.75 12H21M12 8.25a3.75 3.75 0 1 0 0 7.5 3.75 3.75 0 0 0 0-7.5Z" />
                                        </svg>
                                        <span>Lấy vị trí hiện tại</span>
                                    </button>
                                    <button type="button" id="novaBtnSyncAddressMap"
                                        class="inline-flex items-center gap-1 border border-neutral-300 bg-white text-neutral-700 hover:border-neutral-900 hover:text-neutral-900 px-3 py-1.5 text-[11px] font-medium uppercase tracking-wider cursor-pointer transition focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900">
                                        Định vị theo địa chỉ
                                    </button>
                                </div>
                            </div>

                            <div id="novaMapStatus" aria-live="polite" class="px-4 py-2 text-xs text-neutral-600 border-b border-neutral-100 bg-neutral-50">
                                Bấm <strong>Lấy vị trí hiện tại</strong> để định vị GPS trên Google Maps và tự động điền địa chỉ nhận hàng.
                            </div>

                            <div class="relative w-full h-56 sm:h-64 bg-neutral-100">
                                <iframe id="novaGoogleMapFrame"
                                    title="Bản đồ Google Maps vị trí giao hàng"
                                    src="about:blank"
                                    loading="lazy"
                                    referrerpolicy="no-referrer-when-downgrade"
                                    class="w-full h-full border-0"></iframe>
                            </div>

                            <div class="px-4 py-2 bg-white border-t border-neutral-200 flex flex-wrap items-center justify-between gap-2 text-[11px] text-neutral-500">
                                <span id="novaMapCoords" class="tabular-nums truncate">Đang hiển thị bản đồ giao hàng</span>
                                <a id="novaOpenExternalMap" href="https://www.google.com/maps" target="_blank" rel="noopener noreferrer"
                                    class="font-semibold uppercase tracking-wider text-neutral-800 hover:text-red-600 underline underline-offset-4">
                                    Mở trên Google Maps &nearr;
                                </a>
                            </div>
                        </div>

                        <div>
                            <label for="<%: txtProfileAddress.ClientID %>" class="block text-xs font-semibold uppercase tracking-wider text-neutral-700 mb-2">
                                Địa chỉ giao hàng mặc định
                            </label>
                            <asp:TextBox ID="txtProfileAddress" runat="server" TextMode="MultiLine" Rows="3" MaxLength="300" autocomplete="street-address"
                                placeholder="Số nhà, tên đường, phường/xã, quận/huyện, tỉnh/thành phố…"
                                CssClass="w-full border border-neutral-300 bg-white px-4 py-2.5 text-sm text-neutral-900 placeholder:text-neutral-400 focus:border-neutral-900 focus:outline-none" />
                            <p class="mt-1.5 text-xs text-neutral-500">Thông tin này sẽ được tự động điền sẵn khi bạn tiến hành Thanh toán đơn hàng.</p>
                        </div>

                        <div class="pt-3 flex flex-wrap items-center gap-3">
                            <asp:Button ID="btnSaveProfile" runat="server" Text="Lưu thay đổi" OnClick="btnSaveProfile_Click" CausesValidation="false"
                                CssClass="cursor-pointer bg-neutral-900 text-white hover:bg-neutral-800 px-7 py-3 text-xs font-semibold uppercase tracking-widest transition focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2" />
                            <a href="<%: ResolveUrl("~/MyOrders.aspx?tab=orders") %>"
                                class="inline-flex items-center justify-center border border-neutral-300 text-neutral-700 hover:border-neutral-900 hover:text-neutral-900 px-5 py-3 text-xs font-semibold uppercase tracking-widest transition focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900">
                                Quay lại đơn hàng
                            </a>
                        </div>
                    </asp:Panel>
                </div>
            </div>
        </asp:Panel>

        <!-- ================================================================ -->
        <!-- KHU VỰC 3: ĐỔI MẬT KHẨU & BẢO MẬT (?tab=password)               -->
        <!-- ================================================================ -->
        <asp:Panel ID="pnlTabPassword" runat="server" Visible="false">
            <asp:Panel ID="pnlPasswordFeedback" runat="server" Visible="false" aria-live="polite" CssClass="mb-6 border px-4 py-3.5 text-sm">
                <asp:Label ID="lblPasswordMessage" runat="server" />
            </asp:Panel>

            <div class="grid grid-cols-1 lg:grid-cols-12 gap-8 items-start">
                <!-- GỢI Ý BẢO MẬT -->
                <aside class="lg:col-span-4 border border-neutral-200 bg-neutral-50/70 p-6 space-y-4">
                    <div>
                        <p class="text-[11px] uppercase tracking-[0.18em] font-semibold text-neutral-500">An toàn tài khoản</p>
                        <h2 class="font-serif text-xl text-neutral-900 mt-1">Khuyến nghị mật khẩu</h2>
                    </div>
                    <ul class="space-y-2.5 text-xs sm:text-sm text-neutral-600 border-t border-neutral-200 pt-4 list-disc pl-4">
                        <li>Sử dụng tối thiểu 6 ký tự (khuyến nghị từ 8 ký tự trở lên).</li>
                        <li>Kết hợp chữ hoa, chữ thường, chữ số hoặc ký tự đặc biệt để tăng độ an toàn.</li>
                        <li>Không sử dụng lại mật khẩu cũ hoặc chia sẻ mật khẩu với người khác.</li>
                    </ul>
                </aside>

                <!-- FORM ĐỔI MẬT KHẨU -->
                <div class="lg:col-span-8 border border-neutral-200 bg-white p-6 sm:p-8">
                    <div class="border-b border-neutral-100 pb-4 mb-6">
                        <h2 class="font-serif text-2xl text-neutral-900">Đổi mật khẩu đăng nhập</h2>
                        <p class="mt-1 text-xs sm:text-sm text-neutral-500">Xác nhận mật khẩu hiện tại trước khi thiết lập mật khẩu mới cho tài khoản NOVA.VN.</p>
                    </div>

                    <asp:Panel ID="pnlPasswordForm" runat="server" DefaultButton="btnChangePassword" CssClass="space-y-5">
                        <div>
                            <label for="<%: txtCurrentPassword.ClientID %>" class="block text-xs font-semibold uppercase tracking-wider text-neutral-700 mb-2">
                                Mật khẩu hiện tại <span class="text-red-600">*</span>
                            </label>
                            <div class="relative">
                                <asp:TextBox ID="txtCurrentPassword" runat="server" TextMode="Password" MaxLength="100" autocomplete="current-password"
                                    placeholder="Nhập mật khẩu hiện tại"
                                    CssClass="w-full border border-neutral-300 bg-white px-4 py-2.5 pr-16 text-sm text-neutral-900 placeholder:text-neutral-400 focus:border-neutral-900 focus:outline-none" />
                                <button type="button" data-pwd-target="<%: txtCurrentPassword.ClientID %>" aria-label="Hiện mật khẩu hiện tại" aria-pressed="false"
                                    class="nova-pwd-toggle absolute inset-y-0 right-0 px-3.5 text-[11px] font-semibold uppercase tracking-wider text-neutral-500 hover:text-neutral-900 cursor-pointer focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900">
                                    Hiện
                                </button>
                            </div>
                        </div>

                        <div>
                            <label for="<%: txtNewPassword.ClientID %>" class="block text-xs font-semibold uppercase tracking-wider text-neutral-700 mb-2">
                                Mật khẩu mới <span class="text-red-600">*</span>
                            </label>
                            <div class="relative">
                                <asp:TextBox ID="txtNewPassword" runat="server" TextMode="Password" MaxLength="100" autocomplete="new-password"
                                    placeholder="Tối thiểu 6 ký tự"
                                    CssClass="w-full border border-neutral-300 bg-white px-4 py-2.5 pr-16 text-sm text-neutral-900 placeholder:text-neutral-400 focus:border-neutral-900 focus:outline-none" />
                                <button type="button" data-pwd-target="<%: txtNewPassword.ClientID %>" aria-label="Hiện mật khẩu mới" aria-pressed="false"
                                    class="nova-pwd-toggle absolute inset-y-0 right-0 px-3.5 text-[11px] font-semibold uppercase tracking-wider text-neutral-500 hover:text-neutral-900 cursor-pointer focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900">
                                    Hiện
                                </button>
                            </div>
                            <div id="novaProfilePwdStrength" class="mt-2 hidden" aria-live="polite">
                                <div class="flex items-center justify-between text-xs mb-1">
                                    <span class="text-neutral-500">Độ mạnh mật khẩu:</span>
                                    <span id="novaProfilePwdStrengthText" class="font-semibold text-neutral-700"></span>
                                </div>
                                <div class="h-1.5 w-full bg-neutral-100 overflow-hidden">
                                    <div id="novaProfilePwdStrengthBar" class="h-full transition-all duration-200 bg-red-500" style="width: 0%;"></div>
                                </div>
                            </div>
                        </div>

                        <div>
                            <label for="<%: txtConfirmNewPassword.ClientID %>" class="block text-xs font-semibold uppercase tracking-wider text-neutral-700 mb-2">
                                Nhập lại mật khẩu mới <span class="text-red-600">*</span>
                            </label>
                            <div class="relative">
                                <asp:TextBox ID="txtConfirmNewPassword" runat="server" TextMode="Password" MaxLength="100" autocomplete="new-password"
                                    placeholder="Nhập lại giống mật khẩu mới"
                                    CssClass="w-full border border-neutral-300 bg-white px-4 py-2.5 pr-16 text-sm text-neutral-900 placeholder:text-neutral-400 focus:border-neutral-900 focus:outline-none" />
                                <button type="button" data-pwd-target="<%: txtConfirmNewPassword.ClientID %>" aria-label="Hiện xác nhận mật khẩu mới" aria-pressed="false"
                                    class="nova-pwd-toggle absolute inset-y-0 right-0 px-3.5 text-[11px] font-semibold uppercase tracking-wider text-neutral-500 hover:text-neutral-900 cursor-pointer focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900">
                                    Hiện
                                </button>
                            </div>
                        </div>

                        <div class="pt-3 flex flex-wrap items-center gap-3">
                            <asp:Button ID="btnChangePassword" runat="server" Text="Cập nhật mật khẩu" OnClick="btnChangePassword_Click" CausesValidation="false"
                                CssClass="cursor-pointer bg-neutral-900 text-white hover:bg-neutral-800 px-7 py-3 text-xs font-semibold uppercase tracking-widest transition focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2" />
                            <a href="<%: ResolveUrl("~/MyOrders.aspx?tab=profile") %>"
                                class="inline-flex items-center justify-center border border-neutral-300 text-neutral-700 hover:border-neutral-900 hover:text-neutral-900 px-5 py-3 text-xs font-semibold uppercase tracking-widest transition focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900">
                                Về thông tin cá nhân
                            </a>
                        </div>
                    </asp:Panel>
                </div>
            </div>
        </asp:Panel>
    </div>

    <script>
        (function () {
            "use strict";
            var toggleBtns = document.querySelectorAll(".nova-pwd-toggle");
            for (var i = 0; i < toggleBtns.length; i++) {
                (function (btn) {
                    btn.addEventListener("click", function () {
                        var targetId = btn.getAttribute("data-pwd-target");
                        var input = targetId ? document.getElementById(targetId) : null;
                        if (!input) return;
                        var show = input.type === "password";
                        input.type = show ? "text" : "password";
                        btn.textContent = show ? "Ẩn" : "Hiện";
                        btn.setAttribute("aria-pressed", show ? "true" : "false");
                    });
                })(toggleBtns[i]);
            }

            var newPwdInput = document.getElementById("<%: txtNewPassword.ClientID %>");
            var wrap = document.getElementById("novaProfilePwdStrength");
            var bar = document.getElementById("novaProfilePwdStrengthBar");
            var label = document.getElementById("novaProfilePwdStrengthText");
            if (newPwdInput && wrap && bar && label) {
                newPwdInput.addEventListener("input", function () {
                    var val = newPwdInput.value || "";
                    if (!val.length) {
                        wrap.classList.add("hidden");
                        return;
                    }
                    wrap.classList.remove("hidden");
                    var score = 0;
                    if (val.length >= 6) score++;
                    if (val.length >= 10) score++;
                    if (/[A-Z]/.test(val) && /[a-z]/.test(val)) score++;
                    if (/[0-9]/.test(val)) score++;
                    if (/[^A-Za-z0-9]/.test(val)) score++;

                    if (score <= 2) {
                        label.textContent = "Yếu";
                        label.className = "font-semibold text-red-600";
                        bar.className = "h-full transition-all duration-200 bg-red-500";
                        bar.style.width = "33%";
                    } else if (score <= 3) {
                        label.textContent = "Trung bình";
                        label.className = "font-semibold text-amber-600";
                        bar.className = "h-full transition-all duration-200 bg-amber-500";
                        bar.style.width = "66%";
                    } else {
                        label.textContent = "Tốt";
                        label.className = "font-semibold text-emerald-700";
                        bar.className = "h-full transition-all duration-200 bg-emerald-600";
                        bar.style.width = "100%";
                    }
                });
            }
            // GOOGLE MAPS ĐỊNH VỊ VỊ TRÍ GIAO HÀNG TRONG HỒ SƠ CÁ NHÂN
            var mapFrame = document.getElementById("novaGoogleMapFrame");
            var addressInput = document.getElementById("<%: txtProfileAddress.ClientID %>");
            var locateBtn = document.getElementById("novaBtnLocateMe");
            var syncBtn = document.getElementById("novaBtnSyncAddressMap");
            var mapStatus = document.getElementById("novaMapStatus");
            var mapCoords = document.getElementById("novaMapCoords");
            var externalMapLink = document.getElementById("novaOpenExternalMap");

            if (mapFrame && addressInput) {
                var addressTimer = null;

                function setMapStatus(text, tone) {
                    if (!mapStatus) return;
                    mapStatus.textContent = text;
                    if (tone === "success") {
                        mapStatus.className = "px-4 py-2 text-xs text-emerald-800 border-b border-emerald-200 bg-emerald-50";
                    } else if (tone === "error") {
                        mapStatus.className = "px-4 py-2 text-xs text-red-700 border-b border-red-200 bg-red-50";
                    } else {
                        mapStatus.className = "px-4 py-2 text-xs text-neutral-600 border-b border-neutral-100 bg-neutral-50";
                    }
                }

                function updateGoogleMapQuery(query, zoom, caption) {
                    var q = (query || "").trim();
                    var finalQuery = q || "Việt Nam";
                    var z = zoom || (q ? 16 : 6);
                    mapFrame.src = "https://maps.google.com/maps?q=" + encodeURIComponent(finalQuery) + "&hl=vi&z=" + z + "&output=embed";
                    if (externalMapLink) {
                        externalMapLink.href = "https://www.google.com/maps/search/?api=1&query=" + encodeURIComponent(finalQuery);
                    }
                    if (mapCoords) {
                        mapCoords.textContent = caption || (q ? ("Vị trí: " + q) : "Chưa có địa chỉ — hãy bấm Lấy vị trí hiện tại");
                    }
                }

                function formatVietnameseAddress(data) {
                    if (!data) return "";
                    if (data.address) {
                        var a = data.address;
                        var parts = [];
                        var houseRoad = [a.house_number, a.road || a.pedestrian || a.residential].filter(Boolean).join(" ");
                        if (houseRoad) parts.push(houseRoad);
                        var ward = a.suburb || a.quarter || a.neighbourhood || a.village || a.hamlet;
                        if (ward) parts.push(ward);
                        var district = a.city_district || a.county || a.town || a.district;
                        if (district && parts.indexOf(district) === -1) parts.push(district);
                        var city = a.city || a.state || a.province;
                        if (city && parts.indexOf(city) === -1) parts.push(city);
                        if (parts.length > 0) return parts.join(", ");
                    }
                    return data.display_name || "";
                }

                function reverseGeocodeToAddress(lat, lng) {
                    var nomUrl = "https://nominatim.openstreetmap.org/reverse?format=jsonv2&lat=" + encodeURIComponent(lat) + "&lon=" + encodeURIComponent(lng) + "&accept-language=vi";
                    var fallbackUrl = "https://api.bigdatacloud.net/data/reverse-geocode-client?latitude=" + encodeURIComponent(lat) + "&longitude=" + encodeURIComponent(lng) + "&localityLanguage=vi";

                    return fetch(nomUrl, { headers: { "Accept": "application/json" } })
                        .then(function (r) {
                            if (!r.ok) throw new Error("nominatim");
                            return r.json();
                        })
                        .then(function (data) {
                            var addr = formatVietnameseAddress(data);
                            if (addr) return addr;
                            throw new Error("empty");
                        })
                        .catch(function () {
                            return fetch(fallbackUrl)
                                .then(function (r) { return r.json(); })
                                .then(function (d) {
                                    var parts = [];
                                    if (d.locality) parts.push(d.locality);
                                    if (d.city && parts.indexOf(d.city) === -1) parts.push(d.city);
                                    if (d.principalSubdivision && parts.indexOf(d.principalSubdivision) === -1) parts.push(d.principalSubdivision);
                                    if (d.countryName && parts.indexOf(d.countryName) === -1) parts.push(d.countryName);
                                    return parts.join(", ");
                                })
                                .catch(function () { return ""; });
                        });
                }

                // Khởi tạo bản đồ theo địa chỉ đã lưu sẵn của khách
                var initialAddr = (addressInput.value || "").trim();
                updateGoogleMapQuery(initialAddr, initialAddr ? 16 : 6);

                if (syncBtn) {
                    syncBtn.addEventListener("click", function () {
                        var typed = (addressInput.value || "").trim();
                        if (!typed) {
                            setMapStatus("Vui lòng nhập địa chỉ vào ô bên dưới hoặc bấm Lấy vị trí hiện tại.", "error");
                            addressInput.focus();
                            return;
                        }
                        updateGoogleMapQuery(typed, 16, "Đã định vị theo địa chỉ: " + typed);
                        setMapStatus("Đã cập nhật bản đồ Google Maps theo địa chỉ bạn nhập.", "success");
                    });
                }

                addressInput.addEventListener("input", function () {
                    if (addressTimer) clearTimeout(addressTimer);
                    addressTimer = setTimeout(function () {
                        var typed = (addressInput.value || "").trim();
                        if (typed.length >= 4) {
                            updateGoogleMapQuery(typed, 16);
                        }
                    }, 900);
                });

                if (locateBtn) {
                    locateBtn.addEventListener("click", function () {
                        if (!navigator.geolocation) {
                            setMapStatus("Trình duyệt của bạn không hỗ trợ định vị GPS. Vui lòng nhập địa chỉ thủ công.", "error");
                            return;
                        }

                        locateBtn.disabled = true;
                        setMapStatus("Đang lấy tọa độ GPS chính xác từ thiết bị của bạn…", "neutral");

                        navigator.geolocation.getCurrentPosition(
                            function (pos) {
                                var lat = pos.coords.latitude.toFixed(6);
                                var lng = pos.coords.longitude.toFixed(6);
                                var coordQuery = lat + "," + lng;

                                updateGoogleMapQuery(coordQuery, 17, "Tọa độ GPS: " + lat + ", " + lng);
                                setMapStatus("Đã ghim vị trí GPS trên Google Maps. Đang tự động điền tên đường/phường…", "neutral");

                                reverseGeocodeToAddress(lat, lng).then(function (resolvedAddr) {
                                    locateBtn.disabled = false;
                                    if (resolvedAddr) {
                                        var trimmed = resolvedAddr.length > 300 ? resolvedAddr.substring(0, 300) : resolvedAddr;
                                        addressInput.value = trimmed;
                                        setMapStatus("Đã tự động điền địa chỉ từ vị trí GPS — bạn có thể bổ sung số nhà/hẻm rồi bấm Lưu thay đổi.", "success");
                                    } else {
                                        setMapStatus("Đã ghim đúng tọa độ GPS trên bản đồ (" + lat + ", " + lng + "). Bạn hãy kiểm tra hoặc bổ sung chi tiết địa chỉ bên dưới.", "success");
                                    }
                                    addressInput.focus();
                                });
                            },
                            function (err) {
                                locateBtn.disabled = false;
                                if (err && err.code === 1) {
                                    setMapStatus("Bạn đã từ chối quyền truy cập vị trí. Hãy cho phép Location trên thanh địa chỉ trình duyệt hoặc nhập địa chỉ rồi bấm Định vị theo địa chỉ.", "error");
                                } else {
                                    setMapStatus("Không thể lấy tín hiệu GPS lúc này. Bạn có thể gõ địa chỉ bên dưới rồi bấm Định vị theo địa chỉ.", "error");
                                }
                            },
                            {
                                enableHighAccuracy: true,
                                timeout: 10000,
                                maximumAge: 60000
                            }
                        );
                    });
                }
            }
        })();
    </script>
</asp:Content>
