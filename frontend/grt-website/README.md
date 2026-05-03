# GRT Torch Bearer - Frontend Application

A React/TypeScript frontend application for the GRT Torch Bearer platform.

## Quick Start

### Prerequisites
- Node.js 18+
- npm 11+

### Installation

1. Install dependencies:
```bash
npm install
```

2. Create environment file:
```bash
cp .env.example .env.local
```

3. Configure API endpoint in `.env.local`:
```env
REACT_APP_API_URL=http://localhost:5000/api
```

### Development

Start the development server:
```bash
npm start
```

The app will open at [http://localhost:3000](http://localhost:3000)

### Build

Build for production:
```bash
npm run build
```

### Testing

Run tests:
```bash
npm test
```

## Project Structure

```
src/
├── components/          # React components
│   ├── Dashboard/       # User dashboard
│   ├── Market/          # Marketplace components
│   ├── Profile/         # User profile components
│   └── Registration/    # Registration components
├── services/           # API services
│   ├── apiClient.ts    # API client with interceptors
│   ├── authService.ts  # Authentication service
│   ├── userService.ts  # User profile service
│   ├── businessService.ts  # Business account service
│   ├── journeyService.ts   # User journey service
│   └── marketService.ts    # Marketplace service
├── types/              # TypeScript type definitions
├── App.tsx            # Main app component
└── index.tsx          # Entry point
```

## Key Features

### API Integration
The frontend includes a complete service layer for API integration:

- **apiClient.ts** - HTTP client with auth token management and refresh token flow
- **authService.ts** - Login, register, logout functionality
- **userService.ts** - User profile, skills, portfolio management
- **businessService.ts** - Business account management and analytics
- **journeyService.ts** - User journey tracking and milestones
- **marketService.ts** - Marketplace listings and leads

### Authentication
- JWT-based authentication with access and refresh tokens
- Automatic token refresh on 401 responses
- Secure token storage in localStorage
- Auth guards for protected routes

### API Error Handling
- Standardized API response format
- Automatic error handling and user feedback
- Request/response interceptors
- Token expiration handling

## Environment Variables

See `.env.example` for available configuration options.

| Variable | Default | Description |
|----------|---------|-------------|
| `REACT_APP_API_URL` | `http://localhost:5000/api` | Backend API URL |
| `REACT_APP_ENVIRONMENT` | `development` | Environment name |
| `REACT_APP_AUTH_TIMEOUT` | `3600000` | Auth timeout in ms |

## Building Components

### Using API Services

```typescript
import userService from '../services/userService';

const MyComponent = () => {
  const [userData, setUserData] = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    userService
      .getProfile()
      .then(profile => setUserData(profile))
      .catch(error => console.error(error))
      .finally(() => setLoading(false));
  }, []);

  if (loading) return <div>Loading...</div>;
  return <div>{userData?.firstName}</div>;
};
```

## Deployment

### Development Build
```bash
npm run build
# Output: /build
```

### Docker Build
```bash
docker build -t grt-website .
docker run -p 3000:3000 grt-website
```

## Common Issues

### CORS Errors
Ensure the backend is running and CORS is configured for your frontend URL.

### API Connection Failed
1. Verify `REACT_APP_API_URL` in `.env.local`
2. Check backend is running on the correct port
3. Check browser console for specific error messages

### "Token Expired" Errors
The app automatically handles token refresh. If you still see these errors:
1. Clear localStorage
2. Login again
3. Check backend token expiration settings

## Development Tips

- Use React DevTools for debugging components
- Check Network tab in browser DevTools for API issues
- Use `console.log()` in services for request/response debugging
- Check `.env.local` matches backend configuration

## Support

For issues or questions, refer to the main project README or contact the development team.
