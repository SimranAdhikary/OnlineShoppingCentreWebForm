<%@ Page Title="Products" Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Products.aspx.cs"
    Inherits="OnlineShoppingCentreWebForm.Products" %>

<asp:Content ID="ProductsContent" ContentPlaceHolderID="MainContent" runat="server">

    <link href="Content/Products.css" rel="stylesheet" />

    <div class="container py-4">

        <div class="d-flex justify-content-between align-items-center mb-4">
            <h2>Our Products</h2>
            <asp:Label ID="lblProductCount" runat="server" CssClass="text-muted" />
        </div>

        <div class="row">

            <!-- Filters -->
            <div class="col-lg-3 mb-4">
                <div class="card shadow-sm">
                    <div class="card-body">

                        <h6 class="fw-bold mb-3">Filters</h6>

                        <label class="form-label">Search</label>
                        <asp:TextBox ID="txtSearch" runat="server"
                            CssClass="form-control mb-3"
                            placeholder="Search products..." />

                        <label class="form-label">Category</label>
                        <asp:DropDownList ID="ddlCategory" runat="server"
                            CssClass="form-select mb-3"
                            AppendDataBoundItems="true">
                            <asp:ListItem Text="All Categories" Value="" />
                        </asp:DropDownList>

                        <label class="form-label">Sort By</label>
                        <asp:DropDownList ID="ddlSort" runat="server"
                            CssClass="form-select mb-3">
                            <asp:ListItem Text="Newest" Value="" />
                            <asp:ListItem Text="Price: Low to High" Value="price_asc" />
                            <asp:ListItem Text="Price: High to Low" Value="price_desc" />
                            <asp:ListItem Text="Name" Value="name" />
                        </asp:DropDownList>

                        <asp:Button ID="btnApplyFilters" runat="server"
                            Text="Apply Filters"
                            CssClass="btn apply-filter-btn w-100"
                            OnClick="btnApplyFilters_Click" />

                    </div>
                </div>
            </div>

            <!-- Products -->
            <div class="col-lg-9">

                <asp:Label ID="lblNoProducts" runat="server"
                    Text="No products found. Try adjusting your filters."
                    CssClass="text-center d-block text-muted py-5"
                    Visible="false" />

                <div class="row row-cols-1 row-cols-md-2 row-cols-xl-3 g-4">

                    <asp:Repeater ID="rptProducts" runat="server">
                        <ItemTemplate>

                            <div class="col">
                                <a href='ProductDetails.aspx?id=<%# Eval("Id") %>'
                                    class="text-decoration-none">

                                    <div class="card product-card h-100 shadow-sm">

                                        <asp:Image runat="server"
                                            ImageUrl='<%# Eval("ImagePath") %>'
                                            AlternateText='<%# Eval("Name") %>'
                                            CssClass="card-img-top product-image" />

                                        <div class="card-body d-flex flex-column">

                                            <span class="product-category mb-1">
                                                <%# Eval("CategoryName") %>
                                            </span>

                                            <h6 class="card-title text-dark">
                                                <%# Eval("Name") %>
                                            </h6>

                                            <div class="d-flex justify-content-between align-items-center mt-auto">

                                                <span class="product-price">
                                                    Rs. <%# Eval("Price", "{0:F2}") %>
                                                </span>

                                                <span class='<%# Convert.ToInt32(Eval("Stock")) > 0
                                                    ? "badge bg-success"
                                                    : "badge bg-danger" %>'>
                                                    <%# Convert.ToInt32(Eval("Stock")) > 0
                                                        ? "In Stock"
                                                        : "Sold Out" %>
                                                </span>

                                            </div>
                                        </div>

                                    </div>
                                </a>
                            </div>

                        </ItemTemplate>
                    </asp:Repeater>

                </div>
            </div>

        </div>
    </div>

</asp:Content>