
<%@ Page Title="Order Details" Language="C#"
    MasterPageFile="~/Admin/Admin.Master"
    AutoEventWireup="true"
    Async="true"
    CodeBehind="CustomerOrderDetails.aspx.cs"
    Inherits="OnlineShoppingCentreWebForm.Admin.CustomerOrderDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">

    <div class="customer-order-details-page">

        <!-- Back navigation -->
        <div class="order-details-breadcrumb">
            <a href="<%= ResolveUrl("~/Admin/CustomerOrders.aspx") %>">
                <i class="bi bi-arrow-left"></i>
                Back to Customer Orders
            </a>
        </div>

        <!-- Not found -->
        <asp:Panel ID="pnlNotFound" runat="server" Visible="false">
            <div class="order-details-empty">
                <i class="bi bi-receipt"></i>
                <h3>Order Not Found</h3>
                <p>The requested order could not be found.</p>

                <a href="<%= ResolveUrl("~/Admin/CustomerOrders.aspx") %>"
                   class="btn btn-primary">
                    Back to Orders
                </a>
            </div>
        </asp:Panel>

        <!-- Order details -->
        <asp:Panel ID="pnlDetails" runat="server" Visible="false">

            <!-- Page heading -->
            <div class="order-details-header">

                <div class="order-details-heading">
                    <span class="order-details-eyebrow">ORDER DETAILS</span>

                    <h1>
                        Order <span>#<asp:Literal ID="litOrderId"
                            runat="server" /></span>
                    </h1>

                    <p>
                        Placed on
                        <asp:Literal ID="litOrderDate" runat="server" />
                    </p>
                </div>

                <div class="order-status-update">

                    <label for="<%= ddlOrderStatus.ClientID %>">
                        Update Order Status
                    </label>

                    <div class="order-status-update-controls">

                        <asp:DropDownList
                            ID="ddlOrderStatus"
                            runat="server"
                            CssClass="form-select">

                            <asp:ListItem Text="Pending" Value="Pending" />
                            <asp:ListItem Text="Processing" Value="Processing" />
                            <asp:ListItem Text="Shipped" Value="Shipped" />
                            <asp:ListItem Text="Delivered" Value="Delivered" />
                            <asp:ListItem Text="Cancelled" Value="Cancelled" />

                        </asp:DropDownList>

                        <asp:Button
                            ID="btnUpdateStatus"
                            runat="server"
                            Text="Update"
                            CssClass="btn btn-primary order-update-button"
                            OnClick="btnUpdateStatus_Click" />

                    </div>

                    <asp:Label
                        ID="lblUpdateMessage"
                        runat="server"
                        CssClass="order-update-message"
                        EnableViewState="false" />

                </div>

            </div>

            <!-- Current status -->
            <div class="order-current-status">
                <span class="order-current-status-label">Current Status</span>

                <asp:Label
                    ID="lblOrderStatus"
                    runat="server"
                    CssClass="order-status" />
            </div>

            <!-- Main layout -->
            <div class="order-details-layout">

                <!-- Left: Order items -->
                <div class="order-details-main">

                    <section class="admin-order-card">

                        <div class="admin-order-card-header">
                            <div>
                                <h2>Order Summary</h2>
                                <p>
                                    <asp:Literal ID="litTotalItems"
                                        runat="server" />
                                    item(s) in this order
                                </p>
                            </div>

                            <i class="bi bi-bag-check"></i>
                        </div>

                        <div class="admin-order-items-wrapper">

                            <asp:Repeater
                                ID="rptOrderItems"
                                runat="server">

                                <ItemTemplate>

                                    <div class="admin-order-item">

                                        <div class="admin-order-item-info">

                                            <div class="admin-order-item-icon">
                                                <i class="bi bi-box-seam"></i>
                                            </div>

                                            <div>
                                                <h3>
                                                    <%#: Eval("ProductName") %>
                                                </h3>

                                                <span>
                                                    Qty: <%#: Eval("Quantity") %>
                                                </span>
                                            </div>

                                        </div>

                                        <div class="admin-order-item-price">
                                            <span>
                                                <%#: Eval("UnitPriceText") %>
                                                each
                                            </span>

                                            <strong>
                                                <%#: Eval("LineTotalText") %>
                                            </strong>
                                        </div>

                                    </div>

                                </ItemTemplate>

                            </asp:Repeater>

                        </div>

                        <div class="admin-order-total">
                            <span>Grand Total</span>

                            <strong>
                                <asp:Literal ID="litGrandTotal"
                                    runat="server" />
                            </strong>
                        </div>

                    </section>

                    <!-- Shipping address -->
                    <section class="admin-order-card">

                        <div class="admin-order-card-header">
                            <div>
                                <h2>Shipping Address</h2>
                                <p>Delivery destination for this order</p>
                            </div>

                            <i class="bi bi-geo-alt"></i>
                        </div>

                        <div class="admin-shipping-address">

                            <div class="admin-address-icon">
                                <i class="bi bi-house-door"></i>
                            </div>

                            <div class="admin-address-content">

                                <strong>
                                    <asp:Literal ID="litStreet"
                                        runat="server" />
                                </strong>

                                <span>
                                    <asp:Literal ID="litCity"
                                        runat="server" />
                                </span>

                                <span>
                                    <asp:Literal ID="litState"
                                        runat="server" />
                                    <asp:Literal ID="litZipCode"
                                        runat="server" />
                                </span>

                                <span>
                                    <asp:Literal ID="litCountry"
                                        runat="server" />
                                </span>

                            </div>

                        </div>

                    </section>

                </div>

                <!-- Right: Payment and customer information -->
                <div class="order-details-sidebar">

                    <!-- Payment details -->
                    <section class="admin-order-card">

                        <div class="admin-order-card-header">
                            <div>
                                <h2>Payment Details</h2>
                                <p>Payment information</p>
                            </div>

                            <i class="bi bi-credit-card"></i>
                        </div>

                        <div class="admin-payment-details">

                            <div class="admin-payment-method">
                                <div class="admin-payment-icon">
                                    <i class="bi bi-cash-stack"></i>
                                </div>

                                <div>
                                    <span>Payment Method</span>

                                    <strong>
                                        <asp:Literal
                                            ID="litPaymentMethod"
                                            runat="server" />
                                    </strong>
                                </div>
                            </div>

                            <div class="admin-payment-row">
                                <span>Order Status</span>

                                <strong>
                                    <asp:Literal
                                        ID="litStatusSummary"
                                        runat="server" />
                                </strong>
                            </div>

                            <div class="admin-payment-row">
                                <span>Payment Method</span>

                                <strong>
                                    <asp:Literal
                                        ID="litPaymentMethodSummary"
                                        runat="server" />
                                </strong>
                            </div>

                            <div class="admin-payment-total">
                                <span>Order Total</span>

                                <strong>
                                    <asp:Literal
                                        ID="litPaymentTotal"
                                        runat="server" />
                                </strong>
                            </div>

                        </div>

                    </section>

                    <!-- Customer information -->
                    <section class="admin-order-card">

                        <div class="admin-order-card-header">
                            <div>
                                <h2>Customer Information</h2>
                                <p>Order placed by</p>
                            </div>

                            <i class="bi bi-person"></i>
                        </div>

                        <div class="admin-customer-information">

                            <div class="admin-customer-avatar">
                                <i class="bi bi-person-fill"></i>
                            </div>

                            <div>
                                <strong>
                                    <asp:Literal
                                        ID="litCustomerName"
                                        runat="server" />
                                </strong>

                                <span>
                                    <asp:Literal
                                        ID="litCustomerEmail"
                                        runat="server" />
                                </span>
                            </div>

                        </div>

                    </section>

                </div>

            </div>

        </asp:Panel>

    </div>

</asp:Content>
