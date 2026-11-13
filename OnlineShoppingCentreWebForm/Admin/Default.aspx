
<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Admin/Admin.Master"
    AutoEventWireup="true" Async="true"
    CodeBehind="Default.aspx.cs"
    Inherits="OnlineShoppingCentreWebForm.Admin.Default" %>

<asp:Content ID="DashboardContent"
    ContentPlaceHolderID="AdminContent"
    runat="server">

    <div class="dashboard-heading">
        <h1>Dashboard</h1>
        <p>Here's what's happening with your store today.</p>
    </div>

    <!-- Summary cards -->
    <div class="row g-3 mb-4">

        <div class="col-12 col-md-6">
            <div class="dashboard-stat-card">
                <div class="stat-card-top">
                    <span class="stat-card-label">Total Sales</span>
                    <span class="stat-card-icon stat-icon-blue">
                        <i class="bi bi-currency-rupee"></i>
                    </span>
                </div>

                <div class="stat-card-value">
                    <asp:Label ID="lblTotalSales" runat="server" Text="Rs. 0.00" />
                </div>

                <div class="stat-card-description">
                    Revenue from delivered orders
                </div>
            </div>
        </div>

        <div class="col-12 col-md-6">
            <div class="dashboard-stat-card">
                <div class="stat-card-top">
                    <span class="stat-card-label">Total Orders</span>
                    <span class="stat-card-icon stat-icon-green">
                        <i class="bi bi-bag-check"></i>
                    </span>
                </div>

                <div class="stat-card-value">
                    <asp:Label ID="lblOrderCount" runat="server" Text="0" />
                </div>

                <div class="stat-card-description">
                    All orders placed
                </div>
            </div>
        </div>

    </div>

    <!-- Order status summary -->
    <div class="dashboard-panel mb-4">
        <div class="d-flex justify-content-between align-items-center mb-3">
            <h5 class="dashboard-panel-title">Orders Overview</h5>
            <span class="text-muted small">Orders by status</span>
        </div>

        <div class="row g-3">
            <asp:Repeater ID="rptOrderStatuses" runat="server">
                <ItemTemplate>
                    <div class="col-6 col-md-4 col-xl">
                        <div class="order-status-summary">
                            <div class="order-status-summary-icon <%# Eval("CssClass") %>">
                                <i class="bi <%# Eval("Icon") %>"></i>
                            </div>
                            <div class="order-status-summary-count">
                                <%# Eval("Count") %>
                            </div>
                            <div class="order-status-summary-label">
                                <%# Eval("Status") %>
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>

    <!-- Sales chart -->
    <div class="row g-3 mb-4">
        <div class="col-12">
            <div class="dashboard-panel">

                <div class="d-flex justify-content-between align-items-center flex-wrap gap-2">
                    <div>
                        <h5 class="dashboard-panel-title">Sales Overview</h5>
                        <small class="text-muted">Revenue from delivered orders</small>
                    </div>

                    <div class="btn-group btn-group-sm" role="group"
                         aria-label="Sales chart period">
                        <button type="button"
                                class="btn btn-outline-secondary active"
                                data-sales-period="week">
                            Week
                        </button>
                        <button type="button"
                                class="btn btn-outline-secondary"
                                data-sales-period="month">
                            Month
                        </button>
                        <button type="button"
                                class="btn btn-outline-secondary"
                                data-sales-period="year">
                            Year
                        </button>
                    </div>
                </div>

                <div class="sales-chart-container">
                    <canvas id="salesChart"></canvas>
                </div>

                <asp:HiddenField ID="hfWeekSales" runat="server" />
                <asp:HiddenField ID="hfMonthSales" runat="server" />
                <asp:HiddenField ID="hfYearSales" runat="server" />

            </div>
        </div>
    </div>

    <!-- Top products -->
    <div class="row">
        <div class="col-12">
            <div class="dashboard-panel">

                <div class="d-flex justify-content-between align-items-center">
                    <h5 class="dashboard-panel-title">Top Products</h5>
                    <span class="text-muted small">Top 5 by units sold</span>
                </div>

                <div class="table-responsive">
                    <table class="table top-products-table align-middle mb-0">
                        <thead>
                            <tr>
                                <th>Product Name</th>
                                <th>Category</th>
                                <th class="text-end">Current Price</th>
                                <th class="text-end">Units Sold</th>
                                <th class="text-end">Sales Revenue</th>
                            </tr>
                        </thead>

                        <tbody>
                            <asp:Repeater ID="rptTopProducts" runat="server">
                                <ItemTemplate>
                                    <tr>
                                        <td class="fw-semibold">
                                            <%#: Eval("ProductName") %>
                                        </td>
                                        <td>
                                            <%#: Eval("CategoryName") %>
                                        </td>
                                        <td class="text-end">
                                            <%#: Eval("PriceText") %>
                                        </td>
                                        <td class="text-end fw-semibold">
                                            <%#: Eval("UnitsSold") %>
                                        </td>
                                        <td class="text-end">
                                            <%#: Eval("RevenueText") %>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                </div>

                <asp:Panel ID="pnlNoTopProducts" runat="server"
                    CssClass="dashboard-empty-state" Visible="false">
                    No product sales data is available yet.
                </asp:Panel>

            </div>
        </div>
    </div>

    <!-- Chart.js -->
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>

    <script>
        (function () {
            var chartInstance = null;

            function getSalesData(fieldId) {
                var field = document.getElementById(fieldId);

                if (!field || !field.value) {
                    return { labels: [], values: [] };
                }

                try {
                    return JSON.parse(field.value);
                } catch (error) {
                    console.error("Unable to read sales chart data.", error);
                    return { labels: [], values: [] };
                }
            }

            function formatCurrency(value) {
                return "Rs. " + Number(value).toLocaleString("en-IN", {
                    minimumFractionDigits: 2,
                    maximumFractionDigits: 2
                });
            }

            function renderSalesChart(period) {
                var data;

                if (period === "month") {
                    data = getSalesData("<%= hfMonthSales.ClientID %>");
                } else if (period === "year") {
                    data = getSalesData("<%= hfYearSales.ClientID %>");
                } else {
            data = getSalesData("<%= hfWeekSales.ClientID %>");
        }

        var canvas = document.getElementById("salesChart");

        if (!canvas || typeof Chart === "undefined") {
            return;
        }

        if (chartInstance) {
            chartInstance.destroy();
        }

        chartInstance = new Chart(canvas, {
            type: "line",
            data: {
                labels: data.labels,
                datasets: [{
                    label: "Sales",
                    data: data.values,
                    borderColor: "#3265df",
                    backgroundColor: "rgba(50, 101, 223, 0.10)",
                    borderWidth: 2,
                    fill: true,
                    tension: 0.35,
                    pointRadius: 3,
                    pointHoverRadius: 5
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                interaction: {
                    intersect: false,
                    mode: "index"
                },
                plugins: {
                    legend: { display: false },
                    tooltip: {
                        callbacks: {
                            label: function (context) {
                                return formatCurrency(context.parsed.y);
                            }
                        }
                    }
                },
                scales: {
                    y: {
                        beginAtZero: true,
                        ticks: {
                            callback: function (value) {
                                return "Rs. " + Number(value).toLocaleString("en-IN");
                            }
                        },
                        grid: { color: "#f0f1f3" }
                    },
                    x: {
                        grid: { display: false }
                    }
                }
            }
        });
    }

    document.addEventListener("DOMContentLoaded", function () {
        var buttons = document.querySelectorAll("[data-sales-period]");

        buttons.forEach(function (button) {
            button.addEventListener("click", function () {
                buttons.forEach(function (item) {
                    item.classList.remove("active");
                });

                button.classList.add("active");
                renderSalesChart(button.getAttribute("data-sales-period"));
            });
        });

        renderSalesChart("week");
    });
})();
</script>

</asp:Content>
