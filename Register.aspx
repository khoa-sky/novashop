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
                        <div class="relative">
                            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" MaxLength="100"
                                autocomplete="new-password"
                                placeholder="Tối thiểu 6 ký tự…"
                                CssClass="w-full border border-neutral-300 px-3.5 pr-16 py-2.5 text-sm text-neutral-900 focus:outline-none focus:border-neutral-900 focus-visible:ring-2 focus-visible:ring-neutral-900 transition" />
                            <button type="button" data-toggle-pwd="<%= txtPassword.ClientID %>"
                                aria-label="Hiện mật khẩu" aria-pressed="false"
                                class="absolute right-2 top-1/2 -translate-y-1/2 cursor-pointer px-2 py-1 text-[11px] font-medium uppercase tracking-wider text-neutral-500 hover:text-neutral-900 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 transition">
                                Hiện
                            </button>
                        </div>
                        <div id="novaPwdStrength" class="mt-2 hidden" aria-live="polite">
                            <div class="grid grid-cols-3 gap-1 h-1">
                                <span id="novaPwdBar1" class="bg-neutral-200 transition-colors"></span>
                                <span id="novaPwdBar2" class="bg-neutral-200 transition-colors"></span>
                                <span id="novaPwdBar3" class="bg-neutral-200 transition-colors"></span>
                            </div>
                            <p id="novaPwdLabel" class="mt-1 text-[11px] text-neutral-500"></p>
                        </div>
                        <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword"
                            ValidationGroup="Register" ErrorMessage="Vui lòng nhập mật khẩu."
                            Display="Dynamic" CssClass="mt-1 block text-xs text-red-600" SetFocusOnError="true" />
                    </div>

                    <div>
                        <label for="<%= txtConfirmPassword.ClientID %>" class="block text-xs font-medium uppercase tracking-wider text-neutral-600 mb-1.5">
                            Nhập lại mật khẩu <span class="text-red-600" aria-hidden="true">*</span>
                        </label>
                        <div class="relative">
                            <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password" MaxLength="100"
                                autocomplete="new-password"
                                placeholder="Nhập lại mật khẩu…"
                                CssClass="w-full border border-neutral-300 px-3.5 pr-16 py-2.5 text-sm text-neutral-900 focus:outline-none focus:border-neutral-900 focus-visible:ring-2 focus-visible:ring-neutral-900 transition" />
                            <button type="button" data-toggle-pwd="<%= txtConfirmPassword.ClientID %>"
                                aria-label="Hiện mật khẩu xác nhận" aria-pressed="false"
                                class="absolute right-2 top-1/2 -translate-y-1/2 cursor-pointer px-2 py-1 text-[11px] font-medium uppercase tracking-wider text-neutral-500 hover:text-neutral-900 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 transition">
                                Hiện
                            </button>
                        </div>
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

            var pwdInput = document.getElementById("<%= txtPassword.ClientID %>");
            var wrap = document.getElementById("novaPwdStrength");
            var bar1 = document.getElementById("novaPwdBar1");
            var bar2 = document.getElementById("novaPwdBar2");
            var bar3 = document.getElementById("novaPwdBar3");
            var label = document.getElementById("novaPwdLabel");
            if (pwdInput && wrap && bar1 && bar2 && bar3 && label) {
                pwdInput.addEventListener("input", function () {
                    var val = pwdInput.value || "";
                    if (!val.length) {
                        wrap.classList.add("hidden");
                        return;
                    }
                    wrap.classList.remove("hidden");
                    var score = 0;
                    if (val.length >= 6) score++;
                    if (val.length >= 8 && /[A-Za-z]/.test(val) && /\d/.test(val)) score++;
                    if (val.length >= 10 && /[^A-Za-z0-9]/.test(val)) score++;

                    bar1.className = "bg-neutral-200 transition-colors";
                    bar2.className = "bg-neutral-200 transition-colors";
                    bar3.className = "bg-neutral-200 transition-colors";

                    if (score <= 1) {
                        bar1.className = "bg-red-500 transition-colors";
                        label.textContent = "Độ mạnh: Yếu (nên từ 8 ký tự gồm chữ và số)";
                        label.className = "mt-1 text-[11px] text-red-600";
                    } else if (score === 2) {
                        bar1.className = "bg-amber-500 transition-colors";
                        bar2.className = "bg-amber-500 transition-colors";
                        label.textContent = "Độ mạnh: Trung bình";
                        label.className = "mt-1 text-[11px] text-amber-700";
                    } else {
                        bar1.className = "bg-emerald-600 transition-colors";
                        bar2.className = "bg-emerald-600 transition-colors";
                        bar3.className = "bg-emerald-600 transition-colors";
                        label.textContent = "Độ mạnh: Tốt";
                        label.className = "mt-1 text-[11px] text-emerald-700";
                    }
                });
            }
        })();
    </script>
</asp:Content>
