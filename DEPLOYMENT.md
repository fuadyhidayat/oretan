# Deployment Guide for Oretan

This guide provides detailed instructions for deploying Oretan to various cloud platforms.

## Table of Contents
1. [Azure App Service](#azure-app-service)
2. [AWS Elastic Beanstalk](#aws-elastic-beanstalk)
3. [Google Cloud Platform](#google-cloud-platform)
4. [Docker Deployment](#docker-deployment)
5. [Environment Configuration](#environment-configuration)

## Azure App Service

### Prerequisites
- Azure account
- Azure CLI installed
- .NET 10 SDK

### Steps

1. **Login to Azure**
```bash
az login
```

2. **Create a Resource Group**
```bash
az group create --name oretan-rg --location eastus
```

3. **Create an App Service Plan**
```bash
az appservice plan create --name oretan-plan --resource-group oretan-rg --sku B1 --is-linux
```

4. **Create a Web App**
```bash
az webapp create --resource-group oretan-rg --plan oretan-plan --name oretan-app --runtime "DOTNET:10.0"
```

5. **Configure Connection Strings** (Optional - for Redis)
```bash
az webapp config connection-string set --resource-group oretan-rg --name oretan-app --connection-string-type Custom --settings Redis="your-redis-connection-string"
```

6. **Deploy the Application**
```bash
cd Oretan
dotnet publish -c Release -o ./publish
cd publish
zip -r ../deploy.zip .
az webapp deployment source config-zip --resource-group oretan-rg --name oretan-app --src ../deploy.zip
```

### Azure Cache for Redis (Optional)

1. **Create Redis Cache**
```bash
az redis create --name oretan-cache --resource-group oretan-rg --location eastus --sku Basic --vm-size c0
```

2. **Get Connection String**
```bash
az redis list-keys --name oretan-cache --resource-group oretan-rg
```

3. **Update App Settings**
```bash
az webapp config connection-string set --resource-group oretan-rg --name oretan-app --connection-string-type Custom --settings Redis="oretan-cache.redis.cache.windows.net:6380,password=YOUR_KEY,ssl=True,abortConnect=False"
```

## AWS Elastic Beanstalk

### Prerequisites
- AWS account
- AWS CLI and EB CLI installed
- .NET 10 SDK

### Steps

1. **Initialize EB Application**
```bash
cd Oretan
eb init -p "64bit Amazon Linux 2023 v3.0.0 running .NET 8" oretan-app --region us-east-1
```

2. **Create Environment**
```bash
eb create oretan-env
```

3. **Publish and Deploy**
```bash
dotnet publish -c Release -o ./publish
cd publish
zip -r ../deploy.zip .
cd ..
eb deploy --staged
```

4. **Configure Environment Variables**
```bash
eb setenv ConnectionStrings__Redis="your-redis-connection-string"
```

### AWS ElastiCache for Redis (Optional)

1. **Create ElastiCache Cluster**
```bash
aws elasticache create-cache-cluster --cache-cluster-id oretan-cache --cache-node-type cache.t3.micro --engine redis --num-cache-nodes 1
```

2. **Get Endpoint**
```bash
aws elasticache describe-cache-clusters --cache-cluster-id oretan-cache --show-cache-node-info
```

3. **Update EB Environment**
```bash
eb setenv ConnectionStrings__Redis="oretan-cache.xxxxx.cache.amazonaws.com:6379"
```

## Google Cloud Platform

### Prerequisites
- GCP account
- gcloud CLI installed
- Docker installed
- .NET 10 SDK

### Steps

1. **Create Dockerfile**
```bash
cat > Oretan/Dockerfile << 'EOF'
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Oretan.csproj", "./"]
RUN dotnet restore "Oretan.csproj"
COPY . .
RUN dotnet publish "Oretan.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "Oretan.dll"]
EOF
```

2. **Build and Deploy to Cloud Run**
```bash
cd Oretan
gcloud run deploy oretan --source . --platform managed --region us-central1 --allow-unauthenticated
```

3. **Configure Environment Variables**
```bash
gcloud run services update oretan --set-env-vars ConnectionStrings__Redis="your-redis-connection-string"
```

### Google Cloud Memorystore for Redis (Optional)

1. **Create Redis Instance**
```bash
gcloud redis instances create oretan-cache --size=1 --region=us-central1 --tier=basic
```

2. **Get Connection Info**
```bash
gcloud redis instances describe oretan-cache --region=us-central1
```

3. **Create VPC Connector** (Cloud Run needs this to access Redis)
```bash
gcloud compute networks vpc-access connectors create oretan-connector --region us-central1 --range 10.8.0.0/28
```

4. **Update Cloud Run Service**
```bash
gcloud run services update oretan --vpc-connector oretan-connector --set-env-vars ConnectionStrings__Redis="REDIS_HOST:6379"
```

## Docker Deployment

### Create Dockerfile

```dockerfile
# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Oretan.csproj", "./"]
RUN dotnet restore "Oretan.csproj"
COPY . .
RUN dotnet publish "Oretan.csproj" -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .

# Set environment variables
ENV ASPNETCORE_URLS=http://+:80
EXPOSE 80

ENTRYPOINT ["dotnet", "Oretan.dll"]
```

### Build and Run

```bash
# Build image
docker build -t oretan:latest .

# Run without Redis
docker run -d -p 5000:80 --name oretan oretan:latest

# Run with Redis
docker run -d -p 5000:80 \
  -e ConnectionStrings__Redis="redis:6379" \
  --name oretan oretan:latest
```

### Docker Compose with Redis

Create `docker-compose.yml`:

```yaml
version: '3.8'

services:
  oretan:
    build: ./Oretan
    ports:
      - "5000:80"
    environment:
      - ConnectionStrings__Redis=redis:6379
    depends_on:
      - redis
    volumes:
      - ./data:/app/data

  redis:
    image: redis:7-alpine
    ports:
      - "6379:6379"
    volumes:
      - redis-data:/data

volumes:
  redis-data:
```

Run with:
```bash
docker-compose up -d
```

## Environment Configuration

### Environment Variables

The application supports configuration through environment variables using the ASP.NET Core configuration system:

- `ConnectionStrings__DefaultConnection`: SQLite database path
- `ConnectionStrings__Redis`: Redis connection string

### Production Settings

For production deployments, create `appsettings.Production.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=/app/data/oretan.db",
    "Redis": ""
  }
}
```

### HTTPS Configuration

For production deployments, enable HTTPS:

1. **In Program.cs**, enable HTTPS redirection:
```csharp
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}
```

2. **Configure SSL certificate** based on your cloud provider

## Performance Optimization

### Database Optimization

For high-traffic scenarios:

1. Consider using PostgreSQL or SQL Server instead of SQLite
2. Implement connection pooling
3. Add database indexes on frequently queried fields

### Redis Configuration

For optimal Redis performance:

```csharp
// In Program.cs
var redisOptions = ConfigurationOptions.Parse(redisConnection);
redisOptions.AbortOnConnectFail = false;
redisOptions.ConnectTimeout = 5000;
redisOptions.SyncTimeout = 5000;
builder.Services.AddSingleton<IConnectionMultiplexer>(
    ConnectionMultiplexer.Connect(redisOptions)
);
```

## Monitoring and Logging

### Application Insights (Azure)

Add Application Insights:

```bash
dotnet add package Microsoft.ApplicationInsights.AspNetCore
```

Configure in `Program.cs`:
```csharp
builder.Services.AddApplicationInsightsTelemetry();
```

### CloudWatch (AWS)

Install AWS logging provider:

```bash
dotnet add package AWS.Logger.AspNetCore
```

### Cloud Logging (GCP)

Install Google Cloud logging:

```bash
dotnet add package Google.Cloud.Diagnostics.AspNetCore
```

## Troubleshooting

### Common Issues

1. **Database Permission Issues**: Ensure the app has write permissions to the database directory
2. **Redis Connection Failures**: Check firewall rules and connection string format
3. **Memory Issues**: Monitor application memory usage and adjust container/VM size accordingly

### Health Checks

Add health check endpoint in `Program.cs`:

```csharp
builder.Services.AddHealthChecks()
    .AddDbContextCheck<ApplicationDbContext>();

app.MapHealthChecks("/health");
```

## Security Considerations

1. **API Keys**: Never commit connection strings or API keys to source control
2. **HTTPS**: Always use HTTPS in production
3. **Database Security**: Use encrypted connections for database access
4. **Redis Security**: Enable Redis authentication and use SSL/TLS
5. **Rate Limiting**: Consider implementing rate limiting to prevent abuse

## Backup Strategy

### SQLite Backup

```bash
# Automated backup script
sqlite3 oretan.db ".backup '/backup/oretan-$(date +%Y%m%d).db'"
```

### Cloud Storage Backup

Configure automated backups to cloud storage (Azure Blob Storage, AWS S3, Google Cloud Storage) based on your deployment platform.
