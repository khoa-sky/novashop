<%@ Page Title="Danh sách sản phẩm" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Products.aspx.cs" Inherits="NovaShop.Products" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-10">

        <!-- ĐẦU TRANG -->
        <div class="border-b border-neutral-900 pb-5">
            <nav aria-label="Đường dẫn" class="text-xs uppercase tracking-wider text-neutral-500">
                <a href="<%: ResolveUrl("~/Default.aspx") %>" class="nova-focus hover:text-neutral-900 transition-colors">Trang chủ</a>
                <span class="mx-1.5" aria-hidden="true">/</span>
                <asp:Label ID="lblBreadcrumb" runat="server" Text="Tất cả sản phẩm" CssClass="text-neutral-900"></asp:Label>
            </nav>
            <div class="mt-2.5 flex flex-wrap items-baseline justify-between gap-3">
                <h1 class="font-serif nova-heading-balance text-3xl lg:text-4xl text-neutral-900">
                    <asp:Label ID="lblHeading" runat="server" Text="Tất cả sản phẩm"></asp:Label>
                </h1>
                <p class="text-xs uppercase tracking-wider text-neutral-500 nova-tabular">
                    <asp:Label ID="lblResultCount" runat="server"></asp:Label>
                </p>
            </div>
        </div>

        <!-- THANH BỘ LỌC -->
        <asp:Panel ID="pnlSearchFilter" runat="server" DefaultButton="btnFilter" CssClass="mt-6 bg-neutral-50 border border-neutral-200 p-4 md:p-5 grid gap-4 md:grid-cols-12 items-end">
            <div class="md:col-span-4">
                <label for="<%= txtSearch.ClientID %>" class="block text-xs uppercase tracking-wider font-medium text-neutral-600 mb-1.5">
                    Tìm kiếm
                </label>
                <asp:TextBox ID="txtSearch" runat="server" MaxLength="100"
                    CssClass="w-full bg-white border border-neutral-300 px-3.5 py-2.5 text-sm focus:outline-none focus:border-neutral-900 transition-colors"
                    placeholder="Tên áo, quần…" autocomplete="off" data-nova-search-input="1"></asp:TextBox>
            </div>
            <div class="md:col-span-3">
                <label for="<%= ddlCategory.ClientID %>" class="block text-xs uppercase tracking-wider font-medium text-neutral-600 mb-1.5">
                    Danh mục
                </label>
                <asp:DropDownList ID="ddlCategory" runat="server"
                    CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm bg-white text-neutral-900 focus:outline-none focus:border-neutral-900 transition-colors">
                </asp:DropDownList>
            </div>
            <div class="md:col-span-3">
                <label for="<%= ddlSort.ClientID %>" class="block text-xs uppercase tracking-wider font-medium text-neutral-600 mb-1.5">
                    Sắp xếp
                </label>
                <asp:DropDownList ID="ddlSort" runat="server"
                    CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm bg-white text-neutral-900 focus:outline-none focus:border-neutral-900 transition-colors">
                    <asp:ListItem Value="newest" Text="Mới nhất"></asp:ListItem>
                    <asp:ListItem Value="price_asc" Text="Giá thấp đến cao"></asp:ListItem>
                    <asp:ListItem Value="price_desc" Text="Giá cao đến thấp"></asp:ListItem>
                    <asp:ListItem Value="name_asc" Text="Tên A – Z"></asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="md:col-span-2 flex flex-col gap-2">
                <asp:Button ID="btnFilter" runat="server" Text="Áp dụng lọc" OnClick="btnFilter_Click"
                    CssClass="nova-focus w-full bg-neutral-900 text-white hover:bg-neutral-800 px-5 py-2.5 text-xs font-semibold uppercase tracking-widest cursor-pointer transition-colors duration-200" />
                <asp:LinkButton ID="btnClear" runat="server" Text="Xóa bộ lọc" OnClick="btnClear_Click" Visible="false"
                    CssClass="nova-focus text-xs text-neutral-600 hover:text-neutral-900 underline underline-offset-2 text-center transition-colors" />
            </div>

            <div class="md:col-span-3">
                <label for="<%= txtMinPrice.ClientID %>" class="block text-xs uppercase tracking-wider font-medium text-neutral-600 mb-1.5">
                    Giá từ (₫)
                </label>
                <asp:TextBox ID="txtMinPrice" runat="server" TextMode="Number" min="0" step="10000" MaxLength="12"
                    CssClass="w-full bg-white border border-neutral-300 px-3.5 py-2 text-sm nova-tabular focus:outline-none focus:border-neutral-900 transition-colors"
                    placeholder="Ví dụ: 150000" autocomplete="off"></asp:TextBox>
            </div>
            <div class="md:col-span-3">
                <label for="<%= txtMaxPrice.ClientID %>" class="block text-xs uppercase tracking-wider font-medium text-neutral-600 mb-1.5">
                    Giá đến (₫)
                </label>
                <asp:TextBox ID="txtMaxPrice" runat="server" TextMode="Number" min="0" step="10000" MaxLength="12"
                    CssClass="w-full bg-white border border-neutral-300 px-3.5 py-2 text-sm nova-tabular focus:outline-none focus:border-neutral-900 transition-colors"
                    placeholder="Ví dụ: 500000" autocomplete="off"></asp:TextBox>
            </div>
            <div class="md:col-span-6 flex items-center pb-2">
                <label for="<%= chkSale.ClientID %>" class="inline-flex items-center gap-2 text-sm text-neutral-700 select-none cursor-pointer">
                    <asp:CheckBox ID="chkSale" runat="server" CssClass="accent-neutral-900" />
                    <span>Chỉ xem sản phẩm đang giảm giá (SALE)</span>
                </label>
            </div>

            <div class="md:col-span-12 flex flex-wrap items-center gap-2 pt-1">
                <span class="text-xs uppercase tracking-wider font-medium text-neutral-500 mr-1">Chọn nhanh giá:</span>
                <asp:Literal ID="litQuickPriceLinks" runat="server"></asp:Literal>
            </div>

            <div class="md:col-span-12">
                <asp:Literal ID="litActiveFilters" runat="server"></asp:Literal>
            </div>
        </asp:Panel>

        <!-- TRẠNG THÁI TRỐNG -->
        <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="mt-14 text-center py-16 px-4 border border-dashed border-neutral-300 bg-neutral-50/50">
            <p class="font-serif text-2xl text-neutral-900">Không tìm thấy sản phẩm phù hợp</p>
            <p class="text-sm text-neutral-500 mt-2 max-w-md mx-auto">
                Hãy thử đổi từ khóa tìm kiếm, chọn danh mục khác hoặc xóa bớt điều kiện lọc hiện tại.
            </p>
            <a href="<%: ResolveUrl("~/Products.aspx") %>"
                class="nova-focus inline-block mt-6 border border-neutral-900 text-neutral-900 hover:bg-neutral-900 hover:text-white px-6 py-3 text-xs font-semibold uppercase tracking-widest transition-colors duration-200">
                Xem tất cả sản phẩm
            </a>
        </asp:Panel>

        <!-- LƯỚI SẢN PHẨM -->
        <div class="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-4 gap-6 mt-8">
            <asp:Repeater ID="rptProducts" runat="server">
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

        <!-- PHÂN TRANG -->
        <nav aria-label="Phân trang sản phẩm" class="mt-12 flex flex-wrap items-center justify-center gap-2 nova-tabular">
            <asp:Literal ID="litPager" runat="server"></asp:Literal>
        </nav>

    </div>

</asp:Content>
