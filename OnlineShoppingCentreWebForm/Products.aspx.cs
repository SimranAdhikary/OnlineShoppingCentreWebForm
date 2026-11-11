
using OnlineShoppingCentreWebForm.Helpers;
using OnlineShoppingCentreWebForm.Models;
using OnlineShoppingCentreWebForm.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;

namespace OnlineShoppingCentreWebForm
{
    public partial class Products : System.Web.UI.Page
    {
        private const int PageSize = 20;

        public IRepository<Product> ProductRepository { get; set; }
        public IRepository<Category> CategoryRepository { get; set; }
        public IRepository<FileEntity> FileRepository { get; set; }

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
            List<ProductListItem> productItems =
                paginatedProducts.Select(p =>
                {
                    string imagePath = null;

                    imageLookup.TryGetValue(
                        p.Id,
                        out imagePath
                    );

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
                        ImagePath = imagePath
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
    }
}
