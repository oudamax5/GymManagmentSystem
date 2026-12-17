# Gym Management System (`GymManagmentSystem`)

A full-featured **ASP.NET Core MVC** web application built with a multi-layered architecture (**DAL**, **BLL**, and **PL**) for managing gym operations, members, roles, and real-time notifications.

## Key Features
- **Authentication & Authorization:** User and role management powered by **ASP.NET Core Identity**.
- **Real-Time Updates:** Live notifications and instant state updates using **SignalR** hubs.
- **Validation & Mapping:** Clean request validation with **FluentValidation** and DTO/ViewModel mapping via **AutoMapper**.
- **Structured Logging:** Application logging configured with **Serilog** (`Logs/` directory) for easier diagnostics and monitoring.
- **Media & Assets:** Member photo handling and static assets served via `wwwroot` and `MemberPhoto`.

## Architecture & Tech Stack
- **Framework:** ASP.NET Core MVC (.NET)
- **ORM & Database:** Entity Framework Core with **SQL Server** (`GymDbContext`)
- **Real-Time Communication:** ASP.NET Core SignalR
- **Logging:** Serilog
- **Mapping & Validation:** AutoMapper, FluentValidation
- **Identity:** ASP.NET Core Identity (`ApplicationUser`, `IdentityRole`)
- **Project Structure:**
  - `GymManagmentSystem.DAL` — Data Access Layer (`DbContext`, entities/models, data persistence)
  - `GymManagmentSystem.BLL` — Business Logic / Application layer (`AddApplicationServices()`, domain rules, validators, mapping profiles)
  - `GymManagmentSystem.PL` — Presentation Layer (Controllers, Views, Hubs, DI extensions, `wwwroot`, `Logs`)

## Getting Started

### Prerequisites
- .NET SDK installed
- SQL Server instance (LocalDB, Express, or full SQL Server)

### Setup & Run
1. **Clone the repository:**
   ```bash
   git clone [https://github.com/oudamax5/](https://github.com/oudamax5/)<your-repo-name>.git
   cd <your-repo-name>
