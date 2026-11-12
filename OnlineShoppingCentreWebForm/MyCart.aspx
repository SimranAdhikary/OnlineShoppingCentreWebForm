
<%@ Page Title="Shopping Cart"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    Async="true"
    CodeBehind="MyCart.aspx.cs"
    Inherits="OnlineShoppingCentreWebForm.MyCart" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="cart-page">

        <%-- Page heading --%>
        <div class="cart-page-header">
            <div>
                <h2>Shopping Cart</h2>
                <p>Review your selected products before proceeding to checkout.</p>
            </div>
        </div>

        <%-- Feedback message --%>
        <asp:Panel ID="pnlCartMessage"
            runat="server"
            Visible="false"
            CssClass="cart-message">
            <asp:Label ID="lblCartMessage" runat="server" />
        </asp:Panel>

        <%-- Empty cart --%>
        <asp:Panel ID="phEmptyCart"
            runat="server"
            Visible="false"
            CssClass="cart-empty-state">

            <div class="cart-empty-icon">
                <svg xmlns="http://www.w3.org/2000/svg"
                     width="48"
                     height="48"
                     viewBox="0 0 24 24"
                     fill="none"
                     stroke="currentColor"
                     stroke-width="1.5"
                     stroke-linecap="round"
                     stroke-linejoin="round">
                    <circle cx="9" cy="21" r="1"></circle>
                    <circle cx="20" cy="21" r="1"></circle>
                    <path d="M1 1h4l2.68 13.39a2 2 0 0 0 2 1.61h9.72a2 2 0 0 0 2-1.61L23 6H6"></path>
                </svg>
            </div>

            <h3>Your cart is empty</h3>
            <p>You haven't added any products to your cart yet.</p>

            <asp:HyperLink ID="lnkEmptyContinueShopping"
                runat="server"
                NavigateUrl="~/Products.aspx"
                CssClass="cart-primary-button">
                Continue Shopping
            </asp:HyperLink>

        </asp:Panel>

        <%-- Cart content --%>
        <asp:Panel ID="phCartContent"
            runat="server"
            Visible="false">

            <div class="row g-4">

                <%-- Cart items --%>
                <div class="col-lg-8">

                    <div class="cart-items-card">

                        <div class="cart-items-header">
                            <h4>Your Items</h4>

                            <asp:Label ID="lblCartItemCount"
                                runat="server"
                                CssClass="cart-items-count" />
                        </div>

                        <asp:Repeater ID="rptCartItems"
                            runat="server"
                            OnItemCommand="rptCartItems_ItemCommand">

                            <ItemTemplate>

                                <div class="cart-item">

                                    <%-- Product image --%>
                                    <div class="cart-item-image-wrapper">

                                        <asp:Image ID="imgCartProduct"
                                            runat="server"
                                            ImageUrl='<%# Eval("ImagePath") %>'
                                            AlternateText='<%# Eval("ProductName") %>'
                                            CssClass="cart-product-image"
                                            Visible='<%# !String.IsNullOrWhiteSpace(Eval("ImagePath") as string) %>' />

                                        <asp:PlaceHolder ID="phCartImagePlaceholder"
                                            runat="server"
                                            Visible='<%# String.IsNullOrWhiteSpace(Eval("ImagePath") as string) %>'>

                                            <div class="cart-product-placeholder">
                                                <span>No Image</span>
                                            </div>

                                        </asp:PlaceHolder>

                                    </div>

                                    <%-- Product details --%>
                                    <div class="cart-item-details">

                                        <div class="cart-item-info">

                                            <h5 class="cart-product-name">
                                                <%#: Eval("ProductName") %>
                                            </h5>

                                            <div class="cart-unit-price">
                                                <%#: Eval("UnitPriceText") %>
                                                <span> / unit</span>
                                            </div>

                                            <asp:PlaceHolder ID="phCartOutOfStock"
                                                runat="server"
                                                Visible='<%# Convert.ToInt32(Eval("Stock")) <= 0 %>'>
                                                <span class="cart-out-of-stock">
                                                    Out of stock
                                                </span>
                                            </asp:PlaceHolder>

                                        </div>

                                        <div class="cart-item-bottom">

                                            <%-- Quantity controls --%>
                                            <div class="cart-quantity-control">

                                                <asp:LinkButton ID="btnDecreaseQuantity"
                                                    runat="server"
                                                    CssClass="cart-qty-button"
                                                    CommandName="Decrease"
                                                    CommandArgument='<%# Eval("ProductId") %>'
                                                    CausesValidation="false"
                                                    ToolTip="Decrease quantity">
                                                    −
                                                </asp:LinkButton>

                                                <span class="cart-quantity-value">
                                                    <%#: Eval("Quantity") %>
                                                </span>

                                                <asp:LinkButton ID="btnIncreaseQuantity"
                                                    runat="server"
                                                    CssClass="cart-qty-button"
                                                    CommandName="Increase"
                                                    CommandArgument='<%# Eval("ProductId") %>'
                                                    CausesValidation="false"
                                                    Enabled='<%# Convert.ToInt32(Eval("Stock")) > Convert.ToInt32(Eval("Quantity")) %>'
                                                    ToolTip='<%# Convert.ToInt32(Eval("Stock")) <= Convert.ToInt32(Eval("Quantity")) ? "Out of stock" : "Increase quantity" %>'>
                                                    +
                                                </asp:LinkButton>

                                            </div>

                                            <%-- Remove item --%>
                                            <asp:LinkButton ID="btnRemoveItem"
                                                runat="server"
                                                CssClass="cart-remove-button"
                                                CommandName="Remove"
                                                CommandArgument='<%# Eval("ProductId") %>'
                                                CausesValidation="false"
                                                OnClientClick="return confirm('Are you sure you want to remove this item from your cart?');">
                                                Remove
                                            </asp:LinkButton>

                                        </div>

                                    </div>

                                    <%-- Product subtotal --%>
                                    <div class="cart-item-subtotal">
                                        <span class="cart-subtotal-label">Subtotal</span>
                                        <strong>
                                            <%#: Eval("SubtotalText") %>
                                        </strong>
                                    </div>

                                </div>

                            </ItemTemplate>

                        </asp:Repeater>

                    </div>

                    <%-- Continue shopping --%>
                    <div class="cart-continue-wrapper">

                        <asp:HyperLink ID="lnkContinueShopping"
                            runat="server"
                            NavigateUrl="~/Products.aspx"
                            CssClass="cart-continue-button">
                            <span aria-hidden="true">←</span>
                            Continue Shopping
                        </asp:HyperLink>

                    </div>

                </div>

                <%-- Order summary --%>
                <div class="col-lg-4">

                    <div class="cart-summary-card">

                        <h4>Order Summary</h4>

                        <div class="cart-summary-row">
                            <span>Total Items</span>
                            <strong>
                                <asp:Label ID="lblSummaryItemCount" runat="server" />
                            </strong>
                        </div>

                        <div class="cart-summary-divider"></div>

                        <div class="cart-grand-total">
                            <span>Grand Total</span>
                            <strong>
                                <asp:Label ID="lblGrandTotal" runat="server" />
                            </strong>
                        </div>

                        <asp:HyperLink ID="lnkCheckout"
                            runat="server"
                            NavigateUrl="~/Checkout.aspx"
                            CssClass="cart-checkout-button">
                            Proceed to Checkout
                            <span aria-hidden="true">→</span>
                        </asp:HyperLink>

                        <div class="cart-summary-note">
                            <span aria-hidden="true">🔒</span>
                            Your cart is saved securely to your account.
                        </div>

                    </div>

                </div>

            </div>

        </asp:Panel>

    </div>

</asp:Content>
