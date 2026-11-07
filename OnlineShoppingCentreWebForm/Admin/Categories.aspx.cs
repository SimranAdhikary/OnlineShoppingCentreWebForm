
using OnlineShoppingCentreWebForm.Models;
using OnlineShoppingCentreWebForm.Repositories.Interfaces;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace OnlineShoppingCentreWebForm.Admin
{
    public partial class Categories : Page
    {
        public IRepository<Category> CategoryRepository { get; set; }

        public IUnitOfWork UnitOfWork { get; set; }

        protected async void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                await BindCategoriesAsync();
            }
        }

        // Fetch and display categories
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

            gvCategories.DataSource = categories;
            gvCategories.DataBind();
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

            lblModalError.Text = string.Empty;
            litModalTitle.Text = "Create Category";
            btnSaveCategory.Text = "Create Category";

            ShowModal();
        }

        // Save new category or update existing category
        protected async void btnSaveCategory_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                ShowModal();
                return;
            }

            var categoryName = txtCategoryName.Text.Trim();

            if (string.IsNullOrWhiteSpace(categoryName))
            {
                lblModalError.Text = "Please enter a category name.";
                ShowModal();
                return;
            }

            // Check whether the category already exists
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
                // Create new category
                var category = new Category
                {
                    Name = categoryName
                };

                await CategoryRepository.AddAsync(category);

                await UnitOfWork.SaveChangesAsync();

                lblMessage.Text = "Category created successfully.";
                lblMessage.CssClass = "text-success d-block mb-3";
            }
            else
            {
                // Update existing category
                int categoryId = Convert.ToInt32(hfCategoryId.Value);

                var category = await CategoryRepository.GetByIdAsync(categoryId);

                if (category == null)
                {
                    lblModalError.Text = "Category not found.";
                    ShowModal();
                    return;
                }

                category.Name = categoryName;

                // The entity is already tracked by EF6.
                await UnitOfWork.SaveChangesAsync();

                lblMessage.Text = "Category updated successfully.";
                lblMessage.CssClass = "text-success d-block mb-3";
            }

            hfCategoryId.Value = string.Empty;

            await BindCategoriesAsync();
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
    }
}
