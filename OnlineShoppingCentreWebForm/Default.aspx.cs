
using OnlineShoppingCentreWebForm.Models;
using OnlineShoppingCentreWebForm.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.UI;

namespace OnlineShoppingCentreWebForm
{
    public partial class _Default : Page
    {
        public IRepository<Category> CategoryRepository { get; set; }

        public IRepository<Product> ProductRepository { get; set; }

        public IFileRepository FileRepository { get; set; }

        protected async void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                await BindHomePageAsync();
            }
        }

        private async Task BindHomePageAsync()
        {
            await BindCategoriesAsync();
            await BindFeaturedProductsAsync();
        }

        // =========================================
        // CATEGORIES
        // =========================================

        private async Task BindCategoriesAsync()
        {
            var categories = await CategoryRepository.GetAll()
                .Where(c => c.IsFeatured)
                .OrderByDescending(c => c.CreatedAt)
                .ThenByDescending(c => c.Id)
                .Take(4)
                .ToListAsync();

            var categoryList = new List<CategoryViewModel>();

            foreach (var category in categories)
            {
                var files = await FileRepository.GetFilesByOwnerAsync(
                    "Category",
                    category.Id);

                var image = files.FirstOrDefault(
                    f => IsImageFile(f.Path));

                categoryList.Add(new CategoryViewModel
                {
                    Id = category.Id,
                    Name = category.Name,
                    ImagePath = image != null
                        ? image.Path
                        : null,
                    FilterKey = CreateFilterKey(category.Name)
                });
            }

            rptCategories.DataSource = categoryList;
            rptCategories.DataBind();

            pnlNoCategories.Visible = !categoryList.Any();
        }

        // =========================================
        // FEATURED PRODUCTS
        // =========================================

        private async Task BindFeaturedProductsAsync()
        {
            // Load the latest four products with their categories.
            var products = await ProductRepository.GetAll()
                .Include(p => p.Category)
                .Where(p => p.IsFeatured)
                .OrderByDescending(p => p.CreatedAt)
                .ThenByDescending(p => p.Id)
                .Take(4)
                .ToListAsync();

            var productList = new List<ProductViewModel>();

            foreach (var product in products)
            {
                // Retrieve product images using FileRepository.
                var files = await FileRepository.GetFilesByOwnerAsync(
                    "Product",
                    product.Id);

                var image = files.FirstOrDefault(
                    f => IsImageFile(f.Path));

                string categoryName = product.Category != null
                    ? product.Category.Name
                    : "Uncategorized";

                productList.Add(new ProductViewModel
                {
                    Id = product.Id,
                    Name = product.Name,
                    CategoryName = categoryName,
                    CategoryFilterKey = CreateFilterKey(categoryName),
                    PriceText = FormatPrice(product.Price),
                    ImagePath = image != null
                        ? image.Path
                        : null
                });
            }

            rptFeaturedProducts.DataSource = productList;
            rptFeaturedProducts.DataBind();

            pnlNoProducts.Visible = !productList.Any();
        }

        // =========================================
        // IMAGE HELPERS
        // =========================================

        private bool IsImageFile(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return false;

            string extension = Path.GetExtension(path)
                .ToLowerInvariant();

            return extension == ".jpg" ||
                   extension == ".jpeg" ||
                   extension == ".png" ||
                   extension == ".gif" ||
                   extension == ".webp" ||
                   extension == ".bmp";
        }

        protected string GetImageUrl(object value)
        {
            string path = Convert.ToString(value);

            if (string.IsNullOrWhiteSpace(path))
                return string.Empty;

            path = path.Replace('\\', '/').Trim();

            // Support externally stored image URLs too.
            if (path.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                return path;
            }

            path = path.TrimStart('/');

            // Paths stored as Content/uploads/...
            if (path.StartsWith(
                "Content/",
                StringComparison.OrdinalIgnoreCase))
            {
                return ResolveUrl("~/" + path);
            }

            // Older paths stored as uploads/...
            if (path.StartsWith(
                "uploads/",
                StringComparison.OrdinalIgnoreCase))
            {
                return ResolveUrl("~/Content/" + path);
            }

            return ResolveUrl("~/" + path);
        }

        // =========================================
        // URL HELPERS
        // =========================================

        protected string GetCategoryUrl(object value)
        {
            return ResolveUrl(
                "~/Products.aspx?categoryID=" +
                Convert.ToString(value));
        }

        protected string GetProductUrl(object value)
        {
            return ResolveUrl(
                "~/Products.aspx/Details/" +
                Convert.ToString(value));
        }

        // =========================================
        // GENERAL HELPERS
        // =========================================

        private string CreateFilterKey(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "uncategorized";

            return Regex.Replace(
                name.Trim().ToLowerInvariant(),
                @"[^a-z0-9]+",
                "-").Trim('-');
        }

        private string FormatPrice(decimal price)
        {
            CultureInfo culture = new CultureInfo("en-IN");

            return "Rs. " + price.ToString("N2", culture);
        }

        // =========================================
        // VIEW MODELS
        // =========================================

        public class CategoryViewModel
        {
            public int Id { get; set; }

            public string Name { get; set; }

            public string ImagePath { get; set; }

            public string FilterKey { get; set; }
        }

        public class ProductViewModel
        {
            public int Id { get; set; }

            public string Name { get; set; }

            public string CategoryName { get; set; }

            public string CategoryFilterKey { get; set; }

            public string PriceText { get; set; }

            public string ImagePath { get; set; }
        }
    }
}
