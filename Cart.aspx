<%@ Page Title="Giỏ hàng" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Cart.aspx.cs" Inherits="NovaShop.Cart" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-10">
        <div class="flex flex-wrap items-end justify-between gap-3 border-b border-neutral-900 pb-4 mb-8">
            <div>
                <p class="text-[11px] uppercase tracking-[0.2em] font-medium text-neutral-500">NOVA.VN · Mua sắm</p>
                <h1 class="font-serif text-3xl lg:text-4xl tracking-wide text-neutral-900 mt-1.5">Giỏ hàng</h1>
            </div>
            <a href="<%: ResolveUrl("~/Products.aspx") %>" class="text-xs uppercase tracking-widest font-medium text-neutral-600 hover:text-neutral-900 transition-colors focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900">
                Tiếp tục mua sắm
            </a>
        </div>

        <asp:Panel ID="pnlMessage" runat="server" Visible="false" aria-live="polite" CssClass="mb-6 border px-4 py-3 text-sm">
            <asp:Literal ID="litMessage" runat="server" />
        </asp:Panel>

        <!-- GIỎ HÀNG TRỐNG -->
        <asp:Panel ID="pnlEmpty" runat="server" Visible="false">
            <div class="py-20 px-4 text-center border border-dashed border-neutral-300 bg-neutral-50/50">
                <p class="font-serif text-2xl text-neutral-900 mb-2">Giỏ hàng của bạn đang trống</p>
                <p class="text-sm text-neutral-500 mb-6">Hãy khám phá bộ sưu tập mới nhất của NOVA.VN và chọn mẫu yêu thích.</p>
                <a href="<%: ResolveUrl("~/Products.aspx") %>" class="inline-block bg-neutral-900 px-6 py-3 text-xs font-semibold uppercase tracking-widest text-white hover:bg-neutral-800 transition-colors focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2">
                    Xem sản phẩm
                </a>
            </div>
        </asp:Panel>

        <!-- DANH SÁCH MÓN TRONG GIỎ -->
        <asp:Panel ID="pnlCart" runat="server" Visible="false">
            <div class="grid grid-cols-1 lg:grid-cols-3 gap-10">
                <div class="lg:col-span-2">
                    <div class="hidden sm:grid grid-cols-12 gap-4 pb-3 border-b border-neutral-200 text-[11px] uppercase tracking-widest text-neutral-500">
                        <span class="col-span-5">Sản phẩm</span>
                        <span class="col-span-3 text-center">Số lượng</span>
                        <span class="col-span-2 text-right">Đơn giá</span>
                        <span class="col-span-2 text-right">Thành tiền</span>
                    </div>

                    <asp:Repeater ID="rptItems" runat="server" OnItemCommand="rptItems_ItemCommand">
                        <ItemTemplate>
                            <div class="grid grid-cols-12 gap-4 py-5 border-b border-neutral-200 items-center">
                                <div class="col-span-12 sm:col-span-5 flex gap-4">
                                    <a href='<%# ResolveUrl("~/ProductDetail.aspx?id=") + Eval("ProductID") %>' class="block w-20 shrink-0 bg-neutral-100 border border-neutral-200 overflow-hidden">
                                        <img src='<%# ResolveProductImage(Eval("Thumbnail")) %>'
                                            alt='<%# Encode(Eval("ProductName")) %>'
                                            width="80" height="107" loading="lazy"
                                            class="w-20 aspect-[3/4] object-cover bg-neutral-100" />
                                    </a>
                                    <div class="min-w-0">
                                        <a href='<%# ResolveUrl("~/ProductDetail.aspx?id=") + Eval("ProductID") %>' class="block text-sm font-medium text-neutral-900 hover:underline transition line-clamp-2">
                                            <%# Encode(Eval("ProductName")) %>
                                        </a>
                                        <p class="mt-1 text-xs text-neutral-500">Màu: <%# Encode(Eval("ColorName")) %> &middot; Size: <%# Encode(Eval("SizeName")) %></p>
                                        <asp:Panel ID="pnlStockHint" runat="server" Visible='<%# Convert.ToInt32(Eval("MaxStock")) > 0 && Convert.ToInt32(Eval("MaxStock")) <= 10 %>' CssClass="mt-1 text-[11px] text-amber-700 tabular-nums">
                                            Còn tối đa <%# Eval("MaxStock") %> sản phẩm
                                        </asp:Panel>
                                        <asp:LinkButton ID="btnRemove" runat="server" CommandName="Remove" CommandArgument='<%# Eval("VariantID") %>' CausesValidation="false" CssClass="mt-2.5 inline-block text-[11px] uppercase tracking-widest text-neutral-400 hover:text-red-600 transition-colors focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-red-600">
                                            Xóa
                                        </asp:LinkButton>
                                    </div>
                                </div>

                                <div class="col-span-6 sm:col-span-3 flex flex-col sm:items-center gap-1.5">
                                    <div class="inline-flex items-stretch border border-neutral-300 bg-white">
                                        <asp:LinkButton ID="btnDecrease" runat="server" CommandName="Decrease" CommandArgument='<%# Eval("VariantID") %>' CausesValidation="false" aria-label="Giảm số lượng"
                                            CssClass="w-8 h-8 flex items-center justify-center text-sm text-neutral-700 hover:bg-neutral-100 transition-colors">
                                            −
                                        </asp:LinkButton>
                                        <asp:TextBox ID="txtQty" runat="server" TextMode="Number" Text='<%# Eval("Quantity") %>' min="1" MaxLength="4" aria-label="Số lượng sản phẩm"
                                            CssClass="w-12 h-8 border-x border-neutral-200 text-sm text-center tabular-nums focus:outline-none focus:bg-neutral-50" />
                                        <asp:LinkButton ID="btnIncrease" runat="server" CommandName="Increase" CommandArgument='<%# Eval("VariantID") %>' CausesValidation="false" aria-label="Tăng số lượng"
                                            CssClass="w-8 h-8 flex items-center justify-center text-sm text-neutral-700 hover:bg-neutral-100 transition-colors">
                                            +
                                        </asp:LinkButton>
                                    </div>
                                    <asp:LinkButton ID="btnUpdate" runat="server" CommandName="Update" CommandArgument='<%# Eval("VariantID") %>' CausesValidation="false" CssClass="text-[11px] uppercase tracking-widest text-neutral-500 hover:text-neutral-900 underline underline-offset-2 transition-colors">
                                        Cập nhật
                                    </asp:LinkButton>
                                </div>

                                <div class="col-span-3 sm:col-span-2 text-right text-sm text-neutral-500 tabular-nums"><%# FormatMoney(Eval("UnitPrice")) %></div>
                                <div class="col-span-3 sm:col-span-2 text-right text-sm font-semibold text-neutral-900 tabular-nums"><%# FormatMoney(Eval("LineTotal")) %></div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>

                <aside class="lg:col-span-1">
                    <div class="border border-neutral-200 bg-white p-6 lg:sticky lg:top-28">
                        <h2 class="font-serif text-xl text-neutral-900 mb-4">Tóm tắt đơn hàng</h2>
                        <dl class="space-y-3 text-sm">
                            <div class="flex justify-between"><dt class="text-neutral-500">Số lượng</dt><dd class="tabular-nums text-neutral-900"><asp:Literal ID="litItemCount" runat="server" /></dd></div>
                            <div class="flex justify-between"><dt class="text-neutral-500">Tạm tính</dt><dd class="tabular-nums text-neutral-900"><asp:Literal ID="litSubtotal" runat="server" /></dd></div>
                            <div class="flex justify-between"><dt class="text-neutral-500">Vận chuyển</dt><dd class="text-emerald-700 font-medium">Miễn phí</dd></div>
                        </dl>
                        <div class="flex justify-between border-t border-neutral-200 mt-4 pt-4 text-base font-semibold text-neutral-900">
                            <span>Tổng cộng</span>
                            <span class="tabular-nums"><asp:Literal ID="litTotal" runat="server" /></span>
                        </div>
                        <asp:Button ID="btnCheckout" runat="server" Text="Tiến hành thanh toán" OnClick="btnCheckout_Click" CssClass="mt-6 w-full cursor-pointer bg-neutral-900 px-6 py-3 text-xs font-semibold uppercase tracking-widest text-white hover:bg-neutral-800 transition-colors focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2" />
                        <asp:Button ID="btnClearCart" runat="server" Text="Xóa toàn bộ giỏ hàng" OnClick="btnClearCart_Click" OnClientClick="return confirm('Bạn chắc chắn muốn xóa toàn bộ giỏ hàng?');" CssClass="mt-3 w-full cursor-pointer border border-neutral-300 px-6 py-3 text-xs font-semibold uppercase tracking-widest text-neutral-700 hover:bg-neutral-100 transition-colors focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2" />
                    </div>
                </aside>
            </div>
        </asp:Panel>
    </div>
</asp:Content>
