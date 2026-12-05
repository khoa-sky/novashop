<%@ Page Title="Dashboard Quản trị" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="NovaShop.Admin.Default" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="max-w-7xl mx-auto">
        <header class="mb-8 border-b border-neutral-200 pb-6">
            <p class="text-xs font-semibold uppercase tracking-widest text-neutral-500">NOVA.VN</p>
            <h1 class="mt-2 text-3xl font-serif font-semibold tracking-wide text-neutral-950">Tổng quan quản trị</h1>
            <p class="mt-2 max-w-2xl text-sm leading-6 text-neutral-600">Doanh thu, đơn hàng, sản phẩm và tồn kho trong một màn hình.</p>
        </header>

        <section aria-labelledby="kpiHeading" class="mb-8">
            <h2 id="kpiHeading" class="sr-only">Chỉ số chính</h2>
            <div class="grid grid-cols-1 gap-4 sm:grid-cols-2 xl:grid-cols-4">
                <article class="border border-neutral-200 bg-white p-5">
                    <p class="text-xs font-semibold uppercase tracking-widest text-neutral-500">Tổng doanh thu</p>
                    <p class="mt-3 text-2xl font-semibold tabular-nums text-neutral-950">
                        <asp:Literal ID="litTotalRevenue" runat="server" />
                    </p>
                    <p class="mt-1 text-xs text-neutral-500">Đơn hàng đã hoàn thành</p>
                </article>
                <article class="border border-neutral-200 bg-white p-5">
                    <p class="text-xs font-semibold uppercase tracking-widest text-neutral-500">Tổng số đơn hàng</p>
                    <p class="mt-3 text-2xl font-semibold tabular-nums text-neutral-950">
                        <asp:Literal ID="litTotalOrders" runat="server" />
                    </p>
                    <p class="mt-1 text-xs text-neutral-500">Tất cả trạng thái</p>
                </article>
                <article class="border border-neutral-200 bg-white p-5">
                    <p class="text-xs font-semibold uppercase tracking-widest text-neutral-500">Đơn chờ xử lý</p>
                    <p class="mt-3 text-2xl font-semibold tabular-nums text-neutral-950">
                        <asp:Literal ID="litPendingOrders" runat="server" />
                    </p>
                    <p class="mt-1 text-xs text-neutral-500">Pending</p>
                </article>
                <article class="border border-neutral-200 bg-white p-5">
                    <p class="text-xs font-semibold uppercase tracking-widest text-neutral-500">Sản phẩm đang bán</p>
                    <p class="mt-3 text-2xl font-semibold tabular-nums text-neutral-950">
                        <asp:Literal ID="litActiveProducts" runat="server" />
                    </p>
                    <p class="mt-1 text-xs text-neutral-500">IsActive = true</p>
                </article>
            </div>
        </section>

        <section aria-labelledby="lowStockHeading" class="mb-8 border border-neutral-200 bg-white">
            <div class="flex flex-col gap-2 border-b border-neutral-200 p-5 sm:flex-row sm:items-center sm:justify-between">
                <div>
                    <h2 id="lowStockHeading" class="text-lg font-semibold text-neutral-950">Biến thể sắp hết hàng</h2>
                    <p class="text-sm text-neutral-600">Tồn kho nhỏ hơn 5. Số lượng: <asp:Literal ID="litLowStockCount" runat="server" />.</p>
                </div>
                <a href="<%: ResolveUrl("~/Admin/ProductVariants.aspx") %>" class="inline-flex items-center justify-center border border-neutral-900 px-4 py-2 text-xs font-semibold uppercase tracking-widest text-neutral-950 transition hover:bg-neutral-900 hover:text-white focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2">Mở biến thể</a>
            </div>
            <div class="overflow-x-auto">
                <table class="w-full text-left text-sm">
                    <caption class="sr-only">Biến thể sản phẩm có số lượng tồn kho nhỏ hơn 5</caption>
                    <thead class="bg-neutral-50 text-xs uppercase tracking-wider text-neutral-500">
                        <tr>
                            <th scope="col" class="px-5 py-3">Sản phẩm</th>
                            <th scope="col" class="px-5 py-3">SKU</th>
                            <th scope="col" class="px-5 py-3">Màu</th>
                            <th scope="col" class="px-5 py-3">Size</th>
                            <th scope="col" class="px-5 py-3 text-right">Tồn kho</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptLowStock" runat="server">
                            <ItemTemplate>
                                <tr class="border-t border-neutral-200">
                                    <td class="px-5 py-3">
                                        <a class="font-medium text-neutral-950 underline-offset-2 hover:underline" href="<%# ResolveUrl("~/Admin/ProductVariants.aspx?productId=" + Convert.ToString(Eval("ProductID"))) %>">
                                            <%# Encode(Eval("Product.ProductName")) %>
                                        </a>
                                    </td>
                                    <td class="px-5 py-3 break-all text-neutral-600"><%# Encode(Eval("SKU")) %></td>
                                    <td class="px-5 py-3"><%# Encode(Eval("ColorName")) %></td>
                                    <td class="px-5 py-3"><%# Encode(Eval("SizeName")) %></td>
                                    <td class="px-5 py-3 text-right font-semibold tabular-nums <%# Eval("StockQuantity").ToString() == "0" ? "text-red-600" : "text-amber-700" %>">
                                        <%# Eval("StockQuantity") %>
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </div>
            <asp:Panel ID="pnlEmptyLowStock" runat="server" Visible="false" CssClass="border-t border-neutral-200 p-5 text-sm text-neutral-600">
                Không có biến thể nào dưới 5 sản phẩm. Tồn kho đang an toàn.
            </asp:Panel>
        </section>

        <section aria-labelledby="recentOrdersHeading" class="border border-neutral-200 bg-white">
            <div class="border-b border-neutral-200 p-5">
                <h2 id="recentOrdersHeading" class="text-lg font-semibold text-neutral-950">5 đơn hàng mới nhất</h2>
                <p class="text-sm text-neutral-600">Theo thời gian đặt hàng giảm dần.</p>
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
                                    <td class="px-5 py-3 font-medium tabular-nums">#<%# Eval("OrderID") %></td>
                                    <td class="px-5 py-3">
                                        <p class="font-medium break-words"><%# Encode(Eval("CustomerName")) %></p>
                                        <p class="text-xs text-neutral-500"><%# Encode(Eval("CustomerPhone")) %></p>
                                    </td>
                                    <td class="px-5 py-3 whitespace-nowrap text-neutral-600"><%# FormatDateTime(Eval("OrderDate")) %></td>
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
                Chưa có đơn hàng. Đơn mới sẽ xuất hiện tại đây.
            </asp:Panel>
        </section>
    </div>
</asp:Content>
