<%@ Page Title="Đơn hàng của tôi" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MyOrders.aspx.cs" Inherits="NovaShop.MyOrders" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="max-w-7xl mx-auto px-4 py-10">
        <h1 class="text-2xl font-semibold mb-4">Lịch sử đơn hàng của tôi</h1>
        <asp:PlaceHolder ID="phNoOrders" runat="server">
            <p class="text-neutral-600">Bạn chưa có đơn hàng nào.</p>
        </asp:PlaceHolder>
        <asp:Repeater ID="rptOrders" runat="server" OnItemDataBound="rptOrders_ItemDataBound" OnItemCommand="rptOrders_ItemCommand">
            <ItemTemplate>
                <div class="border rounded overflow-md p-4 mb-4">
                    <div class="flex justify-between items-start mb-3">
                        <h3 class="text-semibold">Đơn #<%# Eval("OrderID") %></h3>
                        <span class="text-sm text-neutral-500"><%# Eval("OrderDate", "{0:dd/MM/yyyy}") %></span>
                    </div>
                    <p class="text-neutral-600"><%# Eval("StatusVietnamese") %></p>
                    <div class="grid grid-cols-2 md:grid-cols-4 gap-4 mb-3">
                        <asp:Repeater ID="rptDetails" runat="server">
                            <ItemTemplate>
                                <div class="text-sm">
                                    <span><%# Eval("Variant.Product.ProductName") %></span>
                                    <span>x<%# Eval("Quantity") %></span>
                                    <span><%# Eval("UnitPrice", "{0:N0}₫") %></span>
                                    <span class="text-xs text-neutral-500">Màu:<%# Eval("Variant.ColorName") %> Size:<%# Eval("Variant.SizeName") %></span>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                    <asp:LinkButton ID="btnCancel" runat="server" CommandName="Cancel" CommandArgument='<%# Eval("OrderID") %>' CssClass="bg-red-100 text-red-800 px-4 py-2 rounded text-sm mt-2">Hủy đơn</asp:LinkButton>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Content>