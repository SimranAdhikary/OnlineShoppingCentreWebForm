using OnlineShoppingCentreWebForm.Data;
using OnlineShoppingCentreWebForm.Models;
using System;
using System.Data.Entity;
using System.Linq;

namespace OnlineShoppingCentreWebForm
{
    public partial class Products : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindCategories();
                BindProducts();
            }
        }

        private void BindCategories()
        {
            using (var db = new ApplicationDbContext())
            {
                ddlCategory.DataSource = db.Categories.ToList();
                ddlCategory.DataTextField = "Name";
                ddlCategory.DataValueField = "Id";
                ddlCategory.DataBind();
            }
        }

        private void BindProducts()
        {
            using (var db = new ApplicationDbContext())
            {
                var query = db.Products
                    .Include(p => p.Category)
                    .Include(p => p.Files)
                    .AsQueryable();

                // Search
                if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    string search = txtSearch.Text.Trim();

                    query = query.Where(p => p.Name.Contains(search));
                }

                // Category filter
                if (!string.IsNullOrEmpty(ddlCategory.SelectedValue))
                {
                    int categoryId = Convert.ToInt32(ddlCategory.SelectedValue);

                    query = query.Where(p => p.CategoryId == categoryId);
                }

                // Sorting
                switch (ddlSort.SelectedValue)
                {
                    case "price_asc":
                        query = query.OrderBy(p => p.Price);
                        break;

                    case "price_desc":
                        query = query.OrderByDescending(p => p.Price);
                        break;

                    case "name":
                        query = query.OrderBy(p => p.Name);
                        break;

                    default:
                        query = query.OrderByDescending(p => p.Id);
                        break;
                }

                // Load products and prepare display data
                var products = query.ToList()
                    .Select(p => new
                    {
                        p.Id,
                        p.Name,
                        p.Price,
                        p.Stock,

                        CategoryName = p.Category != null
                            ? p.Category.Name
                            : "Uncategorised",

                        ImagePath = p.Files
                            .FirstOrDefault(f => f.Type == "image")?.Path
                    })
                    .ToList();

                rptProducts.DataSource = products;
                rptProducts.DataBind();

                lblProductCount.Text = products.Count + " products found";

                lblNoProducts.Visible = products.Count == 0;
            }
        }

        protected void btnApplyFilters_Click(object sender, EventArgs e)
        {
            BindProducts();
        }
    }
}