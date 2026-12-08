<%@ Page Title="Trang chủ" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="NovaShop.Default" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- HERO EDITORIAL -->
    <section class="border-b border-neutral-200">
        <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-12 lg:py-20 grid lg:grid-cols-2 gap-10 lg:gap-16 items-center">
            <div>
                <p class="text-xs uppercase tracking-wider font-medium text-neutral-500">Bộ sưu tập mới 2026</p>
                <h1 class="font-serif text-4xl lg:text-6xl leading-tight mt-4 text-neutral-900">
                    TƯỞNG ĐỒ NAM CHÍNH, NỮ MẶC CỰC DÍNH
                </h1>
                <p class="mt-6 text-sm lg:text-base text-neutral-600 leading-relaxed max-w-md">
                    Áo quần cơ bản may form chuẩn người Việt — chất liệu thoáng, độ bền cao,
                    phối được từ văn phòng đến cuối tuần.
                </p>
                <div class="mt-8 flex flex-wrap gap-4">
                    <a href="<%: ResolveUrl("~/Products.aspx") %>"
                        class="bg-neutral-900 text-white hover:bg-neutral-700 px-6 py-3 text-xs font-semibold uppercase tracking-widest transition">
                        Mua ngay
                    </a>
                    <a href="<%: ResolveUrl("~/Products.aspx?sale=1") %>"
                        class="border border-neutral-900 text-neutral-900 hover:bg-neutral-100 px-6 py-3 text-xs font-semibold uppercase tracking-widest transition">
                        Xem đồ SALE
                    </a>
                </div>
            </div>
            <div class="relative">
                <img src="https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?auto=format&fit=crop&w=800&q=80"
                    alt="Áo thun NOVA.VN" class="w-full aspect-[4/5] object-cover bg-neutral-100" />
            </div>
        </div>
    </section>

    <!-- DANH MỤC NHANH -->
    <section class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        <div class="flex flex-wrap gap-3">
            <asp:Repeater ID="rptCats" runat="server">
                <ItemTemplate>
                    <a href='<%#: "Products.aspx?cat=" + Eval("CategoryID") %>'
                        class="text-xs uppercase tracking-wider border border-neutral-200 px-4 py-2 hover:border-neutral-900 transition">
                        <%#: Eval("CategoryName") %>
                    </a>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </section>

    <!-- 3 BANNER CHIẾN DỊCH -->
    <section class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 pb-4">
        <div class="grid md:grid-cols-3 gap-6">
            <a href="<%: ResolveUrl("~/Products.aspx?sale=1") %>" class="group relative block overflow-hidden bg-neutral-100">
                <img src="https://images.unsplash.com/photo-1583743814966-8936f5b7be1a?auto=format&fit=crop&w=800&q=80"
                    alt="SALE mùa này" class="w-full aspect-[4/3] object-cover group-hover:scale-105 transition-transform duration-500" />
                <div class="absolute inset-0 bg-black/40 flex flex-col justify-end p-6">
                    <p class="text-white text-xs uppercase tracking-wider">Giảm giá có hạn</p>
                    <p class="font-serif text-2xl text-white mt-1">SALE đến 30%</p>
                </div>
            </a>
            <a href='<%: ResolveUrl("~/Products.aspx?kw=Áo sơ mi") %>' class="group relative block overflow-hidden bg-neutral-100">
                <img src="https://images.unsplash.com/photo-1602810318383-e386cc2a3ccf?auto=format&fit=crop&w=800&q=80"
                    alt="Áo sơ mi công sở" class="w-full aspect-[4/3] object-cover group-hover:scale-105 transition-transform duration-500" />
                <div class="absolute inset-0 bg-black/40 flex flex-col justify-end p-6">
                    <p class="text-white text-xs uppercase tracking-wider">Phong cách công sở</p>
                    <p class="font-serif text-2xl text-white mt-1">Áo sơ mi</p>
                </div>
            </a>
            <a href='<%: ResolveUrl("~/Products.aspx?kw=Jeans") %>' class="group relative block overflow-hidden bg-neutral-100">
                <img src="https://images.unsplash.com/photo-1542272604-787c3835535d?auto=format&fit=crop&w=800&q=80"
                    alt="Quần Jeans" class="w-full aspect-[4/3] object-cover group-hover:scale-105 transition-transform duration-500" />
                <div class="absolute inset-0 bg-black/40 flex flex-col justify-end p-6">
                    <p class="text-white text-xs uppercase tracking-wider">Basics phối mọi outfit</p>
                    <p class="font-serif text-2xl text-white mt-1">Quần Jeans</p>
                </div>
            </a>
        </div>
    </section>

    <!-- SẢN PHẨM NỔI BẬT -->
    <section class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 pt-10">
        <div class="flex items-end justify-between border-b border-neutral-900 pb-3">
            <h2 class="font-serif text-2xl lg:text-3xl">Sản phẩm nổi bật</h2>
            <a href="<%: ResolveUrl("~/Products.aspx") %>"
                class="text-xs uppercase tracking-wider hover:text-neutral-500 transition">Xem tất cả</a>
        </div>
        <div class="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-4 gap-6 mt-8">
            <asp:Repeater ID="rptFeatured" runat="server">
                <ItemTemplate>
                    <a href='<%#: "ProductDetail.aspx?id=" + Eval("ProductID") %>' class="group block">
                        <div class="relative overflow-hidden bg-neutral-100">
                            <img src='<%#: Eval("Thumbnail") %>' alt='<%#: Eval("ProductName") %>'
                                class="aspect-[3/4] w-full object-cover group-hover:scale-105 transition-transform duration-500" />
                            <asp:Panel ID="pnlSale" runat="server" Visible='<%# (bool)Eval("HasSale") %>'
                                CssClass="absolute top-2 left-2 bg-red-600 text-white text-[10px] font-semibold uppercase tracking-wider px-2 py-1">
                                -<%#: Eval("DiscountPercent") %>%
                            </asp:Panel>
                        </div>
                        <div class="mt-3">
                            <p class="text-[11px] uppercase tracking-wider text-neutral-500"><%#: Eval("Category.CategoryName") %></p>
                            <h3 class="text-sm mt-1 leading-snug line-clamp-2 group-hover:underline"><%#: Eval("ProductName") %></h3>
                            <div class="mt-1.5 flex items-baseline gap-2 text-sm font-medium">
                                <span><%#: Eval("EffectivePrice", "{0:N0}₫") %></span>
                                <asp:Panel ID="pnlOldPrice" runat="server" Visible='<%# (bool)Eval("HasSale") %>'>
                                    <span class="text-neutral-400 line-through font-normal"><%#: Eval("Price", "{0:N0}₫") %></span>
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
            <p class="font-serif text-2xl lg:text-4xl leading-snug max-w-3xl mx-auto">
                Ít mà chất — mỗi món trong tủ đồ NOVA đều mặc được 365 ngày.
            </p>
            <a href="<%: ResolveUrl("~/Products.aspx") %>"
                class="inline-block mt-8 border border-white text-white hover:bg-white hover:text-neutral-900 px-6 py-3 text-xs font-semibold uppercase tracking-widest transition">
                Khám phá bộ sưu tập
            </a>
        </div>
    </section>

    <!-- SẢN PHẨM MỚI NHẤT -->
    <section class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 pt-14">
        <div class="flex items-end justify-between border-b border-neutral-900 pb-3">
            <h2 class="font-serif text-2xl lg:text-3xl">Mới nhất</h2>
            <a href="<%: ResolveUrl("~/Products.aspx") %>"
                class="text-xs uppercase tracking-wider hover:text-neutral-500 transition">Xem tất cả</a>
        </div>
        <div class="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-4 gap-6 mt-8">
            <asp:Repeater ID="rptLatest" runat="server">
                <ItemTemplate>
                    <a href='<%#: "ProductDetail.aspx?id=" + Eval("ProductID") %>' class="group block">
                        <div class="relative overflow-hidden bg-neutral-100">
                            <img src='<%#: Eval("Thumbnail") %>' alt='<%#: Eval("ProductName") %>'
                                class="aspect-[3/4] w-full object-cover group-hover:scale-105 transition-transform duration-500" />
                            <asp:Panel ID="pnlSale" runat="server" Visible='<%# (bool)Eval("HasSale") %>'
                                CssClass="absolute top-2 left-2 bg-red-600 text-white text-[10px] font-semibold uppercase tracking-wider px-2 py-1">
                                -<%#: Eval("DiscountPercent") %>%
                            </asp:Panel>
                        </div>
                        <div class="mt-3">
                            <p class="text-[11px] uppercase tracking-wider text-neutral-500"><%#: Eval("Category.CategoryName") %></p>
                            <h3 class="text-sm mt-1 leading-snug line-clamp-2 group-hover:underline"><%#: Eval("ProductName") %></h3>
                            <div class="mt-1.5 flex items-baseline gap-2 text-sm font-medium">
                                <span><%#: Eval("EffectivePrice", "{0:N0}₫") %></span>
                                <asp:Panel ID="pnlOldPrice" runat="server" Visible='<%# (bool)Eval("HasSale") %>'>
                                    <span class="text-neutral-400 line-through font-normal"><%#: Eval("Price", "{0:N0}₫") %></span>
                                </asp:Panel>
                            </div>
                        </div>
                    </a>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </section>

</asp:Content>
