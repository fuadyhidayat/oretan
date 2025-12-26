# Oretan - Project Summary

## Overview
Oretan is a minimalist, fast notepad web application inspired by notepad.cc and notepad.pw, built with modern .NET technologies.

## Technology Stack
- **Framework**: Blazor Web App (.NET 10)
- **Language**: C# 14
- **Primary Database**: SQLite with Entity Framework Core 10.0.0
- **Caching Layer**: Redis (optional) with StackExchange.Redis 2.8.16
- **Rendering Mode**: Interactive Server-Side Rendering

## Architecture

### Data Flow
1. User visits home page → Auto-generated unique 8-character ID → Redirect to note URL
2. User types in textarea → Debounced auto-save (1 second) → Save to SQLite
3. When loading notes → Check Redis cache first → Fallback to SQLite → Cache result

### Components
- **NotePage.razor**: Main note editing page with auto-save functionality
- **Home.razor**: Landing page that generates and redirects to new notes
- **NoteService**: Business logic for creating, updating, and retrieving notes
- **RedisCacheService**: Caching layer for improved read performance
- **ApplicationDbContext**: EF Core database context for SQLite

## Key Features

### 1. Auto-Generated URLs
```
User visits: oretan.com
Redirects to: oretan.com/abc123xy (random 8-char ID)
```

### 2. Custom URLs
```
User can directly visit: oretan.com/my-shopping-list
Creates note at that URL if doesn't exist
```

### 3. Auto-Save with Debounce
- Saves 1 second after user stops typing
- Shows status: "Saving..." → "✓ Saved"
- Prevents excessive database writes

### 4. Data Persistence
- Primary storage: SQLite database file (oretan.db)
- Optional caching: Redis for faster reads
- Graceful degradation: Works without Redis

### 5. Real-Time Feedback
- Save status indicator
- Creation and last updated timestamps
- Note URL display

## Configuration

### appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=oretan.db",
    "Redis": ""
  }
}
```

### Environment Variables
- `ConnectionStrings__DefaultConnection`: SQLite database path
- `ConnectionStrings__Redis`: Redis connection string (optional)

## Deployment Options

### 1. Azure App Service
- Supports .NET 10 runtime
- Optional: Azure Cache for Redis
- Easy deployment via Azure CLI or GitHub Actions

### 2. AWS Elastic Beanstalk
- Supports .NET applications
- Optional: AWS ElastiCache for Redis
- Deployment via EB CLI or AWS Console

### 3. Google Cloud Run
- Containerized deployment
- Optional: Google Cloud Memorystore for Redis
- Serverless, scales to zero

### 4. Docker
- Self-contained deployment
- Can run anywhere with Docker
- Easy local development and testing

## Project Structure
```
oretan/
├── README.md                    # Main documentation
├── DEPLOYMENT.md                # Deployment guide
├── LICENSE                      # MIT License
├── .gitignore                   # Git ignore rules
└── Oretan/                      # Main application
    ├── Components/
    │   ├── App.razor           # Root component
    │   ├── Routes.razor        # Routing configuration
    │   ├── Layout/             # Layout components
    │   └── Pages/              # Razor pages
    │       ├── Home.razor      # Landing page
    │       └── NotePage.razor  # Note editor
    ├── Data/
    │   └── ApplicationDbContext.cs  # EF Core context
    ├── Models/
    │   └── Note.cs             # Note entity
    ├── Services/
    │   ├── ICacheService.cs    # Cache interface
    │   ├── RedisCacheService.cs # Redis implementation
    │   ├── INoteService.cs     # Note service interface
    │   └── NoteService.cs      # Note business logic
    ├── wwwroot/                # Static files
    │   ├── app.css            # Application styles
    │   └── lib/               # Bootstrap
    ├── Program.cs              # Application startup
    ├── appsettings.json        # Configuration
    └── Oretan.csproj           # Project file
```

## Database Schema

### Notes Table
```sql
CREATE TABLE Notes (
    Id TEXT PRIMARY KEY NOT NULL,        -- Note identifier
    Content TEXT NOT NULL,               -- Note content
    CreatedAt DATETIME NOT NULL,         -- Creation timestamp
    UpdatedAt DATETIME NOT NULL          -- Last update timestamp
);
```

## Performance Considerations

### SQLite
- Lightweight, embedded database
- Good for small to medium traffic
- Single file storage
- Automatic WAL mode for better concurrency

### Redis (Optional)
- In-memory caching
- 30-minute TTL per note
- Reduces database reads
- Improves response times

### Auto-Save Debounce
- 1-second delay reduces write operations
- Prevents database overload
- Better user experience

## Security Features

### Built-in Security
- HTTPS support (production)
- Anti-forgery tokens
- XSS protection via Blazor
- SQL injection protection via EF Core

### Recommended Additions
- Rate limiting (not implemented)
- Content size limits (not implemented)
- Captcha for abuse prevention (not implemented)

## Future Enhancements

### Potential Features
1. **Note Expiration**: Auto-delete notes after X days of inactivity
2. **Password Protection**: Optional password for private notes
3. **Markdown Support**: Rich text editing with Markdown
4. **Revision History**: Track changes and allow rollback
5. **Export Options**: Download notes as .txt or .md files
6. **Share Links**: Generate read-only share links
7. **API Endpoints**: REST API for programmatic access
8. **Multi-language Support**: Internationalization

### Performance Improvements
1. **PostgreSQL Option**: For high-traffic scenarios
2. **CDN Integration**: Serve static assets via CDN
3. **Load Balancing**: Multiple app instances
4. **Database Replication**: Read replicas for scaling

## Development

### Prerequisites
- .NET 10 SDK
- Optional: Redis (for caching)
- Optional: Visual Studio 2022 or VS Code

### Commands
```bash
# Build
dotnet build

# Run
dotnet run

# Watch mode (auto-reload)
dotnet watch run

# Publish for production
dotnet publish -c Release
```

### Testing Locally
1. Run the application: `dotnet run`
2. Open browser: `http://localhost:5000`
3. Start typing to create a note
4. Note auto-saves after 1 second
5. Open same URL in another tab to verify persistence

## Maintenance

### Database Backup
```bash
# Backup SQLite database
cp oretan.db oretan.db.backup

# Or use SQLite backup command
sqlite3 oretan.db ".backup 'backup.db'"
```

### Monitoring
- Check application logs
- Monitor database file size
- Track Redis memory usage (if enabled)
- Monitor response times

## Support

For issues, questions, or contributions:
- GitHub Issues: [https://github.com/fuadyhidayat/oretan/issues](https://github.com/fuadyhidayat/oretan/issues)
- Pull Requests Welcome!

## License

MIT License - Free to use, modify, and distribute.

---

**Built with ❤️ using Blazor and .NET 10**
