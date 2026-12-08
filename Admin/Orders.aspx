<%@ Page Title="Quản lý Đơn hàng" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Orders.aspx.cs" Inherits="NovaShop.Admin.Orders" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="max-w-7xl mx-auto">
        <header class="mb-8 border-b border-neutral-200 pb-6">
            <p class="text-xs font-semibold uppercase tracking-widest text-neutral-500">Sales</p>
            <h1 class="mt-2 text-3xl font-serif font-semibold tracking-wide text-neutral-950">Quản lý đơn hàng</h1>
            <p class="mt-2 max-w-2xl text-sm leading-6 text-neutral-600">Lọc đơn, xem chi tiết và cập nhật trạng thái. Hủy đơn hoàn kho, khôi phục từ hủy sẽ trừ kho lại.</p>
        </header>

        <section aria-labelledby="orderFilterHeading" class="mb-6 border border-neutral-200 bg-white p-5">
            <h2 id="orderFilterHeading" class="text-lg font-semibold text-neutral-950">Lọc đơn hàng</h2>
            <div class="mt-4 grid grid-cols-1 gap-4 md:grid-cols-[minmax(0,1fr)_auto_auto] md:items-end">
                <div>
                    <asp:Label ID="lblOrderStatusFilter" runat="server" AssociatedControlID="ddlOrderStatusFilter" CssClass="mb-1 block text-sm font-medium" Text="Trạng thái" />
                    <asp:DropDownList ID="ddlOrderStatusFilter" runat="server" CssClass="w-full border border-neutral-300 bg-white px-3.5 py-2.5 text-sm transition focus:border-neutral-900 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900" AutoPostBack="true" OnSelectedIndexChanged="ddlOrderStatusFilter_SelectedIndexChanged">
                        <asp:ListItem Value="">Tất cả trạng thái</asp:ListItem>
                        <asp:ListItem Value="Pending">Chờ xử lý</asp:ListItem>
                        <asp:ListItem Value="Shipping">Đang giao hàng</asp:ListItem>
                        <asp:ListItem Value="Completed">Hoàn thành</asp:ListItem>
                        <asp:ListItem Value="Cancelled">Đã hủy</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <asp:Button ID="btnFilterOrders" runat="server" Text="Lọc" OnClick="btnFilterOrders_Click" CausesValidation="false" CssClass="border border-neutral-900 px-5 py-2.5 text-xs font-semibold uppercase tracking-widest text-neutral-950 transition hover:bg-neutral-900 hover:text-white focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2" />
                <asp:Button ID="btnClearOrderFilters" runat="server" Text="Xóa bộ lọc" OnClick="btnClearOrderFilters_Click" CausesValidation="false" CssClass="border border-neutral-300 px-5 py-2.5 text-xs font-semibold uppercase tracking-widest text-neutral-700 transition hover:bg-neutral-100 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2" />
            </div>
        </section>

        <asp:Label ID="lblOrderMessage" runat="server" CssClass="mb-4 block text-sm" aria-live="polite" />
        <section aria-labelledby="orderListHeading" class="border border-neutral-200 bg-white">
            <div class="border-b border-neutral-200 p-5">
                <h2 id="orderListHeading" class="text-lg font-semibold text-neutral-950">Danh sách đơn hàng</h2>
                <p class="text-sm text-neutral-600">Số lượng: <asp:Literal ID="litOrderCount" runat="server" />. Sắp xếp mới nhất trước.</p>
            </div>
            <div class="space-y-4 p-5">
                <asp:Repeater ID="rptOrders" runat="server" OnItemCommand="rptOrders_ItemCommand">
                    <ItemTemplate>
                        <article class="border border-neutral-200 bg-white">
                            <div class="flex flex-col gap-3 border-b border-neutral-200 bg-neutral-50 p-4 lg:flex-row lg:items-start lg:justify-between">
                                <div class="min-w-0">
                                    <h3 class="font-semibold text-neutral-950">Đơn #<%# Eval("OrderID") %></h3>
                                    <p class="mt-1 text-sm text-neutral-600"><%# FormatDateTime(Eval("OrderDate")) %></p>
                                    <p class="mt-2 font-semibold tabular-nums"><%# FormatMoney(Eval("TotalAmount")) %></p>
                                </div>
                                <div class="min-w-0">
                                    <p class="font-medium break-words"><%# Encode(Eval("CustomerName")) %></p>
                                    <p class="text-sm text-neutral-600"><%# Encode(Eval("CustomerPhone")) %></p>
                                    <p class="mt-1 max-w-md text-sm text-neutral-600 break-words"><%# Encode(Eval("ShippingAddress")) %></p>
                                </div>
                                <div class="shrink-0">
                                    <span class="<%# OrderStatusBadgeClass(Eval("OrderStatus")) %>"><%# Encode(Eval("StatusVietnamese")) %></span>
                                </div>
                            </div>

                            <div class="p-4">
                                <details>
                                    <summary class="cursor-pointer text-sm font-semibold text-neutral-950">Xem chi tiết các món (<%# Eval("OrderDetails.Count") %>)</summary>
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

                                <asp:Panel ID="pnlOrderNote" runat="server" Visible='<%# !string.IsNullOrWhiteSpace(Convert.ToString(Eval("Note"))) %>' CssClass="mt-3 text-sm text-neutral-600 break-words">
                                    Ghi chú: <%# Encode(Eval("Note")) %>
                                </asp:Panel>

                                <div class="mt-4 flex flex-col gap-3 border-t border-neutral-200 pt-4 sm:flex-row sm:items-end">
                                    <div class="w-full sm:max-w-xs">
                                        <asp:Label ID="lblOrderStatusEdit" runat="server" AssociatedControlID="ddlOrderStatusEdit" CssClass="mb-1 block text-sm font-medium" Text="Cập nhật trạng thái" />
                                        <asp:DropDownList ID="ddlOrderStatusEdit" runat="server" CssClass="w-full border border-neutral-300 bg-white px-3.5 py-2.5 text-sm transition focus:border-neutral-900 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900" SelectedValue='<%# Eval("OrderStatus") %>'>
                                            <asp:ListItem Value="Pending">Chờ xử lý</asp:ListItem>
                                            <asp:ListItem Value="Shipping">Đang giao hàng</asp:ListItem>
                                            <asp:ListItem Value="Completed">Hoàn thành</asp:ListItem>
                                            <asp:ListItem Value="Cancelled">Đã hủy</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <asp:Button ID="btnUpdateOrderStatus" runat="server" Text="Lưu trạng thái" CommandName="UpdateStatus" CommandArgument='<%# Eval("OrderID") %>' CausesValidation="false" OnClientClick="return confirm('Cập nhật trạng thái đơn hàng này? Hủy đơn sẽ hoàn kho.');" CssClass="bg-neutral-900 px-5 py-2.5 text-xs font-semibold uppercase tracking-widest text-white transition hover:bg-neutral-800 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2" />
                                </div>
                            </div>
                        </article>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <asp:Panel ID="pnlEmptyOrders" runat="server" Visible="false" CssClass="border-t border-neutral-200 p-5 text-sm text-neutral-600">
                Không có đơn hàng phù hợp. Đổi bộ lọc hoặc chờ khách đặt hàng.
            </asp:Panel>
        </section>
    </div>
</asp:Content>
