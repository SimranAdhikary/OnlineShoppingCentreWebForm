
using Microsoft.AspNet.Identity;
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
    public partial class Checkout : Page
    {
        public ICartRepository CartRepository { get; set; }

        public IOrderRepository OrderRepository { get; set; }

        public IRepository<FileEntity> FileRepository { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Context.User == null ||
                !Context.User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Default.aspx?showLogin=1", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                RegisterAsyncTask(new PageAsyncTask(LoadCheckoutAsync));
            }
        }

        private async Task LoadCheckoutAsync()
        {
            if (CartRepository == null ||
                OrderRepository == null ||
                FileRepository == null)
            {
                throw new InvalidOperationException(
                    "Checkout page dependencies have not been initialized. Check Autofac property injection.");
            }

            string userId = Context.User.Identity.GetUserId();

            // Check whether this is an order confirmation request.
            int orderId;

            if (Int32.TryParse(Request.QueryString["orderPlaced"], out orderId))
            {
                Order placedOrder =
                    await OrderRepository.GetOrderDetailsAsync(orderId, userId);

                if (placedOrder != null)
                {
                    ShowOrderConfirmation(placedOrder);
                    return;
                }
            }

            // Load the current user's cart.
            OnlineShoppingCentreWebForm.Models.Cart cart =
                await CartRepository.GetCartAsync(userId);

            List<CartItem> cartItems = cart.Items
                .Where(item => item.Product != null)
                .ToList();

            if (cartItems.Count == 0)
            {
                phEmptyCart.Visible = true;
                phCheckoutForm.Visible = false;
                phOrderConfirmation.Visible = false;
                return;
            }

            // Retrieve product images separately because Product.Files
            // is ignored in the EF6 model configuration.
            List<int> productIds = cartItems
                .Select(item => item.ProductId)
                .Distinct()
                .ToList();

            Dictionary<int, string> productImages =
                FileRepository.GetAll()
                    .Where(file =>
                        file.OwnerType == "Product" &&
                        file.Type == "Image" &&
                        productIds.Contains(file.OwnerId))
                    .ToList()
                    .GroupBy(file => file.OwnerId)
                    .ToDictionary(
                        group => group.Key,
                        group => group.First().Path
                    );

            List<CheckoutItemDisplayModel> displayItems =
                new List<CheckoutItemDisplayModel>();

            decimal grandTotal = 0m;
            int totalQuantity = 0;

            foreach (CartItem item in cartItems)
            {
                Product product = item.Product;

                decimal subtotal = product.Price * item.Quantity;

                string imagePath = null;

                if (productImages.ContainsKey(product.Id))
                {
                    imagePath = ResolveImageUrl(
                        productImages[product.Id]);
                }

                CheckoutItemDisplayModel displayItem =
                    new CheckoutItemDisplayModel();

                displayItem.ProductId = product.Id;
                displayItem.ProductName = product.Name;
                displayItem.Quantity = item.Quantity;
                displayItem.UnitPrice = product.Price;
                displayItem.Subtotal = subtotal;
                displayItem.ImagePath = imagePath;

                displayItem.UnitPriceText = FormatPrice(product.Price);
                displayItem.SubtotalText = FormatPrice(subtotal);

                displayItems.Add(displayItem);

                grandTotal += subtotal;
                totalQuantity += item.Quantity;
            }

            rptCheckoutItems.DataSource = displayItems;
            rptCheckoutItems.DataBind();

            lblSummaryItemCount.Text = totalQuantity.ToString();
            lblTotalQuantity.Text = totalQuantity.ToString();
            lblGrandTotal.Text = FormatPrice(grandTotal);

            phEmptyCart.Visible = false;
            phCheckoutForm.Visible = true;
            phOrderConfirmation.Visible = false;
        }

        protected void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            Page.Validate("Checkout");

            if (!Page.IsValid)
                return;

            RegisterAsyncTask(new PageAsyncTask(PlaceOrderAsync));
        }

        private async Task PlaceOrderAsync()
        {
            try
            {
                string userId = Context.User.Identity.GetUserId();

                if (String.IsNullOrWhiteSpace(userId))
                {
                    ShowCheckoutMessage(
                        "Please sign in before placing your order.",
                        false);
                    return;
                }

                // Only the currently implemented payment method is accepted.
                string paymentMethod = rblPaymentMethod.SelectedValue;

                if (paymentMethod != "Cash on Delivery")
                {
                    ShowCheckoutMessage(
                        "Please select a supported payment method.",
                        false);
                    return;
                }

                // Build the shipping address using the existing Address model.
                Address shippingAddress = new Address
                {
                    UserId = userId,
                    Street = txtStreet.Text.Trim(),
                    City = txtCity.Text.Trim(),
                    State = txtState.Text.Trim(),
                    ZipCode = txtZipCode.Text.Trim(),
                    Country = txtCountry.Text.Trim()
                };

                // The repository handles the transaction, stock validation,
                // order creation, order items and cart clearing.
                string baseUrl =
                    Request.Url.GetLeftPart(UriPartial.Authority);

                Order order = await OrderRepository.CheckoutAsync(
                    userId,
                    shippingAddress,
                    baseUrl,
                    paymentMethod
                );

                if (order == null)
                {
                    ShowCheckoutMessage(
                        "We could not place your order. Please try again.",
                        false);
                    return;
                }

                // Refresh the cart badge in the master page.
                RefreshMasterCartCount();

                // Redirect to a confirmation view on this page.
                Response.Redirect(
                    ResolveUrl("~/Checkout.aspx?orderPlaced=" + order.Id),
                    false
                );

                Context.ApplicationInstance.CompleteRequest();
            }
            catch (InvalidOperationException ex)
            {
                ShowCheckoutMessage(ex.Message, false);

                // Reload the cart in case stock validation failed.
                await LoadCheckoutAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Checkout error: " + ex);

                ShowCheckoutMessage(
                    "Something went wrong while placing your order. Please try again.",
                    false);

                await LoadCheckoutAsync();
            }
        }

        private void ShowOrderConfirmation(Order order)
        {
            lblConfirmationOrderId.Text = order.Id.ToString();

            lblConfirmationStatus.Text =
                HttpUtility.HtmlEncode(order.Status);

            lblConfirmationPayment.Text =
                HttpUtility.HtmlEncode(order.PaymentMethod);

            lblConfirmationTotal.Text =
                FormatPrice(order.TotalAmount);

            if (order.Address != null)
            {
                string address = String.Join(", ",
                    new string[]
                    {
                        order.Address.Street,
                        order.Address.City,
                        order.Address.State,
                        order.Address.ZipCode,
                        order.Address.Country
                    }.Where(value =>
                        !String.IsNullOrWhiteSpace(value))
                );

                lblConfirmationAddress.Text =
                    HttpUtility.HtmlEncode(address);
            }
            else
            {
                lblConfirmationAddress.Text = "Not available";
            }

            phEmptyCart.Visible = false;
            phCheckoutForm.Visible = false;
            phOrderConfirmation.Visible = true;
        }

        private void RefreshMasterCartCount()
        {
            SiteMaster siteMaster = this.Master as SiteMaster;

            if (siteMaster != null)
            {
                siteMaster.RefreshCartCount();
            }
        }

        private void ShowCheckoutMessage(
            string message,
            bool isSuccess)
        {
            lblCheckoutMessage.Text =
                HttpUtility.HtmlEncode(message);

            pnlCheckoutMessage.CssClass = isSuccess
                ? "checkout-message checkout-message-success"
                : "checkout-message checkout-message-error";

            pnlCheckoutMessage.Visible = true;
        }

        private string FormatPrice(decimal amount)
        {
            NumberFormatInfo format =
                (NumberFormatInfo)CultureInfo.InvariantCulture
                    .NumberFormat.Clone();

            format.NumberGroupSeparator = ",";
            format.NumberDecimalSeparator = ".";
            format.NumberGroupSizes = new int[] { 3, 2 };

            return "Rs. " + amount.ToString("N2", format);
        }

        private string ResolveImageUrl(string path)
        {
            if (String.IsNullOrWhiteSpace(path))
                return null;

            path = path.Trim();

            if (path.StartsWith("http://",
                StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("https://",
                StringComparison.OrdinalIgnoreCase))
            {
                return path;
            }

            if (path.StartsWith("~/"))
                return ResolveUrl(path);

            if (path.StartsWith("/"))
                return path;

            return ResolveUrl("~/" + path.TrimStart('/'));
        }
    }

    public class CheckoutItemDisplayModel
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; }

        public string ImagePath { get; set; }

        public decimal UnitPrice { get; set; }

        public string UnitPriceText { get; set; }

        public int Quantity { get; set; }

        public decimal Subtotal { get; set; }

        public string SubtotalText { get; set; }
    }
}
