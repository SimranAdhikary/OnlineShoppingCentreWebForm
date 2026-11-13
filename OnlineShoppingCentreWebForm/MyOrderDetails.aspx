<%@ Page Title="Order Details"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="MyOrderDetails.aspx.cs"
    Inherits="OnlineShoppingCentreWebForm.MyOrderDetails"
    Async="true" %>


<asp:Content ID="OrderDetailsContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="my-orders-page order-details-page">

        <a href="<%= ResolveUrl("~/MyOrders.aspx") %>" class="orders-back-link">
            <i class="bi bi-arrow-left"></i> Back to My Orders
        </a>

        <asp:Panel ID="pnlNotFound" runat="server"
            CssClass="orders-empty" Visible="false">
            <div class="orders-empty-icon">
                <i class="bi bi-exclamation-circle"></i>
            </div>
            <h3>Order not found</h3>
            <p>This order may not exist or may not be available in your account.</p>
            <a href="<%= ResolveUrl("~/MyOrders.aspx") %>" class="orders-primary-button">
                Return to My Orders
            </a>
        </asp:Panel>

        <asp:Panel ID="pnlDetails" runat="server" Visible="false">

            <div class="details-heading">
                <div>
                    <h1>Order Details</h1>
                    <p>Order reference: <strong>#<asp:Literal ID="litOrderId" runat="server" /></strong></p>
                </div>
                <asp:Label ID="lblOrderStatus" runat="server" />
            </div>

            <div class="details-meta-card">
                <div>
                    <span>Order Date</span>
                    <strong><asp:Literal ID="litOrderDate" runat="server" /></strong>
                </div>
                <div>
                    <span>Payment Method</span>
                    <strong><asp:Literal ID="litPaymentMethod" runat="server" /></strong>
                </div>
                <div>
                    <span>Total Items</span>
                    <strong><asp:Literal ID="litTotalItems" runat="server" /></strong>
                </div>
            </div>

            <div class="details-layout">

                <div class="details-main-column">

                    <section class="details-card">
                        <div class="details-card-heading">
                            <i class="bi bi-bag-check"></i>
                            <h2>Order Summary</h2>
                        </div>

                        <div class="order-items-table-wrapper">
                            <table class="order-items-table">
                                <thead>
                                    <tr>
                                        <th>Product</th>
                                        <th>Unit Price</th>
                                        <th>Quantity</th>
                                        <th class="text-end">Total</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:Repeater ID="rptOrderItems" runat="server">
                                        <ItemTemplate>
                                            <tr>
                                                <td class="detail-product-name">
                                                    <%#: Eval("Product.Name") %>
                                                </td>
                                                <td>
                                                    <%# FormatPrice(Convert.ToDecimal(Eval("UnitPrice"))) %>
                                                </td>
                                                <td>
                                                    <%# Eval("Quantity") %>
                                                </td>
                                                <td class="text-end detail-line-total">
                                                    <%# FormatPrice(
                                                        Convert.ToDecimal(Eval("UnitPrice")) *
                                                        Convert.ToInt32(Eval("Quantity"))) %>
                                                </td>
                                            </tr>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </tbody>
                            </table>
                        </div>

                        <div class="details-total-row">
                            <span>Grand Total</span>
                            <strong><asp:Literal ID="litGrandTotal" runat="server" /></strong>
                        </div>
                    </section>

                </div>

                <div class="details-side-column">

                    <section class="details-card">
                        <div class="details-card-heading">
                            <i class="bi bi-geo-alt"></i>
                            <h2>Shipping Address</h2>
                        </div>

                        <div class="shipping-address-details">
                            <p><asp:Literal ID="litStreet" runat="server" /></p>
                            <p><asp:Literal ID="litCity" runat="server" /></p>
                            <p><asp:Literal ID="litState" runat="server" /></p>
                            <p><asp:Literal ID="litZipCode" runat="server" /></p>
                            <p><asp:Literal ID="litCountry" runat="server" /></p>
                        </div>
                    </section>

                    <section class="details-card payment-details-card">
                        <div class="details-card-heading">
                            <i class="bi bi-credit-card"></i>
                            <h2>Payment Information</h2>
                        </div>

                        <div class="payment-detail-row">
                            <span>Payment Method</span>
                            <strong><asp:Literal ID="litPaymentMethodSummary" runat="server" /></strong>
                        </div>

                        <div class="payment-detail-row">
                            <span>Order Status</span>
                            <strong><asp:Literal ID="litStatusSummary" runat="server" /></strong>
                        </div>

                        <div class="payment-detail-row payment-total-row">
                            <span>Total Paid / Due</span>
                            <strong><asp:Literal ID="litPaymentTotal" runat="server" /></strong>
                        </div>
                    </section>

                </div>
            </div>

        </asp:Panel>
    </div>

</asp:Content>

