# BarberShop

## A layered ASP.NET Core Web API for barbershop billing management, authentication, and monthly report generation

![Swagger UI](.github/images/swagger.png)

## Table of Contents

- [Features](#features)
- [Built with](#built-with)
- [Getting started](#getting-started)

## Features

- User registration and login with JWT authentication
- Authenticated user profile management
- Billing CRUD operations
- Billing listing with filtering, sorting, and pagination
- Monthly Excel report generation for billings
- Monthly PDF report generation for billings
- Swagger UI for quick API exploration
- Unit and integration test coverage

## Built with

![.NET][badge-dot-net]
![Windows][badge-windows]
![Visual Studio][badge-visual-studio]
![MySQL][badge-mysql]
![Swagger][badge-swagger]
![Docker][badge-docker]

## Getting started

To run the application locally or with Docker, follow the steps below.

### Requirements

- Visual Studio 2022+ or Visual Studio Code
- Windows, Linux, or macOS with [.NET SDK 8][dot-net-sdk]
- MySQL Server for local database usage, or Docker for containerized execution

### Installation

1. Clone the repository:

   ```sh
   git clone https://github.com/LucasFdCosta/BarberShop.git
   cd BarberShop
   ```

2. Restore and build the solution:

   ```sh
   dotnet restore BarberShop.sln
   dotnet build BarberShop.sln
   ```

### Running locally

For local execution and debugging, the API reads sensitive configuration from `dotnet user-secrets`.

1. Configure the required secrets for the API project:

   ```sh
   dotnet user-secrets set --project src/BarberShop.API "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=barbershop;User=your-user;Password=your-password;"
   dotnet user-secrets set --project src/BarberShop.API "Settings:Jwt:SigningKey" "your-development-jwt-signing-key"
   ```

2. Run the API:

   ```sh
   dotnet run --project src/BarberShop.API
   ```

3. Open Swagger in the browser:

   ```text
   https://localhost:7177/swagger
   ```

### Running with Docker

For Docker Compose, the API and MySQL containers read configuration from a local `.env` file.

1. Create your environment file from the example:

   ```sh
   copy .env.example .env
   ```

   On Linux/macOS, use:

   ```sh
   cp .env.example .env
   ```

2. Update `.env` with your values. The compose setup expects:

   - `CONNECTION_STRING`
   - `JWT_KEY`
   - `DB_NAME`
   - `DB_USER`
   - `DB_USER_PASSWORD`
   - `DB_ROOT_PASSWORD`

3. Start the containers:

   ```sh
   docker compose up --build
   ```

The containerized app exposes ports `8080` and `8081`, and MySQL is exposed on `3306`.

### Tests

Run the automated tests when needed:

   ```sh
   dotnet test BarberShop.sln
   ```

<!-- Links -->

[dot-net-sdk]: https://dotnet.microsoft.com/en-us/download/dotnet/8.0

<!-- Badges -->

[badge-dot-net]: https://img.shields.io/badge/.NET-512BD4?logo=dotnet&logoColor=fff&style=for-the-badge
[badge-windows]: https://img.shields.io/badge/Windows-0078D4?logo=windows&logoColor=fff&style=for-the-badge
[badge-visual-studio]: https://img.shields.io/badge/Visual%20Studio-5C2D91?logo=visualstudio&logoColor=fff&style=for-the-badge
[badge-mysql]: https://img.shields.io/badge/MySQL-4479A1?logo=mysql&logoColor=fff&style=for-the-badge
[badge-swagger]: https://img.shields.io/badge/Swagger-85EA2D?logo=swagger&logoColor=000&style=for-the-badge
[badge-docker]: https://img.shields.io/badge/Docker-2496ED?logo=docker&logoColor=fff&style=for-the-badge
