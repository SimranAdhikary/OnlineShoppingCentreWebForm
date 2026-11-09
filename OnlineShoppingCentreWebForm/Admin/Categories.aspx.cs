
using OnlineShoppingCentreWebForm.Models;
using OnlineShoppingCentreWebForm.Repositories.Interfaces;
using System;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace OnlineShoppingCentreWebForm.Admin
{
    public partial class Categories : Page
    {
        public IRepository<Category> CategoryRepository { get; set; }

        public IFileRepository FileRepository { get; set; }

        public IUnitOfWork UnitOfWork { get; set; }

        protected async void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                await BindCategoriesAsync();
            }
        }

        // Display categories and their images
        private async Task BindCategoriesAsync()
        {
            var search = txtSearch.Text.Trim();

            var query = CategoryRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c => c.Name.Contains(search));
            }

            var categories = await query
                .OrderBy(c => c.Name)
                .ToListAsync();

            var categoryItems = new System.Collections.Generic.List<CategoryListItem>();

            foreach (var category in categories)
            {
                var files = await FileRepository.GetFilesByOwnerAsync(
                    "Category", category.Id);

                var imageFile = files.FirstOrDefault(f =>
                    IsImageFile(f.OriginalName));

                categoryItems.Add(new CategoryListItem
                {
                    Id = category.Id,
                    Name = category.Name,
                    IsFeatured = category.IsFeatured,
                    ImagePath = imageFile != null ? imageFile.Path : null
                });
            }

            gvCategories.DataSource = categoryItems;
            gvCategories.DataBind();
        }

        // Check whether an uploaded file is an image
        private bool IsImageFile(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return false;

            string extension = Path.GetExtension(fileName).ToLowerInvariant();

            return extension == ".jpg"
                || extension == ".jpeg"
                || extension == ".png"
                || extension == ".gif"
                || extension == ".webp"
                || extension == ".bmp";
        }

        // Convert stored file path into a browser URL
        protected string GetImageUrl(object imagePath)
        {
            string path = Convert.ToString(imagePath);

            if (string.IsNullOrWhiteSpace(path))
                return string.Empty;

            path = path.Replace("\\", "/");

            if (path.StartsWith("~/"))
                return ResolveUrl(path);

            if (!path.StartsWith("/"))
                path = "/" + path;

            return ResolveUrl("~" + path);
        }

        // Search categories
        protected async void txtSearch_TextChanged(object sender, EventArgs e)
        {
            await BindCategoriesAsync();
        }

        // Open Create Category modal
        protected void btnCreateCategory_Click(object sender, EventArgs e)
        {
            hfCategoryId.Value = string.Empty;

            txtCategoryName.Text = string.Empty;
            txtDescription.Text = string.Empty;
            chkIsFeatured.Checked = false;

            lblModalError.Text = string.Empty;

            litModalTitle.Text = "Create Category";
            btnSaveCategory.Text = "Create Category";

            ShowModal();
        }

        // Create or update category
        protected async void btnSaveCategory_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                ShowModal();
                return;
            }

            string categoryName = txtCategoryName.Text.Trim();
            string description = txtDescription.Text.Trim();
            bool isFeatured = chkIsFeatured.Checked;

            if (string.IsNullOrWhiteSpace(categoryName))
            {
                lblModalError.Text = "Please enter a category name.";
                ShowModal();
                return;
            }

            // Check for duplicate category names
            var existingCategory = await CategoryRepository.GetAll()
                .FirstOrDefaultAsync(c =>
                    c.Name.ToLower() == categoryName.ToLower());

            if (existingCategory != null &&
                existingCategory.Id.ToString() != hfCategoryId.Value)
            {
                lblModalError.Text = "This category already exists.";
                ShowModal();
                return;
            }

            if (string.IsNullOrEmpty(hfCategoryId.Value))
            {
                await CreateCategoryAsync(
                    categoryName,
                    description,
                    isFeatured);
            }
            else
            {
                int categoryId = Convert.ToInt32(hfCategoryId.Value);

                await UpdateCategoryAsync(
                    categoryId,
                    categoryName,
                    description,
                    isFeatured);
            }

            hfCategoryId.Value = string.Empty;

            await BindCategoriesAsync();
        }

        // Create a new category
        private async Task CreateCategoryAsync(
            string name,
            string description,
            bool isFeatured)
        {
            var category = new Category
            {
                Name = name,
                Description = description,
                IsFeatured = isFeatured
            };

            await CategoryRepository.AddAsync(category);

            // Save first so the category gets its database ID
            await UnitOfWork.SaveChangesAsync();

            // Upload files after the category has been created
            if (fuCategoryFiles.HasFiles)
            {
                await FileRepository.UploadFilesAsync(
                    fuCategoryFiles.PostedFiles,
                    "Category",
                    category.Id);

                await UnitOfWork.SaveChangesAsync();
            }

            lblMessage.Text = "Category created successfully.";
            lblMessage.CssClass = "text-success d-block mb-3";
        }

        // Update an existing category
        private async Task UpdateCategoryAsync(
            int categoryId,
            string name,
            string description,
            bool isFeatured)
        {
            var category = await CategoryRepository.GetByIdAsync(categoryId);

            if (category == null)
            {
                lblModalError.Text = "Category not found.";
                ShowModal();
                return;
            }

            category.Name = name;
            category.Description = description;
            category.IsFeatured = isFeatured;

            // Save the category changes
            await UnitOfWork.SaveChangesAsync();

            // Replace existing files only when new files are selected
            if (fuCategoryFiles.HasFiles)
            {
                await FileRepository.ReplaceFilesAsync(
                    fuCategoryFiles.PostedFiles,
                    "Category",
                    category.Id);

                await UnitOfWork.SaveChangesAsync();
            }

            lblMessage.Text = "Category updated successfully.";
            lblMessage.CssClass = "text-success d-block mb-3";
        }

        // Handle Edit and Delete actions
        protected async void gvCategories_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditCategory")
            {
                int categoryId = Convert.ToInt32(e.CommandArgument);

                var category = await CategoryRepository.GetByIdAsync(categoryId);

                if (category == null)
                {
                    lblMessage.Text = "Category not found.";
                    lblMessage.CssClass = "text-danger d-block mb-3";
                    return;
                }

                hfCategoryId.Value = category.Id.ToString();

                txtCategoryName.Text = category.Name;
                txtDescription.Text = category.Description;
                chkIsFeatured.Checked = category.IsFeatured;

                lblModalError.Text = string.Empty;

                litModalTitle.Text = "Edit Category";
                btnSaveCategory.Text = "Update Category";

                ShowModal();
            }
            else if (e.CommandName == "DeleteCategory")
            {
                int categoryId = Convert.ToInt32(e.CommandArgument);

                var category = await CategoryRepository.GetByIdAsync(categoryId);

                if (category == null)
                {
                    lblMessage.Text = "Category not found.";
                    lblMessage.CssClass = "text-danger d-block mb-3";
                    return;
                }

                var hasProducts = await CategoryRepository.GetAll()
                    .Where(c => c.Id == categoryId)
                    .Select(c => c.Products.Any())
                    .FirstOrDefaultAsync();

                if (hasProducts)
                {
                    lblMessage.Text =
                        "This category cannot be deleted because it contains products.";

                    lblMessage.CssClass = "text-danger d-block mb-3";
                    return;
                }

                // Delete uploaded files and the category's upload folder
                await FileRepository.DeleteFilesByOwnerAsync(
                    "Category",
                    categoryId,
                    true);

                CategoryRepository.Delete(category);

                await UnitOfWork.SaveChangesAsync();

                lblMessage.Text = "Category deleted successfully.";
                lblMessage.CssClass = "text-success d-block mb-3";

                await BindCategoriesAsync();
            }
        }

        // Reopen modal after a server-side operation
        private void ShowModal()
        {
            ClientScript.RegisterStartupScript(
                GetType(),
                "ShowCategoryModal",
                "showCategoryModal();",
                true);
        }

        // Data displayed in the GridView
        public class CategoryListItem
        {
            public int Id { get; set; }

            public string Name { get; set; }

            public bool IsFeatured { get; set; }

            public string ImagePath { get; set; }
        }
    }
}
