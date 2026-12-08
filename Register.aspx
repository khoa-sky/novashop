<%@ Page Title="Đăng ký tài khoản" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="NovaShop.Register" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="max-w-md mx-auto px-4 py-12">
        <h1 class="text-2xl font-semibold mb-4">Đăng ký tài khoản</h1>
        <div id="divError" runat="server" class="bg-red-100 border-l-4 border-red-500 text-red-700 p-4 rounded mb-4" style="display:none;">
            <p><span id="spnErrorMessage" runat="server"></span></p>
        </div>
        <div class="space-y-4">
            <div>
                <label class="block text-sm font-medium uppercase tracking-wider text-neutral-600 mb-2">Họ tên</label>
                <asp:TextBox ID="txtFullName" runat="server" CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm focus:outline-none focus:border-neutral-900 transition" placeholder="Ví dụ: Nguyễn Văn A" />
            </div>
            <div>
                <label class="block text-sm font-medium uppercase tracking-wider text-neutral-600 mb-2">Email</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm focus:outline-none focus:border-neutral-900 transition" placeholder="email@example.com" />
            </div>
            <div>
                <label class="block text-sm font-medium uppercase tracking-wider text-neutral-600 mb-2">Số điện thoại</label>
                <asp:TextBox ID="txtPhone" runat="server" CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm focus:outline-none focus:border-neutral-900 transition" placeholder="09xx-xxxxxxx" />
            </div>
            <div>
                <label class="block text-sm font-medium uppercase tracking-wider text-neutral-600 mb-2">Địa chỉ</label>
                <asp:TextBox ID="txtAddress" runat="server" CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm focus:outline-none focus:border-neutral-900 transition" placeholder="Địa chỉ của bạn" />
            </div>
            <div class="relative">
                <label class="block text-sm font-medium uppercase tracking-wider text-neutral-600 mb-2">Mật khẩu</label>
                <asp:TextBox ID="txtPassword" runat="server" CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm focus:outline-none focus:border-neutral-900 transition" type="password" placeholder="••••••••" />
            </div>
            <div class="relative">
                <label class="block text-sm font-medium uppercase tracking-wider text-neutral-600 mb-2">Xác nhận mật khẩu</label>
                <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm focus:outline-none focus:border-neutral-900 transition" type="password" placeholder="••••••••" />
            </div>
            <div>
                <asp:Button ID="btnRegister" runat="server" Text="Đăng ký" CssClass="bg-neutral-900 text-white hover:bg-neutral-800 px-6 py-3 text-xs font-semibold uppercase tracking-widest transition" OnClick="btnRegister_Click" />
                <asp:LinkButton ID="lnkLogin" runat="server" CssClass="border border-neutral-900 text-neutral-900 hover:bg-neutral-800 hover:text-white px-6 py-3 text-xs font-semibold uppercase tracking-widest transition" OnClick="lnkLogin_Click">Đã có tài khoản - Đăng nhập</asp:LinkButton>
            </div>
        </div>
    </div>
</asp:Content>