
using Microsoft.AspNet.Identity;
using OnlineShoppingCentreWebForm.Helpers;
using OnlineShoppingCentreWebForm.Models;
using OnlineShoppingCentreWebForm.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace OnlineShoppingCentreWebForm
{
    public partial class Products : System.Web.UI.Page
    {
        private const int PageSize = 20;

        public IRepository<Product> ProductRepository { get; set; }
        public IRepository<Category> CategoryRepository { get; set; }
        public IRepository<FileEntity> FileRepository { get; set; }
        public IRepository<ProductRating> ProductRatingRepository { get; set; }
        public ICartRepository CartRepository { get; set; }
        public IUnitOfWork UnitOfWork { get; set; }

        private int _currentPage = 1;
        private int _totalPages = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                RegisterAsyncTask(
                    new PageAsyncTask(LoadProductsAsync)
                );
            }
        }

        private async Task LoadProductsAsync()
        {
            if (ProductRepository == null ||
                CategoryRepository == null ||
                FileRepository == null)
            {
                throw new InvalidOperationException(
                    "Product, Category or File repository has not been injected."
                );
            }

            // Read query parameters.
            string search = (Request.QueryString["search"] ?? "").Trim();

            int categoryId;

            int.TryParse(
                Request.QueryString["categoryId"],
                out categoryId
            );

            string sortBy = Request.QueryString["sortBy"];

            int.TryParse(
                Request.QueryString["page"],
                out _currentPage
            );

            if (_currentPage < 1)
                _currentPage = 1;

            // Validate sort option.
            string[] validSortOptions =
            {
                "newest",
                "priceLow",
                "priceHigh",
                "name"
            };

            if (!validSortOptions.Contains(sortBy))
                sortBy = "newest";

            // Bind category dropdown.
            BindCategories(categoryId);

            // Set selected sort option.
            ddlSortBy.SelectedValue = sortBy;

            // Start product query.
            IQueryable<Product> query = ProductRepository
                .GetAll()
                .AsNoTracking()
                .Include(p => p.Category);

            // Search products by name, description or category.
            if (!String.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p =>
                    p.Name.Contains(search) ||
                    p.Description.Contains(search) ||
                    p.Category.Name.Contains(search)
                );
            }

            // Filter by category.
            if (categoryId > 0)
            {
                query = query.Where(p => p.CategoryId == categoryId);
            }

            // Apply sorting.
            switch (sortBy)
            {
                case "priceLow":
                    query = query
                        .OrderBy(p => p.Price)
                        .ThenByDescending(p => p.Id);
                    break;

                case "priceHigh":
                    query = query
                        .OrderByDescending(p => p.Price)
                        .ThenByDescending(p => p.Id);
                    break;

                case "name":
                    query = query
                        .OrderBy(p => p.Name)
                        .ThenByDescending(p => p.Id);
                    break;

                default:
                    // Assumes newer products have higher identity IDs.
                    query = query.OrderByDescending(p => p.Id);
                    break;
            }

            // Count matching products.
            int totalCount = await query.CountAsync();

            // Calculate pagination.
            _totalPages = (int)Math.Ceiling(
                totalCount / (double)PageSize
            );

            // Keep requested page within the available range.
            if (_totalPages > 0 && _currentPage > _totalPages)
            {
                _currentPage = _totalPages;
            }

            if (_totalPages == 0)
            {
                _currentPage = 1;
            }

            // Fetch only the products for the current page.
            PaginatedList<Product> paginatedProducts =
                await PaginatedList<Product>.CreateAsync(
                    query,
                    _currentPage,
                    PageSize
                );

            // Get product IDs from this page.
            List<int> productIds = paginatedProducts
                .Select(p => p.Id)
                .ToList();

            // Retrieve rating summaries for products on this page.
            var ratingSummaries = await ProductRatingRepository
                .GetAll()
                .AsNoTracking()
                .Where(r => productIds.Contains(r.ProductId))
                .GroupBy(r => r.ProductId)
                .Select(g => new
                {
                    ProductId = g.Key,
                    TotalRatings = g.Count(),
                    AverageRating = g.Average(r => (double?)r.Rating) ?? 0
                })
                .ToListAsync();

            // Create a lookup for quick access to each product's ratings.
            var ratingLookup = ratingSummaries.ToDictionary(
                r => r.ProductId,
                r => r
            );

            // Retrieve images for products on this page.
            var productImages = await FileRepository
                .GetAll()
                .AsNoTracking()
                .Where(f =>
                    f.OwnerType == "Product" &&
                    f.Type == "Image" &&
                    productIds.Contains(f.OwnerId)
                )
                .OrderBy(f => f.Id)
                .ToListAsync();

            // Select the first image for each product.
            var imageLookup = productImages
                .GroupBy(f => f.OwnerId)
                .ToDictionary(
                    g => g.Key,
                    g => g.First().Path
                );

            // Prepare product card data.
            // Get the current user's cart quantities.
            Dictionary<int, int> cartQuantities = new Dictionary<int, int>();

            if (Context.User != null &&
                Context.User.Identity.IsAuthenticated)
            {
                string userId = Context.User.Identity.GetUserId();

                Cart cart = await CartRepository.GetCartAsync(userId);

                if (cart != null && cart.Items != null)
                {
                    cartQuantities = cart.Items
                        .GroupBy(ci => ci.ProductId)
                        .ToDictionary(
                            g => g.Key,
                            g => g.Sum(ci => ci.Quantity)
                        );
                }
            }

            // Create product list items.
            List<ProductListItem> productItems = paginatedProducts.Select(p =>
            {
                string imagePath = null;
                imageLookup.TryGetValue(p.Id, out imagePath);

                int cartQuantity = 0;
                cartQuantities.TryGetValue(p.Id, out cartQuantity);

                // Get rating information for this product.
                int totalRatings = 0;
                double averageRating = 0;

                if (ratingLookup.TryGetValue(p.Id, out var rating))
                {
                    totalRatings = rating.TotalRatings;
                    averageRating = rating.AverageRating;
                }

                return new ProductListItem
                {
                    Id = p.Id,
                    Name = p.Name,
                    CategoryName = p.Category != null
                        ? p.Category.Name
                        : "Uncategorized",
                    Price = p.Price,
                    Stock = p.Stock,
                    IsFeatured = p.IsFeatured,
                    ImagePath = imagePath,
                    CartQuantity = cartQuantity,

                    // Product rating information.
                    AverageRating = averageRating,
                    TotalRatings = totalRatings
                };
            }).ToList();

            // Bind product cards.
            rptProducts.DataSource = productItems;
            rptProducts.DataBind();

            // Show empty state when no products exist.
            bool hasProducts = productItems.Count > 0;

            pnlProducts.Visible = hasProducts;
            pnlNoProducts.Visible = !hasProducts;

            // Results count.
            lblResultsCount.Text =
                totalCount == 0
                    ? "No products found"
                    : "Showing " +
                      (((_currentPage - 1) * PageSize) + 1) +
                      "–" +
                      Math.Min(_currentPage * PageSize, totalCount) +
                      " of " +
                      totalCount +
                      " products";

            // Bind pagination.
            BindPagination();
        }

        private void BindCategories(int selectedCategoryId)
        {
            var categories = CategoryRepository
                .GetAll()
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToList();

            ddlCategory.Items.Clear();

            ddlCategory.Items.Add(
                new System.Web.UI.WebControls.ListItem(
                    "All Categories",
                    ""
                )
            );

            foreach (Category category in categories)
            {
                ddlCategory.Items.Add(
                    new System.Web.UI.WebControls.ListItem(
                        category.Name,
                        category.Id.ToString()
                    )
                );
            }

            // Select the requested category if it exists.
            if (selectedCategoryId > 0 &&
                ddlCategory.Items.FindByValue(
                    selectedCategoryId.ToString()
                ) != null)
            {
                ddlCategory.SelectedValue =
                    selectedCategoryId.ToString();
            }
        }

        private void BindPagination()
        {
            pnlPagination.Visible = _totalPages > 1;

            if (_totalPages <= 1)
                return;

            // Display a maximum of five page numbers.
            int startPage = Math.Max(1, _currentPage - 2);
            int endPage = Math.Min(_totalPages, _currentPage + 2);

            // Keep five numbers visible where possible.
            if (endPage - startPage < 4)
            {
                if (startPage == 1)
                {
                    endPage = Math.Min(_totalPages, 5);
                }
                else if (endPage == _totalPages)
                {
                    startPage = Math.Max(1, _totalPages - 4);
                }
            }

            List<int> pages = Enumerable
                .Range(startPage, endPage - startPage + 1)
                .ToList();

            rptPagination.DataSource = pages;
            rptPagination.DataBind();

            lnkPrevious.NavigateUrl = GetPageUrl(_currentPage - 1);
            lnkNext.NavigateUrl = GetPageUrl(_currentPage + 1);

            lnkPrevious.Enabled = _currentPage > 1;
            lnkNext.Enabled = _currentPage < _totalPages;

            if (_currentPage == 1)
                lnkPrevious.CssClass += " disabled";

            if (_currentPage == _totalPages)
                lnkNext.CssClass += " disabled";
        }

        public string GetPageUrl(int page)
        {
            string url = ResolveUrl("~/Products.aspx");

            var parameters = HttpUtility.ParseQueryString("");

            string search = Request.QueryString["search"];
            string categoryId = Request.QueryString["categoryId"];
            string sortBy = Request.QueryString["sortBy"];

            if (!String.IsNullOrWhiteSpace(search))
                parameters["search"] = search;

            if (!String.IsNullOrWhiteSpace(categoryId))
                parameters["categoryId"] = categoryId;

            if (!String.IsNullOrWhiteSpace(sortBy))
                parameters["sortBy"] = sortBy;

            parameters["page"] = page.ToString();

            return url + "?" + parameters.ToString();
        }

        public string GetPageCssClass(int page)
        {
            return page == _currentPage
                ? "products-page-button active"
                : "products-page-button";
        }

        protected string FormatPrice(object price)
        {
            decimal amount;

            if (price == null ||
                !decimal.TryParse(Convert.ToString(price), out amount))
            {
                return "Rs. 0.00";
            }

            NumberFormatInfo nepaliFormat =
                (NumberFormatInfo)CultureInfo.InvariantCulture.NumberFormat.Clone();

            // Nepali-style digit grouping: 1,23,456.00
            nepaliFormat.NumberGroupSizes = new int[] { 3, 2 };

            return "Rs. " + amount.ToString("N2", nepaliFormat);
        }

        protected string GetProductRatingHtml(
             object averageRating,
             object totalRatings)
        {
            double average = Convert.ToDouble(averageRating);
            int count = Convert.ToInt32(totalRatings);

            int filledStars = count > 0
                ? (int)Math.Round(
                    average,
                    MidpointRounding.AwayFromZero
                  )
                : 0;

            string stars = String.Concat(
                Enumerable.Range(1, 5).Select(i =>
                    i <= filledStars
                        ? "<i class='bi bi-star-fill'></i>"
                        : "<i class='bi bi-star'></i>"
                )
            );

            return
                "<div class='product-card-rating-stars'>" +
                    stars +
                "</div>" +
                "<span class='product-card-rating-value'>" +
                    average.ToString("0.0", CultureInfo.InvariantCulture) +
                "</span>" +
                "<span class='product-card-rating-count'>" +
                    "(" + count + " " +
                    (count == 1 ? "rating" : "ratings") +
                    ")" +
                "</span>";
        }

        public string GetImageUrl(object imagePath)
        {
            if (imagePath == null ||
                String.IsNullOrWhiteSpace(imagePath.ToString()))
            {
                return "";
            }

            string path = imagePath.ToString();

            // Keep external image URLs unchanged.
            if (path.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                return path;
            }

            // Handle application-relative paths.
            if (path.StartsWith("~/"))
            {
                return ResolveUrl(path);
            }

            // Handle root-relative paths.
            if (path.StartsWith("/"))
            {
                return path;
            }

            return ResolveUrl("~/" + path.TrimStart('/'));
        }


        protected void rptProducts_ItemCommand(
    object source,
    RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "AddToCart" &&
                e.CommandName != "IncreaseQuantity" &&
                e.CommandName != "DecreaseQuantity")
            {
                return;
            }

            int productId;

            if (!Int32.TryParse(Convert.ToString(e.CommandArgument), out productId))
            {
                ShowCartMessage("Invalid product.", false);
                return;
            }

            RegisterAsyncTask(new PageAsyncTask(
                () => HandleCartQuantityAsync(e.CommandName, productId)
            ));
        }


        private async Task HandleCartQuantityAsync(string commandName, int productId)
        {
            if (CartRepository == null ||
                UnitOfWork == null ||
                ProductRepository == null)
            {
                throw new InvalidOperationException(
                    "Cart dependencies have not been injected."
                );
            }

            // Require authentication.
            if (Context.User == null ||
                !Context.User.Identity.IsAuthenticated)
            {
                RedirectToLoginModal();
                return;
            }

            string userId = Context.User.Identity.GetUserId();

            if (String.IsNullOrWhiteSpace(userId))
            {
                RedirectToLoginModal();
                return;
            }

            // Retrieve the product.
            Product product = await ProductRepository.GetByIdAsync(productId);

            if (product == null)
            {
                ShowCartMessage("This product could not be found.", false);
                return;
            }

            // Retrieve the user's cart and current product quantity.
            Cart cart = await CartRepository.GetCartAsync(userId);

            CartItem existingItem = cart.Items.FirstOrDefault(
                ci => ci.ProductId == productId
            );

            int currentQuantity = existingItem != null
                ? existingItem.Quantity
                : 0;

            // Refresh navbar cart count.
            SiteMaster siteMaster = this.Master as SiteMaster;

            // ADD OR INCREASE QUANTITY
            if (commandName == "AddToCart" ||
                commandName == "IncreaseQuantity")
            {
                if (product.Stock <= 0)
                {
                    ShowCartMessage(
                        "Sorry, this product is currently out of stock.",
                        false
                    );
                    return;
                }

                if (currentQuantity >= product.Stock)
                {
                    ShowCartMessage(
                        "You cannot add more than the available stock.",
                        false
                    );
                    return;
                }

                await CartRepository.AddToCartAsync(userId, productId, 1);

                await UnitOfWork.SaveChangesAsync();
                if (siteMaster != null)
                {
                    siteMaster.RefreshCartCount();
                }

                ShowCartMessage(
                    product.Name + " quantity updated successfully.",
                    true
                );
            }

            // DECREASE QUANTITY
            else if (commandName == "DecreaseQuantity")
            {
                if (existingItem == null)
                {
                    ShowCartMessage(
                        "This product is no longer in your cart.",
                        false
                    );
                    return;
                }

                await CartRepository.UpdateQuantityAsync(
                    userId,
                    productId,
                    currentQuantity - 1
                );

                await UnitOfWork.SaveChangesAsync();

                if (siteMaster != null)
                {
                    siteMaster.RefreshCartCount();
                }

                if (currentQuantity == 1)
                {
                    ShowCartMessage(
                        product.Name + " was removed from your cart.",
                        true
                    );
                }
                else
                {
                    ShowCartMessage(
                        product.Name + " quantity decreased successfully.",
                        true
                    );
                }
            }

            // Refresh product cards to display the latest cart quantity.
            await LoadProductsAsync();
        }

        private async Task AddProductToCartAsync(int productId)
        {
            // Ensure dependencies are available.
            if (CartRepository == null ||
                UnitOfWork == null ||
                ProductRepository == null)
            {
                throw new InvalidOperationException(
                    "Cart dependencies have not been injected."
                );
            }

            // Redirect guests to the existing login modal.
            if (Context.User == null ||
                !Context.User.Identity.IsAuthenticated)
            {
                RedirectToLoginModal();
                return;
            }

            // Get the authenticated user's Identity ID.
            string userId = Context.User.Identity.GetUserId();

            if (String.IsNullOrWhiteSpace(userId))
            {
                RedirectToLoginModal();
                return;
            }

            // Retrieve the product.
            Product product =
                await ProductRepository.GetByIdAsync(productId);

            if (product == null)
            {
                ShowCartMessage(
                    "This product could not be found.",
                    false
                );
                return;
            }

            // Check stock availability.
            if (product.Stock <= 0)
            {
                ShowCartMessage(
                    "Sorry, this product is currently out of stock.",
                    false
                );
                return;
            }

            // Retrieve the user's cart.
            Cart cart = await CartRepository.GetCartAsync(userId);

            // Check whether this product already exists in the cart.
            CartItem existingItem = cart.Items
                .FirstOrDefault(ci => ci.ProductId == productId);

            int currentQuantity = existingItem != null
                ? existingItem.Quantity
                : 0;

            // Prevent adding more items than available stock.
            if (currentQuantity + 1 > product.Stock)
            {
                ShowCartMessage(
                    "You cannot add more than the available stock.",
                    false
                );
                return;
            }

            // Add the product or increase its quantity.
            await CartRepository.AddToCartAsync(
                userId,
                productId,
                1
            );

            // Persist changes to the database.
            await UnitOfWork.SaveChangesAsync();

            ShowCartMessage(
                product.Name + " was added to your cart successfully.",
                true
            );
        }

        private void RedirectToLoginModal()
        {
            // Preserve the current Products page filters and search.
            var parameters = HttpUtility.ParseQueryString(
                Request.Url.Query
            );

            parameters["showLogin"] = "1";

            string redirectUrl =
                ResolveUrl("~/Products.aspx") +
                "?" +
                parameters.ToString();

            Response.Redirect(redirectUrl, false);

            Context.ApplicationInstance.CompleteRequest();
        }

        private void ShowCartMessage(string message, bool success)
        {
            lblCartMessage.Text = HttpUtility.HtmlEncode(message);
            lblCartMessage.Visible = true;

            lblCartMessage.CssClass = success
                ? "cart-feedback success"
                : "cart-feedback error";
        }

    }

    public class ProductListItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string CategoryName { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public bool IsFeatured { get; set; }
        public string ImagePath { get; set; }
        public int CartQuantity { get; set; }
        public double AverageRating { get; set; }
        public int TotalRatings { get; set; }
    }
}
