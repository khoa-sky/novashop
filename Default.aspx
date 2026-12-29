<%@ Page Async="true" Title="Trang chủ" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="NovaShop.Default" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- HERO EDITORIAL -->
    <section class="border-b border-neutral-200 bg-white">
        <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-12 lg:py-20 grid lg:grid-cols-12 gap-10 lg:gap-14 items-center">
            <div class="lg:col-span-6">
                <p class="text-xs uppercase tracking-[0.2em] font-medium text-neutral-500">
                    BẢO HÀNH 365 NGÀY · MIỄN PHÍ SHIP
                </p>
                <h1 class="font-serif nova-heading-balance text-3xl sm:text-4xl lg:text-5xl leading-[1.15] tracking-wide mt-4 text-neutral-900">
                    TƯỞNG ĐỒ NAM CHÍNH, NỮ MẶC CỰC DÍNH
                </h1>
                <p class="mt-5 italic text-sm md:text-base text-neutral-600 leading-relaxed max-w-xl">
                    Phom dáng tối giản chuẩn vóc dáng người Việt — chất liệu thoáng mát, bền màu,
                    dễ phối từ văn phòng thường ngày đến những chuyến đi cuối tuần.
                </p>
                <div class="mt-8 flex flex-wrap gap-3.5">
                    <a href="<%: ResolveUrl("~/Products.aspx") %>"
                        class="nova-focus bg-neutral-900 text-white hover:bg-neutral-800 px-6 py-3 text-xs font-semibold uppercase tracking-widest transition-colors duration-200">
                        Mua ngay
                    </a>
                    <a href="<%: ResolveUrl("~/Products.aspx?sale=1") %>"
                        class="nova-focus border border-neutral-900 text-neutral-900 hover:bg-neutral-900 hover:text-white px-6 py-3 text-xs font-semibold uppercase tracking-widest transition-colors duration-200">
                        Xem đồ SALE
                    </a>
                </div>
            </div>
            <div class="lg:col-span-6">
                <div id="novaHeroCarousel" class="nova-hero-carousel group relative overflow-hidden bg-neutral-100" aria-roledescription="carousel" aria-label="Sản phẩm nổi bật NOVA.VN">
                    <div class="nova-hero-track" data-hero-track="1">
                        <asp:Repeater ID="rptHeroSlides" runat="server">
                            <ItemTemplate>
                                <a href='<%#: ResolveUrl("~/ProductDetail.aspx?id=" + Eval("ProductID")) %>'
                                    class="nova-hero-slide block relative shrink-0 w-full overflow-hidden bg-neutral-100 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-inset focus-visible:ring-neutral-900">
                                    <img src='<%#: ResolveProductImage(Eval("Thumbnail")) %>'
                                        alt='<%#: Eval("ProductName") %>'
                                        width="900" height="1125" data-nova-img="1"
                                        class="nova-hero-img w-full aspect-[4/5] object-cover bg-neutral-100" />
                                    <div class="absolute inset-x-0 bottom-0 bg-gradient-to-t from-black/75 via-black/30 to-transparent pt-16 pb-10 px-6 text-white">
                                        <div class="flex items-center gap-2">
                                            <span class="text-[10px] font-semibold uppercase tracking-[0.18em] text-white/80"><%#: Eval("Category.CategoryName") %></span>
                                            <asp:PlaceHolder runat="server" Visible='<%# (bool)Eval("HasSale") %>'>
                                                <span class="bg-red-600 text-white text-[10px] font-semibold px-1.5 py-0.5 leading-none tabular-nums">-<%# Eval("DiscountPercent") %>%</span>
                                            </asp:PlaceHolder>
                                        </div>
                                        <p class="mt-1 font-serif text-lg sm:text-xl leading-snug text-white line-clamp-1"><%#: Eval("ProductName") %></p>
                                        <div class="mt-1.5 flex items-center justify-between gap-3">
                                            <div class="flex items-baseline gap-2 tabular-nums">
                                                <span class="text-sm font-semibold text-white"><%#: string.Format(new System.Globalization.CultureInfo("vi-VN"), "{0:N0}₫", Eval("EffectivePrice")) %></span>
                                                <asp:PlaceHolder runat="server" Visible='<%# (bool)Eval("HasSale") %>'>
                                                    <span class="text-xs text-white/65 line-through"><%#: string.Format(new System.Globalization.CultureInfo("vi-VN"), "{0:N0}₫", Eval("Price")) %></span>
                                                </asp:PlaceHolder>
                                            </div>
                                            <span class="text-[11px] uppercase tracking-widest text-white/90 underline underline-offset-4">Xem chi tiết &rarr;</span>
                                        </div>
                                    </div>
                                </a>
                            </ItemTemplate>
                        </asp:Repeater>

                        <asp:Panel ID="pnlHeroFallback" runat="server" Visible="false" CssClass="nova-hero-slide shrink-0 w-full">
                            <img src="https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?auto=format&fit=crop&w=900&q=80"
                                alt="Bộ sưu tập thời trang tối giản NOVA.VN"
                                width="900" height="1125" fetchpriority="high" data-nova-img="1"
                                class="w-full aspect-[4/5] object-cover bg-neutral-100" />
                        </asp:Panel>
                    </div>

                    <!-- NÚT CHUYỂN TRÁI / PHẢI TINH TẾ -->
                    <button type="button" data-hero-prev="1" aria-label="Sản phẩm trước"
                        class="nova-hero-nav-btn left-3 opacity-0 group-hover:opacity-100 focus:opacity-100">
                        <svg xmlns="http://www.w3.org/2000/svg" class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.8" aria-hidden="true">
                            <path stroke-linecap="round" stroke-linejoin="round" d="M15.75 19.5 8.25 12l7.5-7.5" />
                        </svg>
                    </button>
                    <button type="button" data-hero-next="1" aria-label="Sản phẩm tiếp theo"
                        class="nova-hero-nav-btn right-3 opacity-0 group-hover:opacity-100 focus:opacity-100">
                        <svg xmlns="http://www.w3.org/2000/svg" class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.8" aria-hidden="true">
                            <path stroke-linecap="round" stroke-linejoin="round" d="m8.25 4.5 7.5 7.5-7.5 7.5" />
                        </svg>
                    </button>

                    <!-- THANH CHẤM CHỈ BÁO SLIDE -->
                    <div data-hero-dots="1" class="nova-hero-dots" aria-label="Chọn sản phẩm hiển thị"></div>
                </div>
            </div>
        </div>
    </section>

    <!-- DANH MỤC NHANH -->
    <asp:Panel ID="pnlCats" runat="server" CssClass="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-7 border-b border-neutral-100">
        <div class="flex flex-wrap items-center gap-2.5">
            <a href="<%: ResolveUrl("~/Products.aspx?sale=1") %>"
                class="nova-focus text-xs uppercase tracking-wider font-semibold text-red-600 border border-red-200 bg-red-50/50 px-4 py-2 hover:border-red-600 transition-colors duration-200">
                SALE
            </a>
            <asp:Repeater ID="rptCats" runat="server">
                <ItemTemplate>
                    <a href='<%#: ResolveUrl("~/Products.aspx?cat=" + Eval("CategoryID")) %>'
                        class="nova-focus text-xs uppercase tracking-wider font-medium text-neutral-700 border border-neutral-200 px-4 py-2 hover:border-neutral-900 hover:text-neutral-900 transition-colors duration-200">
                        <%#: Eval("CategoryName") %>
                    </a>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </asp:Panel>

    <!-- 3 BANNER CHIẾN DỊCH -->
    <section class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 pt-10 pb-4">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <a href="<%: ResolveUrl("~/Products.aspx?sale=1") %>"
                class="nova-focus group relative block overflow-hidden bg-neutral-100">
                <img src="https://images.unsplash.com/photo-1583743814966-8936f5b7be1a?auto=format&fit=crop&w=800&q=80"
                    alt="Chiến dịch SALE mùa này tại NOVA.VN"
                    width="800" height="1000" loading="lazy" data-nova-img="1"
                    class="w-full aspect-[4/5] object-cover group-hover:scale-105 transition-transform duration-500" />
                <div class="absolute inset-0 bg-gradient-to-t from-black/75 via-black/20 to-transparent flex flex-col justify-end p-6">
                    <p class="text-neutral-200 text-xs uppercase tracking-[0.16em]">Ưu đãi có hạn</p>
                    <p class="font-serif text-2xl text-white mt-1">SALE đến 30%</p>
                    <span class="mt-2.5 text-xs uppercase tracking-widest text-white/90 underline underline-offset-4">Xem ngay</span>
                </div>
            </a>
            <a href="<%= HttpUtility.HtmlAttributeEncode(BannerShirtUrl) %>"
                class="nova-focus group relative block overflow-hidden bg-neutral-100">
                <img src="https://images.unsplash.com/photo-1602810318383-e386cc2a3ccf?auto=format&fit=crop&w=800&q=80"
                    alt="Bộ sưu tập Áo sơ mi công sở"
                    width="800" height="1000" loading="lazy" data-nova-img="1"
                    class="w-full aspect-[4/5] object-cover group-hover:scale-105 transition-transform duration-500" />
                <div class="absolute inset-0 bg-gradient-to-t from-black/75 via-black/20 to-transparent flex flex-col justify-end p-6">
                    <p class="text-neutral-200 text-xs uppercase tracking-[0.16em]">Phong cách công sở</p>
                    <p class="font-serif text-2xl text-white mt-1">Áo sơ mi</p>
                    <span class="mt-2.5 text-xs uppercase tracking-widest text-white/90 underline underline-offset-4">Khám phá</span>
                </div>
            </a>
            <a href="<%= HttpUtility.HtmlAttributeEncode(BannerJeansUrl) %>"
                class="nova-focus group relative block overflow-hidden bg-neutral-100">
                <img src="https://images.unsplash.com/photo-1542272604-787c3835535d?auto=format&fit=crop&w=800&q=80"
                    alt="Bộ sưu tập Quần Jeans cơ bản"
                    width="800" height="1000" loading="lazy" data-nova-img="1"
                    class="w-full aspect-[4/5] object-cover group-hover:scale-105 transition-transform duration-500" />
                <div class="absolute inset-0 bg-gradient-to-t from-black/75 via-black/20 to-transparent flex flex-col justify-end p-6">
                    <p class="text-neutral-200 text-xs uppercase tracking-[0.16em]">Basics phối mọi outfit</p>
                    <p class="font-serif text-2xl text-white mt-1">Quần Jeans</p>
                    <span class="mt-2.5 text-xs uppercase tracking-widest text-white/90 underline underline-offset-4">Khám phá</span>
                </div>
            </a>
        </div>
    </section>

    <!-- SẢN PHẨM NỔI BẬT -->
    <section class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 pt-12">
        <div class="flex items-end justify-between border-b border-neutral-900 pb-3 gap-4">
            <h2 class="font-serif text-2xl lg:text-3xl text-neutral-900">Sản phẩm nổi bật</h2>
            <a href="<%: ResolveUrl("~/Products.aspx") %>"
                class="nova-focus text-xs uppercase tracking-wider font-medium text-neutral-600 hover:text-neutral-900 transition-colors duration-200 shrink-0">
                Xem tất cả
            </a>
        </div>

        <asp:Panel ID="pnlNoFeatured" runat="server" Visible="false" CssClass="mt-8 border border-dashed border-neutral-300 py-12 text-center text-sm text-neutral-500">
            Hiện chưa có sản phẩm nổi bật nào.
        </asp:Panel>

        <div class="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-4 gap-6 mt-8">
            <asp:Repeater ID="rptFeatured" runat="server">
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
    </section>

    <!-- BĂNG EDITORIAL -->
    <section class="bg-neutral-950 text-white mt-16">
        <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-14 lg:py-20 text-center">
            <p class="text-xs uppercase tracking-[0.2em] text-neutral-400">Triết lý thiết kế NOVA.VN</p>
            <p class="font-serif nova-heading-balance text-2xl lg:text-4xl leading-snug max-w-3xl mx-auto mt-3">
                Ít mà chất — mỗi món trong tủ đồ NOVA đều mặc được 365 ngày.
            </p>
            <a href="<%: ResolveUrl("~/Products.aspx") %>"
                class="nova-focus inline-block mt-8 border border-white text-white hover:bg-white hover:text-neutral-900 px-6 py-3 text-xs font-semibold uppercase tracking-widest transition-colors duration-200">
                Khám phá bộ sưu tập
            </a>
        </div>
    </section>

    <!-- SẢN PHẨM MỚI NHẤT -->
    <section class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 pt-14 pb-6">
        <div class="flex items-end justify-between border-b border-neutral-900 pb-3 gap-4">
            <h2 class="font-serif text-2xl lg:text-3xl text-neutral-900">Sản phẩm mới</h2>
            <a href="<%: ResolveUrl("~/Products.aspx") %>"
                class="nova-focus text-xs uppercase tracking-wider font-medium text-neutral-600 hover:text-neutral-900 transition-colors duration-200 shrink-0">
                Xem tất cả
            </a>
        </div>

        <asp:Panel ID="pnlNoLatest" runat="server" Visible="false" CssClass="mt-8 border border-dashed border-neutral-300 py-12 text-center text-sm text-neutral-500">
            Hiện chưa có sản phẩm mới nào.
        </asp:Panel>

        <div class="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-4 gap-6 mt-8">
            <asp:Repeater ID="rptLatest" runat="server">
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
    </section>

</asp:Content>
