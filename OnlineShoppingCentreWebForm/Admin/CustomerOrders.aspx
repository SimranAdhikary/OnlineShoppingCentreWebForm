
<%@ Page Title="Customer Orders"
    Language="C#"
    MasterPageFile="~/Admin/Admin.Master"
    AutoEventWireup="true"
    Async="true"
    CodeBehind="CustomerOrders.aspx.cs"
    Inherits="OnlineShoppingCentreWebForm.Admin.CustomerOrders" %>

<asp:Content ID="HeadContent"
    ContentPlaceHolderID="AdminHead"
    runat="server">

    <link rel="stylesheet"
          href="https://cdn.jsdelivr.net/npm/choices.js/public/assets/styles/choices.min.css" />

</asp:Content>

<asp:Content ID="MainContent"
    ContentPlaceHolderID="AdminContent"
    runat="server">

    <div class="customer-orders-page">

        <!-- Page heading -->
        <div class="customer-orders-heading">
            <div>
                <h1>Sales &amp; Orders</h1>
                <p>View and manage customer orders placed in your store.</p>
            </div>
        </div>

        <!-- Filters -->
        <div class="customer-orders-filter-panel">

            <div class="customer-orders-filter-heading">
                <div>
                    <i class="bi bi-funnel"></i>
                    <strong>Filter Orders</strong>
                </div>
            </div>

            <div class="customer-orders-filters">

                <div class="customer-orders-filter-group customer-filter">
                    <label for="<%= ddlCustomer.ClientID %>">
                        Customer
                    </label>

                    <asp:DropDownList ID="ddlCustomer"
                        runat="server"
                        CssClass="form-select customer-search-dropdown">
                    </asp:DropDownList>
                </div>

                <div class="customer-orders-filter-group status-filter">
                    <label for="<%= ddlStatus.ClientID %>">
                        Order Status
                    </label>

                    <asp:DropDownList ID="ddlStatus"
                        runat="server"
                        CssClass="form-select">
                        <asp:ListItem Text="All Statuses" Value="" />
                        <asp:ListItem Text="Pending" Value="Pending" />
                        <asp:ListItem Text="Processing" Value="Processing" />
                        <asp:ListItem Text="Shipped" Value="Shipped" />
                        <asp:ListItem Text="Delivered" Value="Delivered" />
                        <asp:ListItem Text="Cancelled" Value="Cancelled" />
                    </asp:DropDownList>
                </div>

                <div class="customer-orders-filter-actions">

                    <asp:Button ID="btnApplyFilters"
                        runat="server"
                        Text="Apply Filters"
                        CssClass="customer-orders-apply-button"
                        OnClick="btnApplyFilters_Click" />

                    <asp:HyperLink ID="hlClearFilters"
                        runat="server"
                        NavigateUrl="~/Admin/CustomerOrders.aspx"
                        CssClass="customer-orders-clear-button">
                        <i class="bi bi-arrow-counterclockwise"></i>
                        Reset
                    </asp:HyperLink>

                </div>

            </div>
        </div>

        <!-- Orders table -->
        <div class="customer-orders-table-panel">

            <div class="customer-orders-table-header">
                <div>
                    <h2>All Orders</h2>

                    <asp:Label ID="lblOrderCount"
                        runat="server"
                        CssClass="customer-orders-count" />
                </div>
            </div>

            <div class="table-responsive">

                <table class="table customer-orders-table">

                    <thead>
                        <tr>
                            <th>Order Reference</th>
                            <th>Customer</th>
                            <th>Items</th>
                            <th>Total Amount</th>
                            <th>Order Status</th>
                            <th class="text-end">Action</th>
                        </tr>
                    </thead>

                    <tbody>

                        <asp:Repeater ID="rptOrders"
                            runat="server">

                            <ItemTemplate>

                                <tr>

                                    <!-- Order reference -->
                                    <td>
                                        <span class="customer-order-reference">
                                            <%#: Eval("OrderReference") %>
                                        </span>
                                    </td>

                                    <!-- Customer -->
                                    <td>
                                        <div class="customer-order-customer">
                                            <div class="customer-order-avatar">
                                                <%#: Eval("CustomerInitial") %>
                                            </div>

                                            <div class="customer-order-customer-info">
                                                <strong>
                                                    <%#: Eval("CustomerName") %>
                                                </strong>

                                                <small>
                                                    <%#: Eval("CustomerEmail") %>
                                                </small>
                                            </div>
                                        </div>
                                    </td>

                                    <!-- Items -->
                                    <td>
                                        <span class="customer-order-items">
                                            <%#: Eval("ItemsCount") %>
                                            items
                                        </span>
                                    </td>

                                    <!-- Amount -->
                                    <td>
                                        <strong class="customer-order-amount">
                                            <%#: Eval("FormattedTotal") %>
                                        </strong>
                                    </td>

                                    <!-- Status -->
                                    <td>
                                        <span class='<%# GetStatusCssClass(Eval("Status")) %>'>
                                            <%#: Eval("Status") %>
                                        </span>
                                    </td>

                                    <!-- Action -->
                                    <td class="text-end">
                                        <a class="customer-order-view-button"
                                           href='<%# ResolveUrl("~/Admin/OrderDetails.aspx?orderId=" + Eval("OrderId")) %>'>
                                            View Details
                                            <i class="bi bi-arrow-right"></i>
                                        </a>
                                    </td>

                                </tr>

                            </ItemTemplate>

                        </asp:Repeater>

                    </tbody>

                </table>

            </div>

            <!-- Empty state -->
            <asp:Panel ID="pnlEmptyOrders"
                runat="server"
                Visible="false"
                CssClass="customer-orders-empty">

                <i class="bi bi-receipt"></i>

                <h3>No orders found</h3>

                <p>
                    No orders match the selected customer and status filters.
                </p>

            </asp:Panel>

            <!-- Pagination -->
            <asp:Panel ID="pnlPagination"
                runat="server"
                CssClass="customer-orders-pagination">

                <asp:Label ID="lblPaginationInfo"
                    runat="server"
                    CssClass="customer-orders-pagination-info" />

                <div class="customer-orders-pagination-buttons">

                    <asp:LinkButton ID="btnPrevious"
                        runat="server"
                        CssClass="customer-orders-page-button"
                        OnClick="btnPrevious_Click"
                        CausesValidation="false">
                        <i class="bi bi-chevron-left"></i>
                        Previous
                    </asp:LinkButton>

                    <asp:LinkButton ID="btnNext"
                        runat="server"
                        CssClass="customer-orders-page-button"
                        OnClick="btnNext_Click"
                        CausesValidation="false">
                        Next
                        <i class="bi bi-chevron-right"></i>
                    </asp:LinkButton>

                </div>

            </asp:Panel>

        </div>

    </div>

    <script src="https://cdn.jsdelivr.net/npm/choices.js/public/assets/scripts/choices.min.js"></script>

    <script>
        document.addEventListener("DOMContentLoaded", function () {

            var customerDropdown =
                document.getElementById("<%= ddlCustomer.ClientID %>");

            if (customerDropdown && !customerDropdown.classList.contains("choices-initialized")) {

                new Choices(customerDropdown, {
                    searchEnabled: true,
                    searchPlaceholderValue: "Search customer...",
                    itemSelectText: "",
                    shouldSort: false,
                    allowHTML: false,
                    searchResultLimit: 20
                });

                customerDropdown.classList.add("choices-initialized");
            }

        });
    </script>

</asp:Content>
