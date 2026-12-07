# StocksApp

StocksApp is a stock market web application for exploring US-listed stocks, viewing company and price information, and recording buy and sell orders. Stock reference data, quotes, and company profiles are provided by Finnhub. This project records orders; it is not a brokerage and does not execute trades.

## Features

- Browse a configured list of popular US stocks and select a stock to view its details.
- View stock/company details and price quotes from Finnhub.
- Receive live trade-price updates through Finnhub's WebSocket API.
- Submit buy and sell orders with server-side validation.
- Review saved buy and sell orders.
- Export the orders view as a PDF.
- Log application and HTTP request activity with Serilog; optionally send logs to Seq.

## Architecture

The solution is organized into application layers and test projects:

```text
StocksAppSolution.slnx
├── StocksApp.Core                 Domain entities, DTOs, contracts, validation, and stock-order services
├── StocksApp.Infrastructure       Finnhub integrations, repository implementations, and EF Core DbContext
├── StocksApp.UI                   ASP.NET Core MVC application, controllers, Razor views, and static assets
├── StocksApp.ControllerTests      Controller unit tests
├── StocksApp.ServiceTests         Service and Finnhub-related unit tests
└── StocksApp.IntegrationTests     MVC integration tests
```

- **Core** contains order entities, request/response DTOs, service and repository contracts, validation, and the `StocksService` application logic.
- **Infrastructure** implements the Finnhub API integrations and SQL Server-backed order repositories using Entity Framework Core.
- **UI** is the ASP.NET Core MVC presentation layer. Controllers and Razor views handle stock exploration, trades, and order displays. Autofac wires dependencies, while filters and middleware handle validation and exceptions.
- **Tests** cover controllers, services, and HTTP-level application behavior.

## Technology

- .NET 10 / C# and ASP.NET Core MVC with Razor views
- Entity Framework Core 10 and SQL Server
- Finnhub REST API and WebSocket API
- Autofac dependency injection
- Serilog logging, with console and Seq sinks configured
- Rotativa.AspNetCore for PDF output
- xUnit-based unit and integration tests, with Moq and other test utilities

## Prerequisites

- .NET 10 SDK
- A Finnhub API key (needed for Finnhub-backed stock data)
- SQL Server. The default development connection string uses SQL Server LocalDB on Windows; use a SQL Server connection string appropriate for your environment if you are not using LocalDB.
- EF Core CLI (`dotnet-ef`) if you need to create/apply the database schema as described below

## Clone and run

1. Clone the repository and enter its directory:

   ```powershell
   git clone https://github.com/ahmedtahir929/StocksAppSolution-Clean-Architecture.git
   cd StocksAppSolution-Clean-Architecture
   ```

2. Restore the solution:

   ```powershell
   dotnet restore StocksAppSolution.slnx
   ```

3. Configure the Finnhub key using .NET User Secrets (the UI project has User Secrets enabled):

   ```powershell
   dotnet user-secrets set "TradingApiOptions:ApiKey" "YOUR_FINNHUB_API_KEY" --project StocksApp.UI
   ```

   Alternatively, configure `TradingApiOptions:ApiKey` using an environment-specific configuration provider. Do not commit API keys.

4. Configure the database. The default connection in `StocksApp.UI/appsettings.json` points to `(localdb)\MSSQLLocalDB` and a database named `OrdersDB`. Override `ConnectionStrings:DefaultConnection` for your SQL Server instance, for example with the `ConnectionStrings__DefaultConnection` environment variable.

   The repository does not currently include EF Core migrations or create the schema automatically. Before using order persistence, create and apply an initial migration (or provision the equivalent schema yourself). To create a migration with EF Core 10 tooling:

   ```powershell
   dotnet tool install --global dotnet-ef --version 10.0.12
   dotnet ef migrations add InitialCreate --project StocksApp.Infrastructure --startup-project StocksApp.UI --output-dir Migrations
   dotnet ef database update --project StocksApp.Infrastructure --startup-project StocksApp.UI
   ```

   If you create migrations as part of your setup, keep the generated migration files so the schema can be recreated consistently.

5. Run the MVC application:

   ```powershell
   dotnet run --project StocksApp.UI
   ```

   The included `http` launch profile serves the app at `http://localhost:5268` in Development. Open that URL in a browser.

## Run the tests

Run all solution tests with:

```powershell
dotnet test StocksAppSolution.slnx
```

## Configuration notes

- Popular stock symbols and the default order quantity are configured under `TradingOptions` in `StocksApp.UI/appsettings.json`.
- The SQL Server connection is configured as `ConnectionStrings:DefaultConnection`.
- The Finnhub token is used by the browser-side WebSocket connection, so it is visible to clients. Use a token appropriate for client-side exposure and do not commit it.
- Serilog writes to the console and, by default, to Seq at `http://localhost:5341`. Seq is optional unless you want to view logs there.
