# FinanceGate

Enterprise expense management and financial analytics platform.

## Project Structure

- **FinanceGate.API** - Web API endpoints
- **FinanceGate.Core** - Domain entities and enums
- **FinanceGate.Application** - Business logic and interfaces
- **FinanceGate.Infrastructure** - Data access and external services
- **FinanceGate.Tests.Unit** - Unit tests
- **FinanceGate.Tests.Integration** - Integration tests

## Getting Started

1. Update connection string in appsettings.json
2. Run migrations: `dotnet ef database update`
3. Run the API: `dotnet run --project FinanceGate.API`

## Features

- Multi-company management
- Role-based access control (5 roles)
- Expense tracking (Single, Recurring, Planned, Capital)
- Multi-level approval workflow
- Budget management with alerts
- Document parsing (PDF, Images, Excel)
- Advanced analytics and forecasting
- Multi-currency support
- Report generation (PDF, Excel, CSV, JSON)

## Technologies

- ASP.NET Core 8.0
- Entity Framework Core
- SQL Server
- JWT Authentication
- Background Jobs (Hangfire)
- ML.NET for forecasting

## License

MIT License
