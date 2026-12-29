<%@ Page Title="Quản lý Biến thể Size/Màu" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="ProductVariants.aspx.cs" Inherits="NovaShop.Admin.ProductVariants" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="max-w-7xl mx-auto">
        <header class="mb-8 border-b border-neutral-200 pb-6">
            <p class="text-xs font-semibold uppercase tracking-widest text-neutral-500">NOVA.VN · Tồn kho</p>
            <h1 class="mt-2 text-3xl font-serif font-semibold tracking-wide text-neutral-950">Quản lý biến thể Size / Màu</h1>
            <p class="mt-2 max-w-2xl text-sm leading-6 text-neutral-600">Quản lý SKU, màu sắc, kích cỡ và cập nhật nhanh tồn kho theo từng sản phẩm.</p>
        </header>

        <asp:HiddenField ID="hfProductID" runat="server" Value="" />
        <asp:HiddenField ID="hfVariantID" runat="server" Value="0" />

        <section aria-labelledby="productSelectHeading" class="mb-6 border border-neutral-200 bg-white p-5">
            <h2 id="productSelectHeading" class="text-lg font-semibold text-neutral-950">Chọn sản phẩm</h2>
            <div class="mt-4 grid grid-cols-1 gap-4 md:grid-cols-[minmax(0,1fr)_auto] md:items-end">
                <div>
                    <asp:Label ID="lblProduct" runat="server" AssociatedControlID="ddlProduct" CssClass="mb-1 block text-sm font-medium" Text="Sản phẩm" />
                    <asp:DropDownList ID="ddlProduct" runat="server" CssClass="w-full border border-neutral-300 bg-white px-3.5 py-2.5 text-sm transition focus:border-neutral-900 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900" AutoPostBack="true" OnSelectedIndexChanged="ddlProduct_SelectedIndexChanged" />
                </div>
                <a href="<%: ResolveUrl("~/Admin/Products.aspx") %>" class="inline-flex justify-center border border-neutral-900 px-5 py-2.5 text-xs font-semibold uppercase tracking-widest text-neutral-950 transition hover:bg-neutral-900 hover:text-white focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2">Quay lại sản phẩm</a>
            </div>
            <p class="mt-3 text-sm text-neutral-600"><asp:Literal ID="litSelectedProduct" runat="server" /></p>
        </section>

        <asp:Panel ID="pnlNoProduct" runat="server" Visible="false" CssClass="mb-6 border border-amber-300 bg-amber-50 p-5 text-sm text-amber-900">
            Chưa có sản phẩm nào. Hãy thêm sản phẩm trong trang Quản lý sản phẩm trước khi tạo biến thể.
        </asp:Panel>

        <div class="grid grid-cols-1 gap-6 xl:grid-cols-[minmax(0,1fr)_380px]">
            <section aria-labelledby="variantListHeading" class="min-w-0 border border-neutral-200 bg-white">
                <div class="border-b border-neutral-200 p-5">
                    <h2 id="variantListHeading" class="text-lg font-semibold text-neutral-950">Danh sách biến thể</h2>
                    <p class="text-sm text-neutral-600">Tổng số: <span class="font-semibold tabular-nums text-neutral-950"><asp:Literal ID="litVariantCount" runat="server" /></span> biến thể. Biến thể đã có trong đơn hàng không thể xóa (hãy cập nhật tồn kho về 0).</p>
                </div>
                <div class="overflow-x-auto">
                    <table class="records w-full text-left text-sm">
                        <caption class="sr-only">Danh sách biến thể Size Màu và tồn kho</caption>
                        <thead class="bg-neutral-50 text-xs uppercase tracking-wider text-neutral-500">
                            <tr>
                                <th scope="col" class="px-5 py-3">SKU</th>
                                <th scope="col" class="px-5 py-3">Màu</th>
                                <th scope="col" class="px-5 py-3">Size</th>
                                <th scope="col" class="px-5 py-3 text-right">Tồn kho</th>
                                <th scope="col" class="px-5 py-3 text-right">Cập nhật nhanh</th>
                                <th scope="col" class="px-5 py-3 text-right">Thao tác</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptVariants" runat="server" OnItemCommand="rptVariants_ItemCommand">
                                <ItemTemplate>
                                    <tr class="border-t border-neutral-200 align-top">
                                        <td data-label="SKU" class="px-5 py-3">
                                            <p class="font-medium break-all text-neutral-950"><%# Encode(Eval("SKU")) %></p>
                                            <p class="text-xs text-neutral-500 tabular-nums">ID #<%# Eval("VariantID") %></p>
                                        </td>
                                        <td data-label="Màu" class="px-5 py-3 break-words"><%# Encode(Eval("ColorName")) %></td>
                                        <td data-label="Size" class="px-5 py-3 font-medium"><%# Encode(Eval("SizeName")) %></td>
                                        <td data-label="Tồn kho" class="px-5 py-3 text-right tabular-nums">
                                            <span class="<%# StockBadgeCss(Eval("StockQuantity")) %>">
                                                <%# FormatStockLabel(Eval("StockQuantity")) %>
                                            </span>
                                        </td>
                                        <td data-label="Cập nhật nhanh" class="px-5 py-3">
                                            <div class="flex min-w-[148px] justify-end gap-2">
                                                <asp:TextBox ID="txtStockQuantityEdit" runat="server" Text='<%# Eval("StockQuantity").ToString() %>' TextMode="Number" CssClass="w-24 border border-neutral-300 px-3 py-1.5 text-sm tabular-nums transition focus:border-neutral-900 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900" AutoCompleteType="Disabled" aria-label="Số lượng tồn kho" />
                                                <asp:Button ID="btnUpdateStock" runat="server" Text="Lưu" CommandName="UpdateStock" CommandArgument='<%# Eval("VariantID") %>' CausesValidation="false" CssClass="cursor-pointer border border-neutral-900 px-3 py-1.5 text-xs font-semibold uppercase tracking-wider text-neutral-950 transition hover:bg-neutral-900 hover:text-white focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2" />
                                            </div>
                                        </td>
                                        <td data-label="Thao tác" class="px-5 py-3">
                                            <div class="flex flex-wrap justify-end gap-2">
                                                <asp:Button ID="btnEditVariant" runat="server" Text="Sửa" CommandName="Edit" CommandArgument='<%# Eval("VariantID") %>' CausesValidation="false" CssClass="cursor-pointer border border-neutral-900 px-3 py-1.5 text-xs font-semibold uppercase tracking-wider text-neutral-950 transition hover:bg-neutral-900 hover:text-white focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2" />
                                                <asp:Button ID="btnDeleteVariant" runat="server" Text="Xóa" CommandName="Delete" CommandArgument='<%# Eval("VariantID") %>' CausesValidation="false" OnClientClick="return confirm('Xóa biến thể này? Biến thể đã có trong đơn hàng sẽ không bị xóa.');" CssClass="cursor-pointer border border-red-300 px-3 py-1.5 text-xs font-semibold uppercase tracking-wider text-red-700 transition hover:bg-red-50 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-red-700 focus-visible:ring-offset-2" />
                                            </div>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                </div>
                <asp:Panel ID="pnlEmptyVariants" runat="server" Visible="false" CssClass="border-t border-neutral-200 p-5 text-sm text-neutral-600">
                    Chưa có biến thể nào cho sản phẩm này. Thêm Màu sắc, Size và số lượng tồn kho ở biểu mẫu bên cạnh.
                </asp:Panel>
            </section>

            <asp:Panel ID="pnlVariantForm" runat="server" Visible="true" CssClass="border border-neutral-200 bg-white p-5 self-start">
                <h2 id="variantFormHeading" class="text-lg font-semibold text-neutral-950">Thêm / sửa biến thể</h2>
                <p class="mt-1 text-sm text-neutral-600"><asp:Literal ID="litVariantFormMode" runat="server" Text="Thêm biến thể mới" /></p>

                <asp:Label ID="lblVariantMessage" runat="server" Visible="false" CssClass="mt-4 block border p-3 text-sm" aria-live="polite" />
                <asp:ValidationSummary ID="vsVariant" runat="server" ValidationGroup="Variant" HeaderText="Kiểm tra lại thông tin biến thể:" CssClass="mt-4 border border-red-300 bg-red-50 p-3 text-sm text-red-800" DisplayMode="BulletList" SetFocusOnError="true" />

                <div class="mt-5 space-y-4">
                    <div>
                        <asp:Label ID="lblSKU" runat="server" AssociatedControlID="txtSKU" CssClass="mb-1 block text-sm font-medium" Text="SKU" />
                        <asp:TextBox ID="txtSKU" runat="server" CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm transition focus:border-neutral-900 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900" MaxLength="60" AutoCompleteType="Disabled" Placeholder="Để trống để tự tạo mã NV-…" />
                        <p class="mt-1 text-xs text-neutral-500">Mã định danh duy nhất cho từng biến thể, hệ thống tự sinh nếu bỏ trống.</p>
                    </div>
                    <div>
                        <asp:Label ID="lblColorName" runat="server" AssociatedControlID="txtColorName" CssClass="mb-1 block text-sm font-medium" Text="Màu sắc" />
                        <asp:TextBox ID="txtColorName" runat="server" CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm transition focus:border-neutral-900 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900" MaxLength="50" AutoCompleteType="Disabled" Placeholder="Đen, Trắng, Xanh navy…" />
                        <asp:RequiredFieldValidator ID="rfvColorName" runat="server" ControlToValidate="txtColorName" ValidationGroup="Variant" ErrorMessage="Nhập màu sắc." Display="Dynamic" CssClass="mt-1 block text-sm text-red-700" SetFocusOnError="true" />
                    </div>
                    <div>
                        <asp:Label ID="lblSizeName" runat="server" AssociatedControlID="ddlSizeName" CssClass="mb-1 block text-sm font-medium" Text="Size" />
                        <asp:DropDownList ID="ddlSizeName" runat="server" CssClass="w-full border border-neutral-300 bg-white px-3.5 py-2.5 text-sm transition focus:border-neutral-900 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900">
                            <asp:ListItem Value="S">S</asp:ListItem>
                            <asp:ListItem Value="M">M</asp:ListItem>
                            <asp:ListItem Value="L">L</asp:ListItem>
                            <asp:ListItem Value="XL">XL</asp:ListItem>
                            <asp:ListItem Value="One Size">Một cỡ</asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvSizeName" runat="server" ControlToValidate="ddlSizeName" ValidationGroup="Variant" ErrorMessage="Chọn size." Display="Dynamic" CssClass="mt-1 block text-sm text-red-700" SetFocusOnError="true" />
                    </div>
                    <div>
                        <asp:Label ID="lblStockQuantity" runat="server" AssociatedControlID="txtStockQuantity" CssClass="mb-1 block text-sm font-medium" Text="Số lượng tồn kho" />
                        <asp:TextBox ID="txtStockQuantity" runat="server" Text="0" TextMode="Number" CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm tabular-nums transition focus:border-neutral-900 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900" AutoCompleteType="Disabled" />
                        <asp:RequiredFieldValidator ID="rfvStockQuantity" runat="server" ControlToValidate="txtStockQuantity" ValidationGroup="Variant" ErrorMessage="Nhập số lượng tồn kho." Display="Dynamic" CssClass="mt-1 block text-sm text-red-700" SetFocusOnError="true" />
                        <asp:RangeValidator ID="rvStockQuantity" runat="server" ControlToValidate="txtStockQuantity" ValidationGroup="Variant" MinimumValue="0" MaximumValue="999999" Type="Integer" ErrorMessage="Tồn kho từ 0 đến 999999." Display="Dynamic" CssClass="mt-1 block text-sm text-red-700" SetFocusOnError="true" />
                    </div>
                    <div class="flex flex-wrap gap-2 pt-2">
                        <asp:Button ID="btnSaveVariant" runat="server" Text="Thêm biến thể" OnClick="btnSaveVariant_Click" ValidationGroup="Variant" CausesValidation="true" CssClass="cursor-pointer bg-neutral-900 px-5 py-2.5 text-xs font-semibold uppercase tracking-widest text-white transition hover:bg-neutral-800 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2" />
                        <asp:Button ID="btnCancelVariant" runat="server" Text="Hủy sửa" OnClick="btnCancelVariant_Click" CausesValidation="false" Visible="false" CssClass="cursor-pointer border border-neutral-900 px-5 py-2.5 text-xs font-semibold uppercase tracking-widest text-neutral-950 transition hover:bg-neutral-100 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2" />
                    </div>
                </div>
            </asp:Panel>
        </div>
    </div>
</asp:Content>
