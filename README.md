# Grt-Torch-Too

Grtassist Automations and Security Pvt Ltd - Secure Professional Identity Infrastructure Platform

## Overview

GRT Torch Bearer is a comprehensive platform for secure professional identity management, trust engine services, risk detection, and digital vault operations. Built with ASP.NET Core backend and React Native (Expo) frontend.

## Architecture

- **Backend**: ASP.NET Core 7.0 API with layered architecture (API, Core, Infrastructure)
- **Frontend**: React Native Expo mobile application
- **Database**: SQL Server with Entity Framework Core
- **Authentication**: JWT Bearer tokens
- **Caching**: Redis
- **Background Jobs**: Hangfire
- **Logging**: Serilog
- **Documentation**: Swagger/OpenAPI

## Features

- Identity Management
- Trust Engine Services
- Risk Detection
- Secure Digital Vault
- Email Services
- OCR and Document Processing
- Blockchain Integration (NBitcoin, Nethereum)

## Prerequisites

- .NET 7.0 SDK
- Node.js 18+
- SQL Server
- Redis
- Expo CLI

## Setup

### Backend Setup

1. Clone the repository
2. Navigate to `grt/` directory
3. Copy `.env.example` to `.env` and configure environment variables
4. Restore dependencies:
   ```bash
   dotnet restore
   ```
5. Run database migrations:
   ```bash
   dotnet ef database update
   ```
6. Run the API:
   ```bash
   dotnet run
   ```

### Frontend Setup

1. Navigate to `grt/` directory
2. Install dependencies:
   ```bash
   npm install
   ```
3. Start the development server:
   ```bash
   npm start
   ```

## Environment Variables

See `.env.example` for required environment variables.

## API Documentation

When running in development, visit `https://localhost:5001/swagger` for API documentation.

## Testing

### Backend Tests
```bash
dotnet test
```

### Frontend Tests
```bash
npm test
```

## Linting and Formatting

```bash
npm run lint
npm run format
```

## Deployment

### Docker
```bash
docker-compose up -d
```

### CI/CD
GitHub Actions workflow is configured in `.github/workflows/ci-cd.yml`

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make changes
4. Run tests and linting
5. Submit a pull request

## License

Proprietary - Grtassist Automations and Security Pvt Ltd 
