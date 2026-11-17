
<%@ Page Title="About Us" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="OnlineShoppingCentreWebForm.About" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        .about-page {
            overflow: hidden;
            color: #252b36;
        }

        .about-hero {
            background: linear-gradient(135deg, #110b47, #343b9c);
            color: white;
            padding: 90px 20px;
            text-align: center;
            border-radius: 0 0 25px 25px;
        }

        .about-hero h1 {
            font-size: clamp(30px, 5vw, 48px);
            font-weight: 800;
            margin-bottom: 18px;
        }

        .about-hero p {
            max-width: 650px;
            margin: auto;
            font-size: 16px;
            line-height: 1.8;
            color: #e2e4ff;
        }

        .about-section {
            padding: 65px 15px;
        }

        .about-section-title {
            font-size: 30px;
            font-weight: 750;
            margin-bottom: 18px;
            color: #110b47;
        }

        .about-description {
            color: #6b7280;
            line-height: 1.9;
            font-size: 15px;
        }

        .about-feature {
            height: 100%;
            padding: 28px 20px;
            border: 1px solid #eceef1;
            border-radius: 14px;
            background: white;
            text-align: center;
            transition: transform .2s ease, box-shadow .2s ease;
        }

        .about-feature:hover {
            transform: translateY(-5px);
            box-shadow: 0 8px 25px rgba(0,0,0,.07);
        }

        .about-feature-icon {
            width: 55px;
            height: 55px;
            margin: 0 auto 18px;
            display: flex;
            align-items: center;
            justify-content: center;
            border-radius: 14px;
            background: #eef0ff;
            color: #343b9c;
            font-size: 25px;
        }

        .about-feature h4 {
            font-size: 17px;
            font-weight: 700;
            margin-bottom: 12px;
        }

        .about-feature p {
            color: #777;
            font-size: 14px;
            line-height: 1.7;
            margin: 0;
        }

        .about-highlight {
            background: #f7f8fc;
            padding: 55px 20px;
            border-radius: 18px;
        }

        .about-highlight h2 {
            font-weight: 750;
            color: #110b47;
        }

        .about-cta {
            background: #110b47;
            color: white;
            padding: 55px 20px;
            text-align: center;
            border-radius: 18px;
        }

        .about-cta h2 {
            font-weight: 750;
            margin-bottom: 15px;
        }

        .about-cta p {
            color: #d8d9ee;
            margin-bottom: 25px;
        }

        .about-cta .btn {
            background: white;
            color: #110b47;
            font-weight: 600;
            padding: 12px 28px;
            border-radius: 8px;
        }

        .about-cta .btn:hover {
            background: #eef0ff;
        }

        @media (max-width: 767px) {
            .about-hero {
                padding: 65px 18px;
            }

            .about-section {
                padding: 40px 12px;
            }

            .about-section-title {
                font-size: 25px;
            }

            .about-feature {
                padding: 23px 16px;
            }

            .about-highlight {
                padding: 35px 18px;
            }
        }
    </style>

    <main class="about-page">

        <!-- Hero Section -->
        <section class="about-hero">
            <div class="container">
                <h1>About Our Shopping Centre</h1>

                <p>
                    Welcome to our online shopping centre, where convenience,
                    quality and customer satisfaction come together.
                    Discover products you love and enjoy a simple shopping experience.
                </p>
            </div>
        </section>

        <!-- Introduction -->
        <section class="about-section">
            <div class="container">
                <div class="row align-items-center g-4">

                    <div class="col-lg-6">
                        <h2 class="about-section-title">
                            Who We Are
                        </h2>

                        <p class="about-description">
                            We are an online shopping platform designed to make
                            shopping easier and more convenient. Our goal is to
                            provide customers with an accessible place to explore
                            different products and enjoy a smooth online shopping
                            experience.
                        </p>

                        <p class="about-description">
                            From browsing products to placing orders, we aim to
                            make every step simple, reliable and user-friendly.
                            Customer satisfaction is at the heart of what we do.
                        </p>
                    </div>

                    <div class="col-lg-6">
                        <div class="about-highlight">
                            <h2>Our Mission</h2>

                            <p class="about-description mb-0">
                                Our mission is to make online shopping accessible,
                                convenient and enjoyable by offering a user-friendly
                                platform where customers can discover and purchase
                                products with confidence.
                            </p>
                        </div>
                    </div>

                </div>
            </div>
        </section>

        <!-- Why Choose Us -->
        <section class="about-section bg-light">
            <div class="container">

                <div class="text-center mb-5">
                    <h2 class="about-section-title">
                        Why Choose Us?
                    </h2>

                    <p class="about-description">
                        We focus on making your shopping experience better.
                    </p>
                </div>

                <div class="row g-4">

                    <div class="col-12 col-sm-6 col-lg-3">
                        <div class="about-feature">
                            <div class="about-feature-icon">
                                <i class="bi bi-bag-check"></i>
                            </div>

                            <h4>Easy Shopping</h4>

                            <p>
                                Browse products and place orders through
                                a simple and convenient platform.
                            </p>
                        </div>
                    </div>

                    <div class="col-12 col-sm-6 col-lg-3">
                        <div class="about-feature">
                            <div class="about-feature-icon">
                                <i class="bi bi-shield-check"></i>
                            </div>

                            <h4>Secure Experience</h4>

                            <p>
                                We aim to provide a reliable shopping
                                experience and protect customer information.
                            </p>
                        </div>
                    </div>

                    <div class="col-12 col-sm-6 col-lg-3">
                        <div class="about-feature">
                            <div class="about-feature-icon">
                                <i class="bi bi-grid"></i>
                            </div>

                            <h4>Product Variety</h4>

                            <p>
                                Explore different categories and discover
                                products that suit your needs.
                            </p>
                        </div>
                    </div>

                    <div class="col-12 col-sm-6 col-lg-3">
                        <div class="about-feature">
                            <div class="about-feature-icon">
                                <i class="bi bi-heart"></i>
                            </div>

                            <h4>Customer Focus</h4>

                            <p>
                                We strive to make customer satisfaction
                                an important part of every experience.
                            </p>
                        </div>
                    </div>

                </div>
            </div>
        </section>

        <!-- Closing Section -->
        <section class="about-section">
            <div class="container">
                <div class="about-cta">

                    <h2>Start Shopping With Us</h2>

                    <p>
                        Explore our collection and discover a more convenient
                        way to shop online.
                    </p>

                    <a href="Products.aspx" class="btn">
                        Explore Products
                        <i class="bi bi-arrow-right ms-2"></i>
                    </a>

                </div>
            </div>
        </section>

    </main>

</asp:Content>
