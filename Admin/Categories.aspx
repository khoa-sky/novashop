<%@ Page Title="Quản lý Danh mục" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Categories.aspx.cs" Inherits="NovaShop.Admin.Categories" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="max-w-7xl mx-auto">
        <header class="mb-8 border-b border-neutral-200 pb-6">
            <p class="text-xs font-semibold uppercase tracking-widest text-neutral-500">NOVA.VN · Danh mục</p>
            <h1 class="mt-2 text-3xl font-serif font-semibold tracking-wide text-neutral-950">Quản lý danh mục</h1>
            <p class="mt-2 max-w-2xl text-sm leading-6 text-neutral-600">Thêm, sửa, xóa, ẩn hiện và sắp xếp thứ tự danh mục hiển thị trên thanh menu cửa hàng.</p>
        </header>

        <div class="grid grid-cols-1 gap-6 xl:grid-cols-[minmax(0,1fr)_360px]">
            <section aria-labelledby="categoryListHeading" class="min-w-0 border border-neutral-200 bg-white">
                <div class="border-b border-neutral-200 p-5">
                    <h2 id="categoryListHeading" class="text-lg font-semibold text-neutral-950">Danh sách danh mục</h2>
                    <p class="text-sm text-neutral-600">Tổng số: <span class="font-semibold tabular-nums text-neutral-950"><asp:Literal ID="litCategoryCount" runat="server" /></span>. Danh mục đang chứa sản phẩm hoặc danh mục con không thể xóa.</p>
                </div>
                <div class="overflow-x-auto">
                    <table class="records w-full text-left text-sm">
                        <caption class="sr-only">Danh sách danh mục sản phẩm</caption>
                        <thead class="bg-neutral-50 text-xs uppercase tracking-wider text-neutral-500">
                            <tr>
                                <th scope="col" class="px-5 py-3 text-right">Thứ tự</th>
                                <th scope="col" class="px-5 py-3">Tên danh mục</th>
                                <th scope="col" class="px-5 py-3">Slug</th>
                                <th scope="col" class="px-5 py-3 text-right">Sản phẩm</th>
                                <th scope="col" class="px-5 py-3">Trạng thái</th>
                                <th scope="col" class="px-5 py-3 text-right">Thao tác</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptCategories" runat="server" OnItemCommand="rptCategories_ItemCommand">
                                <ItemTemplate>
                                    <tr class="border-t border-neutral-200 align-top">
                                        <td data-label="Thứ tự" class="px-5 py-3 text-right tabular-nums"><%# Eval("DisplayOrder") %></td>
                                        <td data-label="Tên danh mục" class="px-5 py-3">
                                            <p class="font-medium break-words"><%# Encode(Eval("CategoryName")) %></p>
                                            <p class="text-xs text-neutral-500 tabular-nums">ID #<%# Eval("CategoryID") %></p>
                                        </td>
                                        <td data-label="Slug" class="px-5 py-3 break-all text-neutral-600"><%# Encode(Eval("Slug")) %></td>
                                        <td data-label="Sản phẩm" class="px-5 py-3 text-right tabular-nums">
                                            <a href="<%# ResolveUrl("~/Admin/Products.aspx?categoryId=" + Convert.ToString(Eval("CategoryID"))) %>" class="font-medium text-neutral-900 underline-offset-2 hover:underline">
                                                <%# Eval("ProductCount") %>
                                            </a>
                                        </td>
                                        <td data-label="Trạng thái" class="px-5 py-3">
                                            <span class="<%# (bool)Eval("IsActive") ? "inline-flex border border-green-300 bg-green-50 px-2 py-1 text-xs font-semibold text-green-800" : "inline-flex border border-neutral-300 bg-neutral-100 px-2 py-1 text-xs font-semibold text-neutral-600" %>">
                                                <%# (bool)Eval("IsActive") ? "Đang hiện" : "Đang ẩn" %>
                                            </span>
                                        </td>
                                        <td data-label="Thao tác" class="px-5 py-3">
                                            <div class="flex flex-wrap justify-end gap-2">
                                                <asp:Button ID="btnEditCategory" runat="server" Text="Sửa" CommandName="Edit" CommandArgument='<%# Eval("CategoryID") %>' CausesValidation="false" CssClass="cursor-pointer border border-neutral-900 px-3 py-1.5 text-xs font-semibold uppercase tracking-wider text-neutral-950 transition hover:bg-neutral-900 hover:text-white focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2" />
                                                <asp:Button ID="btnToggleCategoryActive" runat="server" Text='<%# (bool)Eval("IsActive") ? "Ẩn" : "Hiện" %>' CommandName="ToggleActive" CommandArgument='<%# Eval("CategoryID") %>' CausesValidation="false" CssClass="cursor-pointer border border-neutral-300 px-3 py-1.5 text-xs font-semibold uppercase tracking-wider text-neutral-700 transition hover:bg-neutral-100 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2" />
                                                <asp:Button ID="btnDeleteCategory" runat="server" Text="Xóa" CommandName="Delete" CommandArgument='<%# Eval("CategoryID") %>' CausesValidation="false" OnClientClick="return confirm('Xóa danh mục này? Danh mục đang có sản phẩm hoặc danh mục con sẽ không bị xóa.');" CssClass="cursor-pointer border border-red-300 px-3 py-1.5 text-xs font-semibold uppercase tracking-wider text-red-700 transition hover:bg-red-50 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-red-700 focus-visible:ring-offset-2" />
                                            </div>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                </div>
                <asp:Panel ID="pnlEmptyCategories" runat="server" Visible="false" CssClass="border-t border-neutral-200 p-5 text-sm text-neutral-600">
                    Chưa có danh mục nào. Dùng biểu mẫu bên cạnh để thêm danh mục đầu tiên.
                </asp:Panel>
            </section>

            <section aria-labelledby="categoryFormHeading" class="border border-neutral-200 bg-white p-5 self-start">
                <h2 id="categoryFormHeading" class="text-lg font-semibold text-neutral-950">Thêm / sửa danh mục</h2>
                <p class="mt-1 text-sm text-neutral-600"><asp:Literal ID="litCategoryFormMode" runat="server" Text="Thêm danh mục mới" /></p>

                <asp:Label ID="lblCategoryMessage" runat="server" Visible="false" CssClass="mt-4 block border p-3 text-sm" aria-live="polite" />
                <asp:ValidationSummary ID="vsCategory" runat="server" ValidationGroup="Category" HeaderText="Kiểm tra lại thông tin danh mục:" CssClass="mt-4 border border-red-300 bg-red-50 p-3 text-sm text-red-800" DisplayMode="BulletList" SetFocusOnError="true" />

                <div class="mt-5 space-y-4">
                    <asp:HiddenField ID="hfCategoryID" runat="server" Value="0" />
                    <div>
                        <asp:Label ID="lblCategoryName" runat="server" AssociatedControlID="txtCategoryName" CssClass="mb-1 block text-sm font-medium" Text="Tên danh mục" />
                        <asp:TextBox ID="txtCategoryName" runat="server" CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm transition focus:border-neutral-900 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900" MaxLength="100" AutoCompleteType="Disabled" Placeholder="Ví dụ: Áo sơ mi…" />
                        <asp:RequiredFieldValidator ID="rfvCategoryName" runat="server" ControlToValidate="txtCategoryName" ValidationGroup="Category" ErrorMessage="Nhập tên danh mục." Display="Dynamic" CssClass="mt-1 block text-sm text-red-700" SetFocusOnError="true" />
                    </div>
                    <div>
                        <asp:Label ID="lblCategorySlug" runat="server" AssociatedControlID="txtSlug" CssClass="mb-1 block text-sm font-medium" Text="Slug" />
                        <asp:TextBox ID="txtSlug" runat="server" CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm transition focus:border-neutral-900 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900" MaxLength="120" AutoCompleteType="Disabled" Placeholder="Để trống để tự tạo từ tên…" />
                        <p class="mt-1 text-xs text-neutral-500">Đường dẫn không dấu, ví dụ: ao-so-mi.</p>
                    </div>
                    <div>
                        <asp:Label ID="lblDisplayOrder" runat="server" AssociatedControlID="txtDisplayOrder" CssClass="mb-1 block text-sm font-medium" Text="Thứ tự hiển thị" />
                        <asp:TextBox ID="txtDisplayOrder" runat="server" Text="0" TextMode="Number" CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm tabular-nums transition focus:border-neutral-900 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900" AutoCompleteType="Disabled" />
                        <asp:RequiredFieldValidator ID="rfvDisplayOrder" runat="server" ControlToValidate="txtDisplayOrder" ValidationGroup="Category" ErrorMessage="Nhập thứ tự hiển thị." Display="Dynamic" CssClass="mt-1 block text-sm text-red-700" SetFocusOnError="true" />
                        <asp:RangeValidator ID="rvDisplayOrder" runat="server" ControlToValidate="txtDisplayOrder" ValidationGroup="Category" MinimumValue="0" MaximumValue="9999" Type="Integer" ErrorMessage="Thứ tự từ 0 đến 9999." Display="Dynamic" CssClass="mt-1 block text-sm text-red-700" SetFocusOnError="true" />
                    </div>
                    <div class="flex items-center gap-2">
                        <asp:CheckBox ID="chkCategoryIsActive" runat="server" Checked="true" CssClass="h-4 w-4 border-neutral-300" />
                        <asp:Label ID="lblCategoryIsActive" runat="server" AssociatedControlID="chkCategoryIsActive" CssClass="text-sm font-medium cursor-pointer" Text="Hiện danh mục trên menu" />
                    </div>
                    <div class="flex flex-wrap gap-2 pt-2">
                        <asp:Button ID="btnSaveCategory" runat="server" Text="Thêm danh mục" OnClick="btnSaveCategory_Click" ValidationGroup="Category" CausesValidation="true" CssClass="cursor-pointer bg-neutral-900 px-5 py-2.5 text-xs font-semibold uppercase tracking-widest text-white transition hover:bg-neutral-800 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2" />
                        <asp:Button ID="btnCancelCategory" runat="server" Text="Hủy sửa" OnClick="btnCancelCategory_Click" CausesValidation="false" Visible="false" CssClass="cursor-pointer border border-neutral-900 px-5 py-2.5 text-xs font-semibold uppercase tracking-widest text-neutral-950 transition hover:bg-neutral-100 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2" />
                    </div>
                </div>
            </section>
        </div>
    </div>
</asp:Content>
