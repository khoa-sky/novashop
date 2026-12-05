<%@ Page Title="Chi tiết sản phẩm" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ProductDetail.aspx.cs" Inherits="NovaShop.ProductDetail" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- SẢN PHẨM KHÔNG TỒN TẠI -->
    <asp:Panel ID="pnlNotFound" runat="server" Visible="false" CssClass="max-w-7xl mx-auto px-4 py-24 text-center">
        <p class="font-serif text-2xl">Sản phẩm không tồn tại hoặc đã ngừng kinh doanh</p>
        <a href="<%: ResolveUrl("~/Products.aspx") %>"
            class="inline-block mt-6 border border-neutral-900 text-neutral-900 hover:bg-neutral-100 px-6 py-3 text-xs font-semibold uppercase tracking-widest transition">
            Xem tất cả sản phẩm
        </a>
    </asp:Panel>

    <asp:Panel ID="pnlDetail" runat="server">
        <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">

            <!-- CRUMB -->
            <p class="text-xs uppercase tracking-wider text-neutral-500">
                <a href="<%: ResolveUrl("~/Default.aspx") %>" class="hover:text-neutral-900">Trang chủ</a>
                <span class="mx-1">/</span>
                <a href='<%= CategoryUrl %>' class="hover:text-neutral-900"><%= HttpUtility.HtmlEncode(CategoryName) %></a>
                <span class="mx-1">/</span>
                <span class="text-neutral-900"><%= HttpUtility.HtmlEncode(ProductName) %></span>
            </p>

            <div class="mt-6 grid lg:grid-cols-2 gap-10 lg:gap-16">

                <!-- CỘT TRÁI: ẢNH -->
                <div>
                    <div class="bg-neutral-100 overflow-hidden">
                        <img id="mainImage" src="<%= MainImageUrl %>" alt="<%= HttpUtility.HtmlEncode(ProductName) %>"
                            class="w-full aspect-[3/4] object-cover" />
                    </div>
                    <div class="mt-3 flex gap-3 overflow-x-auto pb-1">
                        <asp:Repeater ID="rptThumbs" runat="server">
                            <ItemTemplate>
                                <img src='<%#: Eval(".") %>' alt="Ảnh sản phẩm"
                                    class="w-16 h-20 object-cover bg-neutral-100 border border-neutral-200 hover:border-neutral-900 cursor-pointer shrink-0 transition"
                                    onclick="var m=document.getElementById('mainImage'); if(m) m.src=this.src;" />
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>

                <!-- CỘT PHẢI: THÔNG TIN -->
                <div>
                    <p class="text-xs uppercase tracking-wider text-neutral-500"><%= HttpUtility.HtmlEncode(CategoryName) %></p>
                    <h1 class="font-serif text-3xl lg:text-4xl mt-2 leading-tight"><%= HttpUtility.HtmlEncode(ProductName) %></h1>

                    <div class="mt-4 flex items-baseline gap-3">
                        <span class="text-2xl font-medium"><%= EffectivePrice %></span>
                        <asp:Panel ID="pnlOldPrice" runat="server" Visible="false">
                            <span class="text-neutral-400 line-through text-lg"><%= OriginalPrice %></span>
                        </asp:Panel>
                        <asp:Panel ID="pnlDiscount" runat="server" Visible="false"
                            CssClass="bg-red-600 text-white text-[10px] font-semibold uppercase tracking-wider px-2 py-1">
                            Giảm <%= DiscountPercent %>%
                        </asp:Panel>
                    </div>

                    <p class="mt-5 text-sm text-neutral-600 leading-relaxed whitespace-pre-line"><%= HtmlDescription %></p>

                    <hr class="my-6 border-neutral-200" />

                    <!-- CHỌN BIỂN THỂ -->
                    <div>
                        <label for="<%= ddlVariant.ClientID %>" class="block text-xs uppercase tracking-wider font-medium text-neutral-600 mb-1.5">
                            Chọn Màu sắc &amp; Size
                        </label>
                        <asp:DropDownList ID="ddlVariant" runat="server" AutoPostBack="true"
                            OnSelectedIndexChanged="ddlVariant_SelectedIndexChanged"
                            CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm bg-white focus:outline-none focus:border-neutral-900 transition">
                        </asp:DropDownList>
                        <asp:Label ID="lblStock" runat="server" CssClass="block mt-2 text-xs font-medium"></asp:Label>
                    </div>

                    <!-- SỐ LƯỢNG + THÊM VÀO GIỎ -->
                    <div class="mt-5 flex flex-wrap items-center gap-4">
                        <div>
                            <label for="<%= txtQuantity.ClientID %>" class="block text-xs uppercase tracking-wider font-medium text-neutral-600 mb-1.5">
                                Số lượng
                            </label>
                            <asp:TextBox ID="txtQuantity" runat="server" Text="1" TextMode="Number" min="1" MaxLength="4"
                                CssClass="w-24 border border-neutral-300 px-3.5 py-2.5 text-sm focus:outline-none focus:border-neutral-900 transition" />
                        </div>
                        <asp:Button ID="btnAddToCart" runat="server" Text="Thêm vào giỏ hàng" OnClick="btnAddToCart_Click"
                            CssClass="mt-6 bg-neutral-900 text-white hover:bg-neutral-700 px-8 py-3.5 text-xs font-semibold uppercase tracking-widest transition disabled:opacity-40 disabled:cursor-not-allowed" />
                    </div>

                    <asp:Label ID="lblMessage" runat="server" Visible="false"
                        CssClass="block mt-4 px-4 py-3 text-sm border"></asp:Label>

                    <!-- THÔNG TIN BỔ SUNG -->
                    <div class="mt-8 border border-neutral-200 divide-y divide-neutral-200 text-sm">
                        <div class="flex justify-between px-4 py-3">
                            <span class="text-neutral-500">Danh mục</span>
                            <a href='<%= CategoryUrl %>' class="hover:underline"><%= HttpUtility.HtmlEncode(CategoryName) %></a>
                        </div>
                        <div class="flex justify-between px-4 py-3">
                            <span class="text-neutral-500">Mã sản phẩm</span>
                            <span>NV-P<%= ProductId %></span>
                        </div>
                        <div class="flex justify-between px-4 py-3">
                            <span class="text-neutral-500">Giao hàng</span>
                            <span>Toàn quốc, từ 2 - 5 ngày</span>
                        </div>
                    </div>
                </div>
            </div>

            <!-- SẢN PHẨM LIÊN QUAN -->
            <asp:Panel ID="pnlRelated" runat="server" Visible="false" CssClass="mt-16">
                <div class="flex items-end justify-between border-b border-neutral-900 pb-3">
                    <h2 class="font-serif text-2xl lg:text-3xl">Sản phẩm liên quan</h2>
                    <a href='<%= CategoryUrl %>' class="text-xs uppercase tracking-wider hover:text-neutral-500 transition">Xem thêm</a>
                </div>
                <div class="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-4 gap-6 mt-8">
                    <asp:Repeater ID="rptRelated" runat="server">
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
            </asp:Panel>

        </div>
    </asp:Panel>

</asp:Content>
