<%@ Page Title="Thanh toán & Đặt hàng" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Checkout.aspx.cs" Inherits="NovaShop.Checkout" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-10">
        <header class="border-b border-neutral-900 pb-4 mb-8">
            <p class="text-[11px] uppercase tracking-[0.2em] font-medium text-neutral-500">NOVA.VN · Xác nhận đơn hàng</p>
            <h1 class="font-serif text-3xl lg:text-4xl tracking-wide text-neutral-900 mt-1.5">Thanh toán</h1>
        </header>

        <!-- ĐẶT HÀNG THÀNH CÔNG -->
        <asp:Panel ID="pnlSuccess" runat="server" Visible="false">
            <div class="max-w-xl mx-auto border border-neutral-200 bg-white p-8 sm:p-10 text-center">
                <div class="mx-auto mb-5 flex h-14 w-14 items-center justify-center rounded-full bg-emerald-50 text-emerald-600">
                    <svg xmlns="http://www.w3.org/2000/svg" class="h-7 w-7" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.8" aria-hidden="true">
                        <path stroke-linecap="round" stroke-linejoin="round" d="m4.5 12.75 6 6 9-13.5" />
                    </svg>
                </div>
                <p class="text-[11px] uppercase tracking-[0.2em] font-medium text-emerald-700">Xác nhận thành công</p>
                <h2 class="font-serif text-2xl sm:text-3xl text-neutral-900 mt-2">Đặt hàng thành công</h2>
                <p class="text-sm text-neutral-600 mt-2">Cảm ơn bạn đã mua sắm tại NOVA.VN. Chúng tôi sẽ liên hệ để xác nhận và giao hàng sớm nhất.</p>
                <p class="mt-4 text-sm text-neutral-700">
                    Mã đơn hàng: <strong class="font-semibold text-neutral-900 tabular-nums">#<asp:Literal ID="litOrderId" runat="server" /></strong>
                </p>

                <asp:Panel ID="pnlOrderDetails" runat="server" Visible="false" CssClass="mt-6 border border-neutral-200 bg-neutral-50 p-4 text-left text-sm space-y-2">
                    <div class="flex justify-between gap-4">
                        <span class="text-neutral-500">Người nhận</span>
                        <span class="font-medium text-neutral-900 text-right"><asp:Literal ID="litSuccessCustomer" runat="server" /></span>
                    </div>
                    <div class="flex justify-between gap-4">
                        <span class="text-neutral-500">Số điện thoại</span>
                        <span class="font-medium text-neutral-900 tabular-nums text-right"><asp:Literal ID="litSuccessPhone" runat="server" /></span>
                    </div>
                    <div class="flex justify-between gap-4">
                        <span class="text-neutral-500 shrink-0">Địa chỉ giao</span>
                        <span class="text-neutral-800 text-right break-words"><asp:Literal ID="litSuccessAddress" runat="server" /></span>
                    </div>
                    <div class="flex justify-between gap-4 border-t border-neutral-200 pt-2">
                        <span class="text-neutral-600 font-medium">Tổng thanh toán (COD)</span>
                        <span class="font-semibold text-neutral-900 tabular-nums text-right"><asp:Literal ID="litSuccessTotal" runat="server" /></span>
                    </div>
                </asp:Panel>

                <div class="mt-8 flex flex-col justify-center gap-3 sm:flex-row">
                    <asp:HyperLink ID="lnkViewOrders" runat="server" NavigateUrl="~/MyOrders.aspx" CssClass="bg-neutral-900 px-6 py-3 text-xs font-semibold uppercase tracking-widest text-white hover:bg-neutral-800 transition-colors focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2">Xem đơn hàng của tôi</asp:HyperLink>
                    <a href="<%: ResolveUrl("~/Products.aspx") %>" class="border border-neutral-900 px-6 py-3 text-xs font-semibold uppercase tracking-widest text-neutral-900 hover:bg-neutral-900 hover:text-white transition-colors focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2">Tiếp tục mua sắm</a>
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
                    <h2 class="text-xs uppercase tracking-widest font-semibold text-neutral-600 mb-4">Thông tin giao hàng</h2>
                    <asp:Panel ID="pnlCheckoutForm" runat="server" DefaultButton="btnPlaceOrder">
                        <div class="space-y-4">
                            <div>
                                <label for="<%= txtFullName.ClientID %>" class="mb-1.5 block text-xs uppercase tracking-wider font-medium text-neutral-600">
                                    Họ và tên <span class="text-red-600" aria-hidden="true">*</span>
                                </label>
                                <asp:TextBox ID="txtFullName" runat="server" MaxLength="100" autocomplete="name"
                                    CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm text-neutral-900 focus:border-neutral-900 focus:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 transition"
                                    placeholder="Nguyễn Văn A" />
                            </div>
                            <div>
                                <label for="<%= txtPhone.ClientID %>" class="mb-1.5 block text-xs uppercase tracking-wider font-medium text-neutral-600">
                                    Số điện thoại <span class="text-red-600" aria-hidden="true">*</span>
                                </label>
                                <asp:TextBox ID="txtPhone" runat="server" TextMode="Phone" MaxLength="20" autocomplete="tel"
                                    CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm text-neutral-900 focus:border-neutral-900 focus:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 transition"
                                    placeholder="0901 234 567" />
                            </div>
                            <div>
                                <label for="<%= txtAddress.ClientID %>" class="mb-1.5 block text-xs uppercase tracking-wider font-medium text-neutral-600">
                                    Địa chỉ nhận hàng <span class="text-red-600" aria-hidden="true">*</span>
                                </label>
                                <asp:TextBox ID="txtAddress" runat="server" TextMode="MultiLine" Rows="3" MaxLength="300" autocomplete="street-address"
                                    CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm text-neutral-900 focus:border-neutral-900 focus:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 transition"
                                    placeholder="Số nhà, đường, phường/xã, quận/huyện, tỉnh/thành phố…" />
                            </div>
                            <div>
                                <label for="<%= txtNote.ClientID %>" class="mb-1.5 block text-xs uppercase tracking-wider font-medium text-neutral-600">
                                    Ghi chú giao hàng
                                </label>
                                <asp:TextBox ID="txtNote" runat="server" TextMode="MultiLine" Rows="2" MaxLength="500"
                                    CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm text-neutral-900 focus:border-neutral-900 focus:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 transition"
                                    placeholder="Yêu cầu giao giờ hành chính, gọi trước khi giao…" />
                            </div>
                        </div>

                        <asp:Button ID="btnPlaceOrder" runat="server" Text="Đặt hàng ngay" OnClick="btnPlaceOrder_Click"
                            CssClass="mt-6 w-full cursor-pointer bg-neutral-900 px-8 py-3.5 text-xs font-semibold uppercase tracking-widest text-white hover:bg-neutral-800 transition-colors focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2 sm:w-auto" />
                    </asp:Panel>

                    <p class="mt-4 text-xs text-neutral-500">
                        Bằng việc đặt hàng, bạn đồng ý với điều khoản mua bán của NOVA.VN.
                        <a href="<%: ResolveUrl("~/Cart.aspx") %>" class="underline underline-offset-2 hover:text-neutral-900 transition-colors">Quay lại giỏ hàng</a>
                    </p>
                </section>

                <aside class="lg:col-span-2">
                    <div class="border border-neutral-200 bg-white p-6 lg:sticky lg:top-28">
                        <h2 class="text-xs uppercase tracking-widest font-semibold text-neutral-600 mb-4">Đơn hàng của bạn</h2>

                        <asp:Repeater ID="rptSummary" runat="server">
                            <ItemTemplate>
                                <div class="flex gap-3 border-b border-neutral-100 py-3">
                                    <img src='<%# ResolveProductImage(Eval("Thumbnail")) %>'
                                        alt='<%# Encode(Eval("ProductName")) %>'
                                        width="56" height="75" loading="lazy"
                                        class="h-auto w-14 shrink-0 aspect-[3/4] object-cover bg-neutral-100 border border-neutral-200" />
                                    <div class="min-w-0 flex-1">
                                        <p class="text-sm font-medium text-neutral-900 line-clamp-2"><%# Encode(Eval("ProductName")) %></p>
                                        <p class="mt-1 text-xs text-neutral-500">Màu: <%# Encode(Eval("ColorName")) %> &middot; Size: <%# Encode(Eval("SizeName")) %> &middot; SL: <%# Eval("Quantity") %></p>
                                    </div>
                                    <span class="whitespace-nowrap text-sm font-medium text-neutral-900 tabular-nums"><%# FormatMoney(Eval("LineTotal")) %></span>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>

                        <dl class="mt-4 space-y-3 text-sm">
                            <div class="flex justify-between"><dt class="text-neutral-500">Số lượng</dt><dd class="tabular-nums text-neutral-900"><asp:Literal ID="litItemCount" runat="server" /></dd></div>
                            <div class="flex justify-between"><dt class="text-neutral-500">Tạm tính</dt><dd class="tabular-nums text-neutral-900"><asp:Literal ID="litSubtotal" runat="server" /></dd></div>
                            <div class="flex justify-between"><dt class="text-neutral-500">Vận chuyển</dt><dd class="text-emerald-700 font-medium">Miễn phí</dd></div>
                        </dl>
                        <div class="mt-4 flex justify-between border-t border-neutral-200 pt-4 text-base font-semibold text-neutral-900">
                            <span>Tổng cộng</span>
                            <span class="tabular-nums"><asp:Literal ID="litTotal" runat="server" /></span>
                        </div>
                        <p class="mt-4 text-xs text-neutral-500">Phương thức thanh toán: Thanh toán khi nhận hàng (COD).</p>
                    </div>
                </aside>
            </div>
        </asp:Panel>
    </div>
</asp:Content>
