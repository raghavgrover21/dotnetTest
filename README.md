# GameStore - Clean Architecture with CSV Bulk Upload

A .NET 9 Web API project demonstrating Clean Architecture principles with PostgreSQL database and CSV bulk upload functionality.

## 🏗️ Project Structure

```
dotnetTest/
├── GameStore.Domain/           # Core business entities and interfaces
│   ├── Game.cs
│   ├── GameCsvRecord.cs
│   └── IGameRepository.cs
├── GameStore.Application/      # Business logic and DTOs
│   ├── GameDto.cs
│   └── Services/
│       ├── GameService.cs
│       └── CsvParserService.cs
├── GameStore.Infrastructure/   # Data access and EF Core
│   ├── Data/
│   │   └── GameStoreDbContext.cs
│   ├── Repositories/
│   │   └── GameRepository.cs
│   └── Migrations/
└── GameStore.Web/              # API endpoints and configuration
    ├── Program.cs
    ├── appsettings.json
    ├── requests.http          # API test file
    └── games.csv              # Sample CSV data
```

## 🚀 Getting Started

### Prerequisites

- .NET 9 SDK
- PostgreSQL 12+
- Visual Studio Code (with REST Client extension) or curl

### Setup

1. **Clone the repository**
   ```bash
   git clone <your-repo-url>
   cd dotnetTest
   ```

2. **Update Database Connection String**
   
   Edit `GameStore.Web/appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Port=5432;Database=test;Username=postgres;Password=your_password"
     }
   }
   ```

3. **Restore Dependencies**
   ```bash
   dotnet restore
   ```

4. **Build the Solution**
   ```bash
   dotnet build
   ```

5. **Run the Application** (migrations run automatically)
   ```bash
   cd GameStore.Web
   dotnet run
   ```

   The API will be available at: `http://localhost:5164`

## 📡 API Endpoints

### Base URL
```
http://localhost:5164
```

### Available Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/` | Get all games |
| GET | `/games/{id}` | Get game by ID |
| POST | `/games/bulk-upload` | Upload CSV file to bulk insert games |
| GET | `/todo` | Sample todo endpoint |

## 🧪 Testing APIs

### Option 1: Using REST Client (VS Code) ⭐ Recommended

1. Install **REST Client** extension in VS Code
2. Open `GameStore.Web/requests.http`
3. Click **"Send Request"** above each endpoint to test

### Option 2: Using curl

```bash
# Get all games
curl http://localhost:5164/

# Get game by ID
curl http://localhost:5164/games/1

# Upload CSV file
curl -X POST http://localhost:5164/games/bulk-upload \
  -F "file=@GameStore.Web/games.csv"

# Todo endpoint
curl http://localhost:5164/todo
```

### Option 3: Using Postman

1. **GET All Games**: `GET http://localhost:5164/`
2. **GET Game by ID**: `GET http://localhost:5164/games/1`
3. **POST CSV Upload**:
   - Method: `POST`
   - URL: `http://localhost:5164/games/bulk-upload`
   - Body → form-data
   - Key: `file` (type: File)
   - Value: Select `GameStore.Web/games.csv`

## 📄 CSV Format

The CSV file should have the following format:

```csv
Title,Genre,Price,ReleaseDate
Elden Ring,Action RPG,61.99,2023-02-10
Hogwarts Legacy,Action RPG,61.99,2023-02-10
Starfield,Science Fiction RPG,62.99,2023-09-06
Baldur's Gate 3,Fantasy RPG,59.99,2023-08-03
```

**Sample CSV included**: `GameStore.Web/games.csv`

**Date Format**: `YYYY-MM-DD` or `DD-MM-YYYY` (both supported)

## 🏛️ Architecture

### Clean Architecture Layers

- **Domain**: Core business entities (`Game`, `GameCsvRecord`) and repository interfaces
- **Application**: Business logic, DTOs (`GameDto`), and service classes
- **Infrastructure**: Database context, repository implementations, EF migrations
- **Web**: API endpoints, dependency injection, configuration

### Technologies

- **.NET 9**: Latest framework
- **PostgreSQL**: Database
- **Entity Framework Core 9**: ORM
- **Npgsql**: PostgreSQL provider
- **Minimal APIs**: Lightweight endpoint routing

### Design Patterns

- Clean Architecture
- Repository Pattern
- Dependency Injection
- Service Layer Pattern

## 🔧 Configuration

### Connection String

Set via `appsettings.json` or environment variable:

**PowerShell:**
```powershell
$env:ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=test;Username=postgres;Password=root"
dotnet run --project GameStore.Web
```

**Bash:**
```bash
export ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=test;Username=postgres;Password=root"
dotnet run --project GameStore.Web
```

## 📦 Dependencies

### GameStore.Web
- `Microsoft.EntityFrameworkCore.Design` (9.0.0)

### GameStore.Infrastructure
- `Microsoft.EntityFrameworkCore` (9.0.0)
- `Npgsql.EntityFrameworkCore.PostgreSQL` (9.0.0)

### GameStore.Application
- `GameStore.Domain` (Project Reference)

### GameStore.Domain
- No external dependencies

## 🛠️ Development Commands

```bash
# Clean build artifacts
dotnet clean

# Restore packages
dotnet restore

# Build solution
dotnet build

# Run application
dotnet run --project GameStore.Web

# Create new migration
dotnet ef migrations add MigrationName -p GameStore.Infrastructure -s GameStore.Web

# Update database
dotnet ef database update -p GameStore.Infrastructure -s GameStore.Web

# Kill running process (Windows Git Bash)
taskkill //IM dotnet.exe //F
```

## 🎯 Features

✅ Clean Architecture pattern  
✅ Repository pattern  
✅ Dependency Injection  
✅ Entity Framework Core with PostgreSQL  
✅ CSV bulk upload with validation  
✅ Async/await throughout  
✅ Minimal API endpoints  
✅ Auto database migrations on startup  
✅ RESTful API design  
✅ Error handling and validation  

## 📂 Key Files

- **`GameStore.Web/requests.http`**: Ready-to-use API requests for testing
- **`GameStore.Web/games.csv`**: Sample CSV file with game data
- **`GameStore.Web/appsettings.json`**: Configuration file with connection string
- **`GameStore.slnx`**: Solution file

## 🐛 Troubleshooting

### Build Issues

```bash
# Delete all build artifacts and rebuild
rm -rf */bin */obj
dotnet clean
dotnet restore
dotnet build
```

### Database Connection Issues

- Ensure PostgreSQL is running on `localhost:5432`
- Verify username/password in `appsettings.json`
- Check if database `test` exists (it will be created automatically if missing)

### Port Already in Use

- Kill existing process: `taskkill //IM dotnet.exe //F`
- Or change port in `GameStore.Web/Properties/launchSettings.json`

## 📝 License

This project is for educational purposes.

---

**Happy Coding! 🚀**
