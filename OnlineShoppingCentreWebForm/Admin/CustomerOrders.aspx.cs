
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using Microsoft.AspNet.Identity.Owin;

using OnlineShoppingCentreWebForm.Helpers;
using OnlineShoppingCentreWebForm.Models;
using OnlineShoppingCentreWebForm.Repositories.Interfaces;

namespace OnlineShoppingCentreWebForm.Admin
{
    public partial class CustomerOrders : Page
    {
        private const int PageSize = 10;

        public IOrderRepository OrderRepository { get; set; }

        private int CurrentPage
        {
            get
            {
                int page;

                if (!int.TryParse(Request.QueryString["page"], out page))
                    return 1;

                return Math.Max(1, page);
            }
        }

        private string SelectedCustomerId
        {
            get { return Request.QueryString["customerId"] ?? ""; }
        }

        private string SelectedStatus
        {
            get { return Request.QueryString["status"] ?? ""; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                RegisterAsyncTask(new PageAsyncTask(LoadPageAsync));
            }
        }

        private async System.Threading.Tasks.Task LoadPageAsync()
        {
            await BindCustomersAsync();

            SelectFilterValues();

            await BindOrdersAsync();
        }

        private async System.Threading.Tasks.Task BindCustomersAsync()
        {
            var userManager =
                Context.GetOwinContext()
                    .GetUserManager<ApplicationUserManager>();

            var customers = await userManager.Users
                .Where(u => u.Orders.Any())
                .OrderBy(u => u.FirstName)
                .ThenBy(u => u.LastName)
                .Select(u => new
                {
                    u.Id,
                    u.FirstName,
                    u.LastName,
                    u.Email
                })
                .ToListAsync();

            ddlCustomer.Items.Clear();

            ddlCustomer.Items.Add(
                new ListItem("All Customers", "")
            );

            foreach (var customer in customers)
            {
                string fullName =
                    ((customer.FirstName ?? "") + " " +
                     (customer.LastName ?? "")).Trim();

                if (string.IsNullOrWhiteSpace(fullName))
                    fullName = customer.Email;

                string displayName = fullName + " (" +
                                     customer.Email + ")";

                ddlCustomer.Items.Add(
                    new ListItem(displayName, customer.Id)
                );
            }
        }

        private void SelectFilterValues()
        {
            if (ddlCustomer.Items.FindByValue(SelectedCustomerId) != null)
            {
                ddlCustomer.SelectedValue = SelectedCustomerId;
            }

            if (ddlStatus.Items.FindByValue(SelectedStatus) != null)
            {
                ddlStatus.SelectedValue = SelectedStatus;
            }
        }

        private async System.Threading.Tasks.Task BindOrdersAsync()
        {
            string customerId = ddlCustomer.SelectedValue;
            string status = ddlStatus.SelectedValue;

            var orders = await OrderRepository.GetAllOrdersAsync(
                status,
                customerId,
                CurrentPage,
                PageSize
            );

            var rows = orders.Select(order =>
            {
                string customerName =
                    ((order.User.FirstName ?? "") + " " +
                     (order.User.LastName ?? "")).Trim();

                if (string.IsNullOrWhiteSpace(customerName))
                    customerName = order.User.Email;

                return new CustomerOrderRow
                {
                    OrderId = order.Id,

                    OrderReference =
                        "ORD-" + order.Id.ToString("D6"),

                    CustomerName = customerName,

                    CustomerEmail = order.User.Email,

                    CustomerInitial =
                        !string.IsNullOrWhiteSpace(customerName)
                            ? customerName.Substring(0, 1).ToUpper()
                            : "U",

                    ItemsCount = order.Items == null
                        ? 0
                        : order.Items.Sum(item => item.Quantity),

                    TotalAmount = order.TotalAmount,

                    FormattedTotal =
                        "Rs. " + order.TotalAmount.ToString("N2"),

                    Status = order.Status
                };
            }).ToList();

            rptOrders.DataSource = rows;
            rptOrders.DataBind();

            pnlEmptyOrders.Visible = rows.Count == 0;

            lblOrderCount.Text =
                orders.TotalCount + " orders found";

            pnlPagination.Visible = orders.TotalPages > 1;

            lblPaginationInfo.Text =
                "Page " + orders.PageIndex +
                " of " + orders.TotalPages;

            btnPrevious.Enabled = orders.PageIndex > 1;

            btnNext.Enabled =
                orders.PageIndex < orders.TotalPages;
        }

        protected void btnApplyFilters_Click(
            object sender,
            EventArgs e)
        {
            RedirectToPage(1);
        }

        protected void btnPrevious_Click(object sender, EventArgs e)
        {
            RedirectToPage(CurrentPage - 1);
        }

        protected void btnNext_Click(object sender, EventArgs e)
        {
            RedirectToPage(CurrentPage + 1);
        }

        private void RedirectToPage(int page)
        {
            string url = "CustomerOrders.aspx?page=" + page;

            if (!string.IsNullOrWhiteSpace(ddlCustomer.SelectedValue))
            {
                url += "&customerId=" +
                    HttpUtility.UrlEncode(ddlCustomer.SelectedValue);
            }

            if (!string.IsNullOrWhiteSpace(ddlStatus.SelectedValue))
            {
                url += "&status=" +
                    HttpUtility.UrlEncode(ddlStatus.SelectedValue);
            }

            Response.Redirect(url, false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected string GetStatusCssClass(object statusValue)
        {
            string status = Convert.ToString(statusValue);

            switch (status)
            {
                case "Pending":
                    return "customer-order-status status-pending";

                case "Processing":
                    return "customer-order-status status-processing";

                case "Shipped":
                    return "customer-order-status status-shipped";

                case "Delivered":
                    return "customer-order-status status-delivered";

                case "Cancelled":
                    return "customer-order-status status-cancelled";

                default:
                    return "customer-order-status";
            }
        }

        public class CustomerOrderRow
        {
            public int OrderId { get; set; }

            public string OrderReference { get; set; }

            public string CustomerName { get; set; }

            public string CustomerEmail { get; set; }

            public string CustomerInitial { get; set; }

            public int ItemsCount { get; set; }

            public decimal TotalAmount { get; set; }

            public string FormattedTotal { get; set; }

            public string Status { get; set; }
        }
    }
}
