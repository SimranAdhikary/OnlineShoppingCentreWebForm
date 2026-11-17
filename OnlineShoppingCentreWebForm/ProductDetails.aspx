<%@ Page Title="Product Details"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    Async="true"
    CodeBehind="ProductDetails.aspx.cs"
    Inherits="OnlineShoppingCentreWebForm.ProductDetails" %>


<asp:Content ID="ProductDetailsContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="product-details-page">

        <asp:Panel ID="pnlNotFound" runat="server"
            CssClass="product-details-not-found" Visible="false">
            product-details-title
            <div class="product-details-empty-icon">
                <i class="bi bi-box-seam"></i>
            </div>

            <h2>Product not found</h2>
            <p>This product may have been removed or is no longer available.</p>

            <a href="<%= ResolveUrl("~/Products.aspx") %>"
               class="product-details-back-button">
                Browse Products
            </a>
        </asp:Panel>

        <asp:Panel ID="pnlProductDetails" runat="server" Visible="false">

            <div class="product-details-breadcrumb">
                <a href="<%= ResolveUrl("~/Products.aspx") %>">
                    Products
                </a>

                <i class="bi bi-chevron-right"></i>

                <asp:HyperLink ID="hlCategory" runat="server" />

                <i class="bi bi-chevron-right"></i>

                <span>
                    <asp:Literal ID="litBreadcrumbProductName"
                        runat="server" />
                </span>
            </div>

            <div class="product-details-layout">

                <!-- =====================================
                     LEFT: PRODUCT IMAGES
                ====================================== -->

                <div class="product-details-gallery">

                    <!-- Multiple images -->
                    <asp:Panel ID="pnlImageCarousel"
                        runat="server"
                        CssClass="product-details-image-container"
                        Visible="false">

                        <div id="productImageCarousel"
                            class="carousel slide product-image-carousel"
                            data-bs-ride="false">

                            <div class="carousel-inner">

                                <asp:Repeater ID="rptProductImages"
                                    runat="server">

                                    <ItemTemplate>
                                        <div class='carousel-item <%# Convert.ToBoolean(Eval("IsActive")) ? "active" : "" %>'>

                                            <img src='<%#: Eval("ImageUrl") %>'
                                                 class="product-details-image"
                                                 alt='<%#: Eval("ProductName") %>'
                                                 onerror="this.style.display='none';" />

                                        </div>
                                    </ItemTemplate>

                                </asp:Repeater>

                            </div>

                            <button class="carousel-control-prev"
                                type="button"
                                data-bs-target="#productImageCarousel"
                                data-bs-slide="prev"
                                aria-label="Previous image">

                                <span class="carousel-control-prev-icon"
                                    aria-hidden="true"></span>
                            </button>

                            <button class="carousel-control-next"
                                type="button"
                                data-bs-target="#productImageCarousel"
                                data-bs-slide="next"
                                aria-label="Next image">

                                <span class="carousel-control-next-icon"
                                    aria-hidden="true"></span>
                            </button>

                        </div>
                    </asp:Panel>

                    <!-- Single image -->
                    <asp:Panel ID="pnlSingleImage"
                        runat="server"
                        CssClass="product-details-image-container"
                        Visible="false">

                        <asp:Image ID="imgProduct"
                            runat="server"
                            CssClass="product-details-image"
                            AlternateText="Product image" />

                    </asp:Panel>

                    <!-- No image -->
                    <asp:Panel ID="pnlNoProductImage"
                        runat="server"
                        CssClass="product-details-image-container product-details-image-placeholder"
                        Visible="false">

                        <div>
                            <i class="bi bi-image"></i>
                            <span>No image available</span>
                        </div>

                    </asp:Panel>

                </div>

                <!-- =====================================
                     RIGHT: PRODUCT INFORMATION
                ====================================== -->

                <div class="product-details-information">

                    <div class="product-details-category">
                        <asp:Literal ID="litCategoryName" runat="server" />
                    </div>

                    <h1 class="product-details-title">
                        <asp:Literal ID="litProductName" runat="server" />
                    </h1>
                    <!-- Overall product rating -->
                    <div class="product-overall-rating">
                        <asp:Literal ID="litOverallRating"
                            runat="server" />
                    </div>

                    <div class="product-details-price">
                        <asp:Literal ID="litProductPrice" runat="server" />
                    </div>

                    <div class="product-details-divider"></div>

                    <div class="product-details-description">
                        <h3>Description</h3>

                        <p>
                            <asp:Literal ID="litProductDescription"
                                runat="server"
                                Mode="Encode" />
                        </p>
                    </div>

                    <div class="product-details-stock">
                        <asp:Label ID="lblStockStatus" runat="server" />
                    </div>

                    <asp:Label ID="lblCartFeedback"
                        runat="server"
                        Visible="false"
                        CssClass="product-details-feedback" />

                    <!-- Add to cart -->
                    <asp:Panel ID="pnlAddToCart"
                        runat="server"
                        CssClass="product-details-cart-actions"
                        Visible="false">

                        <asp:LinkButton ID="btnAddToCart"
                            runat="server"
                            CssClass="product-details-add-button"
                            OnClick="btnAddToCart_Click"
                            CausesValidation="false">

                            <i class="bi bi-cart-plus"></i>
                            Add to Cart

                        </asp:LinkButton>

                    </asp:Panel>

                    <!-- Quantity controls -->
                    <asp:Panel ID="pnlQuantityControls"
                        runat="server"
                        CssClass="product-details-cart-actions"
                        Visible="false">

                        <div class="product-details-quantity-control">

                            <asp:LinkButton ID="btnDecreaseQuantity"
                                runat="server"
                                CssClass="product-details-quantity-button"
                                OnClick="btnDecreaseQuantity_Click"
                                CausesValidation="false"
                                ToolTip="Decrease quantity">

                                <i class="bi bi-dash"></i>

                            </asp:LinkButton>

                            <asp:Label ID="lblCartQuantity"
                                runat="server"
                                CssClass="product-details-quantity-value" />

                            <asp:LinkButton ID="btnIncreaseQuantity"
                                runat="server"
                                CssClass="product-details-quantity-button"
                                OnClick="btnIncreaseQuantity_Click"
                                CausesValidation="false"
                                ToolTip="Increase quantity">

                                <i class="bi bi-plus"></i>

                            </asp:LinkButton>

                        </div>

                        <small class="product-details-cart-note">
                            This product is in your cart.
                        </small>

                    </asp:Panel>

                    <!-- Out of stock -->
                    <asp:Panel ID="pnlOutOfStock"
                        runat="server"
                        Visible="false">

                        <button type="button"
                            class="product-details-add-button disabled"
                            disabled="disabled">

                            <i class="bi bi-x-circle"></i>
                            Out of Stock

                        </button>

                    </asp:Panel>

                    <div class="product-details-extra">
                        <div>
                            <i class="bi bi-shield-check"></i>
                            <span>Quality products</span>
                        </div>

                        <div>
                            <i class="bi bi-truck"></i>
                            <span>Reliable shopping experience</span>
                        </div>
                    </div>

                </div>

            </div>

            <!-- =====================================
                 PRODUCT RATING SECTION
            ====================================== -->
            
            <asp:Panel ID="pnlProductRating"
                runat="server"
                CssClass="product-rating-section"
                Visible="false">
            
                <div class="product-rating-divider"></div>
            
                <div class="product-rating-content">
            
                    <h3 class="product-rating-title">
                        Add your rating for the product
                    </h3>
            
                    <p class="product-rating-description">
                        How would you rate this product?
                    </p>
            
                    <div class="product-rating-stars">
                        <asp:LinkButton ID="btnRating1"
                            runat="server"
                            CommandArgument="1"
                            CssClass="product-rating-star"
                            OnClick="btnRateProduct_Click"
                            CausesValidation="false"
                            ToolTip="1 Star">
                            <asp:Literal ID="litRatingStar1" runat="server" />
                        </asp:LinkButton>
            
                        <asp:LinkButton ID="btnRating2"
                            runat="server"
                            CommandArgument="2"
                            CssClass="product-rating-star"
                            OnClick="btnRateProduct_Click"
                            CausesValidation="false"
                            ToolTip="2 Stars">
                            <asp:Literal ID="litRatingStar2" runat="server" />
                        </asp:LinkButton>
            
                        <asp:LinkButton ID="btnRating3"
                            runat="server"
                            CommandArgument="3"
                            CssClass="product-rating-star"
                            OnClick="btnRateProduct_Click"
                            CausesValidation="false"
                            ToolTip="3 Stars">
                            <asp:Literal ID="litRatingStar3" runat="server" />
                        </asp:LinkButton>
            
                        <asp:LinkButton ID="btnRating4"
                            runat="server"
                            CommandArgument="4"
                            CssClass="product-rating-star"
                            OnClick="btnRateProduct_Click"
                            CausesValidation="false"
                            ToolTip="4 Stars">
                            <asp:Literal ID="litRatingStar4" runat="server" />
                        </asp:LinkButton>
            
                        <asp:LinkButton ID="btnRating5"
                            runat="server"
                            CommandArgument="5"
                            CssClass="product-rating-star"
                            OnClick="btnRateProduct_Click"
                            CausesValidation="false"
                            ToolTip="5 Stars">
                            <asp:Literal ID="litRatingStar5" runat="server" />
                        </asp:LinkButton>
            
                    </div>
            
                    <asp:Label ID="lblRatingFeedback"
                        runat="server"
                        Visible="false"
                        CssClass="product-rating-feedback" />
            
                </div>
            
            </asp:Panel>

        </asp:Panel>

    </div>

</asp:Content>
