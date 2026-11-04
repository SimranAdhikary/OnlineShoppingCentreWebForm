
<%@ Page Title="Register" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="OnlineShoppingCentreWebForm.Account.Register" %>

<asp:Content runat="server" ID="BodyContent" ContentPlaceHolderID="MainContent">

    <style>
        /* Registration page */
        .register-page {
            min-height: calc(100vh - 60px);
            display: flex;
            justify-content: center;
            align-items: center;
            padding: 50px 20px;
            background: #f4f7ff;
        }

        .register-container {
            width: 100%;
            max-width: 750px;
        }

        /* Header */
        .register-header {
            margin-bottom: 30px;
        }

        .register-icon {
            width: 56px;
            height: 56px;
            margin-bottom: 15px;
            color: #0d6efd;
        }

        .register-title {
            font-size: 2.2rem;
            font-weight: 700;
            margin-bottom: 8px;
            color: #172554;
        }

        .register-subtitle {
            font-size: 1.1rem;
            color: #64748b;
        }

        /* Registration card */
        .auth-card {
            width: 100%;
            border: none;
            border-radius: 18px;
            background: #ffffff;
            box-shadow: 0 12px 35px rgba(15, 23, 42, 0.12);
        }

        .auth-card .card-body {
            padding: 40px;
        }

        /* Name fields */
        .register-name-row {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 24px;
        }

        /* Form fields */
        .register-field {
            margin-bottom: 22px;
        }

        .register-field .form-label {
            display: block;
            margin-bottom: 9px;
            font-size: 1rem;
            color: #172554;
        }

        .register-field .form-control {
            min-height: 52px;
            padding: 12px 16px;
            font-size: 1rem;
            border: 1px solid #cbd5e1;
            border-radius: 9px;
            transition: border-color 0.2s, box-shadow 0.2s;
        }

        .register-field .form-control:focus {
            border-color: #0d6efd;
            box-shadow: 0 0 0 4px rgba(13, 110, 253, 0.12);
        }

        /* Validation messages */
        .register-field .text-danger {
            display: block;
            margin-top: 6px;
        }

        .auth-card .text-danger {
            margin-bottom: 12px;
        }

        /* Submit button */
        .register-submit {
            min-height: 54px;
            margin-top: 5px;
            font-size: 1.1rem;
            font-weight: 600;
            border-radius: 9px;
            background: #0d6efd;
            border-color: #0d6efd;
            transition: background 0.2s, transform 0.2s;
        }

        .register-submit:hover {
            background: #0b5ed7;
            border-color: #0b5ed7;
            transform: translateY(-1px);
        }

        /* Divider and sign-in link */
        .register-divider {
            margin: 28px 0 22px;
            border-color: #e2e8f0;
        }

        .register-login-text {
            margin-bottom: 0;
            font-size: 1rem;
            color: #475569;
        }

        .register-login-text a {
            color: #0d6efd;
        }

        /* Responsive layout */
        @media (max-width: 600px) {
            .register-page {
                padding: 30px 15px;
                align-items: flex-start;
            }

            .auth-card .card-body {
                padding: 24px 20px;
            }

            .register-name-row {
                grid-template-columns: 1fr;
                gap: 0;
            }

            .register-title {
                font-size: 1.8rem;
            }
        }
    </style>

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
