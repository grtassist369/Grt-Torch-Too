# GRT Torch Bearer - Integration Guide

## Overview
This guide describes how to integrate the ASP.NET Core backend API with the React/TypeScript frontend application.

## Architecture Overview

```
┌─────────────────────────────────────────────────────────────────┐
│                        Frontend (React)                          │
│  /frontend/grt-website - TypeScript React Application           │
│  - Dashboard, Market, Profile, Registration Components          │
│  - Uses Axios for HTTP API calls                                │
│  - Management via npm scripts                                   │
└──────────────────┬──────────────────────────────────────────────┘
                   │ HTTP/REST
                   ▼
┌─────────────────────────────────────────────────────────────────┐
│                  Backend API (ASP.NET Core)                      │
│  /grt - .NET 8.0 Web API                                        │
│  - Controllers: Auth, Identity, Business, Market, Analytics    │
│  - Services: Trust Engine, Risk Detection, Vault                │
│  - Database: Entity Framework Core with SQL Server              │
└─────────────────────────────────────────────────────────────────┘
```

## Backend API Endpoints

### Authentication
- **POST** `/api/auth/register` - Register new user
- **POST** `/api/auth/login` - Login user
- **POST** `/api/auth/refresh-token` - Refresh access token
- **POST** `/api/auth/logout` - Logout user

### User Identity
- **GET** `/api/identity/profile` - Get user profile
- **PUT** `/api/identity/profile` - Update user profile
- **POST** `/api/identity/verify-email` - Verify email address
- **POST** `/api/identity/verify-phone` - Verify phone number

### Trust Score
- **GET** `/api/trust/score` - Get user trust score
- **GET** `/api/trust/score/{userId}` - Get specific user trust score
- **GET** `/api/trust/factors` - Get trust score factors

### Risk Detection
- **GET** `/api/risk/assessment` - Get risk assessment
- **POST** `/api/risk/report` - Report suspicious activity

### Marketplace
- **GET** `/api/market/listings` - Get marketplace listings
- **POST** `/api/market/create-listing` - Create new listing
- **GET** `/api/market/leads` - Get leads
- **POST** `/api/market/post-lead` - Post new lead

## Environment Configuration

### Backend Configuration (`/grt/appsettings.json`)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=GrtTorchBearer;User Id=sa;Password=YourPassword;"
  },
  "JwtSettings": {
    "Secret": "your-secret-key",
    "ExpirationMinutes": 60,
    "RefreshTokenExpirationDays": 7
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning"
    }
  }
}
```

### Frontend Environment Configuration

Create `.env.local` in `/frontend/grt-website/`:

```env
REACT_APP_API_URL=http://localhost:5000/api
REACT_APP_AUTH_TIMEOUT=3600
REACT_APP_ENVIRONMENT=development
```

## Frontend API Service Layer

### API Client Setup

```typescript
// frontend/grt-website/src/services/apiClient.ts
import axios, { AxiosInstance } from 'axios';

const apiClient: AxiosInstance = axios.create({
  baseURL: process.env.REACT_APP_API_URL || 'http://localhost:5000/api',
  timeout: 10000,
  headers: {
    'Content-Type': 'application/json',
  },
});

// Add auth token to requests
apiClient.interceptors.request.use((config) => {
  const token = localStorage.getItem('accessToken');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

export default apiClient;
```

### Example Service: Authentication

```typescript
// frontend/grt-website/src/services/authService.ts
import apiClient from './apiClient';

export interface LoginRequest {
  email: string;
  password: string;
}

export interface AuthResponse {
  accessToken: string;
  refreshToken: string;
  expiresAt: string;
}

export const authService = {
  login: async (credentials: LoginRequest): Promise<AuthResponse> => {
    const response = await apiClient.post('/auth/login', credentials);
    localStorage.setItem('accessToken', response.data.accessToken);
    localStorage.setItem('refreshToken', response.data.refreshToken);
    return response.data;
  },

  logout: async (): Promise<void> => {
    localStorage.removeItem('accessToken');
    localStorage.removeItem('refreshToken');
    await apiClient.post('/auth/logout');
  },

  register: async (data: RegistrationData): Promise<AuthResponse> => {
    const response = await apiClient.post('/auth/register', data);
    localStorage.setItem('accessToken', response.data.accessToken);
    return response.data;
  },
};
```

## Running the Full Stack

### Step 1: Start Backend
```bash
cd /workspaces/Grt-Torch-Too/grt
dotnet run --project GrtTorchBearer.API.csproj
# Backend runs on http://localhost:5000
```

### Step 2: Start Frontend
```bash
cd /workspaces/Grt-Torch-Too/frontend/grt-website
npm start
# Frontend runs on http://localhost:3000
```

### Step 3: Build for Production

**Backend:**
```bash
cd /workspaces/Grt-Torch-Too/grt
dotnet publish -c Release
```

**Frontend:**
```bash
cd /workspaces/Grt-Torch-Too/frontend/grt-website
npm run build
```

## CORS Configuration

The backend should have CORS configured to allow frontend requests. In `/grt/Program.cs`:

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:5000")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

app.UseCors("AllowReact");
```

## Error Handling

### Standard API Response Format

```json
{
  "success": true,
  "data": { /* response data */ },
  "message": null,
  "errors": []
}
```

### Error Response

```json
{
  "success": false,
  "data": null,
  "message": "Validation failed",
  "errors": [
    { "field": "email", "message": "Invalid email format" }
  ]
}
```

## Testing the Integration

### Test Authentication Flow

1. Register new user:
```bash
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "test@example.com",
    "password": "Test123!",
    "firstName": "Test",
    "lastName": "User"
  }'
```

2. Login:
```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "test@example.com",
    "password": "Test123!"
  }'
```

3. Get Profile (requires token):
```bash
curl -X GET http://localhost:5000/api/identity/profile \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN"
```

## Database Integration

### Running Migrations

```bash
cd /workspaces/Grt-Torch-Too/grt
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### Seeding Data

See [DATABASE_SCHEMA.md](DATABASE_SCHEMA.md) for seeding scripts.

## Troubleshooting

### CORS Errors
- Ensure backend CORS policy includes frontend origin
- Check browser console for specific origin issues

### API Connection Errors
- Verify backend is running on correct port
- Check `REACT_APP_API_URL` environment variable
- Validate network connectivity

### Authentication Issues
- Ensure JWT token is stored in localStorage
- Check token expiration time
- Verify Authorization header format: `Bearer {token}`

### Database Connection
- Verify connection string in appsettings.json
- Check SQL Server is running
- Ensure database exists and migrations are applied

## Next Steps

1. Implement complete service layer for all API endpoints
2. Add state management (Redux/Zustand)
3. Set up comprehensive error handling and logging
4. Configure authentication refresh token flow
5. Implement frontend route guards
6. Add API request/response interceptors for logging
