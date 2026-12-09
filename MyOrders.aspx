<%@ Page Title="Đơn hàng của tôi" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MyOrders.aspx.cs" Inherits="NovaShop.MyOrders" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="max-w-5xl mx-auto px-4 sm:px-6 lg:px-8 py-10 lg:py-12">

        <!-- ĐẦU TRANG -->
        <header class="border-b border-neutral-900 pb-5 mb-8 flex flex-col gap-3 sm:flex-row sm:items-end sm:justify-between">
            <div>
                <p class="text-[11px] uppercase tracking-[0.2em] font-medium text-neutral-500">NOVA.VN · Tài khoản khách hàng</p>
                <h1 class="font-serif text-3xl lg:text-4xl tracking-wide text-neutral-900 mt-2">Đơn hàng của tôi</h1>
                <p class="text-sm text-neutral-600 mt-1.5"><asp:Literal ID="litOrderSummary" runat="server" /></p>
            </div>
            <a href="<%: ResolveUrl("~/Products.aspx") %>"
                class="inline-flex items-center justify-center border border-neutral-900 text-neutral-900 hover:bg-neutral-900 hover:text-white px-5 py-2.5 text-xs font-semibold uppercase tracking-widest transition focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2">
                Tiếp tục mua sắm
            </a>
        </header>

        <!-- THANH TAB LỌC TRẠNG THÁI ĐƠN HÀNG -->
        <nav aria-label="Lọc đơn hàng theo trạng thái" class="mb-6 border-b border-neutral-200 flex items-center gap-6 overflow-x-auto whitespace-nowrap">
            <asp:Literal ID="litStatusTabs" runat="server" />
        </nav>

        <!-- THÔNG BÁO KẾT QUẢ HỦY ĐƠN -->
        <asp:Panel ID="pnlFeedback" runat="server" Visible="false" aria-live="polite" CssClass="mb-6 border px-4 py-3.5 text-sm">
            <asp:Label ID="lblMessage" runat="server" />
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
                                                width="64" height="85" loading="lazy"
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
                            <div class="flex items-center justify-between sm:justify-end gap-4">
                                <div class="text-sm text-neutral-700 tabular-nums">
                                    Tổng thanh toán: <strong class="text-base font-semibold text-neutral-900"><%# FormatMoney(Eval("TotalAmount")) %></strong>
                                </div>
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
    </div>
</asp:Content>
