# Employee Management System (ASP.NET Core Identity & JWT)

A secure, structured **ASP.NET Core** backend application for managing employee records, implementing a hybrid authentication architecture that combines **Cookie-based ASP.NET Core Identity** for MVC web views and **stateless JWT Bearer authentication** for RESTful API endpoints.

---

## Key Features

- **Dual Authentication Architecture:**
  - **MVC Session Authentication:** Full registration, login, and logout flows powered by `UserManager` and `SignInManager` using secure authentication cookies.
  - **REST API JWT Authentication:** Stateless token-based login (`POST /api/auth/login`) and protected user profile retrieval (`GET /api/auth/me`) signed with `HMAC-SHA256`.
- **Employee Management (Protected CRUD):**
  - Authorized access (`[Authorize]`) to view, search (by name, email, or department), and add employee records.
  - Optimized read queries using EF Core `.AsNoTracking()`.
- **Security & Validation Best Practices:**
  - CSRF protection on form submissions using `[ValidateAntiForgeryToken]`.
  - Server-side input validation via Data Annotations and dedicated ViewModels (`RegisterViewModel`, `LoginViewModel`).
  - Generic authentication error responses to prevent user enumeration.

---

## Tech Stack

- **Framework:** ASP.NET Core (.NET) — MVC & Web API
- **Authentication & Security:** ASP.NET Core Identity, JWT Bearer (`Microsoft.AspNetCore.Authentication.JwtBearer`)
- **Database & ORM:** Entity Framework Core, SQLite
- **Language:** C#

---

## Project Structure

```text
├── Controllers/
│   ├── AccountController.cs     # MVC Registration, Login & Logout (Cookie Auth)
│   ├── AuthController.cs        # API Login & Current User Claims (JWT Auth)
│   ├── EmployeesController.cs   # Authorized Employee Search & Creation
│   └── HomeController.cs        # Public Views & Error Handling
├── Data/
│   └── ApplicationDbContext.cs  # IdentityDbContext<ApplicationUser> + Employees DbSet
├── Models/                      # Entities & ViewModels
└── Services/                    # JwtTokenService for token generation
