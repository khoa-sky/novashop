<%@ Page Title="Danh sách sản phẩm" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Products.aspx.cs" Inherits="NovaShop.Products" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-10">

        <!-- ĐẦU TRANG -->
        <div class="border-b border-neutral-900 pb-4">
            <p class="text-xs uppercase tracking-wider text-neutral-500">
                <a href="<%: ResolveUrl("~/Default.aspx") %>" class="hover:text-neutral-900">Trang chủ</a>
                <span class="mx-1">/</span>
                <asp:Label ID="lblBreadcrumb" runat="server" Text="Tất cả sản phẩm"></asp:Label>
            </p>
            <h1 class="font-serif text-3xl lg:text-4xl mt-2">
                <asp:Label ID="lblHeading" runat="server" Text="Tất cả sản phẩm"></asp:Label>
            </h1>
            <p class="text-sm text-neutral-500 mt-2">
                <asp:Label ID="lblResultCount" runat="server"></asp:Label>
            </p>
        </div>

        <!-- THANH BỘ LỌC -->
        <div class="mt-6 border border-neutral-200 p-4 md:p-5 grid gap-4 md:grid-cols-12 items-end">
            <div class="md:col-span-4">
                <label for="<%= txtSearch.ClientID %>" class="block text-xs uppercase tracking-wider font-medium text-neutral-600 mb-1.5">Tìm kiếm</label>
                <asp:TextBox ID="txtSearch" runat="server" MaxLength="100"
                    CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm focus:outline-none focus:border-neutral-900 transition"
                    placeholder="Tên áo, quần..."></asp:TextBox>
            </div>
            <div class="md:col-span-3">
                <label for="<%= ddlCategory.ClientID %>" class="block text-xs uppercase tracking-wider font-medium text-neutral-600 mb-1.5">Danh mục</label>
                <asp:DropDownList ID="ddlCategory" runat="server"
                    CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm bg-white focus:outline-none focus:border-neutral-900 transition">
                </asp:DropDownList>
            </div>
            <div class="md:col-span-3">
                <label for="<%= ddlSort.ClientID %>" class="block text-xs uppercase tracking-wider font-medium text-neutral-600 mb-1.5">Sắp xếp</label>
                <asp:DropDownList ID="ddlSort" runat="server"
                    CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm bg-white focus:outline-none focus:border-neutral-900 transition">
                    <asp:ListItem Value="newest" Text="Mới nhất"></asp:ListItem>
                    <asp:ListItem Value="price_asc" Text="Giá thấp đến cao"></asp:ListItem>
                    <asp:ListItem Value="price_desc" Text="Giá cao đến thấp"></asp:ListItem>
                    <asp:ListItem Value="name_asc" Text="Tên A → Z"></asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="md:col-span-2 flex flex-col gap-2">
                <asp:Button ID="btnFilter" runat="server" Text="Lọc" OnClick="btnFilter_Click"
                    CssClass="w-full bg-neutral-900 text-white hover:bg-neutral-700 px-6 py-2.5 text-xs font-semibold uppercase tracking-widest transition" />
                <asp:LinkButton ID="btnClear" runat="server" Text="Xóa bộ lọc" OnClick="btnClear_Click"
                    CssClass="text-xs text-neutral-500 hover:text-neutral-900 underline text-center" />
            </div>
            <div class="md:col-span-12 flex items-center gap-2 pt-1">
                <asp:CheckBox ID="chkSale" runat="server" />
                <label for="<%= chkSale.ClientID %>" class="text-sm text-neutral-700 select-none cursor-pointer">Chỉ xem đồ giảm giá</label>
            </div>
        </div>

        <!-- LƯỚI SẢN PHẨM -->
        <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="mt-16 text-center py-16 border border-dashed border-neutral-300">
            <p class="font-serif text-xl">Không tìm thấy sản phẩm phù hợp</p>
            <p class="text-sm text-neutral-500 mt-2">Thử đổi từ khóa hoặc xóa bớt bộ lọc.</p>
            <a href="<%: ResolveUrl("~/Products.aspx") %>"
                class="inline-block mt-5 border border-neutral-900 text-neutral-900 hover:bg-neutral-100 px-6 py-3 text-xs font-semibold uppercase tracking-widest transition">
                Xem tất cả sản phẩm
            </a>
        </asp:Panel>

        <div class="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-4 gap-6 mt-8">
            <asp:Repeater ID="rptProducts" runat="server">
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

        <!-- PHÂN TRANG -->
        <div class="mt-10 flex flex-wrap items-center justify-center gap-2">
            <asp:Literal ID="litPager" runat="server"></asp:Literal>
        </div>

    </div>

</asp:Content>
