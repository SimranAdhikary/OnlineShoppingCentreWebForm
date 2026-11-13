
using Microsoft.AspNet.Identity;
using OnlineShoppingCentreWebForm.Models;
using OnlineShoppingCentreWebForm.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;

namespace OnlineShoppingCentreWebForm
{
    public partial class ProductDetails : Page
    {
        public IRepository<Product> ProductRepository { get; set; }
        public IFileRepository FileRepository { get; set; }
        public ICartRepository CartRepository { get; set; }
        public IUnitOfWork UnitOfWork { get; set; }

        private int CurrentProductId
        {
            get
            {
                object routeValue = Page.RouteData.Values["productId"];

                string value = routeValue != null
                    ? Convert.ToString(routeValue)
                    : Request.QueryString["productId"];

                int productId;

                return int.TryParse(value, out productId)
                    ? productId
                    : 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                RegisterAsyncTask(
                    new PageAsyncTask(LoadProductAsync));
            }
        }

        private async Task LoadProductAsync()
        {
            int productId = CurrentProductId;

            if (productId <= 0)
            {
                ShowNotFound();
                return;
            }

            try
            {
                Product product = await ProductRepository.GetAll()
                    .Include(p => p.Category)
                    .FirstOrDefaultAsync(p => p.Id == productId);

                if (product == null)
                {
                    ShowNotFound();
                    return;
                }

                pnlNotFound.Visible = false;
                pnlProductDetails.Visible = true;

                BindProductInformation(product);

                await BindProductImagesAsync(product);

                await BindCartInformationAsync(product);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Error loading product details for product {0}: {1}",
                    productId,
                    ex.ToString());

                ShowNotFound();
            }
        }

        private void BindProductInformation(Product product)
        {
            string categoryName = product.Category != null
                ? product.Category.Name
                : "Uncategorized";

            litCategoryName.Text =
                Server.HtmlEncode(categoryName);

            litProductName.Text =
                Server.HtmlEncode(product.Name);

            litBreadcrumbProductName.Text =
                Server.HtmlEncode(product.Name);

            litProductPrice.Text =
                FormatPrice(product.Price);

            litProductDescription.Text =
                String.IsNullOrWhiteSpace(product.Description)
                    ? "No description available."
                    : product.Description;

            if (product.Category != null)
            {
                hlCategory.Visible = true;
                hlCategory.Text = Server.HtmlEncode(categoryName);

                hlCategory.NavigateUrl =
                    ResolveUrl("~/Products.aspx?categoryId=" +
                               product.CategoryId);
            }
            else
            {
                hlCategory.Visible = false;
            }

            if (product.Stock > 0)
            {
                lblStockStatus.Text =
                    "<i class='bi bi-check-circle-fill'></i> In Stock";

                lblStockStatus.CssClass =
                    "product-stock-label product-stock-available";
            }
            else
            {
                lblStockStatus.Text =
                    "<i class='bi bi-x-circle-fill'></i> Out of Stock";

                lblStockStatus.CssClass =
                    "product-stock-label product-stock-unavailable";
            }
        }

        private async Task BindProductImagesAsync(Product product)
        {
            var files = await FileRepository.GetFilesByOwnerAsync(
                "Product",
                product.Id);

            var imageFiles = (files ?? new List<FileEntity>())
                .Where(file => IsImageFile(file.Path))
                .ToList();

            var images = imageFiles.Select((file, index) =>
                new ProductImageViewModel
                {
                    ImageUrl = ResolveUrl(file.Path),
                    ProductName = product.Name,
                    IsActive = index == 0
                }).ToList();

            pnlImageCarousel.Visible = images.Count > 1;
            pnlSingleImage.Visible = images.Count == 1;
            pnlNoProductImage.Visible = images.Count == 0;

            if (images.Count > 1)
            {
                rptProductImages.DataSource = images;
                rptProductImages.DataBind();
            }
            else if (images.Count == 1)
            {
                imgProduct.ImageUrl = images[0].ImageUrl;
                imgProduct.AlternateText = product.Name;
            }
        }

        private bool IsImageFile(string path)
        {
            if (String.IsNullOrWhiteSpace(path))
                return false;

            string extension =
                Path.GetExtension(path).ToLowerInvariant();

            return extension == ".jpg" ||
                   extension == ".jpeg" ||
                   extension == ".png" ||
                   extension == ".gif" ||
                   extension == ".webp" ||
                   extension == ".bmp";
        }

        private async Task BindCartInformationAsync(Product product)
        {
            int cartQuantity = 0;

            if (Context.User.Identity.IsAuthenticated)
            {
                string userId = User.Identity.GetUserId();

                var cart = await CartRepository.GetCartAsync(userId);

                if (cart != null && cart.Items != null)
                {
                    var cartItem = cart.Items.FirstOrDefault(
                        item => item.ProductId == product.Id);

                    if (cartItem != null)
                        cartQuantity = cartItem.Quantity;
                }
            }

            lblCartQuantity.Text = cartQuantity.ToString();

            pnlOutOfStock.Visible = product.Stock <= 0;

            pnlAddToCart.Visible =
                product.Stock > 0 && cartQuantity == 0;

            pnlQuantityControls.Visible =
                product.Stock > 0 && cartQuantity > 0;

            btnIncreaseQuantity.Enabled =
                cartQuantity < product.Stock;

            btnIncreaseQuantity.CssClass =
                cartQuantity < product.Stock
                    ? "product-details-quantity-button"
                    : "product-details-quantity-button disabled";
        }

        protected async void btnAddToCart_Click(object sender, EventArgs e)
        {
            await ChangeCartQuantityAsync(true);
        }

        protected async void btnIncreaseQuantity_Click(object sender, EventArgs e)
        {
            await ChangeCartQuantityAsync(true);
        }

        protected async void btnDecreaseQuantity_Click(object sender, EventArgs e)
        {
            await ChangeCartQuantityAsync(false);
        }

        private async Task ChangeCartQuantityAsync(bool increase)
        {
            if (!Context.User.Identity.IsAuthenticated)
            {
                string currentUrl =
                    Request.Url.GetLeftPart(UriPartial.Path);

                Response.Redirect(
                    currentUrl + "?showLogin=1",
                    false);

                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            int productId = CurrentProductId;

            if (productId <= 0)
            {
                ShowNotFound();
                return;
            }

            try
            {
                Product product = await ProductRepository.GetAll()
                    .FirstOrDefaultAsync(p => p.Id == productId);

                if (product == null)
                {
                    ShowNotFound();
                    return;
                }

                if (product.Stock <= 0)
                {
                    ShowFeedback("This product is currently out of stock.");
                    await LoadProductAsync();
                    return;
                }

                string userId = User.Identity.GetUserId();

                var cart = await CartRepository.GetCartAsync(userId);

                var cartItem = cart.Items.FirstOrDefault(
                    item => item.ProductId == productId);

                int currentQuantity = cartItem != null
                    ? cartItem.Quantity
                    : 0;

                if (increase)
                {
                    if (currentQuantity >= product.Stock)
                    {
                        ShowFeedback(
                            "You cannot add more than the available stock.");
                        await LoadProductAsync();
                        return;
                    }

                    if (currentQuantity == 0)
                    {
                        await CartRepository.AddToCartAsync(
                            userId,
                            productId,
                            1);
                    }
                    else
                    {
                        await CartRepository.UpdateQuantityAsync(
                            userId,
                            productId,
                            currentQuantity + 1);
                    }
                }
                else
                {
                    if (currentQuantity > 0)
                    {
                        await CartRepository.UpdateQuantityAsync(
                            userId,
                            productId,
                            currentQuantity - 1);
                    }
                }

                await UnitOfWork.SaveChangesAsync();

                // Refresh the navbar cart badge.
                SiteMaster siteMaster = Master as SiteMaster;

                if (siteMaster != null)
                    siteMaster.RefreshCartCount();

                ShowFeedback(
                    increase
                        ? "Product added to your cart."
                        : "Cart quantity updated.");

                await LoadProductAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Error updating cart for product {0}: {1}",
                    productId,
                    ex.ToString());

                ShowFeedback(
                    "Something went wrong while updating your cart.");
            }
        }

        private void ShowFeedback(string message)
        {
            lblCartFeedback.Text = Server.HtmlEncode(message);
            lblCartFeedback.Visible = true;
        }

        private void ShowNotFound()
        {
            pnlProductDetails.Visible = false;
            pnlNotFound.Visible = true;
        }

        protected string FormatPrice(object value)
        {
            decimal amount = Convert.ToDecimal(value);

            NumberFormatInfo numberFormat = new NumberFormatInfo
            {
                NumberDecimalDigits = 2,
                NumberDecimalSeparator = ".",
                NumberGroupSeparator = ",",
                NumberGroupSizes = new[] { 3, 2 }
            };

            return "Rs. " + amount.ToString("N2", numberFormat);
        }

        public class ProductImageViewModel
        {
            public string ImageUrl { get; set; }
            public string ProductName { get; set; }
            public bool IsActive { get; set; }
        }
    }
}
