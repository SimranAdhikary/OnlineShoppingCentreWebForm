
using Microsoft.AspNet.Identity;
using OnlineShoppingCentreWebForm.Helpers;
using OnlineShoppingCentreWebForm.Models;
using OnlineShoppingCentreWebForm.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;

namespace OnlineShoppingCentreWebForm
{
    public partial class MyOrders : Page
    {
        public IOrderRepository OrderRepository { get; set; }

        private const int PageSize = 10;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Context.User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Default.aspx?showLogin=1", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                RegisterAsyncTask(new PageAsyncTask(LoadOrdersAsync));
            }
        }

        private async Task LoadOrdersAsync()
        {
            string userId = User.Identity.GetUserId();

            int page = 1;
            int.TryParse(Request.QueryString["page"], out page);

            if (page < 1)
                page = 1;

            try
            {
                PaginatedList<Order> orders =
                    await OrderRepository.GetUserOrdersAsync(
                        userId,
                        page,
                        PageSize);

                if (orders == null || !orders.Any())
                {
                    pnlEmpty.Visible = true;
                    pnlOrders.Visible = false;
                    return;
                }

                var orderList = orders.Select(order => new OrderListItemViewModel
                {
                    OrderId = order.Id,
                    OrderedDate = order.CreatedAt,
                    TotalItems = order.Items == null
                        ? 0
                        : order.Items.Sum(item => item.Quantity),
                    TotalAmount = FormatPrice(order.TotalAmount),
                    Status = order.Status
                }).ToList();

                rptOrders.DataSource = orderList;
                rptOrders.DataBind();

                pnlOrders.Visible = true;
                pnlEmpty.Visible = false;

                // Pagination
                lnkPrevious.Visible = orders.HasPreviousPage;
                lnkNext.Visible = orders.HasNextPage;

                lnkPrevious.NavigateUrl =
                    ResolveUrl("~/MyOrders.aspx?page=" + (page - 1));

                lnkNext.NavigateUrl =
                    ResolveUrl("~/MyOrders.aspx?page=" + (page + 1));

                lblPageInfo.Text =
                    "Page " + orders.PageIndex + " of " + orders.TotalPages;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Error loading user orders: " + ex);

                pnlError.Visible = true;
                litError.Text =
                    "We couldn't load your orders at the moment. Please try again.";
            }
        }

        protected string GetStatusCss(object statusValue)
        {
            string status = Convert.ToString(statusValue);

            switch ((status ?? "").Trim().ToLowerInvariant())
            {
                case "pending":
                    return "order-status status-pending";

                case "processing":
                    return "order-status status-processing";

                case "shipped":
                    return "order-status status-shipped";

                case "delivered":
                    return "order-status status-delivered";

                case "cancelled":
                case "canceled":
                    return "order-status status-cancelled";

                default:
                    return "order-status status-default";
            }
        }

        private string FormatPrice(decimal amount)
        {
            NumberFormatInfo numberFormat = new NumberFormatInfo
            {
                NumberDecimalDigits = 2,
                NumberDecimalSeparator = ".",
                NumberGroupSeparator = ",",
                NumberGroupSizes = new[] { 3, 2 }
            };

            return "Rs. " + amount.ToString("N2", numberFormat);
        }

        public class OrderListItemViewModel
        {
            public int OrderId { get; set; }
            public DateTime OrderedDate { get; set; }
            public int TotalItems { get; set; }
            public string TotalAmount { get; set; }
            public string Status { get; set; }
        }
    }
}
