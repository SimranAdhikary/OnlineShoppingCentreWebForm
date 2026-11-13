
using Microsoft.AspNet.Identity;
using OnlineShoppingCentreWebForm.Models;
using OnlineShoppingCentreWebForm.Repositories.Interfaces;
using System;
using System.Globalization;
using System.Threading.Tasks;
using System.Web.UI;

namespace OnlineShoppingCentreWebForm
{
    public partial class MyOrderDetails : Page
    {
        public IOrderRepository OrderRepository { get; set; }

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
                RegisterAsyncTask(new PageAsyncTask(LoadOrderDetailsAsync));
            }
        }

        private async Task LoadOrderDetailsAsync()
        {
            int orderId;

            object routeOrderId = Page.RouteData.Values["orderId"];

            string orderIdValue = routeOrderId != null
                ? Convert.ToString(routeOrderId)
                : Request.QueryString["orderId"];

            if (!int.TryParse(orderIdValue, out orderId) || orderId <= 0)
            {
                ShowNotFound();
                return;
            }

            string userId = User.Identity.GetUserId();

            try
            {
                Order order = await OrderRepository.GetOrderDetailsAsync(
                    orderId,
                    userId);

                if (order == null)
                {
                    ShowNotFound();
                    return;
                }

                BindOrderDetails(order);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Error loading order details for order {0}: {1}",
                    orderId,
                    ex.ToString());

                ShowNotFound();
            }
        }

        private void BindOrderDetails(Order order)
        {
            pnlDetails.Visible = true;
            pnlNotFound.Visible = false;

            int totalItems = order.Items == null
                ? 0
                : System.Linq.Enumerable.Sum(
                    order.Items,
                    item => item.Quantity);

            litOrderId.Text = order.Id.ToString();
            litOrderDate.Text = order.CreatedAt.ToString("dd MMM yyyy, hh:mm tt");
            litPaymentMethod.Text = Server.HtmlEncode(order.PaymentMethod ?? "Not specified");
            litPaymentMethodSummary.Text = Server.HtmlEncode(order.PaymentMethod ?? "Not specified");
            litTotalItems.Text = totalItems.ToString();

            litGrandTotal.Text = FormatPrice(order.TotalAmount);
            litPaymentTotal.Text = FormatPrice(order.TotalAmount);

            lblOrderStatus.Text = Server.HtmlEncode(order.Status ?? "Unknown");
            lblOrderStatus.CssClass = GetStatusCss(order.Status);

            litStatusSummary.Text = Server.HtmlEncode(order.Status ?? "Unknown");

            if (order.Address != null)
            {
                litStreet.Text = Server.HtmlEncode(order.Address.Street ?? "");
                litCity.Text = Server.HtmlEncode(order.Address.City ?? "");
                litState.Text = Server.HtmlEncode(order.Address.State ?? "");
                litZipCode.Text = Server.HtmlEncode(order.Address.ZipCode ?? "");
                litCountry.Text = Server.HtmlEncode(order.Address.Country ?? "");
            }

            rptOrderItems.DataSource = order.Items;
            rptOrderItems.DataBind();
        }

        private void ShowNotFound()
        {
            pnlDetails.Visible = false;
            pnlNotFound.Visible = true;
        }

        protected string FormatPrice(decimal amount)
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

        private string GetStatusCss(string status)
        {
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
    }
}
