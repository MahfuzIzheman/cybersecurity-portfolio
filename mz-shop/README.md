[All projects](../README.md)

# MZ Shop

**ASP.NET Core MVC · C# · Entity Framework Core · SQL Server**

I built this academic storefront to connect a browser-based shopping flow to a relational database. Customers can register, browse products and submit an order. The application associates orders with users so that an administrator can review the orders in one place.

## Code map

| Area | Start here |
| --- | --- |
| Customer flow | [User controller](Controllers/UserController.cs) and [customer views](Views/User/) |
| Order review | [Admin controller](Controllers/AdminsController.cs) and [order view](Views/Admins/OrderInfo.cshtml) |
| Persistence | [Database context](Models/ApplicationDbContext.cs), [order model](Models/OrderInformation.cs) and [migrations](Migrations/) |
| Application startup | [Program.cs](Program.cs) |

## Build and run locally

Use the .NET 9 SDK and a disposable SQL Server LocalDB instance on Windows. Run the following commands from the `mz-shop` directory.

```powershell
dotnet restore
dotnet build
dotnet tool restore
dotnet ef database update
dotnet run
```

Open the local URL printed by ASP.NET Core and navigate to `/User/Register`. The default LocalDB database is `MZShopPortfolio`. A local environment variable named `ConnectionStrings__Shop` can override this value.

## Scope

This is a local classroom demo. Use fictional sample data only. It does not process payments. Authentication and account management are coursework examples and are unsuitable for a public deployment. In a production version I would use a maintained identity framework and add automated tests for order ownership and validation.

The portfolio copy omits hard-coded demo access, private settings and generated build files. The included front-end libraries retain their license files in [wwwroot/lib](wwwroot/lib/).
