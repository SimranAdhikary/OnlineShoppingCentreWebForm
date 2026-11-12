
<%@ Page Title="Checkout"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    Async="true"
    CodeBehind="Checkout.aspx.cs"
    Inherits="OnlineShoppingCentreWebForm.Checkout" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="checkout-page">

        <!-- Page Header -->
        <div class="checkout-page-header">
            <div>
                <h1>Checkout</h1>
                <p>Complete your shipping details and review your order.</p>
            </div>
        </div>

        <!-- Feedback Message -->
        <asp:Panel ID="pnlCheckoutMessage" runat="server"
            CssClass="checkout-message checkout-message-error"
            Visible="false">
            <asp:Label ID="lblCheckoutMessage" runat="server" />
        </asp:Panel>

        <!-- Empty Cart -->
        <asp:PlaceHolder ID="phEmptyCart" runat="server" Visible="false">
            <div class="checkout-empty-state">
                <div class="checkout-empty-icon">
                    <i class="bi bi-cart3"></i>
                </div>

                <h3>Your cart is empty</h3>
                <p>Add some products to your cart before proceeding to checkout.</p>

                <a href="<%= ResolveUrl("~/Products.aspx") %>"
                   class="checkout-primary-button">
                    Continue Shopping
                </a>
            </div>
        </asp:PlaceHolder>

        <!-- Checkout Form -->
        <asp:PlaceHolder ID="phCheckoutForm" runat="server" Visible="false">

            <asp:ValidationSummary ID="vsCheckout" runat="server"
                ValidationGroup="Checkout"
                CssClass="checkout-validation-summary"
                HeaderText="Please correct the following errors:" />

            <div class="row g-4">

                <!-- Left Column -->
                <div class="col-lg-7">

                    <!-- Shipping Address -->
                    <div class="checkout-section-card">

                        <div class="checkout-section-heading">
                            <div class="checkout-section-icon">
                                <i class="bi bi-geo-alt"></i>
                            </div>

                            <div>
                                <h3>Shipping Address</h3>
                                <p>Where should we deliver your order?</p>
                            </div>
                        </div>

                        <div class="checkout-form-grid">

                            <div class="checkout-form-group checkout-full-width">
                                <label for="<%= txtStreet.ClientID %>">Street Address</label>

                                <asp:TextBox ID="txtStreet" runat="server"
                                    CssClass="form-control"
                                    MaxLength="200"
                                    placeholder="Enter your street address" />

                                <asp:RequiredFieldValidator ID="rfvStreet" runat="server"
                                    ControlToValidate="txtStreet"
                                    ErrorMessage="Street address is required."
                                    ValidationGroup="Checkout"
                                    CssClass="checkout-field-error"
                                    Display="Dynamic" />
                            </div>

                            <div class="checkout-form-group">
                                <label for="<%= txtCity.ClientID %>">City</label>

                                <asp:TextBox ID="txtCity" runat="server"
                                    CssClass="form-control"
                                    MaxLength="100"
                                    placeholder="Enter city" />

                                <asp:RequiredFieldValidator ID="rfvCity" runat="server"
                                    ControlToValidate="txtCity"
                                    ErrorMessage="City is required."
                                    ValidationGroup="Checkout"
                                    CssClass="checkout-field-error"
                                    Display="Dynamic" />
                            </div>

                            <div class="checkout-form-group">
                                <label for="<%= txtState.ClientID %>">State / Province</label>

                                <asp:TextBox ID="txtState" runat="server"
                                    CssClass="form-control"
                                    MaxLength="100"
                                    placeholder="Enter state or province" />

                                <asp:RequiredFieldValidator ID="rfvState" runat="server"
                                    ControlToValidate="txtState"
                                    ErrorMessage="State or province is required."
                                    ValidationGroup="Checkout"
                                    CssClass="checkout-field-error"
                                    Display="Dynamic" />
                            </div>

                            <div class="checkout-form-group">
                                <label for="<%= txtZipCode.ClientID %>">ZIP / Postal Code</label>

                                <asp:TextBox ID="txtZipCode" runat="server"
                                    CssClass="form-control"
                                    MaxLength="20"
                                    placeholder="Enter postal code" />

                                <asp:RequiredFieldValidator ID="rfvZipCode" runat="server"
                                    ControlToValidate="txtZipCode"
                                    ErrorMessage="ZIP / postal code is required."
                                    ValidationGroup="Checkout"
                                    CssClass="checkout-field-error"
                                    Display="Dynamic" />
                            </div>

                            <div class="checkout-form-group">
                                <label for="<%= txtCountry.ClientID %>">Country</label>

                                <asp:TextBox ID="txtCountry" runat="server"
                                    CssClass="form-control"
                                    MaxLength="100"
                                    placeholder="Enter country" />

                                <asp:RequiredFieldValidator ID="rfvCountry" runat="server"
                                    ControlToValidate="txtCountry"
                                    ErrorMessage="Country is required."
                                    ValidationGroup="Checkout"
                                    CssClass="checkout-field-error"
                                    Display="Dynamic" />
                            </div>

                        </div>
                    </div>

                    <!-- Payment Method -->
                    <div class="checkout-section-card">

                        <div class="checkout-section-heading">
                            <div class="checkout-section-icon">
                                <i class="bi bi-wallet2"></i>
                            </div>

                            <div>
                                <h3>Payment Method</h3>
                                <p>Select how you would like to pay.</p>
                            </div>
                        </div>

                        <div class="checkout-payment-option">

                            <asp:RadioButtonList ID="rblPaymentMethod" runat="server"
                                CssClass="checkout-payment-list"
                                RepeatLayout="Flow"
                                RepeatDirection="Vertical">

                                <asp:ListItem
                                    Text="Cash on Delivery"
                                    Value="Cash on Delivery"
                                    Selected="True" />

                            </asp:RadioButtonList>

                            <p class="checkout-payment-description">
                                <i class="bi bi-info-circle"></i>
                                Pay for your order when it is delivered to your address.
                            </p>

                        </div>
                    </div>

                </div>

                <!-- Right Column: Order Summary -->
                <div class="col-lg-5">

                    <div class="checkout-summary-card">

                        <div class="checkout-summary-heading">
                            <h3>Order Summary</h3>
                            <span>
                                <asp:Label ID="lblSummaryItemCount" runat="server" />
                                items
                            </span>
                        </div>

                        <div class="checkout-summary-items">

                            <asp:Repeater ID="rptCheckoutItems" runat="server">
                                <ItemTemplate>

                                    <div class="checkout-summary-item">

                                        <div class="checkout-summary-product-image">

                                            <asp:PlaceHolder ID="phProductImage"
                                                runat="server"
                                                Visible='<%# !String.IsNullOrWhiteSpace(Convert.ToString(Eval("ImagePath"))) %>'>

                                                <asp:Image ID="imgProduct" runat="server"
                                                    ImageUrl='<%# Eval("ImagePath") %>'
                                                    AlternateText='<%# Eval("ProductName") %>' />

                                            </asp:PlaceHolder>

                                            <asp:PlaceHolder ID="phNoProductImage"
                                                runat="server"
                                                Visible='<%# String.IsNullOrWhiteSpace(Convert.ToString(Eval("ImagePath"))) %>'>

                                                <div class="checkout-no-image">
                                                    <i class="bi bi-image"></i>
                                                </div>

                                            </asp:PlaceHolder>

                                        </div>

                                        <div class="checkout-summary-product-info">
                                            <h4><%#: Eval("ProductName") %></h4>

                                            <p>
                                                <%#: Eval("Quantity") %> ×
                                                <%#: Eval("UnitPriceText") %>
                                            </p>
                                        </div>

                                        <div class="checkout-summary-product-total">
                                            <%#: Eval("SubtotalText") %>
                                        </div>

                                    </div>

                                </ItemTemplate>
                            </asp:Repeater>

                        </div>

                        <div class="checkout-summary-total">

                            <div class="checkout-total-row">
                                <span>Total Quantity</span>
                                <strong>
                                    <asp:Label ID="lblTotalQuantity" runat="server" />
                                </strong>
                            </div>

                            <div class="checkout-grand-total">
                                <span>Grand Total</span>
                                <asp:Label ID="lblGrandTotal" runat="server" />
                            </div>

                            <p class="checkout-total-note">
                                Payment will be collected upon delivery.
                            </p>

                        </div>

                        <asp:Button ID="btnPlaceOrder" runat="server"
                            Text="Place Order"
                            CssClass="checkout-place-order-button"
                            ValidationGroup="Checkout"
                            OnClick="btnPlaceOrder_Click" />

                        <a href="<%= ResolveUrl("~/MyCart.aspx") %>"
                           class="checkout-back-cart-link">
                            <i class="bi bi-arrow-left"></i>
                            Return to Cart
                        </a>

                    </div>

                </div>

            </div>

        </asp:PlaceHolder>

        <!-- Order Confirmation -->
        <asp:PlaceHolder ID="phOrderConfirmation" runat="server" Visible="false">

            <div class="checkout-confirmation-card">

                <div class="checkout-confirmation-icon">
                    <i class="bi bi-check-lg"></i>
                </div>

                <h2>Your order has been placed!</h2>

                <p class="checkout-confirmation-description">
                    Thank you for shopping with Online Shopping Centre.
                    Your order has been successfully submitted.
                </p>

                <div class="checkout-confirmation-details">

                    <div>
                        <span>Order Number</span>
                        <strong>
                            #<asp:Label ID="lblConfirmationOrderId" runat="server" />
                        </strong>
                    </div>

                    <div>
                        <span>Order Status</span>
                        <strong>
                            <asp:Label ID="lblConfirmationStatus" runat="server" />
                        </strong>
                    </div>

                    <div>
                        <span>Payment Method</span>
                        <strong>
                            <asp:Label ID="lblConfirmationPayment" runat="server" />
                        </strong>
                    </div>

                    <div>
                        <span>Shipping Address</span>
                        <strong>
                            <asp:Label ID="lblConfirmationAddress" runat="server" />
                        </strong>
                    </div>

                    <div class="checkout-confirmation-total">
                        <span>Order Total</span>
                        <strong>
                            <asp:Label ID="lblConfirmationTotal" runat="server" />
                        </strong>
                    </div>

                </div>

                <a href="<%= ResolveUrl("~/Products.aspx") %>"
                   class="checkout-primary-button">
                    Continue Shopping
                </a>

            </div>

        </asp:PlaceHolder>

    </div>

</asp:Content>
