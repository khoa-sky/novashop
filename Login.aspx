<%@ Page Title="Đăng nhập" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="NovaShop.Login" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="max-w-md mx-auto px-4 sm:px-6 py-12 lg:py-16">
        <div class="border border-neutral-200 bg-white p-6 sm:p-8">
            <header class="border-b border-neutral-200 pb-5 mb-6">
                <p class="text-[11px] uppercase tracking-[0.2em] font-medium text-neutral-500">NOVA.VN · Tài khoản</p>
                <h1 class="font-serif text-3xl tracking-wide text-neutral-900 mt-2">Đăng nhập</h1>
                <p class="text-sm text-neutral-600 mt-1.5">Đăng nhập để theo dõi đơn hàng và thanh toán nhanh hơn.</p>
            </header>

            <asp:Panel ID="pnlFeedback" runat="server" Visible="false" aria-live="polite" CssClass="mb-5 border px-4 py-3 text-sm">
                <asp:Label ID="lblMessage" runat="server" />
            </asp:Panel>

            <asp:ValidationSummary ID="vsLogin" runat="server" ValidationGroup="Login"
                HeaderText="Vui lòng kiểm tra lại:"
                CssClass="mb-5 border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-800"
                DisplayMode="BulletList" SetFocusOnError="true" />

            <asp:Panel ID="pnlLoginForm" runat="server" DefaultButton="btnLogin" CssClass="space-y-4">
                <div>
                    <label for="<%= txtEmail.ClientID %>" class="block text-xs font-medium uppercase tracking-wider text-neutral-600 mb-1.5">
                        Email <span class="text-red-600" aria-hidden="true">*</span>
                    </label>
                    <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" MaxLength="150"
                        autocomplete="email" spellcheck="false"
                        placeholder="email@example.com"
                        CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm text-neutral-900 focus:outline-none focus:border-neutral-900 focus-visible:ring-2 focus-visible:ring-neutral-900 transition" />
                    <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                        ValidationGroup="Login" ErrorMessage="Vui lòng nhập email."
                        Display="Dynamic" CssClass="mt-1 block text-xs text-red-600" SetFocusOnError="true" />
                </div>

                <div>
                    <label for="<%= txtPassword.ClientID %>" class="block text-xs font-medium uppercase tracking-wider text-neutral-600 mb-1.5">
                        Mật khẩu <span class="text-red-600" aria-hidden="true">*</span>
                    </label>
                    <div class="relative">
                        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" MaxLength="100"
                            autocomplete="current-password"
                            placeholder="Nhập mật khẩu…"
                            CssClass="w-full border border-neutral-300 px-3.5 pr-16 py-2.5 text-sm text-neutral-900 focus:outline-none focus:border-neutral-900 focus-visible:ring-2 focus-visible:ring-neutral-900 transition" />
                        <button type="button" data-toggle-pwd="<%= txtPassword.ClientID %>"
                            aria-label="Hiện mật khẩu" aria-pressed="false"
                            class="absolute right-2 top-1/2 -translate-y-1/2 cursor-pointer px-2 py-1 text-[11px] font-medium uppercase tracking-wider text-neutral-500 hover:text-neutral-900 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 transition">
                            Hiện
                        </button>
                    </div>
                    <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword"
                        ValidationGroup="Login" ErrorMessage="Vui lòng nhập mật khẩu."
                        Display="Dynamic" CssClass="mt-1 block text-xs text-red-600" SetFocusOnError="true" />
                </div>

                <div class="pt-2">
                    <asp:Button ID="btnLogin" runat="server" Text="Đăng nhập" OnClick="btnLogin_Click"
                        ValidationGroup="Login" CausesValidation="true"
                        CssClass="w-full cursor-pointer bg-neutral-900 text-white hover:bg-neutral-800 px-6 py-3 text-xs font-semibold uppercase tracking-widest transition focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2" />
                </div>
            </asp:Panel>

            <div class="mt-6 pt-5 border-t border-neutral-200 flex flex-col gap-3 text-center">
                <p class="text-sm text-neutral-600">Chưa có tài khoản NOVA.VN?</p>
                <asp:HyperLink ID="lnkRegister" runat="server" NavigateUrl="~/Register.aspx"
                    CssClass="block w-full border border-neutral-900 text-neutral-900 hover:bg-neutral-900 hover:text-white px-6 py-2.5 text-xs font-semibold uppercase tracking-widest transition focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2">
                    Đăng ký tài khoản mới
                </asp:HyperLink>
                <a href="<%: ResolveUrl("~/Default.aspx") %>" class="text-xs text-neutral-500 hover:text-neutral-900 underline underline-offset-2 transition">
                    Quay lại trang chủ
                </a>
            </div>
        </div>
    </div>

    <script>
        (function () {
            "use strict";
            var buttons = document.querySelectorAll("[data-toggle-pwd]");
            for (var i = 0; i < buttons.length; i++) {
                (function (btn) {
                    btn.addEventListener("click", function () {
                        var input = document.getElementById(btn.getAttribute("data-toggle-pwd"));
                        if (!input) return;
                        var isHidden = input.type === "password";
                        input.type = isHidden ? "text" : "password";
                        btn.textContent = isHidden ? "Ẩn" : "Hiện";
                        btn.setAttribute("aria-label", isHidden ? "Ẩn mật khẩu" : "Hiện mật khẩu");
                        btn.setAttribute("aria-pressed", isHidden ? "true" : "false");
                    });
                })(buttons[i]);
            }
        })();
    </script>
</asp:Content>
