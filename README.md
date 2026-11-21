# Online Shopping Centre

An online shopping web application developed using **C# ASP.NET Web Forms** and **.NET Framework 4.8**. The application provides an online platform where customers can browse products, manage shopping carts, place orders, and track their purchases. It also includes an administrative dashboard for managing products, categories, customers, and orders.

## Project Overview

Online Shopping Centre is designed to provide a convenient online shopping experience for customers and a management platform for administrators.

### Main Features

**Customer Features**
- User registration and login with ASP.NET Identity.
- Browse products and product categories.
- Search, filter, and sort products.
- View product details and ratings.
- Add products to the shopping cart and manage quantities.
- Place orders through the checkout process.
- View order history and order details.
- Track order status.
- Receive order-related email notifications.

**Administrator Features**
- Admin dashboard with sales analytics and reports.
- Manage products and product categories.
- Manage customer accounts.
- View and manage customer orders.
- Update order statuses.
- Monitor sales performance and product statistics.

## Technologies Used

| Technology | Purpose |
|---|---|
| C# | Application programming language |
| ASP.NET Web Forms | Web application framework |
| .NET Framework 4.8 | Application runtime |
| Entity Framework 6 | Object-relational mapping (ORM) |
| ASP.NET Identity 2 | User authentication and authorization |
| SQL Server LocalDB | Database management |
| HTML5 & CSS3 | Front-end structure and styling |
| Bootstrap 5 | Responsive UI framework |
| JavaScript | Client-side functionality |
| Bootstrap Icons | Interface icons |
| Autofac | Dependency injection |
| Brevo API | Email notification service |
| Visual Studio | Development environment |

## Local Setup Guide

Follow the steps below to download, configure, and run the project on your local machine.

### 1. Prerequisites

Make sure the following software is installed:

- [Visual Studio](https://visualstudio.microsoft.com/) with the **ASP.NET and web development** workload.
- [.NET Framework 4.8 Developer Pack](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net48).
- [SQL Server Express LocalDB](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb).

### 2. Clone the Repository

Clone the repository using Git:

```bash
git clone https://github.com/YOUR-USERNAME/OnlineShoppingCentreWebForm.git
```

Alternatively, download the repository as a ZIP file and extract it to your preferred directory.

### 3. Open the Project

1. Navigate to the extracted project directory.
2. Open `OnlineShoppingCentreWebForm.sln` using Visual Studio.
3. Allow Visual Studio to restore the required NuGet packages.
4. Wait for package restoration to complete.

### 4. Configure the Brevo API

The project uses the Brevo API to send email notifications, including order-related emails.

A template configuration file named `Web.secrets.config.example` is provided in the **root directory** of the project.

Rename this file to:

```text
Web.secrets.config
```

Open the renamed file and replace the placeholder values with your actual Brevo credentials:

```xml
<appSettings>
    <add key="BrevoApiKey" value="YOUR-BREVO-API-KEY" />

    <add key="BrevoSenderEmail"
         value="YOUR-SENDER-EMAIL-ADDRESS" />

    <add key="BrevoSenderName"
         value="Online Shopping Centre" />
</appSettings>
```

**How to obtain your Brevo API key:**

1. Visit the [Brevo Developer Documentation](https://developers.brevo.com/).
2. Sign in to your Brevo account or create a new account.
3. Generate your own API key.
4. Copy the API key into the `BrevoApiKey` setting.
5. Configure your verified sender email address in `BrevoSenderEmail`.
6. Keep `BrevoSenderName` as `Online Shopping Centre`, or change it if required.

> **Important:** Do not share your actual API key or commit `Web.secrets.config` to GitHub. Keep your credentials private. Only the `Web.secrets.config.example` template should be included in the repository.

### 5. Database Configuration

The project already includes a SQL Server database file containing sample data.

You can find it in:

```text
App_Data/
└── OSCWebFormDB_AppData.mdf
```

The database contains dummy data for testing the application's functionality, including a preconfigured administrator account.

The project uses SQL Server LocalDB with the following connection string in `Web.config`:

```xml
<connectionStrings>
    <add name="DefaultConnection"
         connectionString="Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\OSCWebFormDB_AppData.mdf;Initial Catalog=OSCWebFormDB_AppData;Integrated Security=True;MultipleActiveResultSets=True"
         providerName="System.Data.SqlClient" />
</connectionStrings>
```

The `|DataDirectory|` placeholder automatically resolves to the application's `App_Data` directory.

**No manual database creation or connection-string changes should be necessary** when the project is extracted and run on a computer with SQL Server LocalDB installed.

> **Note:** Ensure that the application has permission to access and write to the `App_Data` folder. Avoid opening the same MDF file through multiple LocalDB or SQL Server instances simultaneously.

### 6. Default Administrator Account

The included database contains a sample administrator account that you can use to access the administration dashboard.

| Field | Value |
|---|---|
| Username / Email | `appadmin@shoppingcentre.com` |
| Password | `Password@123` |
| Role | Admin |

**Important:** These are demonstration credentials intended for local testing. Change the administrator password before using the application in any real environment. Do not use the sample credentials for a publicly accessible deployment.

### 7. Build and Run the Application

After completing the configuration:

1. Open the solution in Visual Studio.
2. Right-click the `OnlineShoppingCentreWebForm` project in Solution Explorer.
3. Select **Set as Startup Project**.
4. Build the solution using `Build → Build Solution` or press `Ctrl + Shift + B`.
5. Press `F5` to run the application with debugging, or `Ctrl + F5` to run without debugging.

Visual Studio will launch the application using IIS Express in your default browser.

You can now log in using the sample administrator credentials or register a new customer account.

## Project Structure

A simplified overview of the project structure:

```text
OnlineShoppingCentreWebForm/
│
├── Account/                 # User authentication and account pages
├── Admin/                   # Administrator dashboard and management pages
├── App_Data/                # SQL Server MDF database
├── Content/                 # CSS stylesheets
├── Helpers/                 # Application helper classes
├── Models/                  # Entity Framework models
├── Repositories/            # Repository and data access implementations
├── Scripts/                 # JavaScript and front-end libraries
│
├── Web.config               # Application configuration
├── Web.secrets.config.example # Example secret configuration
├── Global.asax              # Application lifecycle configuration
├── Site.Master              # Main master page
└── OnlineShoppingCentreWebForm.sln
```

## Notes

- The application is developed using ASP.NET Web Forms and .NET Framework 4.8.
- SQL Server LocalDB is used for local database access.
- The included MDF database contains sample data for demonstration and testing.
- A valid Brevo API key and sender email address are required for email notifications to work.
- Keep your API credentials private and never commit real secrets to the repository.
- The sample administrator account is intended for development and demonstration purposes only.

## License

This project is developed for educational and academic purposes.
