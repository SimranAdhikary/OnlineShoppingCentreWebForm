
<%@ Page Title="Products" Language="C#" MasterPageFile="~/Admin/Admin.Master"
    AutoEventWireup="true" Async="true" CodeBehind="Products.aspx.cs"
    Inherits="OnlineShoppingCentreWebForm.Admin.Products" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">

    <!-- Page Header -->
    <div class="d-flex justify-content-between align-items-center mb-4">
        <div>
            <h2 class="mb-1">Products</h2>
            <p class="text-muted mb-0">Manage your store products.</p>
        </div>

        <asp:Button ID="btnCreateProduct" runat="server"
            Text="Create Product"
            CssClass="btn btn-primary"
            OnClick="btnCreateProduct_Click" />
    </div>

    <!-- Search -->
    <div class="row mb-3">
        <div class="col-md-5">
            <asp:TextBox ID="txtSearch" runat="server"
                CssClass="form-control"
                placeholder="Search products..."
                AutoPostBack="true"
                OnTextChanged="txtSearch_TextChanged" />
        </div>
    </div>

    <!-- Feedback -->
    <asp:Label ID="lblMessage" runat="server"
        Visible="true"
        CssClass="d-none" />

    <!-- Products Table -->
    <div class="card border-0 shadow-sm">
        <div class="card-body">
            <div class="table-responsive">

                <asp:GridView ID="gvProducts" runat="server"
                    AutoGenerateColumns="false"
                    CssClass="table table-hover align-middle"
                    GridLines="None"
                    DataKeyNames="Id"
                    OnRowCommand="gvProducts_RowCommand"
                    EmptyDataText="No products found.">

                    <Columns>

                        <asp:TemplateField HeaderText="Image">
                            <ItemTemplate>
                                <asp:Image ID="imgProduct" runat="server"
                                    ImageUrl='<%# GetImageUrl(Eval("ImagePath")) %>'
                                    Visible='<%# !string.IsNullOrEmpty(Convert.ToString(Eval("ImagePath"))) %>'
                                    Width="55" Height="55"
                                    Style="object-fit:cover;"
                                    CssClass="rounded" />

                                <asp:Panel ID="pnlNoImage" runat="server"
                                    Visible='<%# string.IsNullOrEmpty(Convert.ToString(Eval("ImagePath"))) %>'
                                    CssClass="bg-light rounded d-flex align-items-center justify-content-center"
                                    Style="width:55px;height:55px;">
                                    <i class="bi bi-image text-muted fs-4"></i>
                                </asp:Panel>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="Name" HeaderText="Name" />

                        <asp:TemplateField HeaderText="Is Featured">
                            <ItemTemplate>
                                <span class='<%# Convert.ToBoolean(Eval("IsFeatured"))
                                    ? "badge bg-success"
                                    : "badge bg-secondary" %>'>
                                    <%# Convert.ToBoolean(Eval("IsFeatured"))
                                        ? "Featured"
                                        : "No" %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="CategoryName"
                            HeaderText="Category" />

                        <asp:BoundField DataField="Price"
                            HeaderText="Price"
                            DataFormatString="{0:N2}" />

                        <asp:BoundField DataField="Stock"
                            HeaderText="Stock" />

                        <asp:TemplateField HeaderText="Action">
                            <ItemTemplate>
                                <div class="d-flex gap-2">

                                    <asp:LinkButton ID="btnEdit" runat="server"
                                        CommandName="EditProduct"
                                        CommandArgument='<%# Eval("Id") %>'
                                        CssClass="btn btn-sm btn-outline-primary"
                                        ToolTip="Edit Product">
                                        <i class="bi bi-pencil-square"></i>
                                    </asp:LinkButton>

                                    <asp:LinkButton ID="btnDelete" runat="server"
                                        CommandName="DeleteProduct"
                                        CommandArgument='<%# Eval("Id") %>'
                                        CssClass="btn btn-sm btn-outline-danger"
                                        ToolTip="Delete Product"
                                        OnClientClick="return confirm('Are you sure you want to delete this product?');">
                                        <i class="bi bi-trash"></i>
                                    </asp:LinkButton>

                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>
                </asp:GridView>

            </div>
        </div>
    </div>

    <!-- Create / Edit Product Modal -->
    <div class="modal fade" id="productModal" tabindex="-1"
        aria-labelledby="productModalLabel" aria-hidden="true">

        <div class="modal-dialog modal-lg modal-dialog-centered">
            <div class="modal-content">

                <div class="modal-header">
                    <h5 class="modal-title" id="productModalLabel">
                        <asp:Literal ID="litModalTitle" runat="server"
                            Text="Create Product" />
                    </h5>

                    <button type="button" class="btn-close"
                        data-bs-dismiss="modal" aria-label="Close">
                    </button>
                </div>

                <div class="modal-body">

                    <asp:HiddenField ID="hfProductId" runat="server" />

                    <asp:Label ID="lblModalError" runat="server"
                        CssClass="text-danger d-block mb-3" />

                    <!-- Product Name -->
                    <div class="mb-3">
                        <label class="form-label">Product Name</label>

                        <asp:TextBox ID="txtProductName" runat="server"
                            CssClass="form-control"
                            MaxLength="200"
                            placeholder="Enter product name" />

                        <asp:RequiredFieldValidator ID="rfvProductName"
                            runat="server"
                            ControlToValidate="txtProductName"
                            ErrorMessage="Product name is required."
                            CssClass="text-danger"
                            Display="Dynamic"
                            ValidationGroup="ProductValidation" />
                    </div>

                    <!-- Is Featured -->
                    <div class="mb-3">
                        <div class="featured-checkbox-container">
                            <asp:CheckBox ID="chkIsFeatured" runat="server"
                                CssClass="featured-checkbox" />
                    
                            <asp:Label ID="lblIsFeatured" runat="server"
                                AssociatedControlID="chkIsFeatured"
                                CssClass="featured-checkbox-label"
                                Text="Featured Product" />
                        </div>
                    </div>

                    <!-- Description -->
                    <div class="mb-3">
                        <label class="form-label">Description</label>

                        <asp:TextBox ID="txtDescription" runat="server"
                            TextMode="MultiLine"
                            Rows="4"
                            CssClass="form-control"
                            placeholder="Enter product description" />
                    </div>

                    <div class="row">

                        <!-- Price -->
                        <div class="col-md-6 mb-3">
                            <label class="form-label">Price</label>

                            <asp:TextBox ID="txtPrice" runat="server"
                                TextMode="Number"
                                step="0.01"
                                min="0.01"
                                CssClass="form-control"
                                placeholder="Enter price" />

                            <asp:RequiredFieldValidator ID="rfvPrice"
                                runat="server"
                                ControlToValidate="txtPrice"
                                ErrorMessage="Price is required."
                                CssClass="text-danger"
                                Display="Dynamic"
                                ValidationGroup="ProductValidation" />

                            <asp:RangeValidator ID="rvPrice" runat="server"
                                ControlToValidate="txtPrice"
                                Type="Double"
                                MinimumValue="0.01"
                                MaximumValue="999999999"
                                ErrorMessage="Enter a valid positive price."
                                CssClass="text-danger"
                                Display="Dynamic"
                                ValidationGroup="ProductValidation" />
                        </div>

                        <!-- Stock -->
                        <div class="col-md-6 mb-3">
                            <label class="form-label">Stock</label>

                            <asp:TextBox ID="txtStock" runat="server"
                                TextMode="Number"
                                min="0"
                                step="1"
                                CssClass="form-control"
                                placeholder="Enter stock quantity" />

                            <asp:RequiredFieldValidator ID="rfvStock"
                                runat="server"
                                ControlToValidate="txtStock"
                                ErrorMessage="Stock is required."
                                CssClass="text-danger"
                                Display="Dynamic"
                                ValidationGroup="ProductValidation" />

                            <asp:RangeValidator ID="rvStock" runat="server"
                                ControlToValidate="txtStock"
                                Type="Integer"
                                MinimumValue="0"
                                MaximumValue="2147483647"
                                ErrorMessage="Enter a valid stock quantity."
                                CssClass="text-danger"
                                Display="Dynamic"
                                ValidationGroup="ProductValidation" />
                        </div>

                    </div>

                    <!-- Category -->
                    <div class="mb-3">
                        <label class="form-label">Category</label>

                        <asp:DropDownList ID="ddlCategory" runat="server"
                            CssClass="form-select"
                            AppendDataBoundItems="false">
                        </asp:DropDownList>

                        <asp:RequiredFieldValidator ID="rfvCategory"
                            runat="server"
                            ControlToValidate="ddlCategory"
                            InitialValue=""
                            ErrorMessage="Please select a category."
                            CssClass="text-danger"
                            Display="Dynamic"
                            ValidationGroup="ProductValidation" />
                    </div>

                    <!-- Images / Videos -->
                    <div class="mb-3">
                        <label class="form-label">Product Images / Videos</label>

                        <asp:FileUpload ID="fuProductFiles" runat="server"
                            CssClass="form-control"
                            AllowMultiple="true" />

                        <small class="text-muted">
                            You can select multiple image or video files.
                            Selecting new files while editing will replace existing files.
                            Leave empty to keep existing files.
                        </small>
                    </div>

                </div>

                <div class="modal-footer">
                    <button type="button" class="btn btn-light"
                        data-bs-dismiss="modal">
                        Cancel
                    </button>

                    <asp:Button ID="btnSaveProduct" runat="server"
                        Text="Create Product"
                        CssClass="btn btn-primary"
                        ValidationGroup="ProductValidation"
                        OnClick="btnSaveProduct_Click" />
                </div>

            </div>
        </div>
    </div>

    <script type="text/javascript">

        function showProductModal() {
            var modalElement = document.getElementById('productModal');
            var modal = bootstrap.Modal.getOrCreateInstance(modalElement);
            modal.show();
        }

</script>

</asp:Content>
