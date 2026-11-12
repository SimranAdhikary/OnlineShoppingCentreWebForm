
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
using System.Web.UI.WebControls;

namespace OnlineShoppingCentreWebForm
{
    public partial class MyCart : System.Web.UI.Page
    {
        // Dependencies injected by Autofac.
        public ICartRepository CartRepository { get; set; }

        public IRepository<FileEntity> FileRepository { get; set; }

        public IUnitOfWork UnitOfWork { get; set; }


        protected void Page_Load(object sender, EventArgs e)
        {
            // The cart is available to authenticated users only.
            if (Context.User == null ||
                !Context.User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Default.aspx?showLogin=1", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                RegisterAsyncTask(new PageAsyncTask(LoadCartAsync));
            }
        }


        // Loads the cart and binds its items to the Repeater.
        private async Task LoadCartAsync()
        {
            if (CartRepository == null ||
                FileRepository == null ||
                UnitOfWork == null)
            {
                throw new InvalidOperationException(
                    "Cart page dependencies have not been initialized. Check Autofac property injection.");
            }

            string userId = Context.User.Identity.GetUserId();

            Cart cart = await CartRepository.GetCartAsync(userId);

            List<CartItem> cartItems = cart.Items
                .Where(item => item.Product != null)
                .ToList();

            // Display the empty-cart message when no items exist.
            if (cartItems.Count == 0)
            {
                phEmptyCart.Visible = true;
                phCartContent.Visible = false;

                lblCartItemCount.Text = "0 items";
                lblSummaryItemCount.Text = "0";
                lblGrandTotal.Text = FormatPrice(0m);

                return;
            }

            // Retrieve product images separately because Product.Files
            // is not configured as an EF6 navigation property.
            List<int> productIds = cartItems
                .Select(item => item.ProductId)
                .Distinct()
                .ToList();

            Dictionary<int, string> productImages = FileRepository
                .GetAll()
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

            // Prepare the data displayed by the Repeater.
            List<CartItemDisplayModel> displayItems =
                new List<CartItemDisplayModel>();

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
                        productImages[product.Id]
                    );
                }

                CartItemDisplayModel displayItem =
                    new CartItemDisplayModel();

                displayItem.ProductId = product.Id;
                displayItem.ProductName = product.Name;
                displayItem.UnitPrice = product.Price;
                displayItem.Quantity = item.Quantity;
                displayItem.Stock = product.Stock;
                displayItem.Subtotal = subtotal;
                displayItem.ImagePath = imagePath;

                displayItem.UnitPriceText = FormatPrice(product.Price);
                displayItem.SubtotalText = FormatPrice(subtotal);

                displayItems.Add(displayItem);

                grandTotal += subtotal;
                totalQuantity += item.Quantity;
            }

            rptCartItems.DataSource = displayItems;
            rptCartItems.DataBind();

            lblCartItemCount.Text = totalQuantity +
                (totalQuantity == 1 ? " item" : " items");

            lblSummaryItemCount.Text = totalQuantity.ToString();
            lblGrandTotal.Text = FormatPrice(grandTotal);

            phEmptyCart.Visible = false;
            phCartContent.Visible = true;
        }


        // Handles increment, decrement and remove operations.
        protected async void rptCartItems_ItemCommand(
            object source,
            RepeaterCommandEventArgs e)
        {
            int productId;

            if (!Int32.TryParse(
                Convert.ToString(e.CommandArgument),
                out productId))
            {
                return;
            }

            string userId = Context.User.Identity.GetUserId();

            Cart cart = await CartRepository.GetCartAsync(userId);

            CartItem cartItem = cart.Items
                .FirstOrDefault(item => item.ProductId == productId);

            if (cartItem == null)
            {
                ShowCartMessage(
                    "This product could not be found in your cart.",
                    false
                );

                await LoadCartAsync();
                return;
            }

            if (e.CommandName == "Remove")
            {
                await CartRepository.RemoveFromCartAsync(
                    userId,
                    productId
                );

                await UnitOfWork.SaveChangesAsync();

                ShowCartMessage(
                    "The product has been removed from your cart.",
                    true
                );
            }
            else if (e.CommandName == "Increase")
            {
                if (cartItem.Product == null ||
                    cartItem.Quantity >= cartItem.Product.Stock)
                {
                    ShowCartMessage(
                        "The requested quantity is not available in stock.",
                        false
                    );
                }
                else
                {
                    await CartRepository.AddToCartAsync(
                        userId,
                        productId,
                        1
                    );

                    await UnitOfWork.SaveChangesAsync();

                    ShowCartMessage(
                        "Cart quantity updated successfully.",
                        true
                    );
                }
            }
            else if (e.CommandName == "Decrease")
            {
                await CartRepository.UpdateQuantityAsync(
                    userId,
                    productId,
                    cartItem.Quantity - 1
                );

                await UnitOfWork.SaveChangesAsync();

                ShowCartMessage(
                    "Cart quantity updated successfully.",
                    true
                );
            }

            // Refresh the navbar badge after the cart changes.
            RefreshMasterCartCount();

            // Rebind the cart so that quantities and totals are updated.
            await LoadCartAsync();
        }


        // Updates the cart count displayed in Site.Master.
        private void RefreshMasterCartCount()
        {
            SiteMaster siteMaster = this.Master as SiteMaster;

            if (siteMaster != null)
            {
                siteMaster.RefreshCartCount();
            }
        }


        // Displays a success or error message.
        private void ShowCartMessage(string message, bool isSuccess)
        {
            lblCartMessage.Text = HttpUtility.HtmlEncode(message);

            pnlCartMessage.CssClass = isSuccess
                ? "cart-message cart-message-success"
                : "cart-message cart-message-error";

            pnlCartMessage.Visible = true;
        }


        // Formats prices using the existing Nepali numbering style.
        private string FormatPrice(decimal amount)
        {
            NumberFormatInfo format =
                (NumberFormatInfo)CultureInfo.InvariantCulture.NumberFormat.Clone();

            format.NumberGroupSeparator = ",";
            format.NumberDecimalSeparator = ".";
            format.NumberGroupSizes = new int[] { 3, 2 };

            return "Rs. " + amount.ToString("N2", format);
        }


        // Resolves stored image paths into URLs usable by the browser.
        private string ResolveImageUrl(string path)
        {
            if (String.IsNullOrWhiteSpace(path))
            {
                return null;
            }

            path = path.Trim();

            if (path.StartsWith(
                "http://",
                StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith(
                "https://",
                StringComparison.OrdinalIgnoreCase))
            {
                return path;
            }

            if (path.StartsWith("~/"))
            {
                return ResolveUrl(path);
            }

            if (path.StartsWith("/"))
            {
                return path;
            }

            return ResolveUrl("~/" + path.TrimStart('/'));
        }
    }


    // View model used to display each cart item.
    public class CartItemDisplayModel
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; }

        public string ImagePath { get; set; }

        public decimal UnitPrice { get; set; }

        public string UnitPriceText { get; set; }

        public int Quantity { get; set; }

        public int Stock { get; set; }

        public decimal Subtotal { get; set; }

        public string SubtotalText { get; set; }
    }
}
