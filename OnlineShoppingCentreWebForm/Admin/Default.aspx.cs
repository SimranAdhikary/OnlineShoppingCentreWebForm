
using OnlineShoppingCentreWebForm.Models;
using OnlineShoppingCentreWebForm.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Data.Entity;
using System.Web.Script.Serialization;
using System.Web.UI;

namespace OnlineShoppingCentreWebForm.Admin
{
    public partial class Default : Page
    {
        public IRepository<Order> OrderRepository { get; set; }
        public IRepository<OrderItem> OrderItemRepository { get; set; }
        public IRepository<Product> ProductRepository { get; set; }

        private static readonly string[] KnownStatuses =
        {
            "Pending",
            "Processing",
            "Shipped",
            "Delivered",
            "Cancelled"
        };

        protected async void Page_Load(object sender, EventArgs e)
        {
            if (!Context.User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Default.aspx?showLogin=1");
                return;
            }

            if (!Context.User.IsInRole("Admin"))
            {
                Response.Redirect("~/Default.aspx");
                return;
            }

            if (!IsPostBack)
            {
                await BindDashboardAsync();
            }
        }

        private async Task BindDashboardAsync()
        {
            // Load orders once and reuse the data for dashboard calculations.
            var orders = await OrderRepository.GetAll()
                .ToListAsync();

            var deliveredOrders = orders
                .Where(o => string.Equals(
                    o.Status, "Delivered",
                    StringComparison.OrdinalIgnoreCase))
                .ToList();

            // 1. Total sales from delivered orders only.
            decimal totalSales = deliveredOrders.Sum(o => o.TotalAmount);

            lblTotalSales.Text = FormatPrice(totalSales);

            // 2. Overall order count and status counts.
            lblOrderCount.Text = orders.Count.ToString("N0");

            BindOrderStatuses(orders);

            // 3. Sales chart for the current week, month and year.
            BindSalesCharts(deliveredOrders);

            // 4. Top five products by units sold.
            await BindTopProductsAsync(orders);
        }

        private void BindOrderStatuses(List<Order> orders)
        {
            var statusCounts = orders
                .GroupBy(o => (o.Status ?? "Unknown").Trim(),
                    StringComparer.OrdinalIgnoreCase)
                .ToDictionary(
                    g => g.Key,
                    g => g.Count(),
                    StringComparer.OrdinalIgnoreCase);

            var statusItems = new List<OrderStatusViewModel>();

            foreach (string status in KnownStatuses)
            {
                int count = statusCounts.ContainsKey(status)
                    ? statusCounts[status]
                    : 0;

                statusItems.Add(new OrderStatusViewModel
                {
                    Status = status,
                    Count = count,
                    CssClass = GetStatusCssClass(status),
                    Icon = GetStatusIcon(status)
                });
            }

            // Include any additional status values already present in the database.
            var unknownStatuses = statusCounts.Keys
                .Where(s => !KnownStatuses.Contains(
                    s, StringComparer.OrdinalIgnoreCase))
                .OrderBy(s => s);

            foreach (string status in unknownStatuses)
            {
                statusItems.Add(new OrderStatusViewModel
                {
                    Status = status,
                    Count = statusCounts[status],
                    CssClass = "status-summary-neutral",
                    Icon = "bi-question-circle"
                });
            }

            rptOrderStatuses.DataSource = statusItems;
            rptOrderStatuses.DataBind();
        }

        private void BindSalesCharts(List<Order> deliveredOrders)
        {
            DateTime today = DateTime.Today;

            // Week starts on Monday.
            int daysSinceMonday =
                ((int)today.DayOfWeek + 6) % 7;

            DateTime weekStart = today.AddDays(-daysSinceMonday);
            DateTime weekEnd = weekStart.AddDays(7);

            var weekLabels = new List<string>();
            var weekValues = new List<decimal>();

            for (int i = 0; i < 7; i++)
            {
                DateTime date = weekStart.AddDays(i);

                weekLabels.Add(date.ToString("ddd dd"));

                decimal amount = deliveredOrders
                    .Where(o => o.CreatedAt.Date == date.Date)
                    .Sum(o => o.TotalAmount);

                weekValues.Add(amount);
            }

            // Current month: one value for each calendar day.
            DateTime monthStart = new DateTime(
                today.Year, today.Month, 1);

            int daysInMonth = DateTime.DaysInMonth(
                today.Year, today.Month);

            var monthLabels = new List<string>();
            var monthValues = new List<decimal>();

            for (int day = 1; day <= daysInMonth; day++)
            {
                DateTime date = monthStart.AddDays(day - 1);

                monthLabels.Add(day.ToString());

                decimal amount = deliveredOrders
                    .Where(o => o.CreatedAt.Date == date.Date)
                    .Sum(o => o.TotalAmount);

                monthValues.Add(amount);
            }

            // Current year: one value for each month.
            var yearLabels = new List<string>();
            var yearValues = new List<decimal>();

            for (int month = 1; month <= 12; month++)
            {
                DateTime monthDate = new DateTime(
                    today.Year, month, 1);

                DateTime nextMonth = monthDate.AddMonths(1);

                yearLabels.Add(monthDate.ToString("MMM"));

                decimal amount = deliveredOrders
                    .Where(o => o.CreatedAt >= monthDate &&
                                o.CreatedAt < nextMonth)
                    .Sum(o => o.TotalAmount);

                yearValues.Add(amount);
            }

            JavaScriptSerializer serializer =
                new JavaScriptSerializer();

            hfWeekSales.Value = serializer.Serialize(new
            {
                labels = weekLabels,
                values = weekValues
            });

            hfMonthSales.Value = serializer.Serialize(new
            {
                labels = monthLabels,
                values = monthValues
            });

            hfYearSales.Value = serializer.Serialize(new
            {
                labels = yearLabels,
                values = yearValues
            });
        }

        private async Task BindTopProductsAsync(List<Order> orders)
        {
            // Exclude cancelled orders from units sold.
            var validOrderIds = orders
                .Where(o => !string.Equals(
                    o.Status, "Cancelled",
                    StringComparison.OrdinalIgnoreCase))
                .Select(o => o.Id)
                .ToList();

            if (!validOrderIds.Any())
            {
                rptTopProducts.DataSource =
                    new List<TopProductViewModel>();

                rptTopProducts.DataBind();
                pnlNoTopProducts.Visible = true;
                return;
            }

            // Load order items and products using existing repositories.
            var orderItems = await OrderItemRepository.GetAll()
                .Where(i => validOrderIds.Contains(i.OrderId))
                .ToListAsync();

            var products = await ProductRepository.GetAll()
                .Include(p => p.Category)
                .ToListAsync();

            var productLookup = products.ToDictionary(p => p.Id);

            var topProducts = orderItems
                .GroupBy(i => i.ProductId)
                .Select(group =>
                {
                    Product product;

                    if (!productLookup.TryGetValue(
                        group.Key, out product))
                    {
                        return null;
                    }

                    int unitsSold = group.Sum(i => i.Quantity);

                    decimal revenue = group.Sum(
                        i => i.UnitPrice * i.Quantity);

                    return new TopProductViewModel
                    {
                        ProductName = product.Name,
                        CategoryName = product.Category != null
                            ? product.Category.Name
                            : "No category",
                        PriceText = FormatPrice(product.Price),
                        UnitsSold = unitsSold,
                        RevenueText = FormatPrice(revenue),
                        Revenue = revenue
                    };
                })
                .Where(p => p != null)
                .OrderByDescending(p => p.UnitsSold)
                .ThenByDescending(p => p.Revenue)
                .Take(5)
                .ToList();

            rptTopProducts.DataSource = topProducts;
            rptTopProducts.DataBind();

            pnlNoTopProducts.Visible = !topProducts.Any();
        }

        private string FormatPrice(decimal amount)
        {
            NumberFormatInfo numberFormat =
                new NumberFormatInfo
                {
                    NumberDecimalDigits = 2,
                    NumberDecimalSeparator = ".",
                    NumberGroupSeparator = ",",
                    NumberGroupSizes = new[] { 3, 2 }
                };

            return "Rs. " + amount.ToString("N2", numberFormat);
        }

        private string GetStatusCssClass(string status)
        {
            switch (status.ToLowerInvariant())
            {
                case "pending":
                    return "status-summary-pending";

                case "processing":
                    return "status-summary-processing";

                case "shipped":
                    return "status-summary-shipped";

                case "delivered":
                    return "status-summary-delivered";

                case "cancelled":
                    return "status-summary-cancelled";

                default:
                    return "status-summary-neutral";
            }
        }

        private string GetStatusIcon(string status)
        {
            switch (status.ToLowerInvariant())
            {
                case "pending":
                    return "bi-clock-history";

                case "processing":
                    return "bi-gear";

                case "shipped":
                    return "bi-truck";

                case "delivered":
                    return "bi-check-circle";

                case "cancelled":
                    return "bi-x-circle";

                default:
                    return "bi-question-circle";
            }
        }

        public class OrderStatusViewModel
        {
            public string Status { get; set; }
            public int Count { get; set; }
            public string CssClass { get; set; }
            public string Icon { get; set; }
        }

        public class TopProductViewModel
        {
            public string ProductName { get; set; }
            public string CategoryName { get; set; }
            public string PriceText { get; set; }
            public int UnitsSold { get; set; }
            public string RevenueText { get; set; }
            public decimal Revenue { get; set; }
        }
    }
}
