
<%@ Page Title="Users" Language="C#" MasterPageFile="~/Admin/Admin.Master"
    AutoEventWireup="true" Async="true" CodeBehind="Users.aspx.cs"
    Inherits="OnlineShoppingCentreWebForm.Admin.Users" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">

    <div class="container-fluid py-4">
        <!-- Page Heading -->
        <div class="d-flex justify-content-between align-items-center mb-4">
        
            <div>
                <h2 class="fw-bold mb-1">Users</h2>
                <p class="text-muted mb-0">
                    Manage registered users and their roles.
                </p>
            </div>
        
            <asp:Button
                ID="btnCreateUser"
                runat="server"
                Text="+ Create User"
                CssClass="btn btn-primary text-nowrap"
                OnClick="btnCreateUser_Click"
                CausesValidation="false" />
        
        </div>

        <!-- Search -->
        <div class="row mb-3">
            <div class="col-md-5">
                <asp:TextBox ID="txtSearch" runat="server"
                    CssClass="form-control"
                    placeholder="Search users..."
                    AutoPostBack="true"
                    OnTextChanged="txtSearch_TextChanged" />
            </div>
        </div>

        <!-- Feedback -->
        <asp:Label ID="lblMessage" runat="server"
            EnableViewState="false"
            CssClass="d-block mb-3" />

        <!-- Users Table -->
        <div class="card border-0 shadow-sm">
            <div class="card-body">
                <div class="table-responsive">

                    <asp:GridView ID="gvUsers" runat="server"
                        AutoGenerateColumns="false"
                        CssClass="table table-hover align-middle mb-0 users-table"
                        GridLines="None"
                        DataKeyNames="Id"
                        OnRowCommand="gvUsers_RowCommand"
                        EmptyDataText="No users found."
                        ShowHeaderWhenEmpty="true">

                        <Columns>
                            <asp:BoundField DataField="Email" HeaderText="Email" />
                            <asp:BoundField DataField="FirstName" HeaderText="First Name" />
                            <asp:BoundField DataField="LastName" HeaderText="Last Name" />
                            <asp:BoundField DataField="Role" HeaderText="Role" />

                            <asp:TemplateField HeaderText="Action">
                                <ItemStyle Width="150px" />
                                <ItemTemplate>
                                     <div class="d-flex gap-2">
                                        <%-- Hide both buttons for SuperAdmin --%>
                                        <asp:PlaceHolder ID="phUserActions" runat="server"
                                            Visible='<%# !(bool)Eval("IsSuperAdmin") %>'>

                                            <%-- Edit button --%>
                                            <asp:LinkButton ID="btnEdit" runat="server"
                                                CommandName="EditUser"
                                                CommandArgument='<%# Eval("Id") %>'
                                                CssClass="btn btn-sm btn-outline-primary"
                                                ToolTip="Edit User">
                                                <i class="bi bi-pencil-square"></i>
                                            </asp:LinkButton>

                                            <%-- Delete button: hide for the currently logged-in user --%>
                                            <asp:LinkButton ID="btnDelete" runat="server"
                                                CommandName="DeleteUser"
                                                CommandArgument='<%# Eval("Id") %>'
                                                CssClass="btn btn-sm btn-outline-danger"
                                                ToolTip="Delete User"
                                                Visible='<%# Convert.ToString(Eval("Id")) != User.Identity.GetUserId() %>'
                                                OnClientClick="return confirm('Are you sure you want to delete this user?');">
                                                <i class="bi bi-trash"></i>
                                            </asp:LinkButton>

                                        </asp:PlaceHolder>
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>

                    </asp:GridView>

                </div>
            </div>
        </div>

    </div>

    <!-- Create / Edit User Modal -->
    <div class="modal fade" id="userModal" tabindex="-1"
        aria-labelledby="userModalLabel" aria-hidden="true">

        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">

                <div class="modal-header">
                    <h5 class="modal-title" id="userModalLabel">
                        <asp:Literal ID="litModalTitle" runat="server"
                            Text="Create User" />
                    </h5>

                    <button type="button" class="btn-close"
                        data-bs-dismiss="modal" aria-label="Close">
                    </button>
                </div>

                <div class="modal-body">

                    <asp:HiddenField ID="hfUserId" runat="server" />

                    <!-- Email -->
                    <div class="mb-3">
                        <asp:Label ID="lblEmail" runat="server"
                            Text="Email Address"
                            AssociatedControlID="txtEmail"
                            CssClass="form-label" />

                        <asp:TextBox ID="txtEmail" runat="server"
                            CssClass="form-control"
                            TextMode="Email"
                            MaxLength="256"
                            placeholder="Enter email address" />

                        <asp:RequiredFieldValidator ID="rfvEmail" runat="server"
                            ControlToValidate="txtEmail"
                            ErrorMessage="Email address is required."
                            CssClass="text-danger small"
                            Display="Dynamic"
                            ValidationGroup="UserValidation" />

                        <asp:RegularExpressionValidator ID="revEmail" runat="server"
                            ControlToValidate="txtEmail"
                            ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                            ErrorMessage="Enter a valid email address."
                            CssClass="text-danger small"
                            Display="Dynamic"
                            ValidationGroup="UserValidation" />
                    </div>

                    <!-- First Name -->
                    <div class="mb-3">
                        <asp:Label ID="lblFirstName" runat="server"
                            Text="First Name"
                            AssociatedControlID="txtFirstName"
                            CssClass="form-label" />

                        <asp:TextBox ID="txtFirstName" runat="server"
                            CssClass="form-control"
                            MaxLength="100"
                            placeholder="Enter first name" />

                        <asp:RequiredFieldValidator ID="rfvFirstName" runat="server"
                            ControlToValidate="txtFirstName"
                            ErrorMessage="First name is required."
                            CssClass="text-danger small"
                            Display="Dynamic"
                            ValidationGroup="UserValidation" />
                    </div>

                    <!-- Last Name -->
                    <div class="mb-3">
                        <asp:Label ID="lblLastName" runat="server"
                            Text="Last Name"
                            AssociatedControlID="txtLastName"
                            CssClass="form-label" />

                        <asp:TextBox ID="txtLastName" runat="server"
                            CssClass="form-control"
                            MaxLength="100"
                            placeholder="Enter last name" />

                        <asp:RequiredFieldValidator ID="rfvLastName" runat="server"
                            ControlToValidate="txtLastName"
                            ErrorMessage="Last name is required."
                            CssClass="text-danger small"
                            Display="Dynamic"
                            ValidationGroup="UserValidation" />
                    </div>

                    <!-- Role -->
                    <div class="mb-3">
                        <asp:Label ID="lblRole" runat="server"
                            Text="Role"
                            AssociatedControlID="ddlRole"
                            CssClass="form-label" />

                        <asp:DropDownList ID="ddlRole" runat="server"
                            CssClass="form-select" />
                    </div>

                    <!-- Temporary Password -->
                    <asp:Panel ID="pnlPassword" runat="server">
                        <div class="mb-3">
                            <asp:Label ID="lblPassword" runat="server"
                                Text="Temporary Password"
                                AssociatedControlID="txtTemporaryPassword"
                                CssClass="form-label" />

                            <asp:TextBox ID="txtTemporaryPassword" runat="server"
                                CssClass="form-control"
                                TextMode="Password"
                                MaxLength="100"
                                autocomplete="new-password"
                                placeholder="Enter temporary password" />

                            <asp:RequiredFieldValidator ID="rfvPassword" runat="server"
                                ControlToValidate="txtTemporaryPassword"
                                ErrorMessage="Temporary password is required."
                                CssClass="text-danger small"
                                Display="Dynamic"
                                ValidationGroup="UserValidation" />

                            <small class="text-muted">
                                The password must meet your application's Identity password policy.
                            </small>
                        </div>
                    </asp:Panel>

                    <asp:Label ID="lblModalError" runat="server"
                        CssClass="text-danger small" />

                </div>

                <div class="modal-footer">
                    <button type="button" class="btn btn-light"
                        data-bs-dismiss="modal">
                        Cancel
                    </button>

                    <asp:Button ID="btnSaveUser" runat="server"
                        Text="Create User"
                        CssClass="btn btn-primary"
                        ValidationGroup="UserValidation"
                        OnClick="btnSaveUser_Click" />
                </div>

            </div>
        </div>
    </div>

    <script type="text/javascript">
        function showUserModal() {
            var modalElement = document.getElementById('userModal');
        
            if (modalElement && typeof bootstrap !== 'undefined') {
                bootstrap.Modal.getOrCreateInstance(modalElement).show();
            }
        }
    </script>

</asp:Content>
