# 🔐 GRT Torch Bearer - Complete Documentation

**Secure Professional Identity Infrastructure Platform**

A comprehensive, enterprise-grade platform for identity verification, trust management, secure communications, and compliance automation.

---

## 📋 Table of Contents

1. [Features](#-features)
2. [Tech Stack](#-tech-stack)
3. [Project Structure](#-project-structure)
4. [Prerequisites](#-prerequisites)
5. [Quick Start](#-quick-start)
6. [API Documentation](#-api-documentation)
7. [Development](#-development)
8. [Testing](#-testing)
9. [Deployment](#-deployment)
10. [Security](#-security)
11. [Troubleshooting](#-troubleshooting)
12. [Contributing](#-contributing)

---

## 🚀 Features

### Core Modules

| Feature | Description |
|---------|-------------|
| **Identity Processing** | Auto KYC, profile building, duplicate detection |
| **Trust Engine** | Automated trust score calculation and management |
| **Secure Vault** | Military-grade AES-256 encryption for sensitive data |
| **Secure Email** | End-to-end encrypted email with risk assessment |
| **Risk Detection** | AI-powered login risk assessment and geo-fencing |
| **Compliance** | Auto audit logs, GDPR handling, policy enforcement |
| **Blockchain Anchor** | Immutable record for audit trails |
| **API Marketplace** | Secure API management and key generation |

---

## 📦 Tech Stack

### Backend
- **Framework**: C# .NET Core 7.0 with ASP.NET Core
- **Database**: MSSQL Server 2022
- **Caching**: Redis
- **Authentication**: JWT Bearer + BCrypt
- **ORM**: Entity Framework Core 7
- **Validation**: FluentValidation
- **API Docs**: Swagger/OpenAPI
- **Logging**: Serilog
- **Background Jobs**: Hangfire
- **Email**: MailKit
- **OCR**: Tesseract
- **Blockchain**: NBitcoin, Nethereum

### Frontend & Mobile
- **Web**: React.js 18 + TypeScript
- **Mobile**: React Native 0.73 with Expo 49
- **State Management**: Zustand
- **Navigation**: React Navigation v6
- **HTTP Client**: Axios
- **Security**: Expo Secure Store, Face Detector

### Infrastructure
- **Containerization**: Docker & Docker Compose
- **Orchestration**: Kubernetes
- **CI/CD**: GitHub Actions (see `ci-cd.yml`)

---

## 🏗️ Project Structure

```
Grt-Torch-Too/
├── grt/                                # Main application
│   ├── Program.cs                     # ASP.NET Core entry point
│   ├── appsettings.json               # Configuration
│   ├── .env.example                   # Environment template
│   
│   ├── Controllers/
│   │   ├── AuthController.cs
│   │   ├── IdentityController.cs
│   │   ├── TrustEngineController.cs (if exists)
│   │   └── ...
│   
│   ├── Services/
│   │   ├── IAuthenticationService.cs & AuthenticationService.cs
│   │   ├── IIdentityService.cs & IdentityService.cs
│   │   ├── ITrustEngineService.cs & TrustEngineService.cs
│   │   ├── IVaultService.cs (if exists)
│   │   ├── IRiskDetectionService.cs & RiskDetectionService.cs
│   │   ├── ISecureEmailService.cs & SecureEmailService.cs
│   │   └── ...
│   
│   ├── DTOs/ (Data Transfer Objects)
│   │   ├── AuthDtos.cs
│   │   ├── IdentityDtos.cs
│   │   ├── RiskDtos.cs
│   │   ├── EmailDtos.cs
│   │   ├── AdvancedFeatureDTOs.cs
│   │   └── ...
│   
│   ├── Data/
│   │   └── GrtDbContext.cs            # Entity Framework DbContext
│   
│   ├── Components/ (React & React Native)
│   │   ├── App.jsx
│   │   ├── Home.jsx
│   │   ├── Login.jsx
│   │   ├── Register.jsx
│   │   ├── Dashboard.jsx
│   │   ├── AdminDashboard.jsx
│   │   └── ...
│   
│   ├── grt_platform_v4.jsx.txt       # Mobile platform code
│   ├── digital_campus_claude.jsx      # Campus module
│   
│   ├── Docker/
│   │   ├── Dockerfile
│   │   ├── docker-compose.yml
│   │   ├── backend-deployment.yaml
│   │   └── database-config.yaml
│   
│   ├── package.json                   # Frontend dependencies
│   ├── GrtTorchBearer.API.csproj      # Backend project
│   ├── GrtTorchBearer.Core.csproj
│   ├── GrtTorchBearer.Infrastructure.csproj
│   
│   └── README.md                      # This file

└── /workspace/root files/
   ├── ci-cd.yml                       # GitHub Actions workflow
   ├── README.md                       # Root documentation
   └── ...
```

---

## 🔧 Prerequisites

### Minimum Requirements
- **Docker** 19.03+ and **Docker Compose** 1.25+
- **.NET SDK** 7.0+ ([Download](https://dotnet.microsoft.com/download))
- **Node.js** 18+ and **npm** 9+ ([Download](https://nodejs.org))
- **Git** 2.30+

### Optional
- **SQL Server Management Studio** (SSMS) - Database management
- **Postman** or **Insomnia** - API testing
- **Visual Studio Code** with C# and JavaScript extensions
- **Docker Desktop** for local Kubernetes

### System Requirements
- **RAM**: 4GB minimum (8GB recommended for comfortable development)
- **Disk Space**: 10GB free space
- **OS**: Windows 10+, macOS 10.14+, or Linux (Ubuntu 18.04+)

---

## 🚀 Quick Start

### Option 1: Docker Compose (Recommended for Local Development)

```bash
# Clone repository
git clone https://github.com/grtassist369/Grt-Torch-Too.git
cd Grt-Torch-Too/grt

# Copy environment template
cp .env.example .env

# Start all services (API, SQL Server, Redis)
docker-compose up -d

# Check status
docker-compose ps

# View logs
docker-compose logs -f backend

# Verify API health
curl http://localhost:5000/health

# Stop services
docker-compose down
```

**Access Points:**
- **API**: http://localhost:5000
- **Swagger UI**: http://localhost:5000/swagger
- **Health Check**: http://localhost:5000/health
- **SQL Server**: `localhost,1433` (User: `sa`, Password: `GrtBearer@2024!`)
- **Redis**: `localhost:6379`

### Option 2: Local Development Setup

#### Backend Setup

```bash
cd grt

# Restore dependencies
dotnet restore

# Build solution
dotnet build

# Apply database migrations
dotnet ef database update

# Start API (development mode)
dotnet run

# API Docs will be available at: https://localhost:5001/swagger
```

**Option 2a: Using VS Code with debugger**
1. Install [C# extension for VS Code](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csharp)
2. Press `F5` to start debugging
3. Set breakpoints and step through code

#### Frontend Setup

```bash
# Install dependencies
npm install

# For React web
npm run start         # Opens http://localhost:3000

# For React Native Expo
npm run start:web     # Web version
npm run android       # Android simulator
npm run ios           # iOS simulator
```

**Environment Configuration:**

Create `.env` file:
```bash
cp .env.example .env
```

Edit and update values:
```env
ASPNETCORE_ENVIRONMENT=Development
ConnectionStrings__DefaultConnection=Server=localhost,1433;Initial Catalog=GrtTorchBearer;User Id=sa;Password=GrtBearer@2024!;
Jwt__Secret=your-32-character-secret-key-change-this
Jwt__Issuer=GrtTorchBearer
Jwt__Audience=GrtTorchBearerAPI
Encryption__Key=your-32-character-encryption-key
Cors__AllowedOrigins__0=http://localhost:3000
Cors__AllowedOrigins__1=http://localhost:8081
Cors__AllowedOrigins__2=http://localhost:5173
```

---

## 📚 API Documentation

### Interactive Swagger Documentation

Once API is running, visit: **http://localhost:5000/swagger**

All endpoints require `Authorization: Bearer <JWT_TOKEN>` header (except auth endpoints).

### Authentication Endpoints

```http
POST /api/auth/register
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "SecurePassword123!",
  "firstName": "John",
  "lastName": "Doe"
}
```

Response:
```json
{
  "success": true,
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiresIn": 3600
}
```

```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "SecurePassword123!"
}
```

### Identity Endpoints

```http
GET /api/identity/profile
Authorization: Bearer <TOKEN>

# Response
{
  "success": true,
  "data": {
    "userId": "123",
    "email": "user@example.com",
    "kycStatus": "verified",
    "trustScore": 95
  }
}
```

```http
POST /api/identity/kyc
Authorization: Bearer <TOKEN>
Content-Type: application/json

{
  "documentType": "passport",
  "documentNumber": "ABC123456",
  "fullName": "John Doe",
  "dateOfBirth": "1990-01-15"
}
```

### Trust Engine Endpoints

```http
GET /api/trust/score/:userId
Authorization: Bearer <TOKEN>

# Returns trust score and metrics
```

### Risk Assessment Endpoints

```http
POST /api/risk/assess-login
Authorization: Bearer <TOKEN>
Content-Type: application/json

{
  "ipAddress": "192.168.1.1",
  "device": "Chrome/Windows",
  "geolocation": "US"
}
```

### Health Check

```http
GET /health

# Response (no auth required)
{
  "status": "Healthy",
  "timestamp": "2024-04-04T10:30:00Z",
  "database": "Connected",
  "cache": "Connected"
}
```

---

## 🧪 Testing

### Backend Tests

```bash
cd grt

# Run all unit tests
dotnet test

# Run with code coverage
dotnet test /p:CollectCoverage=true /p:CoverageFormat=opencover /p:CoverageOutputFormat=lcov

# Run specific test class
dotnet test --filter TestClass=GrtTorchBearer.Tests.AuthServiceTests

# Watch mode (run on file changes)
dotnet watch test
```

### Frontend Tests

```bash
cd grt

# Run all tests
npm test

# Run with coverage
npm run test:coverage

# Watch mode
npm run test:watch

# CI mode (no watch)
npm run test:ci
```

### API Integration Testing

Using Postman or Insomnia:

1. **Create Auth Request**
   ```
   Method: POST
   URL: http://localhost:5000/api/auth/login
   Body (JSON): {"email":"test@example.com","password":"test123"}
   ```

2. **Extract Token** from response

3. **Use Token** in subsequent requests:
   ```
   Header: Authorization: Bearer <token_from_step_2>
   ```

### Manual Testing with Curl

```bash
# Login
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"user@example.com","password":"password"}' | jq .

# Get profile (replace TOKEN with actual JWT)
curl -X GET http://localhost:5000/api/identity/profile \
  -H "Authorization: Bearer TOKEN" | jq .

# Health check
curl -X GET http://localhost:5000/health | jq .
```

---

## 🐳 Deployment

### Docker Build & Push

```bash
# Build Docker image
docker build -t grtassist369/grt-api:latest -f grt/Dockerfile .

# Tag for registry
docker tag grtassist369/grt-api:latest grtassist369/grt-api:v1.0.0

# Push to registry
docker push grtassist369/grt-api:latest
docker push grtassist369/grt-api:v1.0.0

# Run locally
docker run -d \
  -p 5000:80 \
  -e JWT_SECRET="production-secret" \
  -e ConnectionStrings__DefaultConnection="Server=db-host;..." \
  --name grt-api \
  grtassist369/grt-api:latest
```

### Kubernetes Deployment

```bash
# Apply K8s manifests
kubectl apply -f grt/backend-deployment.yaml

# Verify deployment
kubectl get deployments
kubectl get pods
kubectl get services

# Watch rollout
kubectl rollout status deployment/grt-api

# View logs
kubectl logs -f deployment/grt-api

# Port forward for local testing
kubectl port-forward svc/grt-api 5000:80

# Update deployment (rolling update)
kubectl set image deployment/grt-api \
  grt-api=grtassist369/grt-api:v1.0.1
```

### Azure App Service Deployment

```bash
# Login to Azure
az login

# Create resource group
az group create --name grt-rg --location eastus

# Create App Service plan
az appservice plan create \
  --name grt-plan \
  --resource-group grt-rg \
  --sku B2 \
  --is-linux

# Deploy
az webapp up \
  --name grt-api \
  --resource-group grt-rg \
  --plan grt-plan \
  --runtime "DOTNET|7.0"

# Configure environment variables
az webapp config appsettings set \
  --name grt-api \
  --resource-group grt-rg \
  --settings JWT_SECRET="prod-secret" \
    ConnectionStrings__DefaultConnection="Server=..."
```

---

## 🔒 Security

### Implemented Security Features

✅ **JWT Authentication** with expiry and validation  
✅ **CORS Protection** - restricted to known origins  
✅ **HTTPS Enforcement** - SSL/TLS required  
✅ **Password Hashing** - BCrypt with adaptive salt  
✅ **Input Validation** - FluentValidation on all inputs  
✅ **SQL Injection Prevention** - Parameterized EF Core queries  
✅ **HSTS Headers** - HTTP Strict Transport Security  
✅ **Security Headers** - X-Content-Type-Options, Referrer-Policy  
✅ **Rate Limiting** - Optional endpoint throttling  
✅ **Audit Logging** - All sensitive operations logged  

### Security Checklist

**Before Production Deployment:**

- [ ] Change all default secrets in `.env`
- [ ] Generate strong JWT_SECRET (32+ chars): `openssl rand -base64 32`
- [ ] Configure CORS to specific domains only
- [ ] Set up HTTPS/SSL certificate
- [ ] Enable SQL Server authentication (disable Mixed Mode)
- [ ] Configure database firewall rules
- [ ] Set up secrets manager (Azure Key Vault / AWS Secrets Manager)
- [ ] Enable database audit logging
- [ ] Configure API rate limiting
- [ ] Deploy WAF (Web Application Firewall)
- [ ] Run security scanning (OWASP ZAP, Burp Suite)
- [ ] Enable Azure Defender / AWS GuardDuty

### Vulnerability Scanning

```bash
# Scan NuGet packages
dotnet list package --vulnerable

# Install and run OWASP dependency checker
dotnet tool install -g DependencyCheck.CLI
dependency-check.cli --scan ./grt

# Run Snyk
npm install -g snyk
snyk test
```

---

## 🐛 Troubleshooting

### Database Connection Issues

**Error**: "Connection timeout" or "Cannot connect to database"

**Solutions**:
```bash
# 1. Verify SQL Server is running
docker ps | grep mssql

# 2. Check connection string format
# Should be: Server=localhost,1433;Initial Catalog=GrtTorchBearer;User Id=sa;Password=...

# 3. Restart SQL Server
docker-compose restart db

# 4. Test connection
sqlcmd -S localhost,1433 -U sa -P GrtBearer@2024! -Q "SELECT @@VERSION"
```

### JWT Token Issues

**Error**: "Invalid token" or "Token expired"

**Solutions**:
```bash
# 1. Verify JWT_SECRET matches
# Check .env values match appsettings.json

# 2. Check token expiry at jwt.io
# Paste token to decode

# 3. Ensure Authorization header format
# Must be: "Authorization: Bearer <token>" (note space after Bearer)

# 4. Check issuer/audience match
Jwt__Issuer=GrtTorchBearer
Jwt__Audience=GrtTorchBearerAPI
```

### Access Denied / CORS Errors

**Error**: "CORS policy: No 'Access-Control-Allow-Origin' header"

**Solutions**:
```bash
# 1. Add your domain to Cors__AllowedOrigins
# In .env or appsettings.json

# 2. Include credentials in fetch request
fetch(url, {
  credentials: 'include',
  headers: { 'Authorization': '...' }
})

# 3. Check actual request in browser Network tab
# Verify Origin header matches allowed list
```

### Port Already in Use

**Error**: "Address already in use :5000"

```bash
# Find process using port
lsof -i :5000
# or
netstat -ano | findstr :5000

# Kill process
kill -9 <PID>
# or on Windows
taskkill /PID <PID> /F
```

### Redis Connection Errors

```bash
# Check Redis is running
docker ps | grep redis

# Test Redis connection
redis-cli ping

# Restart Redis
docker-compose restart redis
```

### Database Migration Errors

```bash
# List pending migrations
dotnet ef migrations list

# Revert last migration
dotnet ef migrations remove

# Create new migration
dotnet ef migrations add DescriptiveName

# Apply migrations manually
dotnet ef database update

# Show SQL
dotnet ef migrations script
```

---

## 🤝 Contributing

### Development Workflow

1. **Create feature branch**
   ```bash
   git checkout -b feature/amazing-feature
   ```

2. **Make changes and commit**
   ```bash
   git add .
   git commit -m "feat: add amazing feature"
   ```

3. **Add/update tests**
   ```bash
   # Backend tests
   dotnet test

   # Frontend tests
   npm test
   ```

4. **Format code**
   ```bash
   dotnet format

   npm run lint:fix
   npm run format
   ```

5. **Push and create PR**
   ```bash
   git push origin feature/amazing-feature
   ```

### Code Style Guidelines

- **C#**: [Microsoft C# conventions](https://docs.microsoft.com/dotnet/csharp/fundamentals/coding-style/coding-conventions)
- **JavaScript/TypeScript**: ESLint + Prettier (configured in project)
- **Git Commits**: Use conventional commits
  - `feat:` - New feature
  - `fix:` - Bug fix
  - `docs:` - Documentation
  - `test:` - Tests
  - `chore:` - Maintenance

### Pull Request Requirements

- [ ] Code passes `dotnet test` and `npm test`
- [ ] Code formatted with `dotnet format` and `npm run format`
- [ ] Tests added for new functionality (80%+ coverage)
- [ ] No merge conflicts
- [ ] Documentation updated
- [ ] Reviewed by at least 1 maintainer

---

## 📞 Support & Community

- **GitHub Issues**: [Report bugs or request features](https://github.com/grtassist369/Grt-Torch-Too/issues)
- **Email**: support@grtassist.com
- **Documentation**: See [docs/ folder](./docs)
- **Wiki**: [GitHub Wiki](https://github.com/grtassist369/Grt-Torch-Too/wiki)

---

## 📄 License

Proprietary software © 2024 GRT Assist Automations & Security Pvt Ltd.

---

## 🙏 Acknowledgments

- Built with modern tech stack best practices
- Security hardened for enterprise use
- Community feedback welcome via issues

---

**Status**: ✅ Production Ready  
**Version**: 1.0.0  
**Last Updated**: April 4, 2026  
**Maintainer**: GRT Team
