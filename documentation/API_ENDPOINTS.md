# API Endpoints Reference

**Base URL**: `https://api.grtassist.com/api`  
**Version**: 1.0.0  
**Last Updated**: April 4, 2026

---

## Authentication Endpoints

### POST /auth/login
Authenticate user with email and password

**Request**:
```json
{
  "email": "user@example.com",
  "password": "password123"
}
```

**Response**:
```json
{
  "accessToken": "eyJ...",
  "refreshToken": "eyJ...",
  "expiresAt": "2026-04-05T10:00:00Z",
  "user": {
    "id": "user123",
    "email": "user@example.com",
    "firstName": "John",
    "lastName": "Doe"
  }
}
```

### POST /auth/register
Register a new user

**Request**:
```json
{
  "email": "user@example.com",
  "password": "password123",
  "firstName": "John",
  "lastName": "Doe"
}
```

---

## Profile Endpoints

### GET /profile/{userId}
Get user profile

**Headers**: `Authorization: Bearer {token}`

**Response**:
```json
{
  "id": "profile123",
  "userId": "user123",
  "bio": "Software developer",
  "profileImageUrl": "...",
  "headline": "Senior Developer",
  "profileCompleteness": 85
}
```

### PUT /profile/{userId}
Update user profile

### GET /profile/{userId}/portfolio
Get user portfolio items

### POST /profile/{userId}/portfolio
Add portfolio item

---

## Market Endpoints

### GET /market/features
Get available market features

### POST /market/features/{featureId}/activate
Activate a market feature

### GET /market/listings
Get user's market listings

### POST /market/listings
Create new market listing

### POST /market/search
Search market listings

**Request**:
```json
{
  "searchTerm": "web development",
  "category": "services",
  "minPrice": 100,
  "maxPrice": 5000,
  "pageNumber": 1,
  "pageSize": 20
}
```

---

## Business Endpoints

### POST /business
Create business account

### GET /business/{businessId}
Get business details

### PUT /business/{businessId}
Update business account

### GET /business/{businessId}/transactions
Get business transactions

### GET /business/{businessId}/analytics
Get business analytics

---

## Analytics Endpoints (Admin Only)

### GET /analytics/journey/{userId}
Get user journey analytics

### GET /analytics/trust/{userId}
Get trust score analytics

### GET /analytics/audit/{userId}
Generate audit report

---

## Health & Status

### GET /analytics/health
Get system health status

**Response**:
```json
{
  "status": "healthy",
  "timestamp": "2026-04-04T10:00:00Z",
  "version": "1.0.0"
}
```

---

## Error Responses

All endpoints return errors in the following format:

```json
{
  "message": "Error description",
  "code": "ERROR_CODE",
  "timestamp": "2026-04-04T10:00:00Z"
}
```

### Common Status Codes
- `200`: Success
- `400`: Bad Request
- `401`: Unauthorized
- `403`: Forbidden
- `404`: Not Found
- `500`: Server Error

---

## Rate Limiting

- Default: 1000 requests per hour
- Premium: 10000 requests per hour
- Rate limit headers included in all responses

---

## Authentication

All endpoints require JWT bearer token in Authorization header:

```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

---

## Pagination

List endpoints support pagination:

```
GET /endpoint?pageNumber=1&pageSize=20
```

---

## Last Updated

April 4, 2026 - v1.0.0
