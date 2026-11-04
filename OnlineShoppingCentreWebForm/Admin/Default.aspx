
<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Admin/Admin.Master"
    AutoEventWireup="true" CodeBehind="Default.aspx.cs"
    Inherits="OnlineShoppingCentreWebForm.Admin.Default" %>

<asp:Content ID="DashboardContent"
    ContentPlaceHolderID="AdminContent"
    runat="server">

    <!-- Dashboard heading -->
    <div class="dashboard-heading">
        <h1>Dashboard</h1>
        <p>Here's what's happening with your store today.</p>
    </div>

    <!-- Summary cards -->
    <div class="row g-3 mb-4">

        <div class="col-12 col-sm-6">
            <div class="dashboard-stat-card">
                <div class="stat-card-top">
                    <span class="stat-card-label">Total Sales</span>
                    <span class="stat-card-icon stat-icon-blue">$</span>
                </div>

                <div class="stat-card-value">
                    <asp:Label ID="lblTotalSales" runat="server" Text="—" />
                </div>

                <div class="stat-card-description">
                    Revenue from completed orders
                </div>
            </div>
        </div>

        <div class="col-12 col-sm-6">
            <div class="dashboard-stat-card">
                <div class="stat-card-top">
                    <span class="stat-card-label">Orders</span>
                    <span class="stat-card-icon stat-icon-green">▣</span>
                </div>

                <div class="stat-card-value">
                    <asp:Label ID="lblOrderCount" runat="server" Text="0" />
                </div>

                <div class="stat-card-description">
                    Total orders placed
                </div>
            </div>
        </div>

    </div>

    <!-- Daily sales -->
    <div class="row g-3 mb-4">

        <div class="col-12">
            <div class="dashboard-panel">

                <div class="d-flex justify-content-between align-items-center flex-wrap gap-2">
                    <h5 class="dashboard-panel-title">Daily Sales</h5>

                    <div class="btn-group btn-group-sm" role="group"
                         aria-label="Sales chart period">
                        <button type="button" class="btn btn-outline-secondary"
                                disabled>Week</button>
                        <button type="button" class="btn btn-outline-secondary active"
                                disabled>Month</button>
                        <button type="button" class="btn btn-outline-secondary"
                                disabled>Year</button>
                    </div>
                </div>

                <div class="sales-chart-placeholder">
                    Daily sales chart will appear here once we connect
                    it to your order data.
                </div>

            </div>
        </div>

    </div>

    <!-- Top products -->
    <div class="row">
        <div class="col-12">

            <div class="dashboard-panel">

                <h5 class="dashboard-panel-title">Top Products</h5>

                <div class="table-responsive">
                    <table class="table top-products-table align-middle mb-0">

                        <thead>
                            <tr>
                                <th>Product Name</th>
                                <th>Category</th>
                                <th class="text-end">Price</th>
                                <th class="text-end">Units Sold</th>
                                <th class="text-end">Revenue</th>
                            </tr>
                        </thead>

                        <tbody>
                            <tr>
                                <td colspan="5">
                                    <div class="dashboard-empty-state">
                                        Top-selling product information will appear here
                                        once we connect the order items.
                                    </div>
                                </td>
                            </tr>
                        </tbody>

                    </table>
                </div>

            </div>

        </div>
    </div>

</asp:Content>
