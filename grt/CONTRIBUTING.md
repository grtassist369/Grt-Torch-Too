# 🤝 Contributing to GRT Torch Bearer

Thank you for your interest in contributing to the GRT Torch Bearer project! This document provides guidelines and instructions for contributing code, documentation, and other improvements.

---

## 📋 Table of Contents

- [Code of Conduct](#code-of-conduct)
- [How to Contribute](#how-to-contribute)
- [Development Setup](#development-setup)
- [Coding Standards](#coding-standards)
- [Commit Conventions](#commit-conventions)
- [Pull Request Process](#pull-request-process)
- [Testing Requirements](#testing-requirements)
- [Documentation](#documentation)
- [Reporting Issues](#reporting-issues)

---

## 📜 Code of Conduct

- Be respectful and inclusive to all contributors
- Provide constructive feedback
- Focus on the code, not the person
- Help others learn and grow
- Report unethical behavior to: conduct@grtassist.com

---

## 💡 How to Contribute

### Types of Contributions

1. **Bug Fixes** - Fix existing issues
2. **Features** - Implement new functionality
3. **Performance** - Optimize code and systems
4. **Documentation** - Improve docs and guides
5. **Tests** - Add or improve test coverage
6. **Security** - Report or fix security issues

### Before You Start

1. **Check Issues** - See if someone is already working on it
2. **Discuss Major Changes** - Open an issue for significant work
3. **Read Guidelines** - Understand standards before coding
4. **Setup Environment** - Follow development setup below

---

## 🛠️ Development Setup

### Prerequisites

```bash
# Install required tools
- .NET SDK 7.0+
- Node.js 18+
- Docker & Docker Compose
- Git
- Your preferred IDE (VS Code, Visual Studio, etc.)
```

### Local Environment Setup

```bash
# 1. Clone repository
git clone https://github.com/grtassist369/Grt-Torch-Too.git
cd Grt-Torch-Too/grt

# 2. Copy environment template
cp .env.example .env

# 3. Start services
docker-compose up -d

# 4. Restore dependencies
dotnet restore
npm install

# 5. Apply migrations
dotnet ef database update

# 6. Run application
dotnet run
# In another terminal:
npm start
```

### Verify Setup

```bash
# Test API health
curl http://localhost:5000/health

# Test frontend
http://localhost:3000

# View Swagger
http://localhost:5000/swagger
```

---

## 📝 Coding Standards

### C# / Backend Standards

**Naming Conventions:**
```csharp
// Classes and Methods: PascalCase
public class UserAuthenticationService { }
public async Task<Result> AuthenticateUserAsync(string email) { }

// Private fields: camelCase with underscore prefix
private string _jwtSecret;
private readonly ILogger _logger;

// Constants: UPPER_SNAKE_CASE
private const string JWT_ALGORITHM = "HS256";
```

**Code Organization:**
```csharp
// 1. Using statements
 // 2. Namespace
// 3. Class definition
// 4. Constants & Static members
// 5. Fields
// 6. Properties
// 7. Constructors
// 8. Public methods
// 9. Private methods
```

**Best Practices:**
- ✅ Use async/await for I/O operations
- ✅ Implement proper error handling with try-catch
- ✅ Use dependency injection
- ✅ Write XML documentation for public members
- ✅ Keep methods focused and under 20 lines
- ❌ Avoid magic numbers (use constants)
- ❌ Don't catch generic Exception
- ❌ Avoid null reference exceptions (use null coalescing)

**Example Implementation:**
```csharp
public class AuthenticationService : IAuthenticationService
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    private readonly ILogger<AuthenticationService> _logger;

    public AuthenticationService(
        IUserRepository userRepository,
        ITokenService tokenService,
        ILogger<AuthenticationService> logger)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
        _logger = logger;
    }

    /// <summary>
    /// Authenticates user and returns JWT token.
    /// </summary>
    public async Task<Result<AuthResponse>> AuthenticateAsync(LoginRequest request)
    {
        try
        {
            var user = await _userRepository.GetByEmailAsync(request.Email);
            
            if (user == null)
            {
                _logger.LogWarning($"Login attempt for non-existent user: {request.Email}");
                return Result<AuthResponse>.Failure("Invalid credentials");
            }

            var token = _tokenService.GenerateToken(user);
            return Result<AuthResponse>.Success(new AuthResponse { Token = token });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Authentication error");
            throw;
        }
    }
}
```

### JavaScript / React Standards

**Naming Conventions:**
```javascript
// Components: PascalCase
function UserLoginForm() { }

// Functions & variables: camelCase
const getUserData = async () => {}
let isUserAuthenticated = false

// Constants: UPPER_SNAKE_CASE
const API_BASE_URL = 'http://localhost:5000'
const MAX_RETRY_ATTEMPTS = 3
```

**Code Organization:**
```javascript
// 1. Imports
// 2. Types/Interfaces
// 3. Constants
// 4. Component definition
// 5. Styles (if inline)
// 6. Export
```

**Example Implementation:**
```javascript
import { useState, useEffect } from 'react'
import axios from 'axios'

const API_BASE_URL = 'http://localhost:5000'

interface User {
  id: string
  email: string
  name: string
}

export function UserProfile({ userId }) {
  const [user, setUser] = useState<User | null>(null)
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState(null)

  useEffect(() => {
    const fetchUser = async () => {
      try {
        setLoading(true)
        const response = await axios.get(
          `${API_BASE_URL}/api/users/${userId}`,
          { headers: { Authorization: `Bearer ${localStorage.getItem('token')}` } }
        )
        setUser(response.data)
      } catch (err) {
        setError(err.message)
      } finally {
        setLoading(false)
      }
    }

    fetchUser()
  }, [userId])

  if (loading) return <div>Loading...</div>
  if (error) return <div>Error: {error}</div>
  if (!user) return <div>No user found</div>

  return (
    <div className="user-profile">
      <h1>{user.name}</h1>
      <p>{user.email}</p>
    </div>
  )
}
```

**Best Practices:**
- ✅ Use functional components with hooks
- ✅ Lift state up when needed
- ✅ Use custom hooks for logic reuse
- ✅ Memoize expensive computations (useMemo)
- ✅ Use TypeScript for type safety
- ❌ Don't use `any` type (use `unknown` or specific types)
- ❌ Avoid anonymous functions in props
- ❌ Don't mutate state directly

---

## 📌 Commit Conventions

Use [Conventional Commits](https://www.conventionalcommits.org/):

```
type(scope): subject

body

footer
```

### Commit Types
- **feat**: New feature
- **fix**: Bug fix
- **docs**: Documentation changes
- **style**: Code formatting (no logic change)
- **refactor**: Code restructuring
- **perf**: Performance improvements
- **test**: Adding or updating tests
- **chore**: Dependencies, config, build changes
- **ci**: CI/CD changes
- **security**: Security fixes

### Examples

```bash
# Feature
git commit -m "feat(auth): add password reset functionality"

# Bug fix
git commit -m "fix(api): resolve JWT expiration issue"

# Multiple lines
git commit -m "feat(dashboard): add user analytics

- Display user login trends
- Add monthly active users chart
- Fix timezone conversion bug"

# With body and footer
git commit -m "fix(database): optimize query performance

The user list query was taking 5+ seconds due to N+1 problem.
Added eager loading of related entities.

Fixes #456"
```

---

## 🔄 Pull Request Process

### Before Submitting PR

1. **Create Feature Branch**
   ```bash
   git checkout -b feature/user-authentication-improvements
   ```

2. **Make Changes**
   - Follow coding standards
   - Add tests
   - Update documentation

3. **Validate Changes**
   ```bash
   # Run linting
   dotnet format
   npm run lint:fix

   # Run tests
   dotnet test
   npm test

   # Check code coverage
   npm run test:coverage
   ```

4. **Commit with Conventional Messages**
   ```bash
   git add .
   git commit -m "feat: add password reset"
   ```

5. **Push to Remote**
   ```bash
   git push origin feature/user-authentication-improvements
   ```

### PR Template (Use This Format)

```markdown
## Description
Brief description of changes

## Related Issue
Fixes #123

## Changes Made
- Change 1
- Change 2
- Change 3

## screenshots/Testing
If UI changes, provide screenshots.
Describe how to test the changes.

## Checklist
- [ ] Code follows coding standards
- [ ] Tests added/updated
- [ ] Documentation updated
- [ ] No breaking changes
- [ ] All tests passing
```

### Review & Merge Process

1. **Request Review** - Tag relevant reviewers
2. **Address Feedback** - Make requested changes
3. **Re-request Review** - After fixes
4. **Merge** - Once approved and CI passes

### Merge Strategy
- **Squash**: For single logical changes
- **Rebase**: For feature branches
- **Merge Commit**: Rarely (for major releases)

---

## 🧪 Testing Requirements

### Backend Tests (C#)

```csharp
// Unit Test Example
[Fact]
public async Task AuthenticateAsync_WithValidCredentials_ReturnsToken()
{
    // Arrange
    var request = new LoginRequest { Email = "test@example.com", Password = "password" };
    var user = new User { Email = "test@example.com" };
    _userRepository.Setup(r => r.GetByEmailAsync(It.IsAny<string>()))
        .ReturnsAsync(user);

    // Act
    var result = await _service.AuthenticateAsync(request);

    // Assert
    Assert.True(result.IsSuccess);
    Assert.NotEmpty(result.Data.Token);
}

// Integration Test Example
[Fact]
public async Task AuthLoginEndpoint_WithValidCredentials_Returns200()
{
    // Arrange
    var client = _factory.CreateClient();

    // Act
    var response = await client.PostAsJsonAsync("/api/auth/login", 
        new { email = "test@example.com", password = "password" });

    // Assert
    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
}
```

**Coverage Requirements:**
- Minimum 70% code coverage
- 100% coverage for critical paths (auth, security)
- All public APIs must have tests

### Frontend Tests (Jest)

```javascript
// Unit Test Example
import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { LoginForm } from './LoginForm'

test('renders login form', () => {
  render(<LoginForm />)
  expect(screen.getByLabelText(/email/i)).toBeInTheDocument()
  expect(screen.getByLabelText(/password/i)).toBeInTheDocument()
})

test('submits form with credentials', async () => {
  const user = userEvent.setup()
  render(<LoginForm onSubmit={jest.fn()} />)
  
  await user.type(screen.getByLabelText(/email/i), 'test@example.com')
  await user.type(screen.getByLabelText(/password/i), 'password')
  await user.click(screen.getByRole('button', { name: /login/i }))
  
  expect(jest.fn()).toHaveBeenCalled()
})
```

### Running Tests

```bash
# Backend
dotnet test                          # Run all tests
dotnet test --filter Category=Auth   # Run specific category
dotnet test /p:CollectCoverage=true  # With coverage

# Frontend
npm test                             # Run all tests
npm run test:watch                   # Watch mode
npm run test:coverage                # With coverage report
npm run test:ci                      # CI mode (no watch)
```

---

## 📚 Documentation

### Code Documentation

**C# XML Documentation:**
```csharp
/// <summary>
/// Authenticates a user with email and password.
/// </summary>
/// <param name="email">User email address</param>
/// <param name="password">User password</param>
/// <returns>JWT token if successful</returns>
/// <exception cref="UnauthorizedAccessException">Thrown when credentials are invalid</exception>
public async Task<string> AuthenticateAsync(string email, string password)
{
    // Implementation
}
```

**JSDoc Documentation:**
```javascript
/**
 * Authenticates user and stores JWT token
 * @param {string} email - User email address
 * @param {string} password - User password
 * @returns {Promise<AuthResponse>} JWT token
 * @throws {Error} When authentication fails
 */
const authenticate = async (email, password) => {
  // Implementation
}
```

### README Requirements

Update relevant README sections when:
- Adding new features
- Changing configuration
- Adding new endpoints
- Changing deployment process

### API Documentation

- Keep Swagger comments updated
- Document all request/response schemas
- Add example usage for complex endpoints
- Document error responses

---

## 🐛 Reporting Issues

### Security Issues

**⚠️ DO NOT open public issues for security vulnerabilities**

Report to: security@grtassist.com with:
- Description of vulnerability
- Steps to reproduce
- Potential impact
- Suggested fix (if available)

### Bug Reports

Use the bug report template:

```markdown
## Bug Description
Clear and concise description of the bug.

## Steps to Reproduce
1. Step 1
2. Step 2
3. Step 3

## Expected Behavior
What should happen

## Actual Behavior
What actually happened

## Environment
- OS: Windows 10 / macOS / Linux
- .NET Version: 7.0.x
- Browser: Chrome 120.0 (if applicable)

## Screenshots
If applicable, add screenshots

## Logs
Include relevant error logs
```

### Feature Requests

```markdown
## Feature Description
Clear description of the feature

## Use Case
Why is this feature needed?

## Proposed Solution
How should this work?

## Alternatives
Other approaches considered
```

---

## 🎓 Resources

- [.NET Documentation](https://docs.microsoft.com/dotnet/)
- [React Documentation](https://react.dev)
- [TypeScript Handbook](https://www.typescriptlang.org/docs/)
- [Git Documentation](https://git-scm.com/doc)
- [Conventional Commits](https://www.conventionalcommits.org/)

---

## ✉️ Contact

- **Questions**: Open a discussion or issue
- **Security**: security@grtassist.com
- **General**: support@grtassist.com

---

**Thank you for contributing! 🎉**
