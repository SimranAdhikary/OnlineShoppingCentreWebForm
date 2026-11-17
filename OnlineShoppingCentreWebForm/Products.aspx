
<%@ Page Title="Products"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    Async="true"
    CodeBehind="Products.aspx.cs"
    Inherits="OnlineShoppingCentreWebForm.Products" %>

<asp:Content ID="ProductsContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="products-page">

        <!-- Page heading -->
        <div class="products-page-heading">
            <div>
                <h1>Our Products</h1>
                <p>Explore our collection and find what you need.</p>
            </div>
        </div>

        <!-- Filters -->
        <div class="products-filter-bar">

            <!-- Category Filter -->
            <div class="products-filter-group">
                <label for="ddlCategory">Category</label>
                <asp:DropDownList
                    ID="ddlCategory"
                    runat="server"
                    ClientIDMode="Static"
                    CssClass="products-filter-select"
                    onchange="applyProductFilters();">
                </asp:DropDownList>
            </div>

            <!-- Sort By Filter -->
            <div class="products-filter-group">
                <label for="ddlSortBy">Sort By</label>
                <asp:DropDownList
                    ID="ddlSortBy"
                    runat="server"
                    ClientIDMode="Static"
                    CssClass="products-filter-select"
                    onchange="applyProductFilters();">
                    <asp:ListItem Text="Newest" Value="newest" />
                    <asp:ListItem Text="Price: Low to High" Value="priceLow" />
                    <asp:ListItem Text="Price: High to Low" Value="priceHigh" />
                    <asp:ListItem Text="Name" Value="name" />
                </asp:DropDownList>
            </div>

            <!-- Clear Filters - Always Last -->
            <button type="button"
                    class="products-clear-button"
                    onclick="clearProductFilters();">
                <svg xmlns="http://www.w3.org/2000/svg"
                     width="16"
                     height="16"
                     fill="none"
                     viewBox="0 0 24 24"
                     stroke="currentColor"
                     stroke-width="2"
                     stroke-linecap="round"
                     stroke-linejoin="round">
                    <path d="M3 6h18" />
                    <path d="M8 6V4h8v2" />
                    <path d="m19 6-1 14H6L5 6" />
                    <path d="M10 11v5M14 11v5" />
                </svg>
                Clear Filters
            </button>
        </div>

        <!-- Results information -->
        <div class="products-results-header">
            <asp:Label
                ID="lblResultsCount"
                runat="server"
                CssClass="products-results-count">
            </asp:Label>
        </div>

        <asp:Label
            ID="lblCartMessage"
            runat="server"
            Visible="false"
            CssClass="cart-feedback">
        </asp:Label>

        <!-- Product cards -->
        <asp:Panel ID="pnlProducts" runat="server">

            <div class="products-grid">
                <asp:Repeater
                    ID="rptProducts"
                    runat="server"
                    OnItemCommand="rptProducts_ItemCommand">
            
                    <ItemTemplate>
                        <div class="product-card">
                
                            <!-- Product image -->
                            <div class="product-card-image">
                                <a href='<%# ResolveUrl("~/Products/Details/" + Eval("Id")) %>'
                                    class="product-card-image-link"
                                    aria-label='<%# "View " + Convert.ToString(Eval("Name")) %>'>
                
                                    <asp:PlaceHolder
                                        runat="server"
                                        Visible='<%# !String.IsNullOrWhiteSpace(Convert.ToString(Eval("ImagePath"))) %>'>
                
                                        <img
                                            src='<%# GetImageUrl(Eval("ImagePath")) %>'
                                            alt='<%#: Eval("Name") %>'
                                            onerror="this.style.display='none'; this.nextElementSibling.style.display='flex';" />
                
                                        <div class="product-image-placeholder">
                                            No image available
                                        </div>
                
                                    </asp:PlaceHolder>
                
                                    <asp:PlaceHolder
                                        runat="server"
                                        Visible='<%# String.IsNullOrWhiteSpace(Convert.ToString(Eval("ImagePath"))) %>'>
                
                                        <div class="product-image-placeholder" style="display:flex;">
                                            No image available
                                        </div>
                
                                    </asp:PlaceHolder>
                
                                    <div class="shop-product-badges">
                                    
                                        <asp:PlaceHolder ID="phFeaturedBadge"
                                            runat="server"
                                            Visible='<%# Convert.ToBoolean(Eval("IsFeatured")) %>'>
                                            <span class="shop-product-badge shop-featured-badge">
                                                Featured
                                            </span>
                                        </asp:PlaceHolder>
                                    
                                        <asp:PlaceHolder ID="phOutOfStockBadge"
                                            runat="server"
                                            Visible='<%# Convert.ToInt32(Eval("Stock")) <= 0 %>'>
                                            <span class="shop-product-badge shop-out-of-stock-badge">
                                                Out of stock
                                            </span>
                                        </asp:PlaceHolder>
                                    
                                    </div>
                                </a>
                
                            </div>
                
                            <!-- Product details -->
                            <div class="product-card-body">
                
                                <!-- Category -->
                                <div class="product-card-category">
                                    <%#: Eval("CategoryName") %>
                                </div>
                
                                <!-- Product name and price -->
                                <div class="product-card-main">
                
                                    <h3 class="product-card-title">
                                        <a href='<%# ResolveUrl("~/Products/Details/" + Eval("Id")) %>'
                                           class="product-card-title-link">
                                            <%#: Eval("Name") %>
                                        </a>
                                    </h3>
                
                                    <span class="product-card-price">
                                        <%# FormatPrice(Eval("Price")) %>
                                    </span>
                
                                </div>
                                <!-- Product Rating -->
                                <div class="product-card-rating">
                                    <%# GetProductRatingHtml(
                                        Eval("AverageRating"),
                                        Eval("TotalRatings")
                                    ) %>
                                </div>
                
                                <!-- Add to Cart -->
                                <div class="product-card-footer">
                                    <%-- Show Add to Cart when the product is not in the cart --%>
                                    <asp:PlaceHolder
                                        ID="phAddToCart"
                                        runat="server"
                                        Visible='<%# Convert.ToInt32(Eval("CartQuantity")) == 0 %>'>
                                
                                        <asp:LinkButton
                                            ID="btnAddToCart"
                                            runat="server"
                                            CssClass='<%# Convert.ToInt32(Eval("Stock")) > 0 ? "product-add-cart-button" : "product-add-cart-button disabled" %>'
                                            CommandName="AddToCart"
                                            CommandArgument='<%# Eval("Id") %>'
                                            Enabled='<%# Convert.ToInt32(Eval("Stock")) > 0 %>'
                                            ToolTip='<%# Convert.ToInt32(Eval("Stock")) <= 0 ? "Out of stock" : "Add to cart" %>'
                                            CausesValidation="false">
                                
                                            <svg xmlns="http://www.w3.org/2000/svg"
                                                 width="18" height="18"
                                                 fill="currentColor"
                                                 viewBox="0 0 16 16">
                                                <path d="M0 1.5A.5.5 0 0 1 .5 1H2a.5.5 0 0 1 .485.379L2.89 3H14.5a.5.5 0 0 1 .49.598l-1.5 7A.5.5 0 0 1 13 11H4a.5.5 0 0 1-.49-.402L1.61 2H.5a.5.5 0 0 1-.5-.5zM3.102 4l1.2 6h8.294l1.286-6z"/>
                                                <path d="M5 12a1 1 0 1 0 0 2 1 1 0 0 0 0-2m7 0a1 1 0 1 0 0 2 1 1 0 0 0 0-2"/>
                                            </svg>
                                
                                            Add to Cart
                                
                                        </asp:LinkButton>
                                
                                    </asp:PlaceHolder>
                                
                                
                                    <%-- Show quantity controls when the product is already in the cart --%>
                                    <asp:PlaceHolder
                                        ID="phCartQuantity"
                                        runat="server"
                                        Visible='<%# Convert.ToInt32(Eval("CartQuantity")) > 0 %>'>
                                
                                        <div class="product-quantity-control">
                                
                                            <%-- Decrease quantity --%>
                                            <asp:LinkButton
                                                ID="btnDecreaseQuantity"
                                                runat="server"
                                                CssClass="product-quantity-button"
                                                CommandName="DecreaseQuantity"
                                                CommandArgument='<%# Eval("Id") %>'
                                                CausesValidation="false"
                                                ToolTip="Decrease quantity">
                                
                                                <svg xmlns="http://www.w3.org/2000/svg"
                                                     width="18" height="18"
                                                     fill="currentColor"
                                                     viewBox="0 0 16 16">
                                                    <path d="M4 8a.5.5 0 0 1 .5-.5h7a.5.5 0 0 1 0 1h-7A.5.5 0 0 1 4 8"/>
                                                </svg>
                                
                                            </asp:LinkButton>
                                
                                
                                            <%-- Current quantity --%>
                                            <span class="product-quantity-value">
                                                <%#: Eval("CartQuantity") %>
                                            </span>
                                
                                
                                            <%-- Increase quantity --%>
                                            <asp:LinkButton
                                                ID="btnIncreaseQuantity"
                                                runat="server"
                                                CssClass='<%# Convert.ToInt32(Eval("CartQuantity")) < Convert.ToInt32(Eval("Stock")) ? "product-quantity-button" : "product-quantity-button disabled" %>'
                                                CommandName="IncreaseQuantity"
                                                CommandArgument='<%# Eval("Id") %>'
                                                Enabled='<%# Convert.ToInt32(Eval("CartQuantity")) < Convert.ToInt32(Eval("Stock")) %>'
                                                CausesValidation="false"
                                                ToolTip='<%# Convert.ToInt32(Eval("Stock")) <= Convert.ToInt32(Eval("CartQuantity")) ? "Out of stock" : "Increase quantity" %>'>
                                
                                                <svg xmlns="http://www.w3.org/2000/svg"
                                                     width="18" height="18"
                                                     fill="currentColor"
                                                     viewBox="0 0 16 16">
                                                    <path d="M8 4a.5.5 0 0 1 .5.5v3h3a.5.5 0 0 1 0 1h-3v3a.5.5 0 0 1-1 0v-3h-3a.5.5 0 0 1 0-1h3v-3A.5.5 0 0 1 8 4"/>
                                                </svg>
                                
                                            </asp:LinkButton>
                                
                                        </div>
                                
                                    </asp:PlaceHolder>
                                
                                </div>
                                
                            </div>
                        </div>
                    </ItemTemplate>
                
                </asp:Repeater>
            </div>

        </asp:Panel>

        <!-- Empty state -->
        <asp:Panel
            ID="pnlNoProducts"
            runat="server"
            Visible="false"
            CssClass="products-empty-state">

            <div class="products-empty-icon">
                <svg xmlns="http://www.w3.org/2000/svg"
                     width="42"
                     height="42"
                     fill="currentColor"
                     viewBox="0 0 16 16">
                    <path d="M8 1a7 7 0 1 0 0 14A7 7 0 0 0 8 1m0 1a6 6 0 1 1 0 12A6 6 0 0 1 8 2"/>
                    <path d="M5.5 6a.75.75 0 1 0 0-1.5.75.75 0 0 0 0 1.5m5 0a.75.75 0 1 0 0-1.5.75.75 0 0 0 0 1.5M5 10.5a3 3 0 0 1 6 0z"/>
                </svg>
            </div>

            <h3>No products found</h3>

            <p>
                We couldn't find any products matching your search or filters.
                Try changing your search or selecting another category.
            </p>

            <a href="<%= ResolveUrl("~/Products.aspx") %>"
               class="products-clear-filter">
                View all products
            </a>

        </asp:Panel>

        <!-- Pagination -->
        <asp:Panel
            ID="pnlPagination"
            runat="server"
            CssClass="products-pagination">

            <asp:HyperLink
                ID="lnkPrevious"
                runat="server"
                CssClass="products-page-button"
                Text="Previous">
            </asp:HyperLink>

            <asp:Repeater
                ID="rptPagination"
                runat="server">

                <ItemTemplate>

                    <asp:HyperLink
                        runat="server"
                        NavigateUrl='<%# GetPageUrl(Convert.ToInt32(Container.DataItem)) %>'
                        Text='<%# Container.DataItem %>'
                        CssClass='<%# GetPageCssClass(Convert.ToInt32(Container.DataItem)) %>'>
                    </asp:HyperLink>

                </ItemTemplate>

            </asp:Repeater>

            <asp:HyperLink
                ID="lnkNext"
                runat="server"
                CssClass="products-page-button"
                Text="Next">
            </asp:HyperLink>

        </asp:Panel>

    </div>

    <script>
        function applyProductFilters() {

            var categoryElement = document.getElementById('<%= ddlCategory.ClientID %>');
            var sortElement = document.getElementById('<%= ddlSortBy.ClientID %>');
            var searchElement = document.getElementById('txtProductSearch');
        
            var url = new URL(window.location.href);
        
            // Update category.
            if (categoryElement && categoryElement.value) {
                url.searchParams.set('categoryId', categoryElement.value);
            } else {
                url.searchParams.delete('categoryId');
            }
        
            // Update sorting.
            if (sortElement && sortElement.value) {
                url.searchParams.set('sortBy', sortElement.value);
            } else {
                url.searchParams.delete('sortBy');
            }
        
            // Preserve the current search term.
            var search = searchElement
                ? searchElement.value.trim()
                : url.searchParams.get('search');
        
            if (search) {
                url.searchParams.set('search', search);
            } else {
                url.searchParams.delete('search');
            }
        
            // Reset pagination when filters change.
            url.searchParams.set('page', '1');
        
            window.location.href = url.toString();
        }

        function clearProductFilters() {
        
            var url = new URL(window.location.href);
        
            // Remove all product filters.
            url.searchParams.delete('categoryId');
            url.searchParams.delete('sortBy');
            url.searchParams.delete('search');
        
            // Reset pagination.
            url.searchParams.set('page', '1');
        
            window.location.href = url.toString();
        }
    </script>

</asp:Content>
