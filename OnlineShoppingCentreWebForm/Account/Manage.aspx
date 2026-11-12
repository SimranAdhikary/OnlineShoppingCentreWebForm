<%@ Page Title="Manage Account" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Manage.aspx.cs" Inherits="OnlineShoppingCentreWebForm.Account.Manage" %>

<%@ Register Src="~/Account/OpenAuthProviders.ascx" TagPrefix="uc" TagName="OpenAuthProviders" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <main aria-labelledby="title">
        <div class="profile-page">
        
            <div class="profile-page-header">
                <div>
                    <h2>My Profile</h2>
                    <p>Manage your personal information and account security.</p>
                </div>
            </div>
        
            <%-- Personal Details --%>
            <section class="profile-card">
        
                <div class="profile-card-header">
                    <div>
                        <h4>Personal Details</h4>
                        <p>View and update your personal information.</p>
                    </div>
        
                    <asp:LinkButton ID="btnEditProfile"
                                    runat="server"
                                    CssClass="profile-edit-button"
                                    CausesValidation="false"
                                    OnClick="btnEditProfile_Click"
                                    ToolTip="Edit personal details">
                    
                        <svg xmlns="http://www.w3.org/2000/svg"
                             width="18"
                             height="18"
                             fill="currentColor"
                             viewBox="0 0 16 16"
                             aria-hidden="true">
                            <path d="M12.146.146a.5.5 0 0 1 .708 0l3 3a.5.5 0 0 1 0 .708l-9.5 9.5a.5.5 0 0 1-.168.11l-5 2a.5.5 0 0 1-.65-.65l2-5a.5.5 0 0 1 .11-.168zM11.207 2.5 13.5 4.793 14.5 3.793 12.207 1.5zM12.793 5.5 10.5 3.207l-7.9 7.9-.9 2.293 2.293-.9z"/>
                        </svg>
                    
                    </asp:LinkButton>
                </div>
        
                <asp:Label ID="lblProfileMessage"
                           runat="server"
                           Visible="false"
                           EnableViewState="false"
                           CssClass="profile-success-message" />
        
                <asp:Label ID="lblProfileError"
                           runat="server"
                           Visible="false"
                           EnableViewState="false"
                           CssClass="profile-error-message" />
        
                <div class="row">
        
                    <%-- Username / Email --%>
                    <div class="col-md-6 mb-3">
                        <label class="profile-label">Username / Email Address</label>
        
                        <asp:Label ID="lblProfileEmail"
                                   runat="server"
                                   CssClass="profile-readonly-value" />
                    </div>
        
                    <%-- Role --%>
                    <div class="col-md-6 mb-3">
                        <label class="profile-label">Role</label>
        
                        <asp:Label ID="lblProfileRole"
                                   runat="server"
                                   CssClass="profile-readonly-value" />
                    </div>
        
                    <%-- First Name --%>
                    <div class="col-md-6 mb-3">
                        <asp:Label ID="lblFirstName"
                                   runat="server"
                                   AssociatedControlID="txtProfileFirstName"
                                   CssClass="profile-label">
                            First Name
                        </asp:Label>
        
                        <asp:TextBox ID="txtProfileFirstName"
                                     runat="server"
                                     CssClass="form-control profile-input"
                                     MaxLength="50"
                                     Enabled="false" />
        
                        <asp:RequiredFieldValidator
                            ID="rfvProfileFirstName"
                            runat="server"
                            ControlToValidate="txtProfileFirstName"
                            ValidationGroup="ProfileDetails"
                            ErrorMessage="First name is required."
                            CssClass="profile-validation"
                            Display="Dynamic" />
        
                        <asp:RegularExpressionValidator
                            ID="revProfileFirstName"
                            runat="server"
                            ControlToValidate="txtProfileFirstName"
                            ValidationGroup="ProfileDetails"
                            ValidationExpression="^[a-zA-Z][a-zA-Z\s'-]{0,49}$"
                            ErrorMessage="Please enter a valid first name (maximum 50 characters)."
                            CssClass="profile-validation"
                            Display="Dynamic" />
                    </div>
        
                    <%-- Last Name --%>
                    <div class="col-md-6 mb-3">
                        <asp:Label ID="lblLastName"
                                   runat="server"
                                   AssociatedControlID="txtProfileLastName"
                                   CssClass="profile-label">
                            Last Name
                        </asp:Label>
        
                        <asp:TextBox ID="txtProfileLastName"
                                     runat="server"
                                     CssClass="form-control profile-input"
                                     MaxLength="50"
                                     Enabled="false" />
        
                        <asp:RequiredFieldValidator
                            ID="rfvProfileLastName"
                            runat="server"
                            ControlToValidate="txtProfileLastName"
                            ValidationGroup="ProfileDetails"
                            ErrorMessage="Last name is required."
                            CssClass="profile-validation"
                            Display="Dynamic" />
        
                        <asp:RegularExpressionValidator
                            ID="revProfileLastName"
                            runat="server"
                            ControlToValidate="txtProfileLastName"
                            ValidationGroup="ProfileDetails"
                            ValidationExpression="^[a-zA-Z][a-zA-Z\s'-]{0,49}$"
                            ErrorMessage="Please enter a valid last name (maximum 50 characters)."
                            CssClass="profile-validation"
                            Display="Dynamic" />
                    </div>
        
                </div>
        
                <%-- Edit mode buttons --%>
                <asp:Panel ID="pnlProfileActions"
                           runat="server"
                           Visible="false"
                           CssClass="profile-actions">
        
                    <asp:Button ID="btnSaveProfile"
                                runat="server"
                                Text="Save Changes"
                                CssClass="btn profile-primary-button"
                                ValidationGroup="ProfileDetails"
                                OnClick="btnSaveProfile_Click" />
        
                    <asp:Button ID="btnCancelProfile"
                                runat="server"
                                Text="Cancel"
                                CssClass="btn profile-secondary-button"
                                CausesValidation="false"
                                OnClick="btnCancelProfile_Click" />
        
                </asp:Panel>
        
            </section>
        
        
            <%-- Security --%>
            <section class="profile-card">
        
                <div class="profile-card-header">
                    <div>
                        <h4>Security</h4>
                        <p>Update your password to keep your account secure.</p>
                    </div>
                    <div class="profile-section-icon">
                        <svg xmlns="http://www.w3.org/2000/svg"
                              width="19"
                              height="19"
                              fill="currentColor"
                              viewBox="0 0 16 16"
                              aria-hidden="true">
                             <path d="M8 0c-.69 0-1.843.265-2.928.64C3.99 1.014 2.84 1.51 2.15 1.85a.5.5 0 0 0-.28.45v4.27c0 3.2 2.15 6.05 5.88 7.88a.5.5 0 0 0 .5 0c3.73-1.83 5.88-4.68 5.88-7.88V2.3a.5.5 0 0 0-.28-.45C13.16 1.51 12.01 1.014 10.928.64 9.843.265 8.69 0 8 0"/>
                             <path d="M10.854 5.146a.5.5 0 0 1 0 .708l-3 3a.5.5 0 0 1-.708 0l-1.5-1.5a.5.5 0 1 1 .708-.708L7.5 7.793l2.646-2.647a.5.5 0 0 1 .708 0"/>
                         </svg>
                    </div>
                </div>
        
                <asp:Label ID="lblPasswordMessage"
                           runat="server"
                           Visible="false"
                           EnableViewState="false"
                           CssClass="profile-success-message" />
        
                <asp:Label ID="lblPasswordError"
                           runat="server"
                           Visible="false"
                           EnableViewState="false"
                           CssClass="profile-error-message" />
        
                <%-- Current Password --%>
                <div class="mb-3">
                    <asp:Label ID="lblCurrentPassword"
                               runat="server"
                               AssociatedControlID="txtCurrentPassword"
                               CssClass="profile-label">
                        Current Password
                    </asp:Label>
        
                    <asp:TextBox ID="txtCurrentPassword"
                                 runat="server"
                                 TextMode="Password"
                                 CssClass="form-control profile-input"
                                 MaxLength="100"
                                 autocomplete="current-password" />
        
                    <asp:RequiredFieldValidator
                        ID="rfvCurrentPassword"
                        runat="server"
                        ControlToValidate="txtCurrentPassword"
                        ValidationGroup="PasswordUpdate"
                        ErrorMessage="Current password is required."
                        CssClass="profile-validation"
                        Display="Dynamic" />
                </div>
        
                <%-- New Password --%>
                <div class="mb-3">
                    <asp:Label ID="lblNewPassword"
                               runat="server"
                               AssociatedControlID="txtNewPassword"
                               CssClass="profile-label">
                        New Password
                    </asp:Label>
        
                    <asp:TextBox ID="txtNewPassword"
                                 runat="server"
                                 TextMode="Password"
                                 CssClass="form-control profile-input"
                                 MaxLength="100"
                                 autocomplete="new-password" />
        
                    <asp:RequiredFieldValidator
                        ID="rfvNewPassword"
                        runat="server"
                        ControlToValidate="txtNewPassword"
                        ValidationGroup="PasswordUpdate"
                        ErrorMessage="New password is required."
                        CssClass="profile-validation"
                        Display="Dynamic" />
        
                    <asp:RegularExpressionValidator
                        ID="revNewPassword"
                        runat="server"
                        ControlToValidate="txtNewPassword"
                        ValidationGroup="PasswordUpdate"
                        ValidationExpression="^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,100}$"
                        ErrorMessage="Password must be at least 8 characters and include uppercase, lowercase and a number."
                        CssClass="profile-validation"
                        Display="Dynamic" />
                </div>
        
                <%-- Confirm New Password --%>
                <div class="mb-3">
                    <asp:Label ID="lblConfirmPassword"
                               runat="server"
                               AssociatedControlID="txtConfirmPassword"
                               CssClass="profile-label">
                        Confirm New Password
                    </asp:Label>
        
                    <asp:TextBox ID="txtConfirmPassword"
                                 runat="server"
                                 TextMode="Password"
                                 CssClass="form-control profile-input"
                                 MaxLength="100"
                                 autocomplete="new-password" />
        
                    <asp:RequiredFieldValidator
                        ID="rfvConfirmPassword"
                        runat="server"
                        ControlToValidate="txtConfirmPassword"
                        ValidationGroup="PasswordUpdate"
                        ErrorMessage="Please confirm your new password."
                        CssClass="profile-validation"
                        Display="Dynamic" />
        
                    <asp:CompareValidator
                        ID="cvConfirmPassword"
                        runat="server"
                        ControlToValidate="txtConfirmPassword"
                        ControlToCompare="txtNewPassword"
                        ValidationGroup="PasswordUpdate"
                        Operator="Equal"
                        Type="String"
                        ErrorMessage="Passwords do not match."
                        CssClass="profile-validation"
                        Display="Dynamic" />
                </div>
        
                <p class="profile-security-note">
                    Your new password will be used for future logins.
                    Your current session will remain active.
                </p>
        
                <asp:Button ID="btnUpdatePassword"
                            runat="server"
                            Text="Update Password"
                            CssClass="btn profile-primary-button"
                            ValidationGroup="PasswordUpdate"
                            OnClick="btnUpdatePassword_Click" />
        
            </section>
        
        </div>

    </main>
</asp:Content>
