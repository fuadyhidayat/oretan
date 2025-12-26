# Oretan

A minimalist, fast notepad web application inspired by notepad.cc, built with Blazor Web App, .NET 10, and C# 14.

## Features

- 🚀 **Instant Note Creation**: Visit the home page and get automatically redirected to a unique note URL
- 🔗 **Custom URLs**: Create notes with custom URLs like `oretan.com/my-note`
- 💾 **Auto-save**: Notes are automatically saved as you type (1-second debounce)
- 🗄️ **SQLite Database**: Primary storage using Entity Framework Core
- ⚡ **Redis Caching**: Optional Redis support for improved read performance
- 📱 **Responsive Design**: Clean, full-screen editor interface
- 🌐 **Cloud-Ready**: Configured for deployment to Azure, AWS, or GCP

## Screenshots

### Empty Note
![Empty Note](https://github.com/user-attachments/assets/e6e125a0-7803-4822-8063-8f85ef46d706)

### Note with Content
![Note with Content](https://github.com/user-attachments/assets/323f02b1-0852-4480-99a2-ab425cdc5134)

### Saved Note
![Saved Note](https://github.com/user-attachments/assets/6510a794-5471-4854-ab60-1d5f67307427)

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- (Optional) Redis server for caching

### Installation

1. Clone the repository:
```bash
git clone https://github.com/fuadyhidayat/oretan.git
cd oretan
```

2. Navigate to the project directory:
```bash
cd Oretan
```

3. Run the application:
```bash
dotnet run
```

4. Open your browser and navigate to `http://localhost:5000`

### Configuration

The application can be configured through `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=oretan.db",
    "Redis": ""
  }
}
```

- **DefaultConnection**: SQLite database file path
- **Redis**: Redis connection string (optional, leave empty to run without Redis)

## How It Works

1. **Visit Home Page**: Navigate to the root URL (e.g., `oretan.com`)
2. **Auto-Generated URL**: The app automatically generates a unique 8-character ID and redirects you (e.g., `oretan.com/abc123xy`)
3. **Custom URLs**: Alternatively, visit any custom URL directly (e.g., `oretan.com/my-shopping-list`)
4. **Start Typing**: Simply start typing your note
5. **Auto-Save**: Your note is automatically saved 1 second after you stop typing
6. **Share**: Share the URL with anyone who needs access to the note

## Technology Stack

- **Framework**: Blazor Web App (.NET 10)
- **Language**: C# 14
- **Database**: SQLite with Entity Framework Core 10
- **Caching**: Redis (optional) with StackExchange.Redis
- **Rendering**: Interactive Server-Side Rendering
- **Styling**: Custom CSS with full-screen textarea layout

## Project Structure

```
Oretan/
├── Components/
│   ├── Layout/          # Layout components
│   └── Pages/           # Razor pages (Home, NotePage)
├── Data/                # Database context
├── Models/              # Entity models (Note)
├── Services/            # Business logic (NoteService, CacheService)
├── wwwroot/             # Static files (CSS, JS)
└── Program.cs           # Application startup
```

## Deployment

### Azure App Service

1. Create an Azure App Service for .NET 10
2. Configure connection strings in Azure Portal
3. Deploy using:
```bash
dotnet publish -c Release
```

### AWS Elastic Beanstalk

1. Create a .NET environment
2. Package the application:
```bash
dotnet publish -c Release -o ./publish
```
3. Deploy the `publish` folder

### Google Cloud Run

1. Create a `Dockerfile`:
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY publish/ .
ENTRYPOINT ["dotnet", "Oretan.dll"]
```
2. Build and deploy:
```bash
gcloud run deploy oretan --source .
```

### Redis Configuration (Optional)

For production deployments with Redis:

1. Set up a Redis instance (Azure Cache for Redis, AWS ElastiCache, etc.)
2. Update `appsettings.json` or environment variable:
```json
{
  "ConnectionStrings": {
    "Redis": "your-redis-connection-string"
  }
}
```

## Development

### Build
```bash
dotnet build
```

### Run with Watch
```bash
dotnet watch run
```

### Database Migrations

The application uses `EnsureCreated()` for simplicity. For production, consider using migrations:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## License

MIT License - See LICENSE file for details

## Acknowledgments

Inspired by [notepad.cc](https://notepad.cc) and [notepad.pw](https://notepad.pw)
