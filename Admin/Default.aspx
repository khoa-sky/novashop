<%@ Page Title="Dashboard Quản trị" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="NovaShop.Admin.Default" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="max-w-7xl mx-auto">
        <header class="mb-8 border-b border-neutral-200 pb-6 flex flex-col gap-4 sm:flex-row sm:items-end sm:justify-between">
            <div>
                <p class="text-xs font-semibold uppercase tracking-widest text-neutral-500">NOVA.VN · Quản trị</p>
                <h1 class="mt-2 text-3xl font-serif font-semibold tracking-wide text-neutral-950">Tổng quan hệ thống</h1>
                <p class="mt-2 max-w-2xl text-sm leading-6 text-neutral-600">Theo dõi doanh thu, tình trạng đơn hàng, danh mục sản phẩm và cảnh báo tồn kho.</p>
            </div>
            <div class="flex flex-wrap gap-2">
                <a href="<%: ResolveUrl("~/Admin/Products.aspx") %>" class="inline-flex items-center justify-center bg-neutral-900 px-4 py-2.5 text-xs font-semibold uppercase tracking-widest text-white transition hover:bg-neutral-800 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2">Quản lý sản phẩm</a>
                <a href="<%: ResolveUrl("~/Admin/Orders.aspx") %>" class="inline-flex items-center justify-center border border-neutral-900 px-4 py-2.5 text-xs font-semibold uppercase tracking-widest text-neutral-950 transition hover:bg-neutral-900 hover:text-white focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2">Xử lý đơn hàng</a>
            </div>
        </header>

        <section aria-labelledby="kpiHeading" class="mb-8">
            <h2 id="kpiHeading" class="sr-only">Chỉ số chính</h2>
            <div class="grid grid-cols-1 gap-4 sm:grid-cols-2 xl:grid-cols-4">
                <article class="border border-neutral-200 bg-white p-5">
                    <p class="text-xs font-semibold uppercase tracking-widest text-neutral-500">Tổng doanh thu</p>
                    <p class="mt-3 text-2xl font-semibold tabular-nums text-neutral-950">
                        <asp:Literal ID="litTotalRevenue" runat="server" />
                    </p>
                    <p class="mt-1.5 text-xs text-neutral-500">Tính trên các đơn đã hoàn thành</p>
                </article>

                <article class="border border-neutral-200 bg-white p-5">
                    <p class="text-xs font-semibold uppercase tracking-widest text-neutral-500">Tổng số đơn hàng</p>
                    <p class="mt-3 text-2xl font-semibold tabular-nums text-neutral-950">
                        <asp:Literal ID="litTotalOrders" runat="server" />
                    </p>
                    <a href="<%: ResolveUrl("~/Admin/Orders.aspx") %>" class="mt-1.5 inline-block text-xs font-medium text-neutral-600 underline-offset-2 hover:text-neutral-950 hover:underline focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900">Xem tất cả đơn hàng</a>
                </article>

                <article class="border border-amber-200 bg-amber-50/40 p-5">
                    <p class="text-xs font-semibold uppercase tracking-widest text-amber-800">Đơn chờ xử lý</p>
                    <p class="mt-3 text-2xl font-semibold tabular-nums text-amber-950">
                        <asp:Literal ID="litPendingOrders" runat="server" />
                    </p>
                    <a href="<%: ResolveUrl("~/Admin/Orders.aspx?status=Pending") %>" class="mt-1.5 inline-block text-xs font-semibold text-amber-900 underline underline-offset-2 hover:text-neutral-950 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900">Mở danh sách đơn chờ xử lý</a>
                </article>

                <article class="border border-neutral-200 bg-white p-5">
                    <p class="text-xs font-semibold uppercase tracking-widest text-neutral-500">Sản phẩm đang bán</p>
                    <p class="mt-3 text-2xl font-semibold tabular-nums text-neutral-950">
                        <asp:Literal ID="litActiveProducts" runat="server" />
                    </p>
                    <a href="<%: ResolveUrl("~/Admin/Products.aspx") %>" class="mt-1.5 inline-block text-xs font-medium text-neutral-600 underline-offset-2 hover:text-neutral-950 hover:underline focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900">Quản lý danh sách sản phẩm</a>
                </article>
            </div>
        </section>

        <section aria-labelledby="lowStockHeading" class="mb-8 border border-neutral-200 bg-white">
            <div class="flex flex-col gap-3 border-b border-neutral-200 p-5 sm:flex-row sm:items-center sm:justify-between">
                <div>
                    <h2 id="lowStockHeading" class="text-lg font-semibold text-neutral-950">Cảnh báo biến thể sắp hết hàng</h2>
                    <p class="text-sm text-neutral-600">Các biến thể có tồn kho dưới 5 sản phẩm (<span class="font-semibold tabular-nums text-neutral-950"><asp:Literal ID="litLowStockCount" runat="server" /></span> biến thể).</p>
                </div>
                <a href="<%: ResolveUrl("~/Admin/ProductVariants.aspx") %>" class="inline-flex items-center justify-center border border-neutral-900 px-4 py-2 text-xs font-semibold uppercase tracking-widest text-neutral-950 transition hover:bg-neutral-900 hover:text-white focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2">Mở quản lý biến thể</a>
            </div>
            <div class="overflow-x-auto">
                <table class="w-full text-left text-sm">
                    <caption class="sr-only">Biến thể sản phẩm có số lượng tồn kho nhỏ hơn 5</caption>
                    <thead class="bg-neutral-50 text-xs uppercase tracking-wider text-neutral-500">
                        <tr>
                            <th scope="col" class="px-5 py-3">Sản phẩm</th>
                            <th scope="col" class="px-5 py-3">SKU</th>
                            <th scope="col" class="px-5 py-3">Màu / Size</th>
                            <th scope="col" class="px-5 py-3 text-right">Tồn kho</th>
                            <th scope="col" class="px-5 py-3 text-right">Thao tác</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptLowStock" runat="server">
                            <ItemTemplate>
                                <tr class="border-t border-neutral-200">
                                    <td class="px-5 py-3 font-medium text-neutral-950 break-words">
                                        <%# Encode(Eval("Product.ProductName")) %>
                                    </td>
                                    <td class="px-5 py-3 break-all text-neutral-600"><%# Encode(Eval("SKU")) %></td>
                                    <td class="px-5 py-3"><%# Encode(Eval("ColorName")) %> / <%# Encode(Eval("SizeName")) %></td>
                                    <td class="px-5 py-3 text-right tabular-nums">
                                        <span class="<%# Convert.ToInt32(Eval("StockQuantity")) == 0 ? "inline-flex border border-red-300 bg-red-50 px-2 py-0.5 text-xs font-semibold text-red-700" : "inline-flex border border-amber-300 bg-amber-50 px-2 py-0.5 text-xs font-semibold text-amber-800" %>">
                                            <%# Convert.ToInt32(Eval("StockQuantity")) == 0 ? "Hết hàng (0)" : "Còn " + Convert.ToString(Eval("StockQuantity")) %>
                                        </span>
                                    </td>
                                    <td class="px-5 py-3 text-right">
                                        <a class="inline-flex border border-neutral-900 px-3 py-1.5 text-xs font-semibold uppercase tracking-wider text-neutral-950 transition hover:bg-neutral-900 hover:text-white focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2" href="<%# ResolveUrl("~/Admin/ProductVariants.aspx?productId=" + Convert.ToString(Eval("ProductID"))) %>">
                                            Nhập kho
                                        </a>
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </div>
            <asp:Panel ID="pnlEmptyLowStock" runat="server" Visible="false" CssClass="border-t border-neutral-200 p-5 text-sm text-neutral-600">
                Không có biến thể nào dưới 5 sản phẩm. Mức tồn kho hiện đang an toàn.
            </asp:Panel>
        </section>

        <section aria-labelledby="recentOrdersHeading" class="border border-neutral-200 bg-white">
            <div class="flex flex-col gap-3 border-b border-neutral-200 p-5 sm:flex-row sm:items-center sm:justify-between">
                <div>
                    <h2 id="recentOrdersHeading" class="text-lg font-semibold text-neutral-950">5 đơn hàng mới nhất</h2>
                    <p class="text-sm text-neutral-600">Sắp xếp theo thời gian đặt hàng gần nhất.</p>
                </div>
                <a href="<%: ResolveUrl("~/Admin/Orders.aspx") %>" class="inline-flex items-center justify-center border border-neutral-300 px-4 py-2 text-xs font-semibold uppercase tracking-widest text-neutral-700 transition hover:border-neutral-900 hover:text-neutral-950 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2">Xem tất cả đơn</a>
            </div>
            <div class="overflow-x-auto">
                <table class="w-full text-left text-sm">
                    <caption class="sr-only">Năm đơn hàng mới nhất</caption>
                    <thead class="bg-neutral-50 text-xs uppercase tracking-wider text-neutral-500">
                        <tr>
                            <th scope="col" class="px-5 py-3">Mã đơn</th>
                            <th scope="col" class="px-5 py-3">Khách hàng</th>
                            <th scope="col" class="px-5 py-3">Thời gian</th>
                            <th scope="col" class="px-5 py-3 text-right">Tổng tiền</th>
                            <th scope="col" class="px-5 py-3">Trạng thái</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptRecentOrders" runat="server">
                            <ItemTemplate>
                                <tr class="border-t border-neutral-200">
                                    <td class="px-5 py-3 font-medium tabular-nums">
                                        <a href="<%# ResolveUrl("~/Admin/Orders.aspx?status=" + HttpUtility.UrlEncode(Convert.ToString(Eval("OrderStatus")))) %>" class="text-neutral-950 underline-offset-2 hover:underline">#<%# Eval("OrderID") %></a>
                                    </td>
                                    <td class="px-5 py-3">
                                        <p class="font-medium break-words"><%# Encode(Eval("CustomerName")) %></p>
                                        <p class="text-xs text-neutral-500"><%# Encode(Eval("CustomerPhone")) %></p>
                                    </td>
                                    <td class="px-5 py-3 whitespace-nowrap tabular-nums text-neutral-600"><%# FormatDateTime(Eval("OrderDate")) %></td>
                                    <td class="px-5 py-3 text-right font-semibold tabular-nums"><%# FormatMoney(Eval("TotalAmount")) %></td>
                                    <td class="px-5 py-3">
                                        <span class="<%# OrderStatusBadgeClass(Eval("OrderStatus")) %>"><%# Encode(Eval("StatusVietnamese")) %></span>
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </div>
            <asp:Panel ID="pnlEmptyRecentOrders" runat="server" Visible="false" CssClass="border-t border-neutral-200 p-5 text-sm text-neutral-600">
                Chưa có đơn hàng nào. Đơn hàng mới sẽ xuất hiện tại đây.
            </asp:Panel>
        </section>
    </div>
</asp:Content>
