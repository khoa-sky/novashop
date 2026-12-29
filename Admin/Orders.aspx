<%@ Page Title="Quản lý Đơn hàng" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Orders.aspx.cs" Inherits="NovaShop.Admin.Orders" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="max-w-7xl mx-auto">
        <header class="mb-8 border-b border-neutral-200 pb-6">
            <p class="text-xs font-semibold uppercase tracking-widest text-neutral-500">NOVA.VN · Đơn hàng</p>
            <h1 class="mt-2 text-3xl font-serif font-semibold tracking-wide text-neutral-950">Quản lý đơn hàng</h1>
            <p class="mt-2 max-w-2xl text-sm leading-6 text-neutral-600">Lọc theo trạng thái, tìm theo mã đơn / tên / SĐT khách hàng, xem chi tiết món và cập nhật trạng thái (hủy đơn tự động hoàn kho, khôi phục từ hủy sẽ trừ lại kho).</p>
        </header>

        <section aria-labelledby="orderFilterHeading" class="mb-6 border border-neutral-200 bg-white p-5">
            <h2 id="orderFilterHeading" class="text-lg font-semibold text-neutral-950">Tìm kiếm &amp; lọc đơn hàng</h2>
            <asp:Panel ID="pnlOrderFilter" runat="server" DefaultButton="btnFilterOrders" CssClass="mt-4 grid grid-cols-1 gap-4 md:grid-cols-12 md:items-end">
                <div class="md:col-span-5">
                    <asp:Label ID="lblSearchOrder" runat="server" AssociatedControlID="txtSearchOrder" CssClass="mb-1 block text-sm font-medium" Text="Tìm nhanh" />
                    <asp:TextBox ID="txtSearchOrder" runat="server" CssClass="w-full border border-neutral-300 px-3.5 py-2.5 text-sm transition focus:border-neutral-900 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900" MaxLength="100" AutoCompleteType="Disabled" Placeholder="Mã đơn (#1), tên khách hoặc số điện thoại…" />
                </div>
                <div class="md:col-span-4">
                    <asp:Label ID="lblOrderStatusFilter" runat="server" AssociatedControlID="ddlOrderStatusFilter" CssClass="mb-1 block text-sm font-medium" Text="Trạng thái" />
                    <asp:DropDownList ID="ddlOrderStatusFilter" runat="server" CssClass="w-full border border-neutral-300 bg-white px-3.5 py-2.5 text-sm transition focus:border-neutral-900 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900" AutoPostBack="true" OnSelectedIndexChanged="ddlOrderStatusFilter_SelectedIndexChanged">
                        <asp:ListItem Value="">Tất cả trạng thái</asp:ListItem>
                        <asp:ListItem Value="Pending">Chờ xử lý</asp:ListItem>
                        <asp:ListItem Value="Shipping">Đang giao hàng</asp:ListItem>
                        <asp:ListItem Value="Completed">Hoàn thành</asp:ListItem>
                        <asp:ListItem Value="Cancelled">Đã hủy</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="md:col-span-3 flex flex-wrap gap-2">
                    <asp:Button ID="btnFilterOrders" runat="server" Text="Lọc" OnClick="btnFilterOrders_Click" CausesValidation="false" CssClass="flex-1 cursor-pointer bg-neutral-900 px-4 py-2.5 text-xs font-semibold uppercase tracking-widest text-white transition hover:bg-neutral-800 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2" />
                    <asp:Button ID="btnClearOrderFilters" runat="server" Text="Xóa lọc" OnClick="btnClearOrderFilters_Click" CausesValidation="false" CssClass="cursor-pointer border border-neutral-300 px-4 py-2.5 text-xs font-semibold uppercase tracking-widest text-neutral-700 transition hover:bg-neutral-100 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2" />
                </div>
            </asp:Panel>
        </section>

        <asp:Label ID="lblOrderMessage" runat="server" Visible="false" CssClass="mb-5 block border p-3.5 text-sm" aria-live="polite" />

        <section aria-labelledby="orderListHeading" class="border border-neutral-200 bg-white">
            <div class="border-b border-neutral-200 p-5">
                <h2 id="orderListHeading" class="text-lg font-semibold text-neutral-950">Danh sách đơn hàng</h2>
                <p class="text-sm text-neutral-600">Hiển thị <span class="font-semibold tabular-nums text-neutral-950"><asp:Literal ID="litOrderCount" runat="server" /></span> đơn hàng (mới nhất trước).</p>
            </div>
            <div class="space-y-4 p-5 bg-neutral-50">
                <asp:Repeater ID="rptOrders" runat="server" OnItemDataBound="rptOrders_ItemDataBound" OnItemCommand="rptOrders_ItemCommand">
                    <ItemTemplate>
                        <article class="nova-order-card border border-neutral-200 bg-white"
                            data-order-id="<%# Eval("OrderID") %>"
                            data-order-date="<%# Encode(FormatDateTime(Eval("OrderDate"))) %>"
                            data-order-status="<%# Encode(Eval("StatusVietnamese")) %>"
                            data-order-total="<%# Encode(FormatMoney(Eval("TotalAmount"))) %>"
                            data-order-customer="<%# Encode(Eval("CustomerName")) %>"
                            data-order-phone="<%# Encode(Eval("CustomerPhone")) %>"
                            data-order-address="<%# Encode(Eval("ShippingAddress")) %>"
                            data-order-note="<%# Encode(Eval("Note")) %>">
                            <div class="flex flex-col gap-3 border-b border-neutral-200 bg-neutral-50 p-4 lg:flex-row lg:items-start lg:justify-between">
                                <div class="min-w-0">
                                    <h3 class="font-semibold text-neutral-950 tabular-nums">Đơn #<%# Eval("OrderID") %></h3>
                                    <p class="mt-1 text-sm text-neutral-600 tabular-nums"><%# FormatDateTime(Eval("OrderDate")) %></p>
                                    <p class="mt-2 text-base font-semibold tabular-nums text-neutral-950"><%# FormatMoney(Eval("TotalAmount")) %></p>
                                </div>
                                <div class="min-w-0">
                                    <p class="font-medium break-words text-neutral-950"><%# Encode(Eval("CustomerName")) %></p>
                                    <p class="text-sm text-neutral-600 tabular-nums"><%# Encode(Eval("CustomerPhone")) %></p>
                                    <p class="mt-1 max-w-md text-sm text-neutral-600 break-words"><%# Encode(Eval("ShippingAddress")) %></p>
                                </div>
                                <div class="flex flex-wrap items-center gap-3 shrink-0">
                                    <span class="<%# OrderStatusBadgeClass(Eval("OrderStatus")) %>"><%# Encode(Eval("StatusVietnamese")) %></span>
                                    <button type="button" data-print-invoice="1"
                                        aria-label="In hóa đơn đơn hàng số <%# Eval("OrderID") %>"
                                        class="cursor-pointer border border-neutral-900 bg-white px-4 py-2 text-xs font-semibold uppercase tracking-wider text-neutral-900 transition hover:bg-neutral-900 hover:text-white focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2">
                                        In hóa đơn
                                    </button>
                                </div>
                            </div>

                            <div class="p-4">
                                <details>
                                    <summary class="cursor-pointer select-none text-sm font-semibold text-neutral-950 hover:underline">Xem chi tiết các món (<%# Eval("OrderDetails.Count") %>)</summary>
                                    <div class="mt-3 overflow-x-auto">
                                        <table class="records w-full text-left text-sm">
                                            <caption class="sr-only">Chi tiết đơn hàng <%# Eval("OrderID") %></caption>
                                            <thead class="bg-neutral-50 text-xs uppercase tracking-wider text-neutral-500">
                                                <tr>
                                                    <th scope="col" class="px-3 py-2">Sản phẩm</th>
                                                    <th scope="col" class="px-3 py-2">Màu / Size</th>
                                                    <th scope="col" class="px-3 py-2">SKU</th>
                                                    <th scope="col" class="px-3 py-2 text-right">SL</th>
                                                    <th scope="col" class="px-3 py-2 text-right">Đơn giá</th>
                                                    <th scope="col" class="px-3 py-2 text-right">Thành tiền</th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                                <asp:Repeater ID="rptOrderDetails" runat="server" DataSource='<%# Eval("OrderDetails") %>'>
                                                    <ItemTemplate>
                                                        <tr class="nova-order-item-row border-t border-neutral-200"
                                                            data-item-name="<%# Encode(Eval("Variant.Product.ProductName")) %>"
                                                            data-item-variant="<%# Encode(Eval("Variant.ColorName")) %> / <%# Encode(Eval("Variant.SizeName")) %>"
                                                            data-item-sku="<%# Encode(Eval("Variant.SKU")) %>"
                                                            data-item-qty="<%# Eval("Quantity") %>"
                                                            data-item-price="<%# Encode(FormatMoney(Eval("UnitPrice"))) %>"
                                                            data-item-total="<%# Encode(FormatMoney(Eval("LineTotal"))) %>">
                                                            <td data-label="Sản phẩm" class="px-3 py-2 break-words"><%# Encode(Eval("Variant.Product.ProductName")) %></td>
                                                            <td data-label="Màu / Size" class="px-3 py-2"><%# Encode(Eval("Variant.ColorName")) %> / <%# Encode(Eval("Variant.SizeName")) %></td>
                                                            <td data-label="SKU" class="px-3 py-2 break-all text-neutral-600"><%# Encode(Eval("Variant.SKU")) %></td>
                                                            <td data-label="SL" class="px-3 py-2 text-right tabular-nums"><%# Eval("Quantity") %></td>
                                                            <td data-label="Đơn giá" class="px-3 py-2 text-right tabular-nums"><%# FormatMoney(Eval("UnitPrice")) %></td>
                                                            <td data-label="Thành tiền" class="px-3 py-2 text-right font-semibold tabular-nums"><%# FormatMoney(Eval("LineTotal")) %></td>
                                                        </tr>
                                                    </ItemTemplate>
                                                </asp:Repeater>
                                            </tbody>
                                        </table>
                                    </div>
                                </details>

                                <asp:Panel ID="pnlOrderNote" runat="server" Visible='<%# !string.IsNullOrWhiteSpace(Convert.ToString(Eval("Note"))) %>' CssClass="mt-3 border-l-2 border-neutral-300 pl-3 text-sm text-neutral-600 break-words">
                                    Ghi chú: <%# Encode(Eval("Note")) %>
                                </asp:Panel>

                                <div class="mt-4 flex flex-col gap-3 border-t border-neutral-200 pt-4 sm:flex-row sm:items-end">
                                    <div class="w-full sm:max-w-xs">
                                        <asp:Label ID="lblOrderStatusEdit" runat="server" AssociatedControlID="ddlOrderStatusEdit" CssClass="mb-1 block text-sm font-medium" Text="Cập nhật trạng thái" />
                                        <asp:DropDownList ID="ddlOrderStatusEdit" runat="server" CssClass="w-full border border-neutral-300 bg-white px-3.5 py-2.5 text-sm transition focus:border-neutral-900 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900">
                                            <asp:ListItem Value="Pending">Chờ xử lý</asp:ListItem>
                                            <asp:ListItem Value="Shipping">Đang giao hàng</asp:ListItem>
                                            <asp:ListItem Value="Completed">Hoàn thành</asp:ListItem>
                                            <asp:ListItem Value="Cancelled">Đã hủy</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <asp:Button ID="btnUpdateOrderStatus" runat="server" Text="Lưu trạng thái" CommandName="UpdateStatus" CommandArgument='<%# Eval("OrderID") %>' CausesValidation="false" OnClientClick="return confirm('Xác nhận cập nhật trạng thái đơn hàng này? Hủy đơn sẽ tự động hoàn kho.');" CssClass="cursor-pointer bg-neutral-900 px-5 py-2.5 text-xs font-semibold uppercase tracking-widest text-white transition hover:bg-neutral-800 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900 focus-visible:ring-offset-2" />
                                </div>
                            </div>
                        </article>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <asp:Panel ID="pnlEmptyOrders" runat="server" Visible="false" CssClass="border-t border-neutral-200 p-5 text-sm text-neutral-600">
                Không có đơn hàng nào phù hợp. Hãy đổi điều kiện lọc hoặc chờ khách đặt hàng.
            </asp:Panel>
            <asp:Panel ID="pnlOrderPager" runat="server" Visible="false" CssClass="flex flex-wrap items-center justify-between gap-3 border-t border-neutral-200 bg-neutral-50 px-5 py-3 text-sm">
                <p class="text-xs text-neutral-600 tabular-nums"><asp:Literal ID="litOrderPageInfo" runat="server" /></p>
                <div class="flex items-center gap-2">
                    <asp:Button ID="btnOrderPrev" runat="server" Text="‹ Trang trước" OnClick="btnOrderPrev_Click" CausesValidation="false" CssClass="cursor-pointer border border-neutral-300 bg-white px-3 py-1.5 text-xs font-semibold uppercase tracking-wider text-neutral-800 transition hover:border-neutral-900 disabled:cursor-not-allowed disabled:opacity-40 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900" />
                    <asp:Button ID="btnOrderNext" runat="server" Text="Trang sau ›" OnClick="btnOrderNext_Click" CausesValidation="false" CssClass="cursor-pointer border border-neutral-300 bg-white px-3 py-1.5 text-xs font-semibold uppercase tracking-wider text-neutral-800 transition hover:border-neutral-900 disabled:cursor-not-allowed disabled:opacity-40 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-neutral-900" />
                </div>
            </asp:Panel>
        </section>
    </div>

    <script>
        (function () {
            "use strict";

            function escapeHtml(text) {
                return String(text == null ? "" : text)
                    .replace(/&/g, "&amp;")
                    .replace(/</g, "&lt;")
                    .replace(/>/g, "&gt;")
                    .replace(/"/g, "&quot;")
                    .replace(/'/g, "&#39;");
            }

            function buildInvoiceHtml(card) {
                var orderId = card.getAttribute("data-order-id") || "";
                var orderDate = card.getAttribute("data-order-date") || "";
                var status = card.getAttribute("data-order-status") || "";
                var total = card.getAttribute("data-order-total") || "";
                var customer = card.getAttribute("data-order-customer") || "";
                var phone = card.getAttribute("data-order-phone") || "";
                var address = card.getAttribute("data-order-address") || "";
                var note = (card.getAttribute("data-order-note") || "").trim();

                var itemRows = card.querySelectorAll(".nova-order-item-row");
                var rowsHtml = "";
                for (var i = 0; i < itemRows.length; i++) {
                    var row = itemRows[i];
                    rowsHtml +=
                        "<tr>" +
                        "<td>" + (i + 1) + "</td>" +
                        "<td><strong>" + escapeHtml(row.getAttribute("data-item-name")) + "</strong><br/><span class='muted'>SKU: " + escapeHtml(row.getAttribute("data-item-sku")) + "</span></td>" +
                        "<td>" + escapeHtml(row.getAttribute("data-item-variant")) + "</td>" +
                        "<td class='num'>" + escapeHtml(row.getAttribute("data-item-qty")) + "</td>" +
                        "<td class='num'>" + escapeHtml(row.getAttribute("data-item-price")) + "</td>" +
                        "<td class='num'><strong>" + escapeHtml(row.getAttribute("data-item-total")) + "</strong></td>" +
                        "</tr>";
                }

                var noteBlock = note
                    ? "<p class='note'><strong>Ghi chú:</strong> " + escapeHtml(note) + "</p>"
                    : "";

                return "<!DOCTYPE html><html lang='vi'><head><meta charset='utf-8' />" +
                    "<title>Hóa đơn NOVA.VN #" + escapeHtml(orderId) + "</title>" +
                    "<style>" +
                    "body{font-family:'Segoe UI',Arial,sans-serif;color:#171717;margin:0;padding:28px;font-size:13px;line-height:1.5;}" +
                    ".sheet{max-width:760px;margin:0 auto;border:1px solid #d4d4d4;padding:28px;}" +
                    ".top{display:flex;justify-content:space-between;align-items:flex-start;border-bottom:2px solid #171717;padding-bottom:14px;margin-bottom:18px;}" +
                    ".brand{font-family:Georgia,serif;font-size:24px;font-weight:700;letter-spacing:0.18em;margin:0;}" +
                    ".sub{font-size:11px;text-transform:uppercase;letter-spacing:0.12em;color:#525252;margin-top:4px;}" +
                    ".meta{text-align:right;font-size:12px;}" +
                    ".info{display:grid;grid-template-columns:1fr 1fr;gap:12px;margin-bottom:18px;padding:12px;background:#fafafa;border:1px solid #e5e5e5;}" +
                    "table{width:100%;border-collapse:collapse;margin-top:8px;}" +
                    "th,td{border:1px solid #e5e5e5;padding:8px 10px;text-align:left;vertical-align:top;}" +
                    "th{background:#f5f5f5;font-size:11px;text-transform:uppercase;letter-spacing:0.06em;color:#525252;}" +
                    ".num{text-align:right;font-variant-numeric:tabular-nums;white-space:nowrap;}" +
                    ".muted{font-size:11px;color:#737373;}" +
                    ".note{margin-top:12px;padding:8px 12px;border-left:3px solid #171717;background:#fafafa;}" +
                    ".summary{margin-top:18px;display:flex;justify-content:flex-end;}" +
                    ".summary-box{min-width:260px;border-top:2px solid #171717;padding-top:10px;}" +
                    ".summary-row{display:flex;justify-content:space-between;margin-bottom:6px;}" +
                    ".summary-total{font-size:16px;font-weight:700;}" +
                    ".footer{margin-top:28px;padding-top:12px;border-top:1px dashed #d4d4d4;font-size:11px;color:#737373;text-align:center;}" +
                    ".actions{margin-top:18px;text-align:right;}" +
                    ".btn{background:#171717;color:#fff;border:0;padding:8px 16px;font-size:12px;text-transform:uppercase;letter-spacing:0.1em;cursor:pointer;}" +
                    "@media print{body{padding:0;}.sheet{border:0;padding:0;}.actions{display:none;}}" +
                    "</style></head><body>" +
                    "<div class='sheet'>" +
                    "<div class='top'>" +
                    "<div><p class='brand'>NOVA.VN</p><p class='sub'>Phiếu giao hàng &amp; Hóa đơn bán lẻ</p></div>" +
                    "<div class='meta'><strong>Đơn hàng #" + escapeHtml(orderId) + "</strong><br/>Ngày đặt: " + escapeHtml(orderDate) + "<br/>Trạng thái: " + escapeHtml(status) + "</div>" +
                    "</div>" +
                    "<div class='info'>" +
                    "<div><strong>Người nhận:</strong> " + escapeHtml(customer) + "<br/><strong>Số điện thoại:</strong> " + escapeHtml(phone) + "</div>" +
                    "<div><strong>Địa chỉ giao hàng:</strong><br/>" + escapeHtml(address) + "</div>" +
                    "</div>" +
                    "<table><thead><tr><th>#</th><th>Sản phẩm</th><th>Màu / Size</th><th class='num'>SL</th><th class='num'>Đơn giá</th><th class='num'>Thành tiền</th></tr></thead>" +
                    "<tbody>" + rowsHtml + "</tbody></table>" +
                    noteBlock +
                    "<div class='summary'><div class='summary-box'>" +
                    "<div class='summary-row'><span>Phí vận chuyển</span><span>Miễn phí</span></div>" +
                    "<div class='summary-row'><span>Phương thức</span><span>Thanh toán khi nhận hàng (COD)</span></div>" +
                    "<div class='summary-row summary-total'><span>Tổng thu COD</span><span class='num'>" + escapeHtml(total) + "</span></div>" +
                    "</div></div>" +
                    "<div class='footer'>Cảm ơn quý khách đã mua sắm tại NOVA.VN — Bảo hành 365 ngày, hỗ trợ đổi size trong 7 ngày.</div>" +
                    "<div class='actions'><button type='button' class='btn' onclick='window.print()'>In phiếu ngay</button></div>" +
                    "</div></body></html>";
            }

            document.addEventListener("click", function (e) {
                var btn = e.target && e.target.closest ? e.target.closest("[data-print-invoice]") : null;
                if (!btn) {
                    return;
                }
                var card = btn.closest(".nova-order-card");
                if (!card) {
                    return;
                }
                var win = window.open("", "_blank", "width=840,height=720");
                if (!win) {
                    alert("Trình duyệt đang chặn cửa sổ bật lên (popup). Hãy cho phép popup để in hóa đơn.");
                    return;
                }
                win.document.open();
                win.document.write(buildInvoiceHtml(card));
                win.document.close();
                win.focus();
                setTimeout(function () {
                    win.print();
                }, 250);
            });
        })();
    </script>
</asp:Content>
