
<%@ Page Title="Home | Online Shopping Centre" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="OnlineShoppingCentreWebForm._Default" %>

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
                    <a href="Catalog.aspx" class="shop-btn">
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

                <a href="Catalog.aspx?category=Electronics" class="category-card">
                    <div class="category-image">
                        <img src="https://images.unsplash.com/photo-1498049794561-7780e7231661?w=500"
                             alt="Electronics" />
                    </div>
                    <h3>Electronics</h3>
                    <span>Explore Collection &rarr;</span>
                </a>

                <a href="Catalog.aspx?category=Fashion" class="category-card">
                    <div class="category-image">
                        <img src="https://images.unsplash.com/photo-1483985988355-763728e1935b?w=500"
                             alt="Fashion" />
                    </div>
                    <h3>Fashion</h3>
                    <span>Explore Collection &rarr;</span>
                </a>

                <a href="Catalog.aspx?category=Home" class="category-card">
                    <div class="category-image">
                        <img src="https://images.unsplash.com/photo-1616486338812-3dadae4b4ace?w=500"
                             alt="Home and Living" />
                    </div>
                    <h3>Home & Living</h3>
                    <span>Explore Collection &rarr;</span>
                </a>

                <a href="Catalog.aspx?category=Accessories" class="category-card">
                    <div class="category-image">
                        <img src="https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=500"
                             alt="Accessories" />
                    </div>
                    <h3>Accessories</h3>
                    <span>Explore Collection &rarr;</span>
                </a>

            </div>
        </section>


        <!-- FEATURED PRODUCTS -->
        <section class="featured-section" id="featured">

            <div class="section-heading featured-heading">
                <div>
                    <span class="section-label">OUR COLLECTION</span>
                    <h2>Featured Products</h2>
                    <p>Discover some of our popular products.</p>
                </div>

                <a href="Catalog.aspx" class="view-all">
                    View All Products &rarr;
                </a>
            </div>

            <!-- Product search and category filters -->
            <div class="product-tools">
                <input type="text"
                       id="productSearch"
                       placeholder="Search products..."
                       onkeyup="filterProducts()" />

                <div class="filter-buttons">
                    <button type="button" class="filter-btn active"
                            onclick="filterCategory('all', this)">All</button>

                    <button type="button" class="filter-btn"
                            onclick="filterCategory('electronics', this)">Electronics</button>

                    <button type="button" class="filter-btn"
                            onclick="filterCategory('fashion', this)">Fashion</button>

                    <button type="button" class="filter-btn"
                            onclick="filterCategory('home', this)">Home</button>
                </div>
            </div>

            <div class="product-grid" id="productGrid">

                <div class="product-card" data-category="electronics">
                    <div class="product-image">
                        <img src="https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=600"
                             alt="Headphones" />
                        <span class="product-badge">Popular</span>
                    </div>
                    <div class="product-info">
                        <small>Electronics</small>
                        <h3>Wireless Headphones</h3>
                        <p class="product-price">Explore our latest collection</p>
                        <a href="Catalog.aspx" class="product-link">View Details &rarr;</a>
                    </div>
                </div>

                <div class="product-card" data-category="fashion">
                    <div class="product-image">
                        <img src="https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?w=600"
                             alt="Casual T-shirt" />
                        <span class="product-badge">Trending</span>
                    </div>
                    <div class="product-info">
                        <small>Fashion</small>
                        <h3>Casual T-Shirt</h3>
                        <p class="product-price">Explore our latest collection</p>
                        <a href="Catalog.aspx" class="product-link">View Details &rarr;</a>
                    </div>
                </div>

                <div class="product-card" data-category="home">
                    <div class="product-image">
                        <img src="https://images.unsplash.com/photo-1507473885765-e6ed057f782c?w=600"
                             alt="Modern table lamp" />
                        <span class="product-badge">Featured</span>
                    </div>
                    <div class="product-info">
                        <small>Home & Living</small>
                        <h3>Modern Table Lamp</h3>
                        <p class="product-price">Explore our latest collection</p>
                        <a href="Catalog.aspx" class="product-link">View Details &rarr;</a>
                    </div>
                </div>

                <div class="product-card" data-category="electronics">
                    <div class="product-image">
                        <img src="https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=600"
                             alt="Wrist watch" />
                    </div>
                    <div class="product-info">
                        <small>Electronics</small>
                        <h3>Classic Wrist Watch</h3>
                        <p class="product-price">Explore our latest collection</p>
                        <a href="Catalog.aspx" class="product-link">View Details &rarr;</a>
                    </div>
                </div>

            </div>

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

            <a href="Catalog.aspx" class="cta-button">
                Browse Products &rarr;
            </a>
        </section>

    </main>

    <!-- PRODUCT FILTER JAVASCRIPT -->
    <script type="text/javascript">




        var selectedCategory = "all";

        function filterProducts() {

            var search = document.getElementById("productSearch")
                .value.toLowerCase();

            var products = document.querySelectorAll(".product-card");
            var visibleCount = 0;

            products.forEach(function (product) {

                var name = product.querySelector("h3").textContent.toLowerCase();
                var category = product.getAttribute("data-category");

                var matchesSearch = name.includes(search);
                var matchesCategory =
                    selectedCategory === "all" ||
                    selectedCategory === category;

                if (matchesSearch && matchesCategory) {
                    product.style.display = "";
                    visibleCount++;
                } else {
                    product.style.display = "none";
                }

            });

            document.getElementById("noProducts").style.display =
                visibleCount === 0 ? "block" : "none";
        }

        function filterCategory(category, button) {

            selectedCategory = category;

            document.querySelectorAll(".filter-btn").forEach(function (btn) {
                btn.classList.remove("active");
            });

            button.classList.add("active");

            filterProducts();
        }

    </script>

</asp:Content>
