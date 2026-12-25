<%@ Page Title="Chi tiết sản phẩm" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ProductDetail.aspx.cs" Inherits="NovaShop.ProductDetail" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- SẢN PHẨM KHÔNG TỒN TẠI -->
    <asp:Panel ID="pnlNotFound" runat="server" Visible="false" CssClass="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-24 text-center">
        <p class="text-xs uppercase tracking-[0.2em] text-neutral-400">404 · NOVA.VN</p>
        <h1 class="font-serif text-3xl text-neutral-900 mt-3">Sản phẩm không tồn tại hoặc đã ngừng kinh doanh</h1>
        <p class="text-sm text-neutral-500 mt-3 max-w-md mx-auto">
            Mẫu sản phẩm bạn tìm kiếm hiện không còn trên kệ. Hãy khám phá các thiết kế mới nhất của chúng tôi.
        </p>
        <a href="<%: ResolveUrl("~/Products.aspx") %>"
            class="nova-focus inline-block mt-7 border border-neutral-900 text-neutral-900 hover:bg-neutral-900 hover:text-white px-6 py-3 text-xs font-semibold uppercase tracking-widest transition-colors duration-200">
            Xem tất cả sản phẩm
        </a>
    </asp:Panel>

    <asp:Panel ID="pnlDetail" runat="server">
        <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8 lg:py-10">

            <!-- BREADCRUMB -->
            <nav aria-label="Đường dẫn" class="text-xs uppercase tracking-wider text-neutral-500 flex flex-wrap items-center gap-y-1">
                <a href="<%: ResolveUrl("~/Default.aspx") %>" class="nova-focus hover:text-neutral-900 transition-colors">Trang chủ</a>
                <span class="mx-1.5" aria-hidden="true">/</span>
                <a href="<%= HttpUtility.HtmlAttributeEncode(CategoryUrl) %>" class="nova-focus hover:text-neutral-900 transition-colors"><%= HttpUtility.HtmlEncode(CategoryName) %></a>
                <span class="mx-1.5" aria-hidden="true">/</span>
                <span class="text-neutral-900"><%= HttpUtility.HtmlEncode(ProductName) %></span>
            </nav>

            <div class="mt-7 grid lg:grid-cols-12 gap-10 lg:gap-14 items-start">

                <!-- CỘT TRÁI: GALLERY ẢNH -->
                <div class="lg:col-span-6">
                    <div class="relative bg-neutral-100 overflow-hidden">
                        <img id="mainImage"
                            src="<%= HttpUtility.HtmlAttributeEncode(MainImageUrl) %>"
                            alt="<%= HttpUtility.HtmlAttributeEncode(ProductName) %>"
                            width="800" height="1067" fetchpriority="high" data-nova-img="1"
                            class="w-full aspect-[3/4] object-cover bg-neutral-100" />
                    </div>
                    <asp:Panel ID="pnlThumbs" runat="server" Visible="false" CssClass="mt-3 flex gap-3 overflow-x-auto pb-1">
                        <asp:Repeater ID="rptThumbs" runat="server">
                            <ItemTemplate>
                                <button type="button"
                                    data-nova-thumb-btn="1"
                                    data-img-src="<%#: Container.DataItem %>"
                                    aria-label="Xem ảnh sản phẩm số <%# Container.ItemIndex + 1 %>"
                                    aria-pressed="false"
                                    class="nova-thumb-btn w-16 h-20 shrink-0 overflow-hidden">
                                    <img src="<%#: Container.DataItem %>"
                                        alt="Ảnh phụ sản phẩm"
                                        width="64" height="80" loading="lazy" data-nova-img="1"
                                        class="w-full h-full object-cover" />
                                </button>
                            </ItemTemplate>
                        </asp:Repeater>
                    </asp:Panel>
                </div>

                <!-- CỘT PHẢI: THÔNG TIN & CHỌN BIẾN THỂ -->
                <div class="lg:col-span-6">
                    <p class="text-xs uppercase tracking-[0.16em] text-neutral-500"><%= HttpUtility.HtmlEncode(CategoryName) %></p>
                    <h1 class="font-serif nova-heading-balance text-3xl lg:text-4xl text-neutral-900 mt-2 leading-tight">
                        <%= HttpUtility.HtmlEncode(ProductName) %>
                    </h1>

                    <div class="mt-4 flex flex-wrap items-baseline gap-3 nova-tabular">
                        <span class="text-2xl font-semibold text-neutral-900"><%= HttpUtility.HtmlEncode(EffectivePrice) %></span>
                        <asp:Panel ID="pnlOldPrice" runat="server" Visible="false">
                            <span class="text-neutral-400 line-through text-base"><%= HttpUtility.HtmlEncode(OriginalPrice) %></span>
                        </asp:Panel>
                        <asp:Panel ID="pnlDiscount" runat="server" Visible="false"
                            CssClass="bg-red-600 text-white text-[10px] font-semibold uppercase tracking-wider px-2 py-1">
                            Giảm <%= HttpUtility.HtmlEncode(DiscountPercent) %>%
                        </asp:Panel>
                    </div>

                    <p class="mt-5 text-sm text-neutral-600 leading-relaxed whitespace-pre-line"><%= HtmlDescription %></p>

                    <hr class="my-6 border-neutral-200" />

                    <asp:HiddenField ID="hfVariantId" runat="server" />

                    <asp:Panel ID="pnlNoVariants" runat="server" Visible="false" CssClass="p-4 border border-neutral-200 bg-neutral-50 text-sm text-neutral-600">
                        Sản phẩm hiện chưa có thông tin màu sắc hoặc kích cỡ. Vui lòng quay lại sau.
                    </asp:Panel>

                    <!-- BỘ CHỌN MÀU SẮC & SIZE -->
                    <asp:Panel ID="pnlVariantSelector" runat="server">
                        <div id="novaVariantRoot"
                            data-hf-id="<%= hfVariantId.ClientID %>"
                            data-qty-id="<%= txtQuantity.ClientID %>"
                            data-add-btn-id="<%= btnAddToCart.ClientID %>"
                            data-stock-id="<%= lblStock.ClientID %>">

                            <!-- CHỌN MÀU SẮC -->
                            <div>
                                <div class="flex items-center justify-between text-xs uppercase tracking-wider font-medium text-neutral-600 mb-2.5">
                                    <span>Màu sắc: <strong id="novaSelectedColorName" class="text-neutral-900 font-semibold"><%= HttpUtility.HtmlEncode(SelectedColorName) %></strong></span>
                                </div>
                                <div id="novaColorList" class="flex flex-wrap gap-2" role="group" aria-label="Chọn màu sắc"></div>
                            </div>

                            <!-- CHỌN SIZE -->
                            <div class="mt-5">
                                <div class="flex flex-wrap items-center justify-between gap-2 text-xs uppercase tracking-wider font-medium text-neutral-600 mb-2.5">
                                    <span>Kích cỡ: <strong id="novaSelectedSizeName" class="text-neutral-900 font-semibold"><%= HttpUtility.HtmlEncode(SelectedSizeName) %></strong></span>
                                    <div class="flex items-center gap-3">
                                        <span class="text-[11px] normal-case tracking-normal text-neutral-500">SKU: <span id="novaSelectedSku" class="nova-tabular text-neutral-700"><%= HttpUtility.HtmlEncode(SelectedSku) %></span></span>
                                        <button type="button" id="novaSizeGuideOpen"
                                            class="nova-focus text-xs normal-case tracking-normal font-medium text-neutral-700 underline underline-offset-4 hover:text-neutral-900 cursor-pointer transition-colors">
                                            Hướng dẫn chọn size
                                        </button>
                                    </div>
                                </div>
                                <div id="novaSizeList" class="flex flex-wrap gap-2" role="group" aria-label="Chọn kích cỡ"></div>
                            </div>

                            <!-- TRẠNG THÁI TỒN KHO -->
                            <div aria-live="polite">
                                <asp:Label ID="lblStock" runat="server" CssClass="block mt-2.5 text-xs font-medium"></asp:Label>
                            </div>

                            <!-- SỐ LƯỢNG + THÊM VÀO GIỎ -->
                            <div class="mt-6 flex flex-wrap items-end gap-4">
                                <div>
                                    <label for="<%= txtQuantity.ClientID %>" class="block text-xs uppercase tracking-wider font-medium text-neutral-600 mb-2">
                                        Số lượng
                                    </label>
                                    <div class="inline-flex items-stretch border border-neutral-300 bg-white">
                                        <button type="button" id="novaQtyMinus" aria-label="Giảm số lượng"
                                            class="nova-focus w-10 h-11 flex items-center justify-center text-base text-neutral-700 hover:bg-neutral-100 disabled:opacity-40 disabled:cursor-not-allowed transition-colors">
                                            −
                                        </button>
                                        <asp:TextBox ID="txtQuantity" runat="server" Text="1" TextMode="Number" min="1" MaxLength="4"
                                            autocomplete="off"
                                            CssClass="nova-qty-input nova-tabular w-14 h-11 text-center text-sm font-medium text-neutral-900 border-x border-neutral-200 focus:outline-none" />
                                        <button type="button" id="novaQtyPlus" aria-label="Tăng số lượng"
                                            class="nova-focus w-10 h-11 flex items-center justify-center text-base text-neutral-700 hover:bg-neutral-100 disabled:opacity-40 disabled:cursor-not-allowed transition-colors">
                                            +
                                        </button>
                                    </div>
                                </div>

                                <asp:Button ID="btnAddToCart" runat="server" Text="Thêm vào giỏ hàng" OnClick="btnAddToCart_Click"
                                    CssClass="nova-focus flex-1 min-w-[200px] h-11 bg-neutral-900 text-white hover:bg-neutral-800 px-8 text-xs font-semibold uppercase tracking-widest cursor-pointer transition-colors duration-200 disabled:opacity-40 disabled:cursor-not-allowed" />
                            </div>
                        </div>

                        <script id="novaVariantsData" type="application/json"><%= VariantsJson %></script>
                        <noscript>
                            <div class="mt-4 border border-amber-200 bg-amber-50 px-4 py-3 text-xs text-amber-900">
                                Trình duyệt đang tắt JavaScript. Hệ thống đã chọn sẵn biến thể mặc định:
                                <strong><%= HttpUtility.HtmlEncode(SelectedColorName) %> / Size <%= HttpUtility.HtmlEncode(SelectedSizeName) %></strong>
                                (SKU: <%= HttpUtility.HtmlEncode(SelectedSku) %>). Bật JavaScript để đổi nhanh màu sắc và kích cỡ khác.
                            </div>
                        </noscript>
                    </asp:Panel>

                    <!-- THÔNG BÁO THÊM GIỎ HÀNG -->
                    <asp:Panel ID="pnlFeedback" runat="server" Visible="false" aria-live="polite" CssClass="mt-5 px-4 py-3.5 text-sm border flex flex-wrap items-center justify-between gap-3">
                        <asp:Label ID="lblMessage" runat="server"></asp:Label>
                        <asp:HyperLink ID="lnkViewCart" runat="server" NavigateUrl="~/Cart.aspx" Visible="false"
                            CssClass="nova-focus text-xs font-semibold uppercase tracking-wider underline underline-offset-4 whitespace-nowrap">
                            Xem giỏ hàng
                        </asp:HyperLink>
                    </asp:Panel>

                    <!-- THÔNG TIN BỔ SUNG -->
                    <div class="mt-8 border border-neutral-200 divide-y divide-neutral-200 text-sm">
                        <div class="flex justify-between gap-4 px-4 py-3">
                            <span class="text-neutral-500">Danh mục</span>
                            <a href="<%= HttpUtility.HtmlAttributeEncode(CategoryUrl) %>" class="nova-focus text-neutral-900 hover:underline"><%= HttpUtility.HtmlEncode(CategoryName) %></a>
                        </div>
                        <div class="flex justify-between gap-4 px-4 py-3">
                            <span class="text-neutral-500">Mã sản phẩm</span>
                            <span class="nova-tabular text-neutral-900">NV-P<%= ProductId %></span>
                        </div>
                        <div class="flex justify-between gap-4 px-4 py-3">
                            <span class="text-neutral-500">Chính sách</span>
                            <span class="text-neutral-900 text-right">Đổi size trong 7 ngày · Bảo hành 365 ngày</span>
                        </div>
                        <div class="flex justify-between gap-4 px-4 py-3">
                            <span class="text-neutral-500">Giao hàng</span>
                            <span class="text-neutral-900 text-right">Toàn quốc, từ 2 – 5 ngày</span>
                        </div>
                    </div>
                </div>
            </div>

            <!-- SẢN PHẨM LIÊN QUAN -->
            <asp:Panel ID="pnlRelated" runat="server" Visible="false" CssClass="mt-16 pt-4">
                <div class="flex items-end justify-between border-b border-neutral-900 pb-3 gap-4">
                    <h2 class="font-serif text-2xl lg:text-3xl text-neutral-900">Sản phẩm liên quan</h2>
                    <a href="<%= HttpUtility.HtmlAttributeEncode(CategoryUrl) %>"
                        class="nova-focus text-xs uppercase tracking-wider font-medium text-neutral-600 hover:text-neutral-900 transition-colors shrink-0">
                        Xem thêm
                    </a>
                </div>
                <div class="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-4 gap-6 mt-8">
                    <asp:Repeater ID="rptRelated" runat="server">
                        <ItemTemplate>
                            <a href='<%#: ResolveUrl("~/ProductDetail.aspx?id=" + Eval("ProductID")) %>' class="nova-focus group block">
                                <div class="relative overflow-hidden bg-neutral-100">
                                    <img src='<%#: ResolveProductImage(Eval("Thumbnail")) %>'
                                        alt='<%#: Eval("ProductName") %>'
                                        width="600" height="800" loading="lazy" data-nova-img="1"
                                        class="aspect-[3/4] w-full object-cover bg-neutral-100 group-hover:scale-105 transition-transform duration-500" />
                                    <asp:Panel ID="pnlSale" runat="server" Visible='<%# (bool)Eval("HasSale") %>'
                                        CssClass="absolute top-2.5 left-2.5 bg-red-600 text-white text-[10px] font-semibold uppercase tracking-wider px-2 py-1 nova-tabular">
                                        -<%#: Eval("DiscountPercent") %>%
                                    </asp:Panel>
                                </div>
                                <div class="mt-3">
                                    <p class="text-[11px] uppercase tracking-wider text-neutral-500 truncate">
                                        <%#: Eval("Category.CategoryName") %>
                                    </p>
                                    <h3 class="text-sm text-neutral-900 mt-1 leading-snug line-clamp-2 group-hover:underline">
                                        <%#: Eval("ProductName") %>
                                    </h3>
                                    <div class="mt-1.5 flex flex-wrap items-baseline gap-x-2 gap-y-0.5 text-sm font-medium nova-tabular">
                                        <span class="text-neutral-900"><%#: Eval("EffectivePrice", "{0:N0}₫") %></span>
                                        <asp:Panel ID="pnlOldPrice" runat="server" Visible='<%# (bool)Eval("HasSale") %>'>
                                            <span class="text-xs text-neutral-400 line-through font-normal"><%#: Eval("Price", "{0:N0}₫") %></span>
                                        </asp:Panel>
                                    </div>
                                </div>
                            </a>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </asp:Panel>

        </div>
    </asp:Panel>

    <!-- MODAL HƯỚNG DẪN CHỌN SIZE -->
    <div id="novaSizeGuideModal" class="nova-modal-backdrop fixed inset-0 z-[70] hidden items-center justify-center bg-black/60 p-4"
        role="dialog" aria-modal="true" aria-labelledby="novaSizeGuideTitle" hidden="hidden">
        <div class="absolute inset-0" data-size-guide-close="1" aria-hidden="true"></div>
        <div class="relative z-10 w-full max-w-xl bg-white border border-neutral-200 p-6 sm:p-7 max-h-[90vh] overflow-y-auto">
            <div class="flex items-start justify-between gap-4 border-b border-neutral-200 pb-4">
                <div>
                    <p class="text-[11px] uppercase tracking-[0.18em] text-neutral-500">NOVA.VN · Form chuẩn người Việt</p>
                    <h2 id="novaSizeGuideTitle" class="font-serif text-2xl text-neutral-900 mt-1">Hướng dẫn chọn size</h2>
                </div>
                <button type="button" id="novaSizeGuideClose" data-size-guide-close="1" aria-label="Đóng hướng dẫn chọn size"
                    class="nova-focus w-9 h-9 flex items-center justify-center border border-neutral-200 text-neutral-700 hover:border-neutral-900 hover:text-neutral-900 cursor-pointer text-lg leading-none transition-colors">
                    &times;
                </button>
            </div>

            <div class="mt-5 overflow-x-auto">
                <table class="w-full text-left text-sm border-collapse">
                    <caption class="sr-only">Bảng thông số chiều cao, cân nặng, rộng vai và dài áo theo size S, M, L, XL</caption>
                    <thead class="bg-neutral-50 text-xs uppercase tracking-wider text-neutral-500">
                        <tr>
                            <th scope="col" class="border border-neutral-200 px-3.5 py-2.5">Size</th>
                            <th scope="col" class="border border-neutral-200 px-3.5 py-2.5">Chiều cao</th>
                            <th scope="col" class="border border-neutral-200 px-3.5 py-2.5">Cân nặng</th>
                            <th scope="col" class="border border-neutral-200 px-3.5 py-2.5 text-right">Rộng vai</th>
                            <th scope="col" class="border border-neutral-200 px-3.5 py-2.5 text-right">Dài áo</th>
                        </tr>
                    </thead>
                    <tbody class="nova-tabular">
                        <tr>
                            <td class="border border-neutral-200 px-3.5 py-2.5 font-semibold text-neutral-900">S</td>
                            <td class="border border-neutral-200 px-3.5 py-2.5 text-neutral-700">1m55 – 1m64</td>
                            <td class="border border-neutral-200 px-3.5 py-2.5 text-neutral-700">48 – 56 kg</td>
                            <td class="border border-neutral-200 px-3.5 py-2.5 text-right text-neutral-700">43 cm</td>
                            <td class="border border-neutral-200 px-3.5 py-2.5 text-right text-neutral-700">66 cm</td>
                        </tr>
                        <tr class="bg-neutral-50/50">
                            <td class="border border-neutral-200 px-3.5 py-2.5 font-semibold text-neutral-900">M</td>
                            <td class="border border-neutral-200 px-3.5 py-2.5 text-neutral-700">1m65 – 1m72</td>
                            <td class="border border-neutral-200 px-3.5 py-2.5 text-neutral-700">57 – 65 kg</td>
                            <td class="border border-neutral-200 px-3.5 py-2.5 text-right text-neutral-700">45 cm</td>
                            <td class="border border-neutral-200 px-3.5 py-2.5 text-right text-neutral-700">68 cm</td>
                        </tr>
                        <tr>
                            <td class="border border-neutral-200 px-3.5 py-2.5 font-semibold text-neutral-900">L</td>
                            <td class="border border-neutral-200 px-3.5 py-2.5 text-neutral-700">1m72 – 1m78</td>
                            <td class="border border-neutral-200 px-3.5 py-2.5 text-neutral-700">66 – 74 kg</td>
                            <td class="border border-neutral-200 px-3.5 py-2.5 text-right text-neutral-700">47 cm</td>
                            <td class="border border-neutral-200 px-3.5 py-2.5 text-right text-neutral-700">70 cm</td>
                        </tr>
                        <tr class="bg-neutral-50/50">
                            <td class="border border-neutral-200 px-3.5 py-2.5 font-semibold text-neutral-900">XL</td>
                            <td class="border border-neutral-200 px-3.5 py-2.5 text-neutral-700">1m78 – 1m85</td>
                            <td class="border border-neutral-200 px-3.5 py-2.5 text-neutral-700">75 – 84 kg</td>
                            <td class="border border-neutral-200 px-3.5 py-2.5 text-right text-neutral-700">49 cm</td>
                            <td class="border border-neutral-200 px-3.5 py-2.5 text-right text-neutral-700">72 cm</td>
                        </tr>
                    </tbody>
                </table>
            </div>

            <div class="mt-4 bg-neutral-50 border border-neutral-200 p-3.5 text-xs text-neutral-600 leading-relaxed space-y-1">
                <p><strong class="text-neutral-900">Mẹo chọn form:</strong> Nếu bạn thích mặc vừa vặn gọn gàng, chọn đúng size theo cân nặng; nếu thích mặc rộng thoải mái (oversize), tăng thêm 1 size.</p>
                <p>Số đo có thể chênh lệch ±1–2 cm tùy chất liệu vải. NOVA.VN hỗ trợ đổi size trong 7 ngày.</p>
            </div>
        </div>
    </div>

</asp:Content>
