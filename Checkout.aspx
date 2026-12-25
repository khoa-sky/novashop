<%@ Page Title="Thanh toán & Đặt hàng" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Checkout.aspx.cs" Inherits="NovaShop.Checkout" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-10">
        <h1 class="font-serif text-3xl tracking-wide mb-8">Thanh toán</h1>

        <!-- ĐẶT HÀNG THÀNH CÔNG -->
        <asp:Panel ID="pnlSuccess" runat="server" Visible="false">
            <div class="max-w-xl mx-auto border border-neutral-200 p-10 text-center">
                <div class="mx-auto mb-5 flex h-14 w-14 items-center justify-center rounded-full bg-emerald-50 text-emerald-600">
                    <svg xmlns="http://www.w3.org/2000/svg" class="h-7 w-7" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.8" aria-hidden="true">
                        <path stroke-linecap="round" stroke-linejoin="round" d="m4.5 12.75 6 6 9-13.5" />
                    </svg>
                </div>
                <h2 class="font-serif text-2xl mb-2">Đặt hàng thành công</h2>
                <p class="text-sm text-neutral-600">Cảm ơn bạn đã mua sắm tại NOVA.VN. Chúng tôi sẽ liên hệ để xác nhận đơn hàng.</p>
                <p class="mt-4 text-sm">Mã đơn hàng: <span class="font-semibold text-neutral-900">#<asp:Literal ID="litOrderId" runat="server" /></span></p>
                <div class="mt-8 flex flex-col justify-center gap-3 sm:flex-row">
                    <asp:HyperLink ID="lnkViewOrders" runat="server" NavigateUrl="~/MyOrders.aspx" CssClass="bg-neutral-900 px-6 py-3 text-xs font-semibold uppercase tracking-widest text-white hover:bg-neutral-800 transition">Xem đơn hàng của tôi</asp:HyperLink>
                    <a href="<%: ResolveUrl("~/Products.aspx") %>" class="border border-neutral-900 px-6 py-3 text-xs font-semibold uppercase tracking-widest text-neutral-900 hover:bg-neutral-100 transition">Tiếp tục mua sắm</a>
                </div>
            </div>
        </asp:Panel>

        <!-- FORM THANH TOÁN -->
        <asp:Panel ID="pnlCheckout" runat="server">
            <asp:Panel ID="pnlMessage" runat="server" Visible="false" aria-live="polite" CssClass="mb-6 border px-4 py-3 text-sm">
                <asp:Literal ID="litMessage" runat="server" />
            </asp:Panel>

            <div class="grid grid-cols-1 lg:grid-cols-5 gap-10">
                <section class="lg:col-span-3">
                    <h2 class="text-[11px] uppercase tracking-widest font-semibold text-neutral-500 mb-4">Thông tin giao hàng</h2>
                    <div class="space-y-4">
                        <div>
                            <label for="<%= txtFullName.ClientID %>" class="mb-1.5 block text-[11px] uppercase tracking-widest text-neutral-500">Họ và tên *</label>
                            <asp:TextBox ID="txtFullName" runat="server" CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm focus:border-neutral-900 focus:outline-none transition" placeholder="Nguyễn Văn A" />
                        </div>
                        <div>
                            <label for="<%= txtPhone.ClientID %>" class="mb-1.5 block text-[11px] uppercase tracking-widest text-neutral-500">Số điện thoại *</label>
                            <asp:TextBox ID="txtPhone" runat="server" TextMode="Phone" CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm focus:border-neutral-900 focus:outline-none transition" placeholder="09xx xxx xxx" />
                        </div>
                        <div>
                            <label for="<%= txtAddress.ClientID %>" class="mb-1.5 block text-[11px] uppercase tracking-widest text-neutral-500">Địa chỉ nhận hàng *</label>
                            <asp:TextBox ID="txtAddress" runat="server" TextMode="MultiLine" Rows="3" CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm focus:border-neutral-900 focus:outline-none transition" placeholder="Số nhà, đường, phường/xã, quận/huyện, tỉnh/thành phố" />
                        </div>
                        <div>
                            <label for="<%= txtNote.ClientID %>" class="mb-1.5 block text-[11px] uppercase tracking-widest text-neutral-500">Ghi chú</label>
                            <asp:TextBox ID="txtNote" runat="server" TextMode="MultiLine" Rows="2" CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm focus:border-neutral-900 focus:outline-none transition" placeholder="Yêu cầu giao hàng, thời gian nhận hàng..." />
                        </div>
                    </div>

                    <asp:Button ID="btnPlaceOrder" runat="server" Text="Đặt hàng" OnClick="btnPlaceOrder_Click" CssClass="mt-6 w-full bg-neutral-900 px-6 py-3.5 text-xs font-semibold uppercase tracking-widest text-white hover:bg-neutral-800 transition sm:w-auto" />

                    <p class="mt-4 text-xs text-neutral-500">
                        Bằng việc đặt hàng, bạn đồng ý với điều khoản mua bán của NOVA.VN.
                        <a href="<%: ResolveUrl("~/Cart.aspx") %>" class="underline hover:text-neutral-900">Quay lại giỏ hàng</a>
                    </p>
                </section>

                <aside class="lg:col-span-2">
                    <div class="border border-neutral-200 p-6 lg:sticky lg:top-28">
                        <h2 class="text-[11px] uppercase tracking-widest font-semibold text-neutral-500 mb-4">Đơn hàng của bạn</h2>

                        <asp:Repeater ID="rptSummary" runat="server">
                            <ItemTemplate>
                                <div class="flex gap-3 border-b border-neutral-100 py-3">
                                    <img src='<%# Eval("Thumbnail") %>' alt='<%# Eval("ProductName") %>' class="h-auto w-14 shrink-0 aspect-[3/4] object-cover bg-neutral-100" loading="lazy" />
                                    <div class="min-w-0 flex-1">
                                        <p class="text-sm font-medium line-clamp-2"><%# Eval("ProductName") %></p>
                                        <p class="mt-1 text-xs text-neutral-500">Màu: <%# Eval("ColorName") %> &middot; Size: <%# Eval("SizeName") %> &middot; SL: <%# Eval("Quantity") %></p>
                                    </div>
                                    <span class="whitespace-nowrap text-sm font-medium"><%# Eval("LineTotal", "{0:N0}₫") %></span>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>

                        <dl class="mt-4 space-y-3 text-sm">
                            <div class="flex justify-between"><dt class="text-neutral-500">Số lượng</dt><dd><asp:Literal ID="litItemCount" runat="server" /></dd></div>
                            <div class="flex justify-between"><dt class="text-neutral-500">Tạm tính</dt><dd><asp:Literal ID="litSubtotal" runat="server" /></dd></div>
                            <div class="flex justify-between"><dt class="text-neutral-500">Vận chuyển</dt><dd class="text-neutral-500">Miễn phí</dd></div>
                        </dl>
                        <div class="mt-4 flex justify-between border-t border-neutral-200 pt-4 text-base font-semibold">
                            <span>Tổng cộng</span>
                            <span><asp:Literal ID="litTotal" runat="server" /></span>
                        </div>
                        <p class="mt-4 text-xs text-neutral-500">Phương thức thanh toán: Thanh toán khi nhận hàng (COD).</p>
                    </div>
                </aside>
            </div>
        </asp:Panel>
    </div>
</asp:Content>
