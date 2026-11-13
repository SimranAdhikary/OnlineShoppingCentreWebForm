
using OnlineShoppingCentreWebForm.Models;
using OnlineShoppingCentreWebForm.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Data.Entity;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace OnlineShoppingCentreWebForm.Admin
{
    public partial class Products : Page
    {
        public IRepository<Product> ProductRepository { get; set; }
        public IRepository<Category> CategoryRepository { get; set; }
        public IFileRepository FileRepository { get; set; }
        public IUnitOfWork UnitOfWork { get; set; }

        protected async void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                await BindCategoriesAsync();
                await BindProductsAsync();
            }
        }

        // Load categories into the dropdown.
        private async Task BindCategoriesAsync()
        {
            var categories = await CategoryRepository.GetAll()
                .OrderBy(c => c.Name)
                .ToListAsync();

            ddlCategory.DataSource = categories;
            ddlCategory.DataTextField = "Name";
            ddlCategory.DataValueField = "Id";
            ddlCategory.DataBind();

            ddlCategory.Items.Insert(
                0, new ListItem("-- Select Category --", ""));
        }

        // Load products into the GridView.
        private async Task BindProductsAsync()
        {
            string search = txtSearch.Text.Trim();

            var query = ProductRepository.GetAll()
                .Include(p => p.Category);

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p =>
                    p.Name.Contains(search) ||
                    p.Category.Name.Contains(search));
            }

            var products = await query
                .OrderBy(p => p.Name)
                .ToListAsync();

            var productList = new List<ProductListItem>();
            foreach (var product in products)
            {
                var files = await FileRepository.GetFilesByOwnerAsync(
                   "Product", product.Id);

                var image = files.FirstOrDefault(f => IsImageFile(f.Path));

                productList.Add(new ProductListItem
                {
                    Id = product.Id,
                    Name = product.Name,
                    IsFeatured = product.IsFeatured,
                    CategoryName = product.Category != null
                        ? product.Category.Name
                        : "No category",
                    Price = product.Price,
                    Stock = product.Stock,
                    ImagePath = image != null ? image.Path : null
                });

            }

            gvProducts.DataSource = productList;
            gvProducts.DataBind();
        }

        private bool IsImageFile(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return false;

            string extension = Path.GetExtension(path).ToLowerInvariant();

            return extension == ".jpg" ||
                   extension == ".jpeg" ||
                   extension == ".png" ||
                   extension == ".gif" ||
                   extension == ".webp" ||
                   extension == ".bmp";
        }

        protected async void txtSearch_TextChanged(object sender, EventArgs e)
        {
            await BindProductsAsync();
        }

        // Open the create modal.
        protected void btnCreateProduct_Click(object sender, EventArgs e)
        {
            hfProductId.Value = string.Empty;

            txtProductName.Text = string.Empty;
            txtDescription.Text = string.Empty;
            txtPrice.Text = string.Empty;
            txtStock.Text = string.Empty;
            chkIsFeatured.Checked = false;

            ddlCategory.ClearSelection();

            ListItem firstCategory =
                ddlCategory.Items.FindByValue("");

            if (firstCategory != null)
                firstCategory.Selected = true;

            litModalTitle.Text = "Create Product";
            btnSaveProduct.Text = "Create Product";
            lblModalError.Text = string.Empty;

            ShowModal();
        }

        // Create or update a product.
        protected async void btnSaveProduct_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                ShowModal();
                return;
            }

            string name = txtProductName.Text.Trim();
            string description = txtDescription.Text.Trim();
            string categoryValue = ddlCategory.SelectedValue;
            bool isFeatured = chkIsFeatured.Checked;

            decimal price;
            int stock;

            if (!decimal.TryParse(
                txtPrice.Text,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out price) || price <= 0)
            {
                lblModalError.Text = "Please enter a valid price.";
                ShowModal();
                return;
            }

            if (!int.TryParse(txtStock.Text, out stock) || stock < 0)
            {
                lblModalError.Text = "Please enter a valid stock quantity.";
                ShowModal();
                return;
            }

            int categoryId;

            if (!int.TryParse(categoryValue, out categoryId))
            {
                lblModalError.Text = "Please select a valid category.";
                ShowModal();
                return;
            }

            var category = await CategoryRepository.GetByIdAsync(categoryId);

            if (category == null)
            {
                lblModalError.Text = "The selected category does not exist.";
                ShowModal();
                return;
            }

            if (string.IsNullOrEmpty(hfProductId.Value))
            {
                await CreateProductAsync(
                    name, description, price, stock, categoryId, isFeatured);
            }
            else
            {
                int productId;

                if (!int.TryParse(hfProductId.Value, out productId))
                {
                    lblModalError.Text = "Invalid product.";
                    ShowModal();
                    return;
                }

                await UpdateProductAsync(
                    productId, name, description, price, stock, categoryId, isFeatured);
            }
        }

        // Create a new product first, then upload its files.
        private async Task CreateProductAsync(
            string name,
            string description,
            decimal price,
            int stock,
            int categoryId,
            bool isFeatured = false)
        {
            var product = new Product
            {
                Name = name,
                Description = description,
                Price = price,
                Stock = stock,
                CategoryId = categoryId,
                IsFeatured = isFeatured
            };

            try
            {
                await ProductRepository.AddAsync(product);

                // Save first so that the product receives its database ID.
                await UnitOfWork.SaveChangesAsync();

                // Upload files using the newly generated product ID.
                if (fuProductFiles.HasFiles)
                {
                    var files = fuProductFiles.PostedFiles
                        .Cast<HttpPostedFile>();

                    await FileRepository.UploadFilesAsync(
                        files, "Product", product.Id);

                    await UnitOfWork.SaveChangesAsync();
                }

                await BindProductsAsync();
                ShowSuccessMessage("Product created successfully.");
            }
            catch (Exception)
            {
                lblModalError.Text =
                    "An error occurred while creating the product. " +
                    "Please check the product details and uploaded files.";

                ShowModal();
            }
        }

        // Update an existing product.
        private async Task UpdateProductAsync(
            int productId,
            string name,
            string description,
            decimal price,
            int stock,
            int categoryId,
            bool isFeatured)
        {
            try
            {
                var product =
                    await ProductRepository.GetByIdAsync(productId);

                if (product == null)
                {
                    lblModalError.Text = "Product not found.";
                    ShowModal();
                    return;
                }

                product.Name = name;
                product.Description = description;
                product.Price = price;
                product.Stock = stock;
                product.CategoryId = categoryId;
                product.IsFeatured = isFeatured;

                await UnitOfWork.SaveChangesAsync();

                // Add newly selected files without removing existing files.
                if (fuProductFiles.HasFiles)
                {
                    var files = fuProductFiles.PostedFiles
                        .Cast<HttpPostedFile>();

                    await FileRepository.ReplaceFilesAsync(
                        files,
                        "Product",
                        product.Id
                    );

                    await UnitOfWork.SaveChangesAsync();
                }

                await BindProductsAsync();
                ShowSuccessMessage("Product updated successfully.");
            }
            catch (Exception)
            {
                lblModalError.Text =
                    "An error occurred while updating the product.";

                ShowModal();
            }
        }

        // Handle Edit and Delete buttons.
        protected async void gvProducts_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            int productId;

            if (!int.TryParse(
                Convert.ToString(e.CommandArgument), out productId))
                return;

            if (e.CommandName == "EditProduct")
            {
                await LoadProductForEditAsync(productId);
            }
            else if (e.CommandName == "DeleteProduct")
            {
                await DeleteProductAsync(productId);
            }
        }

        // Populate the edit modal.
        private async Task LoadProductForEditAsync(int productId)
        {
            var product =
                await ProductRepository.GetByIdAsync(productId);

            if (product == null)
            {
                ShowErrorMessage("Product not found.");
                return;
            }

            hfProductId.Value = product.Id.ToString();

            txtProductName.Text = product.Name;
            txtDescription.Text = product.Description;
            txtPrice.Text = product.Price.ToString(
                CultureInfo.InvariantCulture);
            txtStock.Text = product.Stock.ToString();
            chkIsFeatured.Checked = product.IsFeatured;

            ddlCategory.ClearSelection();

            ListItem categoryItem =
                ddlCategory.Items.FindByValue(
                    product.CategoryId.ToString());

            if (categoryItem != null)
                categoryItem.Selected = true;

            litModalTitle.Text = "Edit Product";
            btnSaveProduct.Text = "Update Product";
            lblModalError.Text = string.Empty;

            ShowModal();
        }

        // Delete product files and then delete the product.
        private async Task DeleteProductAsync(int productId)
        {
            try
            {
                var product =
                    await ProductRepository.GetByIdAsync(productId);

                if (product == null)
                {
                    ShowErrorMessage("Product not found.");
                    return;
                }

                await FileRepository.DeleteFilesByOwnerAsync(
                    "Product", productId, true);

                ProductRepository.Delete(product);

                await UnitOfWork.SaveChangesAsync();

                await BindProductsAsync();

                ShowSuccessMessage("Product deleted successfully.");
            }
            catch (Exception)
            {
                ShowErrorMessage(
                    "An error occurred while deleting the product.");
            }
        }

        protected string GetImageUrl(object value)
        {
            string path = Convert.ToString(value);

            if (string.IsNullOrWhiteSpace(path))
                return string.Empty;

            // Convert Windows separators to URL separators.
            path = path.Replace('\\', '/').Trim();

            // Remove leading slash.
            path = path.TrimStart('/');

            // Handle paths stored as /Content/uploads/...
            if (path.StartsWith("Content/", StringComparison.OrdinalIgnoreCase))
            {
                return ResolveUrl("~/" + path);
            }

            // Handle older paths stored as /uploads/...
            if (path.StartsWith("uploads/", StringComparison.OrdinalIgnoreCase))
            {
                return ResolveUrl("~/Content/" + path);
            }

            return ResolveUrl("~/" + path);
        }

        private void ShowModal()
        {
            ClientScript.RegisterStartupScript(
                GetType(),
                "ShowProductModal",
                "showProductModal();",
                true);
        }

        private void ShowSuccessMessage(string message)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = "alert alert-success d-block mb-3";
        }

        private void ShowErrorMessage(string message)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = "alert alert-danger d-block mb-3";
        }

        public class ProductListItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public bool IsFeatured { get; set; }
            public string CategoryName { get; set; }
            public decimal Price { get; set; }
            public int Stock { get; set; }
            public string ImagePath { get; set; }
        }
    }
}
