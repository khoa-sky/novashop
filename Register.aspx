<%@ Page Title="Đăng ký tài khoản" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="NovaShop.Register" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="max-w-lg mx-auto px-4 sm:px-6 py-12 lg:py-16">
        <div class="border border-neutral-200 bg-white p-6 sm:p-8">
            <header class="border-b border-neutral-200 pb-5 mb-6">
                <p class="text-[11px] uppercase tracking-[0.2em] font-medium text-neutral-500">NOVA.VN · Thành viên mới</p>
                <h1 class="font-serif text-3xl tracking-wide text-neutral-900 mt-2">Đăng ký tài khoản</h1>
                <p class="text-sm text-neutral-600 mt-1.5">Tạo tài khoản để lưu địa chỉ giao hàng và quản lý lịch sử đơn hàng.</p>
            </header>

            <asp:Panel ID="pnlFeedback" runat="server" Visible="false" aria-live="polite" CssClass="mb-5 border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-800">
                <asp:Label ID="lblMessage" runat="server" />
            </asp:Panel>

            <asp:ValidationSummary ID="vsRegister" runat="server" ValidationGroup="Register"
                HeaderText="Vui lòng kiểm tra lại thông tin đăng ký:"
                CssClass="mb-5 border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-800"
                DisplayMode="BulletList" SetFocusOnError="true" />

            <asp:Panel ID="pnlRegisterForm" runat="server" DefaultButton="btnRegister" CssClass="space-y-4">
                <div>
                    <label for="<%= txtFullName.ClientID %>" class="block text-xs font-medium uppercase tracking-wider text-neutral-600 mb-1.5">
                        Họ và tên <span class="text-red-600" aria-hidden="true">*</span>
                    </label>
                    <asp:TextBox ID="txtFullName" runat="server" MaxLength="100"
                        autocomplete="name"
                        placeholder="Ví dụ: Nguyễn Văn A"
                        CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm text-neutral-900 focus:outline-none focus:border-neutral-900 focus-visible:ring-2 focus-visible:ring-neutral-900 transition" />
                    <asp:RequiredFieldValidator ID="rfvFullName" runat="server" ControlToValidate="txtFullName"
                        ValidationGroup="Register" ErrorMessage="Vui lòng nhập họ và tên."
                        Display="Dynamic" CssClass="mt-1 block text-xs text-red-600" SetFocusOnError="true" />
                </div>

                <div class="grid grid-cols-1 sm:grid-cols-2 gap-4">
                    <div>
                        <label for="<%= txtEmail.ClientID %>" class="block text-xs font-medium uppercase tracking-wider text-neutral-600 mb-1.5">
                            Email <span class="text-red-600" aria-hidden="true">*</span>
                        </label>
                        <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" MaxLength="150"
                            autocomplete="email" spellcheck="false"
                            placeholder="email@example.com"
                            CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm text-neutral-900 focus:outline-none focus:border-neutral-900 focus-visible:ring-2 focus-visible:ring-neutral-900 transition" />
                        <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                            ValidationGroup="Register" ErrorMessage="Vui lòng nhập email."
                            Display="Dynamic" CssClass="mt-1 block text-xs text-red-600" SetFocusOnError="true" />
                        <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail"
                            ValidationGroup="Register" ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                            ErrorMessage="Định dạng email không hợp lệ."
                            Display="Dynamic" CssClass="mt-1 block text-xs text-red-600" SetFocusOnError="true" />
                    </div>

                    <div>
                        <label for="<%= txtPhone.ClientID %>" class="block text-xs font-medium uppercase tracking-wider text-neutral-600 mb-1.5">
                            Số điện thoại <span class="text-red-600" aria-hidden="true">*</span>
                        </label>
                        <asp:TextBox ID="txtPhone" runat="server" TextMode="Phone" MaxLength="20"
                            autocomplete="tel"
                            placeholder="0901 234 567"
                            CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm text-neutral-900 focus:outline-none focus:border-neutral-900 focus-visible:ring-2 focus-visible:ring-neutral-900 transition" />
                        <asp:RequiredFieldValidator ID="rfvPhone" runat="server" ControlToValidate="txtPhone"
                            ValidationGroup="Register" ErrorMessage="Vui lòng nhập số điện thoại."
                            Display="Dynamic" CssClass="mt-1 block text-xs text-red-600" SetFocusOnError="true" />
                        <asp:RegularExpressionValidator ID="revPhone" runat="server" ControlToValidate="txtPhone"
                            ValidationGroup="Register" ValidationExpression="^\+?[\d\s\-]{9,20}$"
                            ErrorMessage="Số điện thoại không hợp lệ (9–15 chữ số)."
                            Display="Dynamic" CssClass="mt-1 block text-xs text-red-600" SetFocusOnError="true" />
                    </div>
                </div>

                <div>
                    <label for="<%= txtAddress.ClientID %>" class="block text-xs font-medium uppercase tracking-wider text-neutral-600 mb-1.5">
                        Địa chỉ giao hàng
                    </label>
                    <asp:TextBox ID="txtAddress" runat="server" MaxLength="300"
                        autocomplete="street-address"
                        placeholder="Số nhà, đường, phường/xã, quận/huyện, tỉnh/thành phố…"
                        CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm text-neutral-900 focus:outline-none focus:border-neutral-900 focus-visible:ring-2 focus-visible:ring-neutral-900 transition" />
                </div>

                <div class="grid grid-cols-1 sm:grid-cols-2 gap-4">
                    <div>
                        <label for="<%= txtPassword.ClientID %>" class="block text-xs font-medium uppercase tracking-wider text-neutral-600 mb-1.5">
                            Mật khẩu <span class="text-red-600" aria-hidden="true">*</span>
                        </label>
                        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" MaxLength="100"
                            autocomplete="new-password"
                            placeholder="Tối thiểu 6 ký tự…"
                            CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm text-neutral-900 focus:outline-none focus:border-neutral-900 focus-visible:ring-2 focus-visible:ring-neutral-900 transition" />
                        <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword"
                            ValidationGroup="Register" ErrorMessage="Vui lòng nhập mật khẩu."
                            Display="Dynamic" CssClass="mt-1 block text-xs text-red-600" SetFocusOnError="true" />
                    </div>

                    <div>
                        <label for="<%= txtConfirmPassword.ClientID %>" class="block text-xs font-medium uppercase tracking-wider text-neutral-600 mb-1.5">
                            Nhập lại mật khẩu <span class="text-red-600" aria-hidden="true">*</span>
                        </label>
                        <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password" MaxLength="100"
                            autocomplete="new-password"
                            placeholder="Nhập lại mật khẩu…"
                            CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm text-neutral-900 focus:outline-none focus:border-neutral-900 focus-visible:ring-2 focus-visible:ring-neutral-900 transition" />
                        <asp:RequiredFieldValidator ID="rfvConfirmPassword" runat="server" ControlToValidate="txtConfirmPassword"
                            ValidationGroup="Register" ErrorMessage="Vui lòng xác nhận mật khẩu."
                            Display="Dynamic" CssClass="mt-1 block text-xs text-red-600" SetFocusOnError="true" />
                        <asp:CompareValidator ID="cvConfirmPassword" runat="server" ControlToValidate="txtConfirmPassword"
                            ControlToCompare="txtPassword" Operator="Equal" Type="String"
                            ValidationGroup="Register" ErrorMessage="Mật khẩu xác nhận không khớp."
                            Display="Dynamic" CssClass="mt-1 block text-xs text-red-600" SetFocusOnError="true" />
                    </div>
                </div>

                <div class="pt-2">
                    <asp:Button ID="btnRegister" runat="server" Text="Tạo tài khoản" OnClick="btnRegister_Click"
                        ValidationGroup="Register" CausesValidation="true"
                        CssClass="w-full cursor-pointer bg-neutral-900 text-white hover:bg-neutral-800 px-6 py-3 text-xs font-semibold uppercase tracking-widest transition focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2" />
                </div>
            </asp:Panel>

            <div class="mt-6 pt-5 border-t border-neutral-200 flex flex-col gap-3 text-center">
                <p class="text-sm text-neutral-600">Đã có tài khoản NOVA.VN?</p>
                <asp:HyperLink ID="lnkLogin" runat="server" NavigateUrl="~/Login.aspx"
                    CssClass="block w-full border border-neutral-900 text-neutral-900 hover:bg-neutral-900 hover:text-white px-6 py-2.5 text-xs font-semibold uppercase tracking-widest transition focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2">
                    Đăng nhập ngay
                </asp:HyperLink>
            </div>
        </div>
    </div>
</asp:Content>
