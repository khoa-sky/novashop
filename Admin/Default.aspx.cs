using System;
using System.Collections.Generic;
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
        protected global::System.Web.UI.WebControls.Repeater rptCategoryRevenue;
        protected global::System.Web.UI.WebControls.Panel pnlEmptyCategoryRevenue;
        protected global::System.Web.UI.WebControls.Literal litOrderStatusTotal;
        protected global::System.Web.UI.WebControls.Repeater rptOrderStatusChart;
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
                    .Select(o => (decimal?)o.TotalAmount)
                    .Sum() ?? 0m;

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
                    .OrderByDescending(o => o.OrderDate)
                    .ThenByDescending(o => o.OrderID)
                    .Take(5)
                    .ToList();

                litTotalRevenue.Text = FormatMoney(totalRevenue);
                litTotalOrders.Text = totalOrders.ToString("N0", VietnameseCulture);
                litPendingOrders.Text = pendingOrders.ToString("N0", VietnameseCulture);
                litActiveProducts.Text = activeProducts.ToString("N0", VietnameseCulture);
                litLowStockCount.Text = lowStock.Count.ToString("N0", VietnameseCulture);
                litOrderStatusTotal.Text = totalOrders.ToString("N0", VietnameseCulture);

                // Biểu đồ 1: Doanh thu theo danh mục (đơn Completed)
                var categoryRevenueRaw = db.OrderDetails
                    .Where(od => od.Order.OrderStatus == "Completed")
                    .Select(od => new
                    {
                        CategoryName = od.Variant.Product.Category != null ? od.Variant.Product.Category.CategoryName : "Khác",
                        LineTotal = od.Quantity * od.UnitPrice
                    })
                    .GroupBy(x => x.CategoryName)
                    .Select(g => new
                    {
                        CategoryName = g.Key,
                        Revenue = g.Sum(x => x.LineTotal)
                    })
                    .OrderByDescending(x => x.Revenue)
                    .Take(6)
                    .ToList();

                decimal maxCatRevenue = categoryRevenueRaw.Count > 0 ? categoryRevenueRaw[0].Revenue : 0m;
                decimal sumCatRevenue = categoryRevenueRaw.Sum(x => x.Revenue);
                var categoryChartItems = categoryRevenueRaw.Select(x => new CategoryRevenueItem
                {
                    CategoryName = string.IsNullOrWhiteSpace(x.CategoryName) ? "Khác" : x.CategoryName,
                    Revenue = x.Revenue,
                    SharePercent = sumCatRevenue > 0m ? (int)Math.Round((x.Revenue / sumCatRevenue) * 100m) : 0,
                    BarWidthPercent = maxCatRevenue > 0m
                        ? Math.Max(x.Revenue > 0m ? 4 : 0, (int)Math.Round((x.Revenue / maxCatRevenue) * 100m))
                        : 0
                }).ToList();

                rptCategoryRevenue.DataSource = categoryChartItems;
                rptCategoryRevenue.DataBind();
                pnlEmptyCategoryRevenue.Visible = categoryChartItems.Count == 0;

                // Biểu đồ 2: Phân bổ trạng thái đơn hàng
                var statusCounts = db.Orders
                    .GroupBy(o => o.OrderStatus)
                    .Select(g => new { Status = g.Key, Count = g.Count() })
                    .ToList()
                    .ToDictionary(x => x.Status ?? string.Empty, x => x.Count, StringComparer.OrdinalIgnoreCase);

                var statusChartItems = new List<OrderStatusChartItem>
                {
                    BuildStatusChartItem("Pending", "Chờ xử lý", statusCounts, totalOrders, "bg-amber-500"),
                    BuildStatusChartItem("Shipping", "Đang giao hàng", statusCounts, totalOrders, "bg-blue-600"),
                    BuildStatusChartItem("Completed", "Hoàn thành", statusCounts, totalOrders, "bg-green-600"),
                    BuildStatusChartItem("Cancelled", "Đã hủy", statusCounts, totalOrders, "bg-red-600")
                };

                rptOrderStatusChart.DataSource = statusChartItems;
                rptOrderStatusChart.DataBind();

                rptLowStock.DataSource = lowStock;
                rptLowStock.DataBind();
                pnlEmptyLowStock.Visible = lowStock.Count == 0;

                rptRecentOrders.DataSource = recentOrders;
                rptRecentOrders.DataBind();
                pnlEmptyRecentOrders.Visible = recentOrders.Count == 0;
            }
        }

        private OrderStatusChartItem BuildStatusChartItem(
            string statusCode,
            string statusLabel,
            Dictionary<string, int> counts,
            int totalOrders,
            string barCss)
        {
            int count;
            if (!counts.TryGetValue(statusCode, out count))
            {
                count = 0;
            }

            int pct = totalOrders > 0 ? (int)Math.Round((count * 100.0) / totalOrders) : 0;
            int barWidth = count > 0 ? Math.Max(4, pct) : 0;

            return new OrderStatusChartItem
            {
                StatusCode = statusCode,
                StatusLabel = statusLabel,
                CountText = count.ToString("N0", VietnameseCulture),
                Percent = pct,
                BarWidthPercent = barWidth,
                BarCss = barCss,
                BadgeCss = OrderStatusBadgeClass(statusCode),
                FilterUrl = ResolveUrl("~/Admin/Orders.aspx?status=" + HttpUtility.UrlEncode(statusCode))
            };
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

        private sealed class CategoryRevenueItem
        {
            public string CategoryName { get; set; }
            public decimal Revenue { get; set; }
            public int SharePercent { get; set; }
            public int BarWidthPercent { get; set; }
        }

        private sealed class OrderStatusChartItem
        {
            public string StatusCode { get; set; }
            public string StatusLabel { get; set; }
            public string CountText { get; set; }
            public int Percent { get; set; }
            public int BarWidthPercent { get; set; }
            public string BarCss { get; set; }
            public string BadgeCss { get; set; }
            public string FilterUrl { get; set; }
        }
    }
}
