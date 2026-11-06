# Empório das Festas — Sistema de Gestão e Locação de Buffet (Simple Monolith)

Backend in C# (ASP.NET Core Web API) for managing the rental of buffet items.
This architecture has been simplified to facilitate development, consisting of a single Web API project.

## Prerequisites

- [.NET SDK 10](https://dotnet.microsoft.com/download) (or higher)
- SQL Server (local or remote)

## How to Configure

### 1. Clone the repository

```bash
git clone <repository-url>
cd TCC
```

### 2. Configure the Connection String

Edit the `appsettings.json` file and replace the placeholder values in the `ConnectionStrings` section:

```json
"ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=BuffetRentalDB;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True;"
}
```

### 3. Configure the Administrator Credentials

In the same `appsettings.json` file, you can change the login data that will be tested directly in the `AuthController`:

```json
"AdminCredentials": {
    "Email": "admin@buffet.com",
    "Password": "admin123"
}
```

### 4. Restore packages and build

```bash
dotnet restore
dotnet build
```

### 5. Run the project

```bash
dotnet run
```

The API will be available (usually at `http://localhost:5000` or `https://localhost:5001`) and Swagger at the `/swagger` route.

## Project Structure (Folders)

- **`Controllers/`**: API endpoints that respond to HTTP requests and access the database directly.
- **`Models/`**: Classes representing database tables (Entities) and Enums.
- **`Data/`**: Contains the Entity Framework Core `AppDbContext`.
- **`DTOs/`**: Objects for sending/receiving API data.

## Next Steps (Modeling and Database)

1. **Entities**: Create the classes in `Models/Entities/`.
2. **DbSets**: Add the `DbSet<>` properties in `Data/AppDbContext.cs`.
3. **Migrations**: Run the command to generate the database:
   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```
4. **Implement Controllers**: Fill in the `TODO`s in the files inside the `Controllers/` folder to perform the actual database operations.
