
<%@ Page Title="Register" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="OnlineShoppingCentreWebForm.Account.Register" %>

<asp:Content runat="server" ID="BodyContent" ContentPlaceHolderID="MainContent">

    <div class="register-page">
        <div class="register-container">

            <!-- Registration Header -->
            <div class="text-center register-header">

                <svg xmlns="http://www.w3.org/2000/svg"
                     width="48"
                     height="48"
                     fill="currentColor"
                     viewBox="0 0 16 16"
                     class="text-primary register-icon">

                    <path d="M1 14s-1 0-1-1 1-4 6-4 6 3 6 4-1 1-1 1zm5-6a3 3 0 1 0 0-6 3 3 0 0 0 0 6"/>

                    <path fill-rule="evenodd"
                          d="M13.5 5a.5.5 0 0 1 .5.5V7h1.5a.5.5 0 0 1 0 1H14v1.5a.5.5 0 0 1-1 0V8h-1.5a.5.5 0 0 1 0-1H13V5.5a.5.5 0 0 1 .5-.5"/>
                </svg>

                <h3 class="register-title">Create Account</h3>

                <p class="register-subtitle">
                    Join OnlineShoppingCenter today
                </p>
            </div>

            <!-- Registration Card -->
            <div class="card auth-card shadow">
                <div class="card-body">

                    <asp:ValidationSummary
                        ID="RegisterValidationSummary"
                        runat="server"
                        ValidationGroup="Register"
                        CssClass="text-danger mb-3"
                        HeaderText="Please correct the following errors:" />

                    <asp:Literal
                        runat="server"
                        ID="ErrorMessage" />

                    <!-- First Name and Last Name -->
                    <div class="register-name-row">

                        <div class="register-field">

                            <asp:Label
                                runat="server"
                                AssociatedControlID="FirstName"
                                CssClass="form-label fw-semibold">
                                First Name
                            </asp:Label>

                            <asp:TextBox
                                runat="server"
                                ID="FirstName"
                                CssClass="form-control form-control-lg"
                                placeholder="First Name"
                                autofocus="autofocus" />

                            <asp:RequiredFieldValidator
                                runat="server"
                                ControlToValidate="FirstName"
                                ErrorMessage="First name is required."
                                CssClass="text-danger small"
                                Display="Dynamic"
                                ValidationGroup="Register" />

                        </div>

                        <div class="register-field">

                            <asp:Label
                                runat="server"
                                AssociatedControlID="LastName"
                                CssClass="form-label fw-semibold">
                                Last Name
                            </asp:Label>

                            <asp:TextBox
                                runat="server"
                                ID="LastName"
                                CssClass="form-control form-control-lg"
                                placeholder="Last Name" />

                            <asp:RequiredFieldValidator
                                runat="server"
                                ControlToValidate="LastName"
                                ErrorMessage="Last name is required."
                                CssClass="text-danger small"
                                Display="Dynamic"
                                ValidationGroup="Register" />

                        </div>

                    </div>

                    <!-- Email -->
                    <div class="register-field">

                        <asp:Label
                            runat="server"
                            AssociatedControlID="Email"
                            CssClass="form-label fw-semibold">
                            Email
                        </asp:Label>

                        <asp:TextBox
                            runat="server"
                            ID="Email"
                            TextMode="Email"
                            CssClass="form-control form-control-lg"
                            placeholder="Enter your email" />

                        <asp:RequiredFieldValidator
                            runat="server"
                            ControlToValidate="Email"
                            ErrorMessage="Email is required."
                            CssClass="text-danger small"
                            Display="Dynamic"
                            ValidationGroup="Register" />

                    </div>

                    <!-- Password -->
                    <div class="register-field">

                        <asp:Label
                            runat="server"
                            AssociatedControlID="Password"
                            CssClass="form-label fw-semibold">
                            Password
                        </asp:Label>

                        <asp:TextBox
                            runat="server"
                            ID="Password"
                            TextMode="Password"
                            CssClass="form-control form-control-lg"
                            placeholder="Enter your password" />

                        <asp:RequiredFieldValidator
                            runat="server"
                            ControlToValidate="Password"
                            ErrorMessage="Password is required."
                            CssClass="text-danger small"
                            Display="Dynamic"
                            ValidationGroup="Register" />

                    </div>

                    <!-- Confirm Password -->
                    <div class="register-field register-confirm-field">

                        <asp:Label
                            runat="server"
                            AssociatedControlID="ConfirmPassword"
                            CssClass="form-label fw-semibold">
                            Confirm Password
                        </asp:Label>

                        <asp:TextBox
                            runat="server"
                            ID="ConfirmPassword"
                            TextMode="Password"
                            CssClass="form-control form-control-lg"
                            placeholder="Confirm your password" />

                        <asp:RequiredFieldValidator
                            runat="server"
                            ControlToValidate="ConfirmPassword"
                            ErrorMessage="Please confirm your password."
                            CssClass="text-danger small"
                            Display="Dynamic"
                            ValidationGroup="Register" />

                        <asp:CompareValidator
                            runat="server"
                            ControlToValidate="ConfirmPassword"
                            ControlToCompare="Password"
                            ErrorMessage="Passwords do not match."
                            CssClass="text-danger small"
                            Display="Dynamic"
                            ValidationGroup="Register" />

                    </div>

                    <!-- Create Account Button -->
                    <asp:Button
                        runat="server"
                        ID="CreateAccountButton"
                        OnClick="CreateUser_Click"
                        Text="Create Account"
                        CssClass="btn btn-primary btn-lg w-100 register-submit"
                        ValidationGroup="Register" />

                    <hr class="register-divider" />

                    <!-- Sign In Link -->
                    <p class="text-center register-login-text">
                        Already have an account?

                        <a href="Login.aspx"
                           class="fw-semibold text-decoration-none">
                            Sign in
                        </a>
                    </p>

                </div>
            </div>

        </div>
    </div>

</asp:Content>
