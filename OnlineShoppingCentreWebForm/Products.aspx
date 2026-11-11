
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

        <!-- Product cards -->
        <asp:Panel ID="pnlProducts" runat="server">

            <div class="products-grid">

                <asp:Repeater
                    ID="rptProducts"
                    runat="server">

                    <ItemTemplate>

                        <div class="product-card">

                            <!-- Product image -->
                            <div class="product-card-image">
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
                                
                                    <div class="product-image-placeholder"
                                         style="display:flex;">
                                        No image available
                                    </div>
                                
                                </asp:PlaceHolder>
                                <asp:PlaceHolder
                                    runat="server"
                                    Visible='<%# Convert.ToBoolean(Eval("IsFeatured")) %>'>

                                    <span class="product-featured-badge">
                                        Featured
                                    </span>

                                </asp:PlaceHolder>

                            </div>

                            <!-- Product details -->
                            <div class="product-card-body">

                                <div class="product-card-category">
                                    <%#: Eval("CategoryName") %>
                                </div>

                                <h3 class="product-card-title">
                                    <%#: Eval("Name") %>
                                </h3>

                                <div class="product-card-footer">

                                    <span class="product-card-price">
                                        <%# String.Format("{0:C}", Eval("Price")) %>
                                    </span>

                                    <span class='<%# Convert.ToInt32(Eval("Stock")) > 0 ? "product-stock-badge in-stock" : "product-stock-badge out-of-stock" %>'>
                                        <%# Convert.ToInt32(Eval("Stock")) > 0 ? "In Stock" : "Out of Stock" %>
                                    </span>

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
