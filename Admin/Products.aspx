<%@ Page Title="Quản lý Sản phẩm" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Products.aspx.cs" Inherits="NovaShop.Admin.Products" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="max-w-7xl mx-auto">
        <header class="mb-8 border-b border-neutral-200 pb-6">
            <p class="text-xs font-semibold uppercase tracking-widest text-neutral-500">NOVA.VN · Sản phẩm</p>
            <h1 class="mt-2 text-3xl font-serif font-semibold tracking-wide text-neutral-950">Quản lý sản phẩm</h1>
            <p class="mt-2 max-w-2xl text-sm leading-6 text-neutral-600">Lọc theo danh mục, tìm theo tên, thêm/sửa/ngừng bán sản phẩm và quản lý hình ảnh.</p>
        </header>

        <section aria-labelledby="productFilterHeading" class="mb-6 border border-neutral-200 bg-white p-5">
            <h2 id="productFilterHeading" class="text-lg font-semibold text-neutral-950">Tìm kiếm &amp; lọc sản phẩm</h2>
            <asp:Panel ID="pnlProductFilter" runat="server" DefaultButton="btnFilterProducts" CssClass="mt-4 grid grid-cols-1 gap-4 md:grid-cols-12 md:items-end">
                <div class="md:col-span-5">
                    <asp:Label ID="lblSearchProduct" runat="server" AssociatedControlID="txtSearchProduct" CssClass="mb-1 block text-sm font-medium" Text="Từ khóa" />
                    <asp:TextBox ID="txtSearchProduct" runat="server" CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm transition focus:border-neutral-900 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900" MaxLength="120" AutoCompleteType="Disabled" Placeholder="Tên sản phẩm hoặc mã ID…" />
                </div>
                <div class="md:col-span-4">
                    <asp:Label ID="lblCategoryFilter" runat="server" AssociatedControlID="ddlCategoryFilter" CssClass="mb-1 block text-sm font-medium" Text="Danh mục" />
                    <asp:DropDownList ID="ddlCategoryFilter" runat="server" CssClass="w-full border border-neutral-300 bg-white px-3.5 py-2.5 text-sm transition focus:border-neutral-900 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900" AutoPostBack="true" OnSelectedIndexChanged="ddlCategoryFilter_SelectedIndexChanged" />
                </div>
                <div class="md:col-span-3 flex flex-wrap gap-2">
                    <asp:Button ID="btnFilterProducts" runat="server" Text="Lọc" OnClick="btnFilterProducts_Click" CausesValidation="false" CssClass="flex-1 cursor-pointer bg-neutral-900 px-4 py-2.5 text-xs font-semibold uppercase tracking-widest text-white transition hover:bg-neutral-800 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2" />
                    <asp:Button ID="btnClearProductFilters" runat="server" Text="Xóa lọc" OnClick="btnClearProductFilters_Click" CausesValidation="false" CssClass="cursor-pointer border border-neutral-300 px-4 py-2.5 text-xs font-semibold uppercase tracking-widest text-neutral-700 transition hover:bg-neutral-100 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2" />
                </div>
            </asp:Panel>
        </section>

        <section aria-labelledby="productListHeading" class="mb-8 border border-neutral-200 bg-white">
            <div class="border-b border-neutral-200 p-5">
                <a href="#productForm" class="float-right bg-neutral-900 px-3 py-2 text-sm text-white hover:bg-neutral-700">Thêm / sửa</a>
                <h2 id="productListHeading" class="text-lg font-semibold text-neutral-950">Danh sách sản phẩm</h2>
                <p class="text-sm text-neutral-600">Hiển thị <span class="font-semibold tabular-nums text-neutral-950"><asp:Literal ID="litProductCount" runat="server" /></span> sản phẩm. Sản phẩm đã có lịch sử đơn hàng không thể xóa (hãy chọn Ngừng bán).</p>
            </div>
            <div class="overflow-x-auto">
                <table class="records w-full text-left text-sm">
                    <caption class="sr-only">Danh sách sản phẩm có thể sửa, xóa hoặc ngừng bán</caption>
                    <thead class="bg-neutral-50 text-xs uppercase tracking-wider text-neutral-500">
                        <tr>
                            <th scope="col" class="px-5 py-3">Sản phẩm</th>
                            <th scope="col" class="px-5 py-3">Danh mục</th>

                            <th scope="col" class="px-5 py-3 text-right">Giá bán</th>
                            <th scope="col" class="px-5 py-3 text-right">Tồn kho</th>
                            <th scope="col" class="px-5 py-3">Trạng thái</th>
                            <th scope="col" class="px-5 py-3 text-right">Thao tác</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptProducts" runat="server" OnItemCommand="rptProducts_ItemCommand">
                            <ItemTemplate>
                                <tr class="border-t border-neutral-200 align-top">
                                    <td data-label="Sản phẩm" class="px-5 py-3">
                                        <div class="flex min-w-0 items-center gap-3">
                                            <asp:Image ID="imgProduct" runat="server" Visible='<%# HasProductImage(Eval("Thumbnail")) %>' ImageUrl='<%# ResolveProductImageUrl(Eval("Thumbnail")) %>' AlternateText='<%# Convert.ToString(Eval("ProductName")) %>' Width="48" Height="64" CssClass="h-16 w-12 shrink-0 border border-neutral-200 bg-neutral-100 object-cover" />
                                            <asp:Panel ID="pnlNoImage" runat="server" Visible='<%# !HasProductImage(Eval("Thumbnail")) %>' CssClass="flex h-16 w-12 shrink-0 items-center justify-center border border-neutral-200 bg-neutral-100 text-[10px] font-medium uppercase text-neutral-400">
                                                No img
                                            </asp:Panel>
                                            <div class="min-w-0">
                                                <p class="font-medium break-words text-neutral-950"><%# Encode(Eval("ProductName")) %></p>
                                                <p class="text-xs text-neutral-500 tabular-nums">ID #<%# Eval("ProductID") %><%# (bool)Eval("IsFeatured") ? " · Nổi bật" : string.Empty %></p>
                                            </div>
                                        </div>
                                    </td>
                                    <td data-label="Danh mục" class="px-5 py-3 break-words"><%# Encode(Eval("CategoryName")) %></td>

                                    <td data-label="Giá bán" class="px-5 py-3 text-right tabular-nums">
                                        <p class="font-semibold"><%# FormatMoney(Eval("EffectivePrice")) %></p>
                                        <del class="text-xs text-neutral-500"><%# (bool)Eval("HasSale") ? FormatMoney(Eval("Price")) : "" %></del>
                                        <p class="text-xs <%# (bool)Eval("HasSale") ? "text-red-600 font-medium" : "text-neutral-500" %>"><%# (bool)Eval("HasSale") ? "Sale -" + Eval("DiscountPercent").ToString() + "%" : "Giá niêm yết" %></p>
                                    </td>
                                    <td data-label="Tồn kho" class="px-5 py-3 text-right tabular-nums">
                                        <a href="<%# ResolveUrl("~/Admin/ProductVariants.aspx?productId=" + Convert.ToString(Eval("ProductID"))) %>" class="inline-block text-right underline-offset-2 hover:underline">
                                            <p class="font-semibold text-neutral-950"><%# Eval("VariantCount") %> biến thể</p>
                                            <p class="text-xs <%# StockSummaryCss(Eval("TotalStock")) %>">Tồn: <%# Eval("TotalStock") %></p>
                                        </a>
                                    </td>
                                    <td data-label="Trạng thái" class="px-5 py-3">
                                        <span class="<%# (bool)Eval("IsActive") ? "inline-flex border border-green-300 bg-green-50 px-2 py-1 text-xs font-semibold text-green-800" : "inline-flex border border-neutral-300 bg-neutral-100 px-2 py-1 text-xs font-semibold text-neutral-600" %>">
                                            <%# (bool)Eval("IsActive") ? "Đang bán" : "Ngừng bán" %>
                                        </span>
                                    </td>
                                    <td data-label="Thao tác" class="px-5 py-3">
                                        <div class="flex flex-wrap justify-end gap-2">
                                            <asp:Button ID="btnEditProduct" runat="server" Text="Sửa" CommandName="Edit" CommandArgument='<%# Eval("ProductID") %>' CausesValidation="false" CssClass="cursor-pointer border border-neutral-900 px-3 py-1.5 text-xs font-semibold uppercase tracking-wider text-neutral-950 transition hover:bg-neutral-900 hover:text-white focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2" />
                                            <asp:HyperLink ID="lnkVariants" runat="server" Text="Biến thể" NavigateUrl='<%# "~/Admin/ProductVariants.aspx?productId=" + Convert.ToString(Eval("ProductID")) %>' CssClass="inline-flex border border-neutral-300 px-3 py-1.5 text-xs font-semibold uppercase tracking-wider text-neutral-700 transition hover:bg-neutral-100 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2" />
                                            <asp:Button ID="btnToggleProductActive" runat="server" Text='<%# (bool)Eval("IsActive") ? "Ngừng bán" : "Bán lại" %>' CommandName="ToggleActive" CommandArgument='<%# Eval("ProductID") %>' CausesValidation="false" CssClass="cursor-pointer border border-neutral-300 px-3 py-1.5 text-xs font-semibold uppercase tracking-wider text-neutral-700 transition hover:bg-neutral-100 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2" />
                                            <asp:Button ID="btnDeleteProduct" runat="server" Text="Xóa" CommandName="Delete" CommandArgument='<%# Eval("ProductID") %>' CausesValidation="false" OnClientClick="return confirm('Xóa sản phẩm này? Biến thể và ảnh phụ đi kèm sẽ bị xóa. Sản phẩm đã có đơn hàng sẽ không bị xóa.');" CssClass="cursor-pointer border border-red-300 px-3 py-1.5 text-xs font-semibold uppercase tracking-wider text-red-700 transition hover:bg-red-50 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-red-700 focus-visible:ring-offset-2" />
                                        </div>
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </div>
            <asp:Panel ID="pnlEmptyProducts" runat="server" Visible="false" CssClass="border-t border-neutral-200 p-5 text-sm text-neutral-600">
                Không tìm thấy sản phẩm phù hợp. Hãy thêm sản phẩm mới hoặc xóa bớt điều kiện lọc.
            </asp:Panel>
            <asp:Panel ID="pnlProductPager" runat="server" Visible="false" CssClass="flex flex-wrap items-center justify-between gap-3 border-t border-neutral-200 bg-neutral-50 px-5 py-3 text-sm">
                <p class="text-xs text-neutral-600 tabular-nums"><asp:Literal ID="litProductPageInfo" runat="server" /></p>
                <div class="flex items-center gap-2">
                    <asp:Button ID="btnProductPrev" runat="server" Text="‹ Trang trước" OnClick="btnProductPrev_Click" CausesValidation="false" CssClass="cursor-pointer border border-neutral-300 bg-white px-3 py-1.5 text-xs font-semibold uppercase tracking-wider text-neutral-800 transition hover:border-neutral-900 disabled:cursor-not-allowed disabled:opacity-40 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900" />
                    <asp:Button ID="btnProductNext" runat="server" Text="Trang sau ›" OnClick="btnProductNext_Click" CausesValidation="false" CssClass="cursor-pointer border border-neutral-300 bg-white px-3 py-1.5 text-xs font-semibold uppercase tracking-wider text-neutral-800 transition hover:border-neutral-900 disabled:cursor-not-allowed disabled:opacity-40 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900" />
                </div>
            </asp:Panel>
        </section>

        <section id="productForm" aria-labelledby="productFormHeading" class="border border-neutral-200 bg-white p-5">
            <h2 id="productFormHeading" class="text-lg font-semibold text-neutral-950">Thêm / sửa sản phẩm</h2>
            <p class="mt-1 text-sm text-neutral-600"><asp:Literal ID="litProductFormMode" runat="server" Text="Thêm sản phẩm mới" /></p>

            <asp:Label ID="lblProductMessage" runat="server" Visible="false" CssClass="mt-4 block border p-3 text-sm" aria-live="polite" />
            <asp:ValidationSummary ID="vsProduct" runat="server" ValidationGroup="Product" HeaderText="Kiểm tra lại thông tin sản phẩm:" CssClass="mt-4 border border-red-300 bg-red-50 p-3 text-sm text-red-800" DisplayMode="BulletList" SetFocusOnError="true" />

            <div class="mt-5 grid grid-cols-1 gap-4 lg:grid-cols-2">
                <asp:HiddenField ID="hfProductID" runat="server" Value="0" />
                <div class="lg:col-span-2">
                    <asp:Label ID="lblProductName" runat="server" AssociatedControlID="txtProductName" CssClass="mb-1 block text-sm font-medium" Text="Tên sản phẩm" />
                    <asp:TextBox ID="txtProductName" runat="server" CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm transition focus:border-neutral-900 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900" MaxLength="200" AutoCompleteType="Disabled" Placeholder="Ví dụ: Áo thun Cotton 250gsm Form Regular…" />
                    <asp:RequiredFieldValidator ID="rfvProductName" runat="server" ControlToValidate="txtProductName" ValidationGroup="Product" ErrorMessage="Nhập tên sản phẩm." Display="Dynamic" CssClass="mt-1 block text-sm text-red-700" SetFocusOnError="true" />
                </div>
                <div>
                    <asp:Label ID="lblCategory" runat="server" AssociatedControlID="ddlCategory" CssClass="mb-1 block text-sm font-medium" Text="Danh mục" />
                    <asp:DropDownList ID="ddlCategory" runat="server" CssClass="w-full border border-neutral-300 bg-white px-3.5 py-2.5 text-sm transition focus:border-neutral-900 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900" />
                    <asp:RequiredFieldValidator ID="rfvCategory" runat="server" ControlToValidate="ddlCategory" ValidationGroup="Product" InitialValue="" ErrorMessage="Chọn danh mục." Display="Dynamic" CssClass="mt-1 block text-sm text-red-700" SetFocusOnError="true" />
                </div>
                <div>
                    <asp:Label ID="lblPrice" runat="server" AssociatedControlID="txtPrice" CssClass="mb-1 block text-sm font-medium" Text="Giá gốc (₫)" />
                    <asp:TextBox ID="txtPrice" runat="server" TextMode="Number" CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm tabular-nums transition focus:border-neutral-900 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900" AutoCompleteType="Disabled" Placeholder="299000" />
                    <asp:RequiredFieldValidator ID="rfvPrice" runat="server" ControlToValidate="txtPrice" ValidationGroup="Product" ErrorMessage="Nhập giá gốc." Display="Dynamic" CssClass="mt-1 block text-sm text-red-700" SetFocusOnError="true" />
                    <asp:RangeValidator ID="rvPrice" CultureInvariantValues="true" runat="server" ControlToValidate="txtPrice" ValidationGroup="Product" MinimumValue="1" MaximumValue="999999999999" Type="Double" ErrorMessage="Giá gốc phải lớn hơn 0." Display="Dynamic" CssClass="mt-1 block text-sm text-red-700" SetFocusOnError="true" />
                </div>
                <div>
                    <asp:Label ID="lblSalePrice" runat="server" AssociatedControlID="txtSalePrice" CssClass="mb-1 block text-sm font-medium" Text="Giá khuyến mãi / Sale (₫)" />
                    <asp:TextBox ID="txtSalePrice" runat="server" TextMode="Number" CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm tabular-nums transition focus:border-neutral-900 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900" AutoCompleteType="Disabled" Placeholder="Để trống nếu không giảm giá…" />
                    <asp:RangeValidator ID="rvSalePrice" CultureInvariantValues="true" runat="server" ControlToValidate="txtSalePrice" ValidationGroup="Product" MinimumValue="1" MaximumValue="999999999999" Type="Double" ErrorMessage="Giá sale phải lớn hơn 0." Display="Dynamic" CssClass="mt-1 block text-sm text-red-700" SetFocusOnError="true" />
                    <asp:CompareValidator ID="cvSalePrice" CultureInvariantValues="true" runat="server" ControlToValidate="txtSalePrice" ControlToCompare="txtPrice" ValidationGroup="Product" Operator="LessThan" Type="Double" ErrorMessage="Giá sale phải nhỏ hơn giá gốc." Display="Dynamic" CssClass="mt-1 block text-sm text-red-700" SetFocusOnError="true" />
                </div>
                <div class="lg:col-span-2">
                    <asp:Label ID="lblThumbnail" runat="server" AssociatedControlID="txtThumbnail" CssClass="mb-1 block text-sm font-medium" Text="Đường dẫn / URL ảnh đại diện" />
                    <asp:TextBox ID="txtThumbnail" runat="server" TextMode="SingleLine" CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm transition focus:border-neutral-900 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900" MaxLength="500" AutoCompleteType="Disabled" Placeholder="https://… hoặc ~/Assets/images/products/anh.jpg" />
                    <p class="mt-1 text-xs text-neutral-500">Chấp nhận URL ngoài (http/https) hoặc đường dẫn nội bộ (~/ hoặc /). Nếu upload file bên dưới, ảnh upload sẽ được ưu tiên.</p>
                </div>
                <div class="lg:col-span-2">
                    <asp:Label ID="lblProductImage" runat="server" AssociatedControlID="fuProductImage" CssClass="mb-1 block text-sm font-medium" Text="Upload ảnh mới từ máy" />
                    <asp:FileUpload ID="fuProductImage" runat="server" CssClass="block w-full border border-neutral-300 bg-white px-3.5 py-2.5 text-sm file:mr-4 file:cursor-pointer file:border-0 file:bg-neutral-900 file:px-4 file:py-2 file:text-xs file:font-semibold file:uppercase file:tracking-wider file:text-white hover:file:bg-neutral-800" Accept="image/jpeg,image/png,image/gif,image/webp" />
                    <p class="mt-1 text-xs text-neutral-500">Hỗ trợ JPG, PNG, GIF hoặc WebP, tối đa 5 MB. Tự động lưu vào ~/Assets/images/products/.</p>
                </div>
                <div class="lg:col-span-2">
                    <asp:Label ID="lblDescription" runat="server" AssociatedControlID="txtDescription" CssClass="mb-1 block text-sm font-medium" Text="Mô tả sản phẩm" />
                    <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="5" CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm transition focus:border-neutral-900 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900" AutoCompleteType="Disabled" Placeholder="Chất liệu, phom dáng, hướng dẫn bảo quản…" />
                </div>
                <div class="flex items-center gap-2">
                    <asp:CheckBox ID="chkIsFeatured" runat="server" CssClass="h-4 w-4 border-neutral-300" />
                    <asp:Label ID="lblIsFeatured" runat="server" AssociatedControlID="chkIsFeatured" CssClass="text-sm font-medium cursor-pointer" Text="Đánh dấu Sản phẩm nổi bật (Trang chủ)" />
                </div>
                <div class="flex items-center gap-2">
                    <asp:CheckBox ID="chkProductIsActive" runat="server" Checked="true" CssClass="h-4 w-4 border-neutral-300" />
                    <asp:Label ID="lblProductIsActive" runat="server" AssociatedControlID="chkProductIsActive" CssClass="text-sm font-medium cursor-pointer" Text="Đang mở bán trên cửa hàng" />
                </div>
                <div class="flex flex-wrap gap-2 pt-2 lg:col-span-2">
                    <asp:Button ID="btnSaveProduct" runat="server" Text="Thêm sản phẩm" OnClick="btnSaveProduct_Click" ValidationGroup="Product" CausesValidation="true" CssClass="cursor-pointer bg-neutral-900 px-5 py-2.5 text-xs font-semibold uppercase tracking-widest text-white transition hover:bg-neutral-800 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2" />
                    <asp:Button ID="btnCancelProduct" runat="server" Text="Hủy sửa" OnClick="btnCancelProduct_Click" CausesValidation="false" Visible="false" CssClass="cursor-pointer border border-neutral-900 px-5 py-2.5 text-xs font-semibold uppercase tracking-widest text-neutral-950 transition hover:bg-neutral-100 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2" />
                </div>
            </div>
        </section>
    </div>
</asp:Content>
