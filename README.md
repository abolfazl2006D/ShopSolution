# ShopSolution – E-Commerce Platform

ShopSolution is a web-based e-commerce application built with **ASP.NET Core 9** using a **Three-Layer Architecture**. It provides essential online shopping features, including product management, shopping cart, order processing, user accounts, and wallet management.

## 🚀 Features

- User Registration, Login, and Account Management
- Product and Category Management
- Product Details and Reviews
- Shopping Cart
- Order Placement and Order History
- Coupon Management
- User Wallet and Balance Management
- Admin Dashboard
- User and Order Management
- Product Image Upload

## 🏗️ Project Architecture

The project follows a Three-Layer Architecture:

- **Shop.Domain:** Core entities, enums, and repository interfaces.
- **Shop.Infrastructure:** Database context, repositories, Entity Framework configurations, migrations, and services.
- **Shop.Web:** ASP.NET Core MVC application, controllers, views, and admin area.

## 🛠️ Technologies

- C#
- ASP.NET Core 9
- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- HTML
- CSS
- JavaScript
- Bootstrap

## 📂 Project Structure

```text
ShopSolution/
│
├── Shop.Domain/
│   ├── Common/
│   ├── Entities/
│   ├── Enums/
│   └── Interfaces/
│
├── Shop.Infrastructure/
│   ├── Migrations/
│   ├── Persistence/
│   ├── Repositories/
│   ├── Seed/
│   └── Services/
│
├── Shop.Web/
│   ├── Areas/
│   ├── Controllers/
│   ├── Models/
│   ├── Views/
│   └── wwwroot/
│
└── ShopSolution.slnx
```

## ⚙️ Getting Started

1. Clone the repository:

   ```bash
   git clone https://github.com/abolfazl2006D/ShopSolution.git
   ```

2. Open `ShopSolution.slnx` in Visual Studio.

3. Configure your database connection string in `appsettings.json`.

4. Apply Entity Framework Core migrations:

   ```bash
   Update-Database
   ```

5. Build and run the `Shop.Web` project.

## 👨‍💻 Developer

**Abolfazl Delavar**

GitHub: [@abolfazl2006D](https://github.com/abolfazl2006D)
