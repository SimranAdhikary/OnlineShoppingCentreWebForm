
using OnlineShoppingCentreWebForm.Models;
using OnlineShoppingCentreWebForm.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace OnlineShoppingCentreWebForm.Admin
{
    public partial class CustomerOrderDetails : Page
    {
        public IOrderRepository OrderRepository { get; set; }

        public IUnitOfWork UnitOfWork { get; set; }

        private static readonly string[] AllowedStatuses =
        {
            "Pending",
            "Processing",
            "Shipped",
            "Delivered",
            "Cancelled"
        };

        protected void Page_Load(object sender, EventArgs e)
        {
            // Require authentication.
            if (!Context.User.Identity.IsAuthenticated)
            {
                Response.Redirect(
                    ResolveUrl("~/Default.aspx?showLogin=1"),
                    false);

                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            // Restrict this page to administrators.
            if (!Context.User.IsInRole("Admin"))
            {
                Response.Redirect(
                    ResolveUrl("~/Default.aspx"),
                    false);

                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                RegisterAsyncTask(
                    new PageAsyncTask(LoadOrderDetailsAsync));
            }
        }

        // ---------------------------------------------
        // LOAD ORDER DETAILS
        // ---------------------------------------------

        private async Task LoadOrderDetailsAsync()
        {
            int orderId;

            if (!TryGetOrderId(out orderId))
            {
                ShowNotFound();
                return;
            }

            try
            {
                Order order = await OrderRepository.GetOrderByIdAsync(
                    orderId);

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
                    "Error loading admin order details for order {0}: {1}",
                    orderId,
                    ex.ToString());

                ShowNotFound();
            }
        }

        // ---------------------------------------------
        // BIND ORDER DETAILS
        // ---------------------------------------------

        private void BindOrderDetails(Order order)
        {
            pnlDetails.Visible = true;
            pnlNotFound.Visible = false;

            int totalItems = order.Items == null
                ? 0
                : order.Items.Sum(item => item.Quantity);

            // Order heading.
            litOrderId.Text = order.Id.ToString();

            litOrderDate.Text = order.CreatedAt.ToString(
                "dd MMM yyyy, hh:mm tt");

            // Customer information.
            if (order.User != null)
            {
                string fullName =
                    (order.User.FirstName + " " + order.User.LastName).Trim();

                if (string.IsNullOrWhiteSpace(fullName))
                {
                    fullName = order.User.Email;
                }

                litCustomerName.Text = Server.HtmlEncode(
                    fullName ?? "Unknown Customer");

                litCustomerEmail.Text = Server.HtmlEncode(
                    order.User.Email ?? "");
            }
            else
            {
                litCustomerName.Text = "Unknown Customer";
                litCustomerEmail.Text = "";
            }

            // Payment information.
            string paymentMethod = order.PaymentMethod ?? "Not specified";

            litPaymentMethod.Text = Server.HtmlEncode(paymentMethod);

            litPaymentMethodSummary.Text = Server.HtmlEncode(
                paymentMethod);

            litTotalItems.Text = totalItems.ToString();

            litGrandTotal.Text = FormatPrice(order.TotalAmount);

            litPaymentTotal.Text = FormatPrice(order.TotalAmount);

            // Current status.
            string currentStatus = order.Status ?? "Unknown";

            lblOrderStatus.Text = Server.HtmlEncode(currentStatus);

            lblOrderStatus.CssClass = GetStatusCss(currentStatus);

            litStatusSummary.Text = Server.HtmlEncode(currentStatus);

            // Select the existing status in the dropdown.
            ListItem selectedStatus =
                ddlOrderStatus.Items.FindByValue(currentStatus);

            if (selectedStatus != null)
            {
                ddlOrderStatus.SelectedValue = currentStatus;
            }

            // Shipping address.
            if (order.Address != null)
            {
                litStreet.Text = Server.HtmlEncode(
                    order.Address.Street ?? "");

                litCity.Text = Server.HtmlEncode(
                    order.Address.City ?? "");

                litState.Text = Server.HtmlEncode(
                    order.Address.State ?? "");

                litZipCode.Text = Server.HtmlEncode(
                    order.Address.ZipCode ?? "");

                litCountry.Text = Server.HtmlEncode(
                    order.Address.Country ?? "");
            }
            else
            {
                litStreet.Text = "No shipping address available";
                litCity.Text = "";
                litState.Text = "";
                litZipCode.Text = "";
                litCountry.Text = "";
            }

            // Order items.
            var orderItems = (order.Items ?? new List<OrderItem>())
                .Select(item => new OrderItemViewModel
                {
                    ProductName = item.Product != null
                        ? item.Product.Name
                        : "Product unavailable",

                    Quantity = item.Quantity,

                    UnitPriceText = FormatPrice(item.UnitPrice),

                    LineTotalText = FormatPrice(
                        item.UnitPrice * item.Quantity)

                })
                .ToList();

            rptOrderItems.DataSource = orderItems;
            rptOrderItems.DataBind();
        }

        // ---------------------------------------------
        // UPDATE ORDER STATUS
        // ---------------------------------------------

        protected async void btnUpdateStatus_Click(
            object sender,
            EventArgs e)
        {
            int orderId;

            if (!TryGetOrderId(out orderId))
            {
                ShowNotFound();
                return;
            }

            string newStatus = ddlOrderStatus.SelectedValue;

            // Validate the selected status.
            if (!AllowedStatuses.Contains(newStatus))
            {
                ShowUpdateMessage(
                    "Please select a valid order status.",
                    false);

                return;
            }

            try
            {
                // Confirm that the order exists.
                Order order = await OrderRepository.GetOrderByIdAsync(
                    orderId);

                if (order == null)
                {
                    ShowNotFound();
                    return;
                }

                // Avoid unnecessary database updates.
                if (string.Equals(
                    order.Status,
                    newStatus,
                    StringComparison.OrdinalIgnoreCase))
                {
                    ShowUpdateMessage(
                        "The order already has this status.",
                        false);

                    BindOrderDetails(order);
                    return;
                }

                // Update using the existing repository.
                await OrderRepository.UpdateOrderStatusAsync(
                    orderId,
                    newStatus);

                // Persist changes using UnitOfWork.
                await UnitOfWork.SaveChangesAsync();

                // Reload updated order details.
                Order updatedOrder =
                    await OrderRepository.GetOrderByIdAsync(orderId);

                if (updatedOrder == null)
                {
                    ShowNotFound();
                    return;
                }

                BindOrderDetails(updatedOrder);

                ShowUpdateMessage(
                    "Order status updated successfully.",
                    true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Error updating status for order {0}: {1}",
                    orderId,
                    ex.ToString());

                ShowUpdateMessage(
                    "Unable to update the order status. Please try again.",
                    false);
            }
        }

        // ---------------------------------------------
        // ROUTE ORDER ID
        // ---------------------------------------------

        private bool TryGetOrderId(out int orderId)
        {
            object routeOrderId =
                Page.RouteData.Values["orderId"];

            string orderIdValue = routeOrderId != null
                ? Convert.ToString(routeOrderId)
                : Request.QueryString["orderId"];

            return int.TryParse(orderIdValue, out orderId)
                && orderId > 0;
        }

        // ---------------------------------------------
        // NOT FOUND
        // ---------------------------------------------

        private void ShowNotFound()
        {
            pnlDetails.Visible = false;
            pnlNotFound.Visible = true;
        }

        // ---------------------------------------------
        // UPDATE MESSAGE
        // ---------------------------------------------

        private void ShowUpdateMessage(
            string message,
            bool success)
        {
            lblUpdateMessage.Text = Server.HtmlEncode(message);

            lblUpdateMessage.CssClass = success
                ? "order-update-message success"
                : "order-update-message error";
        }

        // ---------------------------------------------
        // PRICE FORMATTING
        // ---------------------------------------------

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

        // ---------------------------------------------
        // ORDER STATUS CSS
        // ---------------------------------------------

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

        // ---------------------------------------------
        // ORDER ITEM VIEW MODEL
        // ---------------------------------------------

        public class OrderItemViewModel
        {
            public string ProductName { get; set; }

            public int Quantity { get; set; }

            public string UnitPriceText { get; set; }

            public string LineTotalText { get; set; }
        }
    }
}
