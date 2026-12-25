<%@ Page Title="Giỏ hàng" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Cart.aspx.cs" Inherits="NovaShop.Cart" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-10">
        <div class="flex items-end justify-between border-b border-neutral-200 pb-4 mb-8">
            <h1 class="font-serif text-3xl tracking-wide">Giỏ hàng</h1>
            <a href="<%: ResolveUrl("~/Products.aspx") %>" class="text-[11px] uppercase tracking-widest font-medium text-neutral-500 hover:text-neutral-900 transition">Tiếp tục mua sắm</a>
        </div>

        <asp:Panel ID="pnlMessage" runat="server" Visible="false" aria-live="polite" CssClass="mb-6 border px-4 py-3 text-sm">
            <asp:Literal ID="litMessage" runat="server" />
        </asp:Panel>

        <!-- GIỎ HÀNG TRỐNG -->
        <asp:Panel ID="pnlEmpty" runat="server" Visible="false">
            <div class="py-20 text-center">
                <p class="font-serif text-2xl mb-2">Giỏ hàng đang trống</p>
                <p class="text-sm text-neutral-500 mb-6">Hãy khám phá bộ sưu tập mới nhất của NOVA.VN.</p>
                <a href="<%: ResolveUrl("~/Products.aspx") %>" class="inline-block bg-neutral-900 px-6 py-3 text-xs font-semibold uppercase tracking-widest text-white hover:bg-neutral-800 transition">Xem sản phẩm</a>
            </div>
        </asp:Panel>

        <!-- DANH SÁCH MÓN TRONG GIỎ -->
        <asp:Panel ID="pnlCart" runat="server" Visible="false">
            <div class="grid grid-cols-1 lg:grid-cols-3 gap-10">
                <div class="lg:col-span-2">
                    <div class="hidden sm:grid grid-cols-12 gap-4 pb-3 border-b border-neutral-200 text-[11px] uppercase tracking-widest text-neutral-500">
                        <span class="col-span-6">Sản phẩm</span>
                        <span class="col-span-2 text-center">Số lượng</span>
                        <span class="col-span-2 text-right">Đơn giá</span>
                        <span class="col-span-2 text-right">Thành tiền</span>
                    </div>

                    <asp:Repeater ID="rptItems" runat="server" OnItemCommand="rptItems_ItemCommand">
                        <ItemTemplate>
                            <div class="grid grid-cols-12 gap-4 py-5 border-b border-neutral-200 items-center">
                                <div class="col-span-12 sm:col-span-6 flex gap-4">
                                    <a href='<%# ResolveUrl("~/ProductDetail.aspx?id=") + Eval("ProductID") %>' class="block w-20 shrink-0">
                                        <img src='<%# Eval("Thumbnail") %>' alt='<%# Eval("ProductName") %>' class="w-20 aspect-[3/4] object-cover bg-neutral-100" loading="lazy" />
                                    </a>
                                    <div class="min-w-0">
                                        <a href='<%# ResolveUrl("~/ProductDetail.aspx?id=") + Eval("ProductID") %>' class="block text-sm font-medium hover:text-neutral-600 transition line-clamp-2"><%# Eval("ProductName") %></a>
                                        <p class="mt-1 text-xs text-neutral-500">Màu: <%# Eval("ColorName") %> &middot; Size: <%# Eval("SizeName") %></p>
                                        <asp:LinkButton ID="btnRemove" runat="server" CommandName="Remove" CommandArgument='<%# Eval("VariantID") %>' CausesValidation="false" CssClass="mt-3 inline-block text-[11px] uppercase tracking-widest text-neutral-400 hover:text-red-600 transition">Xóa</asp:LinkButton>
                                    </div>
                                </div>
                                <div class="col-span-6 sm:col-span-2 flex items-center gap-2 sm:justify-center">
                                    <asp:TextBox ID="txtQty" runat="server" TextMode="Number" Text='<%# Eval("Quantity") %>' min="1" CssClass="w-16 border border-neutral-300 px-2 py-1.5 text-sm text-center focus:outline-none focus:border-neutral-900 transition" />
                                    <asp:LinkButton ID="btnUpdate" runat="server" CommandName="Update" CommandArgument='<%# Eval("VariantID") %>' CausesValidation="false" CssClass="text-[11px] uppercase tracking-widest text-neutral-500 hover:text-neutral-900 transition">Cập nhật</asp:LinkButton>
                                </div>
                                <div class="col-span-3 sm:col-span-2 text-right text-sm text-neutral-500"><%# Eval("UnitPrice", "{0:N0}₫") %></div>
                                <div class="col-span-3 sm:col-span-2 text-right text-sm font-semibold"><%# Eval("LineTotal", "{0:N0}₫") %></div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>

                <aside class="lg:col-span-1">
                    <div class="border border-neutral-200 p-6 lg:sticky lg:top-28">
                        <h2 class="font-serif text-xl mb-4">Tóm tắt đơn hàng</h2>
                        <dl class="space-y-3 text-sm">
                            <div class="flex justify-between"><dt class="text-neutral-500">Số lượng</dt><dd><asp:Literal ID="litItemCount" runat="server" /></dd></div>
                            <div class="flex justify-between"><dt class="text-neutral-500">Tạm tính</dt><dd><asp:Literal ID="litSubtotal" runat="server" /></dd></div>
                            <div class="flex justify-between"><dt class="text-neutral-500">Vận chuyển</dt><dd class="text-neutral-500">Miễn phí</dd></div>
                        </dl>
                        <div class="flex justify-between border-t border-neutral-200 mt-4 pt-4 text-base font-semibold">
                            <span>Tổng cộng</span>
                            <span><asp:Literal ID="litTotal" runat="server" /></span>
                        </div>
                        <asp:Button ID="btnCheckout" runat="server" Text="Tiến hành thanh toán" OnClick="btnCheckout_Click" CssClass="mt-6 w-full bg-neutral-900 px-6 py-3 text-xs font-semibold uppercase tracking-widest text-white hover:bg-neutral-800 transition" />
                        <asp:Button ID="btnClearCart" runat="server" Text="Xóa toàn bộ giỏ hàng" OnClick="btnClearCart_Click" OnClientClick="return confirm('Bạn chắc chắn muốn xóa toàn bộ giỏ hàng?');" CssClass="mt-3 w-full border border-neutral-300 px-6 py-3 text-xs font-semibold uppercase tracking-widest text-neutral-700 hover:bg-neutral-100 transition" />
                    </div>
                </aside>
            </div>
        </asp:Panel>
    </div>
</asp:Content>
