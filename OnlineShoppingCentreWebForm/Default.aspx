
<%@ Page Title="Home | Online Shopping Centre" Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    Async="true"
    CodeBehind="Default.aspx.cs"
    Inherits="OnlineShoppingCentreWebForm._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <link href="<%= ResolveUrl("~/Content/Home.css") %>" rel="stylesheet" />

    <main class="shopping-home">

        <!-- HERO SECTION -->
        <section class="hero-section">
            <div class="hero-content">
                <span class="hero-tag">YOUR ONE-STOP SHOPPING DESTINATION</span>

                <h1>Discover Shopping.<br />
                    Experience <span>More.</span>
                </h1>

                <p>
                    Find everything you need in one place.
                    Explore quality products, enjoy great prices
                    and make your shopping experience easier.
                </p>

                <div class="hero-buttons">
                    <a href="Products.aspx" class="shop-btn">
                        Shop Now <span>&rarr;</span>
                    </a>

                    <a href="#featured" class="explore-btn">
                        Explore Products
                    </a>
                </div>

                <div class="hero-features">
                    <div>
                        <strong>Quality</strong>
                        <small>Trusted Products</small>
                    </div>
                    <div>
                        <strong>Secure</strong>
                        <small>Safe Shopping</small>
                    </div>
                    <div>
                        <strong>Easy</strong>
                        <small>Convenient Experience</small>
                    </div>
                </div>
            </div>

            <div class="hero-image">
                <img src="https://www.syte.ai/wp-content/uploads/2022/07/cover.jpg" 
      alt="6 Ways to Bring In-Person Shopping to the Online World"/>

            </div>
        </section>


       <!-- CATEGORIES SECTION -->
        <section class="categories-section">
        
            <div class="section-heading">
                <div>
                    <span class="section-label">EXPLORE OUR STORE</span>
                    <h2>Shop by Category</h2>
                    <p>Find products that match your everyday needs.</p>
                </div>
            </div>
        
            <div class="category-grid">
        
                <asp:Repeater ID="rptCategories" runat="server">
                    <ItemTemplate>
        
                        <a href='<%# GetCategoryUrl(Eval("Id")) %>'
                           class="category-card">
        
                            <div class="category-image">
        
                                <asp:Image
                                    ID="imgCategory"
                                    runat="server"
                                    ImageUrl='<%# GetImageUrl(Eval("ImagePath")) %>'
                                    AlternateText='<%# Eval("Name") %>'
                                    Visible='<%# !string.IsNullOrWhiteSpace(Convert.ToString(Eval("ImagePath"))) %>' />
        
                                <asp:Panel
                                    ID="pnlCategoryImagePlaceholder"
                                    runat="server"
                                    Visible='<%# string.IsNullOrWhiteSpace(Convert.ToString(Eval("ImagePath"))) %>'
                                    CssClass="category-image-placeholder">
        
                                    <i class="bi bi-image"></i>
        
                                </asp:Panel>
        
                            </div>
        
                            <h3><%#: Eval("Name") %></h3>
        
                            <span>Explore Collection &rarr;</span>
        
                        </a>
        
                    </ItemTemplate>
                </asp:Repeater>
        
            </div>
        
            <asp:Panel ID="pnlNoCategories" runat="server"
                CssClass="no-products" Visible="false">
        
                No categories are available at the moment.
        
            </asp:Panel>
        
        </section>

        <!-- FEATURED PRODUCTS -->
        <section class="featured-section" id="featured">
        
            <div class="section-heading featured-heading">
        
                <div>
                    <span class="section-label">OUR COLLECTION</span>
                    <h2>Featured Products</h2>
                    <p>Discover some of our popular products.</p>
                </div>
        
                <a href="Products.aspx" class="view-all">
                    View All Products &rarr;
                </a>
        
            </div>
        
            <!-- Database-driven products -->
            <div class="product-grid" id="productGrid">
        
                <asp:Repeater ID="rptFeaturedProducts" runat="server">
        
                    <ItemTemplate>
        
                        <div class="product-card"
                             data-category='<%#: Eval("CategoryFilterKey") %>'>
                                <span class="featured-label">
                                    <i class="bi bi-star-fill"></i> Featured
                                </span>
        
                            <div class="product-image">
        
                                <asp:Image
                                    ID="imgProduct"
                                    runat="server"
                                    ImageUrl='<%# GetImageUrl(Eval("ImagePath")) %>'
                                    AlternateText='<%# Eval("Name") %>'
                                    Visible='<%# !string.IsNullOrWhiteSpace(Convert.ToString(Eval("ImagePath"))) %>' />
        
                                <asp:Panel
                                    ID="pnlProductImagePlaceholder"
                                    runat="server"
                                    Visible='<%# string.IsNullOrWhiteSpace(Convert.ToString(Eval("ImagePath"))) %>'
                                    CssClass="product-image-placeholder">
        
                                    <i class="bi bi-image"></i>
        
                                </asp:Panel>
        
                            </div>
        
                            <div class="product-info">
        
                                <small><%#: Eval("CategoryName") %></small>
        
                                <h3><%#: Eval("Name") %></h3>
        
                                <p class="product-price">
                                    <%#: Eval("PriceText") %>
                                </p>
        
                                <a href='<%# GetProductUrl(Eval("Id")) %>'
                                   class="product-link">
        
                                    View Details &rarr;
        
                                </a>
        
                            </div>
        
                        </div>
        
                    </ItemTemplate>
        
                </asp:Repeater>
        
            </div>
        
            <asp:Panel ID="pnlNoProducts" runat="server"
                CssClass="no-products" Visible="false">
        
                No products are available at the moment.
        
            </asp:Panel>
        
            <p id="noProducts" class="no-products" style="display:none;">
                No matching products found.
            </p>
        
        </section>


        <!-- WHY CHOOSE US -->
        <section class="benefits-section">
            <div class="benefits-heading">
                <span class="section-label">WHY SHOP WITH US?</span>
                <h2>Shopping Made Simple</h2>
                <p>We aim to make every shopping experience convenient and enjoyable.</p>
            </div>

            <div class="benefits-grid">

                <div class="benefit-card">
                    <div class="benefit-icon">&#10003;</div>
                    <h3>Quality Products</h3>
                    <p>Discover products selected to meet your everyday needs.</p>
                </div>

                <div class="benefit-card">
                    <div class="benefit-icon">&#128274;</div>
                    <h3>Secure Shopping</h3>
                    <p>Enjoy a simple and secure shopping experience.</p>
                </div>

                <div class="benefit-card">
                    <div class="benefit-icon">&#128666;</div>
                    <h3>Convenient Delivery</h3>
                    <p>Shop from the comfort of your home.</p>
                </div>

                <div class="benefit-card">
                    <div class="benefit-icon">&#9825;</div>
                    <h3>Customer Support</h3>
                    <p>We are here to help make your shopping easier.</p>
                </div>

            </div>
        </section>


        <!-- CALL TO ACTION -->
        <section class="cta-section">
            <div>
                <span>YOUR NEXT FAVOURITE PRODUCT IS WAITING</span>
                <h2>Ready to Start Shopping?</h2>
                <p>Explore our collection and discover something you love.</p>
            </div>

            <a href="Products.aspx" class="cta-button">
                Browse Products &rarr;
            </a>
        </section>

    </main>
</asp:Content>
