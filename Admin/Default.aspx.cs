using System;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using NovaShop.Models;

namespace NovaShop.Admin
{
    public partial class Default : Page
    {
        protected global::System.Web.UI.WebControls.Literal litTotalRevenue;
        protected global::System.Web.UI.WebControls.Literal litTotalOrders;
        protected global::System.Web.UI.WebControls.Literal litPendingOrders;
        protected global::System.Web.UI.WebControls.Literal litActiveProducts;
        protected global::System.Web.UI.WebControls.Literal litLowStockCount;
        protected global::System.Web.UI.WebControls.Repeater rptLowStock;
        protected global::System.Web.UI.WebControls.Panel pnlEmptyLowStock;
        protected global::System.Web.UI.WebControls.Repeater rptRecentOrders;
        protected global::System.Web.UI.WebControls.Panel pnlEmptyRecentOrders;

        private static readonly CultureInfo VietnameseCulture = CultureInfo.GetCultureInfo("vi-VN");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDashboard();
            }
        }

        private void LoadDashboard()
        {
            using (var db = new ShopDbContext())
            {
                decimal totalRevenue = db.Orders
                    .Where(o => o.OrderStatus == "Completed")
                    .Select(o => o.TotalAmount)
                    .ToList()
                    .Sum();

                int totalOrders = db.Orders.Count();
                int pendingOrders = db.Orders.Count(o => o.OrderStatus == "Pending");
                int activeProducts = db.Products.Count(p => p.IsActive);

                var lowStock = db.ProductVariants
                    .Include(v => v.Product)
                    .Where(v => v.StockQuantity < 5)
                    .OrderBy(v => v.StockQuantity)
                    .ThenBy(v => v.ProductID)
                    .ThenBy(v => v.VariantID)
                    .ToList();

                var recentOrders = db.Orders
                    .Include(o => o.OrderDetails.Select(od => od.Variant.Product))
                    .OrderByDescending(o => o.OrderDate)
                    .ThenByDescending(o => o.OrderID)
                    .Take(5)
                    .ToList();

                litTotalRevenue.Text = FormatMoney(totalRevenue);
                litTotalOrders.Text = totalOrders.ToString(VietnameseCulture);
                litPendingOrders.Text = pendingOrders.ToString(VietnameseCulture);
                litActiveProducts.Text = activeProducts.ToString(VietnameseCulture);
                litLowStockCount.Text = lowStock.Count.ToString(VietnameseCulture);

                rptLowStock.DataSource = lowStock;
                rptLowStock.DataBind();
                pnlEmptyLowStock.Visible = lowStock.Count == 0;

                rptRecentOrders.DataSource = recentOrders;
                rptRecentOrders.DataBind();
                pnlEmptyRecentOrders.Visible = recentOrders.Count == 0;
            }
        }

        protected string Encode(object value)
        {
            return HttpUtility.HtmlEncode(Convert.ToString(value, CultureInfo.CurrentCulture) ?? string.Empty);
        }

        protected string FormatMoney(object value)
        {
            decimal amount = ConvertMoney(value);
            return amount.ToString("N0", VietnameseCulture) + " ₫";
        }

        protected string FormatDateTime(object value)
        {
            DateTime dateTime;
            if (value == null || value == DBNull.Value)
            {
                return string.Empty;
            }

            if (value is DateTime)
            {
                dateTime = (DateTime)value;
            }
            else if (!DateTime.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTime))
            {
                return string.Empty;
            }

            return dateTime.ToString("dd/MM/yyyy HH:mm", VietnameseCulture);
        }

        protected string OrderStatusBadgeClass(object value)
        {
            string status = Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;
            switch (status)
            {
                case "Pending":
                    return "inline-flex border border-amber-300 bg-amber-50 px-2 py-1 text-xs font-semibold text-amber-800";
                case "Shipping":
                    return "inline-flex border border-blue-300 bg-blue-50 px-2 py-1 text-xs font-semibold text-blue-800";
                case "Completed":
                    return "inline-flex border border-green-300 bg-green-50 px-2 py-1 text-xs font-semibold text-green-800";
                case "Cancelled":
                    return "inline-flex border border-red-300 bg-red-50 px-2 py-1 text-xs font-semibold text-red-800";
                default:
                    return "inline-flex border border-neutral-300 bg-neutral-50 px-2 py-1 text-xs font-semibold text-neutral-700";
            }
        }

        private static decimal ConvertMoney(object value)
        {
            if (value == null || value == DBNull.Value)
            {
                return 0m;
            }

            if (value is decimal)
            {
                return (decimal)value;
            }

            decimal amount;
            if (decimal.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), NumberStyles.Number, CultureInfo.InvariantCulture, out amount))
            {
                return amount;
            }

            return Convert.ToDecimal(value, CultureInfo.InvariantCulture);
        }
    }
}
