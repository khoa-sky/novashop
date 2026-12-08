<%@ Page Title="Quản lý Đơn hàng" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Orders.aspx.cs" Inherits="NovaShop.Admin.Orders" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="max-w-7xl mx-auto">
        <header class="mb-8 border-b border-neutral-200 pb-6">
            <p class="text-xs font-semibold uppercase tracking-widest text-neutral-500">NOVA.VN · Đơn hàng</p>
            <h1 class="mt-2 text-3xl font-serif font-semibold tracking-wide text-neutral-950">Quản lý đơn hàng</h1>
            <p class="mt-2 max-w-2xl text-sm leading-6 text-neutral-600">Lọc theo trạng thái, tìm theo mã đơn / tên / SĐT khách hàng, xem chi tiết món và cập nhật trạng thái (hủy đơn tự động hoàn kho, khôi phục từ hủy sẽ trừ lại kho).</p>
        </header>

        <section aria-labelledby="orderFilterHeading" class="mb-6 border border-neutral-200 bg-white p-5">
            <h2 id="orderFilterHeading" class="text-lg font-semibold text-neutral-950">Tìm kiếm &amp; lọc đơn hàng</h2>
            <asp:Panel ID="pnlOrderFilter" runat="server" DefaultButton="btnFilterOrders" CssClass="mt-4 grid grid-cols-1 gap-4 md:grid-cols-12 md:items-end">
                <div class="md:col-span-5">
                    <asp:Label ID="lblSearchOrder" runat="server" AssociatedControlID="txtSearchOrder" CssClass="mb-1 block text-sm font-medium" Text="Tìm nhanh" />
                    <asp:TextBox ID="txtSearchOrder" runat="server" CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm transition focus:border-neutral-900 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900" MaxLength="100" AutoCompleteType="Disabled" Placeholder="Mã đơn (#1), tên khách hoặc số điện thoại…" />
                </div>
                <div class="md:col-span-4">
                    <asp:Label ID="lblOrderStatusFilter" runat="server" AssociatedControlID="ddlOrderStatusFilter" CssClass="mb-1 block text-sm font-medium" Text="Trạng thái" />
                    <asp:DropDownList ID="ddlOrderStatusFilter" runat="server" CssClass="w-full border border-neutral-300 bg-white px-3.5 py-2.5 text-sm transition focus:border-neutral-900 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900" AutoPostBack="true" OnSelectedIndexChanged="ddlOrderStatusFilter_SelectedIndexChanged">
                        <asp:ListItem Value="">Tất cả trạng thái</asp:ListItem>
                        <asp:ListItem Value="Pending">Chờ xử lý</asp:ListItem>
                        <asp:ListItem Value="Shipping">Đang giao hàng</asp:ListItem>
                        <asp:ListItem Value="Completed">Hoàn thành</asp:ListItem>
                        <asp:ListItem Value="Cancelled">Đã hủy</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="md:col-span-3 flex flex-wrap gap-2">
                    <asp:Button ID="btnFilterOrders" runat="server" Text="Lọc" OnClick="btnFilterOrders_Click" CausesValidation="false" CssClass="flex-1 cursor-pointer bg-neutral-900 px-4 py-2.5 text-xs font-semibold uppercase tracking-widest text-white transition hover:bg-neutral-800 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2" />
                    <asp:Button ID="btnClearOrderFilters" runat="server" Text="Xóa lọc" OnClick="btnClearOrderFilters_Click" CausesValidation="false" CssClass="cursor-pointer border border-neutral-300 px-4 py-2.5 text-xs font-semibold uppercase tracking-widest text-neutral-700 transition hover:bg-neutral-100 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2" />
                </div>
            </asp:Panel>
        </section>

        <asp:Label ID="lblOrderMessage" runat="server" Visible="false" CssClass="mb-5 block border p-3.5 text-sm" aria-live="polite" />

        <section aria-labelledby="orderListHeading" class="border border-neutral-200 bg-white">
            <div class="border-b border-neutral-200 p-5">
                <h2 id="orderListHeading" class="text-lg font-semibold text-neutral-950">Danh sách đơn hàng</h2>
                <p class="text-sm text-neutral-600">Hiển thị <span class="font-semibold tabular-nums text-neutral-950"><asp:Literal ID="litOrderCount" runat="server" /></span> đơn hàng (mới nhất trước).</p>
            </div>
            <div class="space-y-4 p-5">
                <asp:Repeater ID="rptOrders" runat="server" OnItemDataBound="rptOrders_ItemDataBound" OnItemCommand="rptOrders_ItemCommand">
                    <ItemTemplate>
                        <article class="border border-neutral-200 bg-white">
                            <div class="flex flex-col gap-3 border-b border-neutral-200 bg-neutral-50 p-4 lg:flex-row lg:items-start lg:justify-between">
                                <div class="min-w-0">
                                    <h3 class="font-semibold text-neutral-950 tabular-nums">Đơn #<%# Eval("OrderID") %></h3>
                                    <p class="mt-1 text-sm text-neutral-600 tabular-nums"><%# FormatDateTime(Eval("OrderDate")) %></p>
                                    <p class="mt-2 text-base font-semibold tabular-nums text-neutral-950"><%# FormatMoney(Eval("TotalAmount")) %></p>
                                </div>
                                <div class="min-w-0">
                                    <p class="font-medium break-words text-neutral-950"><%# Encode(Eval("CustomerName")) %></p>
                                    <p class="text-sm text-neutral-600 tabular-nums"><%# Encode(Eval("CustomerPhone")) %></p>
                                    <p class="mt-1 max-w-md text-sm text-neutral-600 break-words"><%# Encode(Eval("ShippingAddress")) %></p>
                                </div>
                                <div class="shrink-0">
                                    <span class="<%# OrderStatusBadgeClass(Eval("OrderStatus")) %>"><%# Encode(Eval("StatusVietnamese")) %></span>
                                </div>
                            </div>

                            <div class="p-4">
                                <details>
                                    <summary class="cursor-pointer select-none text-sm font-semibold text-neutral-950 hover:underline">Xem chi tiết các món (<%# Eval("OrderDetails.Count") %>)</summary>
                                    <div class="mt-3 overflow-x-auto">
                                        <table class="w-full text-left text-sm">
                                            <caption class="sr-only">Chi tiết đơn hàng <%# Eval("OrderID") %></caption>
                                            <thead class="bg-neutral-50 text-xs uppercase tracking-wider text-neutral-500">
                                                <tr>
                                                    <th scope="col" class="px-3 py-2">Sản phẩm</th>
                                                    <th scope="col" class="px-3 py-2">Màu / Size</th>
                                                    <th scope="col" class="px-3 py-2">SKU</th>
                                                    <th scope="col" class="px-3 py-2 text-right">SL</th>
                                                    <th scope="col" class="px-3 py-2 text-right">Đơn giá</th>
                                                    <th scope="col" class="px-3 py-2 text-right">Thành tiền</th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                                <asp:Repeater ID="rptOrderDetails" runat="server" DataSource='<%# Eval("OrderDetails") %>'>
                                                    <ItemTemplate>
                                                        <tr class="border-t border-neutral-200">
                                                            <td class="px-3 py-2 break-words"><%# Encode(Eval("Variant.Product.ProductName")) %></td>
                                                            <td class="px-3 py-2"><%# Encode(Eval("Variant.ColorName")) %> / <%# Encode(Eval("Variant.SizeName")) %></td>
                                                            <td class="px-3 py-2 break-all text-neutral-600"><%# Encode(Eval("Variant.SKU")) %></td>
                                                            <td class="px-3 py-2 text-right tabular-nums"><%# Eval("Quantity") %></td>
                                                            <td class="px-3 py-2 text-right tabular-nums"><%# FormatMoney(Eval("UnitPrice")) %></td>
                                                            <td class="px-3 py-2 text-right font-semibold tabular-nums"><%# FormatMoney(Eval("LineTotal")) %></td>
                                                        </tr>
                                                    </ItemTemplate>
                                                </asp:Repeater>
                                            </tbody>
                                        </table>
                                    </div>
                                </details>

                                <asp:Panel ID="pnlOrderNote" runat="server" Visible='<%# !string.IsNullOrWhiteSpace(Convert.ToString(Eval("Note"))) %>' CssClass="mt-3 border-l-2 border-neutral-300 pl-3 text-sm text-neutral-600 break-words">
                                    Ghi chú: <%# Encode(Eval("Note")) %>
                                </asp:Panel>

                                <div class="mt-4 flex flex-col gap-3 border-t border-neutral-200 pt-4 sm:flex-row sm:items-end">
                                    <div class="w-full sm:max-w-xs">
                                        <asp:Label ID="lblOrderStatusEdit" runat="server" AssociatedControlID="ddlOrderStatusEdit" CssClass="mb-1 block text-sm font-medium" Text="Cập nhật trạng thái" />
                                        <asp:DropDownList ID="ddlOrderStatusEdit" runat="server" CssClass="w-full border border-neutral-300 bg-white px-3.5 py-2.5 text-sm transition focus:border-neutral-900 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900">
                                            <asp:ListItem Value="Pending">Chờ xử lý</asp:ListItem>
                                            <asp:ListItem Value="Shipping">Đang giao hàng</asp:ListItem>
                                            <asp:ListItem Value="Completed">Hoàn thành</asp:ListItem>
                                            <asp:ListItem Value="Cancelled">Đã hủy</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <asp:Button ID="btnUpdateOrderStatus" runat="server" Text="Lưu trạng thái" CommandName="UpdateStatus" CommandArgument='<%# Eval("OrderID") %>' CausesValidation="false" OnClientClick="return confirm('Xác nhận cập nhật trạng thái đơn hàng này? Hủy đơn sẽ tự động hoàn kho.');" CssClass="cursor-pointer bg-neutral-900 px-5 py-2.5 text-xs font-semibold uppercase tracking-widest text-white transition hover:bg-neutral-800 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2" />
                                </div>
                            </div>
                        </article>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <asp:Panel ID="pnlEmptyOrders" runat="server" Visible="false" CssClass="border-t border-neutral-200 p-5 text-sm text-neutral-600">
                Không có đơn hàng nào phù hợp. Hãy đổi điều kiện lọc hoặc chờ khách đặt hàng.
            </asp:Panel>
            <asp:Panel ID="pnlOrderPager" runat="server" Visible="false" CssClass="flex flex-wrap items-center justify-between gap-3 border-t border-neutral-200 bg-neutral-50 px-5 py-3 text-sm">
                <p class="text-xs text-neutral-600 tabular-nums"><asp:Literal ID="litOrderPageInfo" runat="server" /></p>
                <div class="flex items-center gap-2">
                    <asp:Button ID="btnOrderPrev" runat="server" Text="‹ Trang trước" OnClick="btnOrderPrev_Click" CausesValidation="false" CssClass="cursor-pointer border border-neutral-300 bg-white px-3 py-1.5 text-xs font-semibold uppercase tracking-wider text-neutral-800 transition hover:border-neutral-900 disabled:cursor-not-allowed disabled:opacity-40 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900" />
                    <asp:Button ID="btnOrderNext" runat="server" Text="Trang sau ›" OnClick="btnOrderNext_Click" CausesValidation="false" CssClass="cursor-pointer border border-neutral-300 bg-white px-3 py-1.5 text-xs font-semibold uppercase tracking-wider text-neutral-800 transition hover:border-neutral-900 disabled:cursor-not-allowed disabled:opacity-40 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900" />
                </div>
            </asp:Panel>
        </section>
    </div>
</asp:Content>
