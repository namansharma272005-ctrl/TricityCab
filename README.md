# TricityCab – Cab Booking Website

TricityCab is a full-stack cab booking web application built using ASP.NET Core MVC. It allows customers to browse available routes and book rides, while owners manage routes and bookings through a dedicated dashboard.

## Features

### Customer Features
- Customer registration and login
- Browse available cab routes
- Book a cab for a selected route
- View booking details and booking status
- Manage account settings

### Owner Features
- Dedicated owner dashboard
- Add, edit and delete cab routes
- View customer bookings
- Confirm pending bookings
- Monitor booking statistics and revenue

## Technology Stack

- C#
- ASP.NET Core MVC (.NET 8)
- Entity Framework Core
- SQL Server LocalDB
- ASP.NET Core Identity
- HTML, CSS, JavaScript
- Bootstrap
- Razor Views

## Project Structure

- Controllers – Application controllers
- Models – Database models
- Data – Database context
- Migrations – Entity Framework migrations
- Views – Razor UI pages
- Security – Authentication and role management
- wwwroot – CSS, JavaScript and static assets

## Getting Started

### Prerequisites

- Visual Studio 2022
- .NET 8 SDK
- SQL Server LocalDB

### Installation

1. Clone the repository:

   `git clone https://github.com/namansharma272005-ctrl/TricityCab.git`

2. Open `TricityCab.sln` in Visual Studio 2022.

3. Restore NuGet packages.

4. Configure owner credentials using .NET User Secrets:

   `dotnet user-secrets set "OwnerAccount:Email" "your-email@example.com"`

   `dotnet user-secrets set "OwnerAccount:Password" "YourStrongPassword123"`

   Use your own credentials. Never publish passwords in GitHub.

5. Apply database migrations in Visual Studio Package Manager Console:

   `Update-Database`

6. Run the application.

## Security

- ASP.NET Core Identity authentication
- Role-based authorization for Customers and Owners
- Secure password hashing
- Owner credentials stored using .NET User Secrets

## Future Improvements

- Online payment integration
- Live cab tracking
- Email and SMS notifications
- Cloud deployment

## Author

**Naman Sharma**

B.E. Computer Science and Engineering

GitHub: https://github.com/namansharma272005-ctrl

## Screenshots

### Home Page
![TricityCab Home Page](screenshots/home.png)

### Authentication
![Login Page](screenshots/login.png)

![Registration Page](screenshots/register.png)

### Customer Dashboard
![Customer Dashboard](screenshots/customer-dashboard.png)

![Customer Dashboard Details](screenshots/customer-dashboard-details.png)

![My Bookings](screenshots/my-bookings.png)

### Owner Dashboard
![Owner Home](screenshots/owner-home.png)

![Owner Dashboard](screenshots/owner-dashboard.png)

![Owner Dashboard Details](screenshots/owner-dashboard-details.png)

### Route and Booking Management
![Manage Routes](screenshots/manage-routes.png)

![Owner Bookings](screenshots/owner-bookings.png)
