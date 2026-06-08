# Medical Insurance Claim Processing System (EliteCare)

This is a comprehensive, enterprise-ready Medical Insurance Claim Processing module built with a Clean Architecture .NET 8 backend and a Blazor WebAssembly frontend.

## Features Completed
- **Module 1**: Policy & Insuree Management (Validation, Storage)
- **Module 2**: Claim Creation & Document Upload
- **Module 3**: Claim Review, Query Workflow, and Decisions
- **Module 4**: Automated Settlements and Reporting Dashboard
- **Module 5**: Comprehensive 100% Unit Test Coverage, Serilog Logging, and Hybrid Database Localization.

## Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (LocalDB or Express)

## How to Run

### 1. Setup the Database
The solution uses Entity Framework Core to manage the SQL database.
1. Open a terminal in the root folder.
2. Navigate to the API project:
   ```bash
   cd MedicalInsuranceClaim.API
   ```
3. Apply the migrations to create the database:
   ```bash
   dotnet ef database update -p ../MedicalInsurance.Infrastructure
   ```

### 2. Run the Backend API
The API handles all business logic, validation, and database operations.
1. From the `MedicalInsuranceClaim.API` folder, start the server:
   ```bash
   dotnet run
   ```
2. The Swagger UI will be available at `https://localhost:7182/swagger`.

### 3. Run the Frontend (Blazor WebAssembly)
The frontend contains the Dashboards, Claim Review, and Claim Creation modules.
1. Open a **new** terminal in the root folder.
2. Navigate to the Blazor project:
   ```bash
   cd MedicalInsurance.Blazor
   ```
3. Start the UI:
   ```bash
   dotnet run
   ```
4. Open the provided `localhost` URL in your browser to access the EliteCare portal.

## Running Unit Tests
This project contains 227 unit tests achieving complete code coverage across the Domain, Application, Infrastructure, and API layers.
To run the tests:
```bash
cd MedicalInsurance.Tests
dotnet test
```

## Localization
This system uses a custom **Hybrid Localizer**. By default, it loads English strings from the `.resx` XML files in the Blazor project. To override any text dynamically without recompiling, simply add a row to the `UIResources` table in the SQL Database!
