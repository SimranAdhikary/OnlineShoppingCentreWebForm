
<%@ Page Title="Categories" Language="C#" MasterPageFile="~/Admin/Admin.Master"
    AutoEventWireup="true" Async="true" CodeBehind="Categories.aspx.cs"
    Inherits="OnlineShoppingCentreWebForm.Admin.Categories" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">

    <div class="container-fluid py-4">

        <!-- Page Heading -->
        <div class="d-flex justify-content-between align-items-center mb-4">

            <div>
                <h2 class="fw-bold mb-1">Categories</h2>
                <p class="text-muted mb-0">
                    Manage product categories in your store.
                </p>
            </div>
        
            <asp:Button
                ID="btnCreateCategory"
                runat="server"
                Text="+ Create Category"
                CssClass="btn btn-primary text-nowrap"
                OnClick="btnCreateCategory_Click"
                CausesValidation="false" />
        
        </div>
        
        <!-- Search -->
         <div class="row mb-3">
            <div class="col-md-5">
                <asp:TextBox ID="txtSearch" runat="server"
                    CssClass="form-control"
                    placeholder="Search categories..."
                    AutoPostBack="true"
                    OnTextChanged="txtSearch_TextChanged" />
            </div>
        </div>

        <!-- Feedback Message -->
        <asp:Label ID="lblMessage" runat="server"
            EnableViewState="false"
            CssClass="d-block mb-3" />

        <!-- Categories Table -->
        <div class="card border-0 shadow-sm">
            <div class="card-body">
                <div class="table-responsive">

                    <asp:GridView ID="gvCategories" runat="server"
                        AutoGenerateColumns="false"
                        CssClass="table categories-table table-hover align-middle mb-0"
                        GridLines="None"
                        DataKeyNames="Id"
                        OnRowCommand="gvCategories_RowCommand"
                        EmptyDataText="No categories found."
                        ShowHeaderWhenEmpty="true">

                        <Columns>

                            <asp:TemplateField HeaderText="Image">
                                <ItemStyle Width="90px" />

                                <ItemTemplate>
                                    <asp:Image ID="imgCategory" runat="server"
                                        ImageUrl='<%# GetImageUrl(Eval("ImagePath")) %>'
                                        Visible='<%# !string.IsNullOrEmpty(Convert.ToString(Eval("ImagePath"))) %>'
                                        Width="55" Height="55"
                                        Style="object-fit: cover;"
                                        CssClass="rounded" />

                                    <asp:Panel runat="server"
                                        Visible='<%# string.IsNullOrEmpty(Convert.ToString(Eval("ImagePath"))) %>'
                                        CssClass="bg-light rounded d-flex align-items-center justify-content-center"
                                        Style="width:55px;height:55px;">
                                        <i class="bi bi-image text-muted fs-4"></i>
                                    </asp:Panel>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:BoundField DataField="Name"
                                HeaderText="Name" />

                            <asp:TemplateField HeaderText="Featured">
                                <ItemStyle Width="120px" />

                                <ItemTemplate>
                                    <asp:Label runat="server"
                                        Text='<%# Convert.ToBoolean(Eval("IsFeatured")) ? "Featured" : "No" %>'
                                        CssClass='<%# Convert.ToBoolean(Eval("IsFeatured")) ? "badge bg-success" : "badge bg-secondary" %>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Action">
                                <ItemStyle Width="150px" />

                                <ItemTemplate>

                                    <asp:LinkButton ID="btnEdit" runat="server"
                                        CommandName="EditCategory"
                                        CommandArgument='<%# Eval("Id") %>'
                                        CssClass="btn btn-sm btn-outline-primary me-2"
                                        CausesValidation="false"
                                        ToolTip="Edit category">
                                        <i class="bi bi-pencil"></i>
                                    </asp:LinkButton>

                                    <asp:LinkButton ID="btnDelete" runat="server"
                                        CommandName="DeleteCategory"
                                        CommandArgument='<%# Eval("Id") %>'
                                        CssClass="btn btn-sm btn-outline-danger"
                                        CausesValidation="false"
                                        OnClientClick="return confirm('Are you sure you want to delete this category?');"
                                        ToolTip="Delete category">
                                        <i class="bi bi-trash"></i>
                                    </asp:LinkButton>

                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>

                    </asp:GridView>

                </div>
            </div>
        </div>

    </div>


    <!-- Create / Edit Category Modal -->
    <div class="modal fade"
        id="categoryModal"
        tabindex="-1"
        aria-labelledby="categoryModalLabel"
        aria-hidden="true">

        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">

                <div class="modal-header">
                    <h5 class="modal-title" id="categoryModalLabel">
                        <asp:Literal ID="litModalTitle" runat="server"
                            Text="Create Category" />
                    </h5>

                    <button type="button" class="btn-close"
                        data-bs-dismiss="modal" aria-label="Close">
                    </button>
                </div>

                <div class="modal-body">

                    <asp:HiddenField ID="hfCategoryId" runat="server" />

                    <!-- Category Name -->
                    <div class="mb-3">
                        <label class="form-label"
                            for="<%= txtCategoryName.ClientID %>">
                            Category Name
                        </label>

                        <asp:TextBox ID="txtCategoryName" runat="server"
                            CssClass="form-control"
                            placeholder="Enter category name"
                            MaxLength="100" />

                        <asp:RequiredFieldValidator ID="rfvCategoryName"
                            runat="server"
                            ControlToValidate="txtCategoryName"
                            ErrorMessage="Category name is required."
                            CssClass="text-danger small"
                            Display="Dynamic"
                            ValidationGroup="CategoryValidation" />
                    </div>

                    <!-- Is Featured -->
                    <div class="mb-3">
                        <div class="featured-checkbox-container">
                            <asp:CheckBox ID="chkIsFeatured" runat="server"
                                CssClass="featured-checkbox" />

                            <asp:Label ID="lblIsFeatured" runat="server"
                                AssociatedControlID="chkIsFeatured"
                                CssClass="featured-checkbox-label"
                                Text="Featured Category" />
                        </div>
                    </div>

                    <!-- Description -->
                    <div class="mb-3">
                        <label class="form-label"
                            for="<%= txtDescription.ClientID %>">
                            Description
                        </label>

                        <asp:TextBox ID="txtDescription" runat="server"
                            CssClass="form-control"
                            TextMode="MultiLine"
                            Rows="3"
                            placeholder="Enter category description" />
                    </div>

                    <!-- Images / Videos -->
                    <div class="mb-3">
                        <label class="form-label">
                            Category Images / Videos
                        </label>

                        <asp:FileUpload ID="fuCategoryFiles" runat="server"
                            CssClass="form-control"
                            AllowMultiple="true" />

                        <small class="text-muted">
                            You can upload multiple images or videos.
                            When editing, selecting new files replaces existing files.
                            Leave empty to keep the existing files.
                        </small>
                    </div>

                    <asp:Label ID="lblModalError" runat="server"
                        CssClass="text-danger small" />

                </div>

                <div class="modal-footer">

                    <button type="button" class="btn btn-light"
                        data-bs-dismiss="modal">
                        Cancel
                    </button>

                    <asp:Button ID="btnSaveCategory" runat="server"
                        Text="Create Category"
                        CssClass="btn btn-primary"
                        ValidationGroup="CategoryValidation"
                        OnClick="btnSaveCategory_Click" />

                </div>

            </div>
        </div>
    </div>


    <script type="text/javascript">
        function showCategoryModal() {
            var modalElement = document.getElementById('categoryModal');
            var modal = bootstrap.Modal.getOrCreateInstance(modalElement);
            modal.show();
        }
    </script>

</asp:Content>
