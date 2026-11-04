
using System;
using System.Linq;
using OnlineShoppingCentreWebForm.Data;

namespace OnlineShoppingCentreWebForm.Admin
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDashboardStatistics();
            }
        }

        private void LoadDashboardStatistics()
        {
            using (var context = new ApplicationDbContext())
            {
                lblOrderCount.Text = context.Orders.Count().ToString("N0");
            }
        }
    }
}
