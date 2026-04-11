# GRT Torch Bearer - PROJECT BLUEPRINT ANALYSIS (After State)

**Date**: April 4, 2026  
**Target State**: Enterprise-Grade Microservices-Ready Architecture  
**Status**: 🟡 **PLANNING** - To be implemented

---

## 🏗️ Target Architecture Structure

```
grt-torch-bearer/
├── 📁 backend/
│   ├── Models/
│   │   ├── UserRegistration.cs
│   │   ├── IdentityVerification.cs
│   │   ├── UserProfile.cs
│   │   ├── MarketActivation.cs
│   │   ├── AdvancedFeatures.cs
│   │   ├── BusinessAccount.cs
│   │   └── AuditLog.cs
│   │
│   ├── Services/
│   │   ├── UserJourneyService.cs
│   │   ├── RegistrationService.cs
│   │   ├── IdentityVerificationService.cs
│   │   ├── ProfileService.cs
│   │   ├── MarketActivationService.cs
│   │   ├── BusinessService.cs
│   │   └── TrustScoreService.cs
│   │
│   ├── Controllers/
│   │   ├── RegistrationController.cs
│   │   ├── IdentityController.cs
│   │   ├── ProfileController.cs
│   │   ├── MarketController.cs
│   │   ├── BusinessController.cs
│   │   └── AnalyticsController.cs
│   │
│   ├── Database/
│   │   ├── GrtDbContext.cs
│   │   ├── Migrations/
│   │   ├── Scripts/
│   │   │   ├── 001_CreateDatabase.sql
│   │   │   ├── 002_CreateTables.sql
│   │   │   ├── 003_CreateViews.sql
│   │   │   ├── 004_CreateStoredProcedures.sql
│   │   │   └── 005_CreateIndexes.sql
│   │   └── Seeds/
│   │       └── InitialData.sql
│   │
│   ├── Middleware/
│   │   ├── JourneyTrackingMiddleware.cs
│   │   ├── AuditLoggingMiddleware.cs
│   │   └── ValidationMiddleware.cs
│   │
│   └── appsettings.json
│
├── 📁 frontend/
│   ├── grt-website/
│   │   ├── src/
│   │   │   ├── components/
│   │   │   │   ├── Registration/
│   │   │   │   │   ├── RegistrationStep1.tsx
│   │   │   │   │   ├── RegistrationStep2.tsx
│   │   │   │   │   └── RegistrationStep3.tsx
│   │   │   │   ├── Profile/
│   │   │   │   │   ├── ProfileBuilder.tsx
│   │   │   │   │   ├── PortfolioManager.tsx
│   │   │   │   │   └── SkillsManager.tsx
│   │   │   │   ├── Market/
│   │   │   │   │   ├── JobsBoard.tsx
│   │   │   │   │   ├── LeadsManager.tsx
│   │   │   │   │   └── CollaborationHub.tsx
│   │   │   │   └── Dashboard/
│   │   │   │       ├── UserJourneyDashboard.tsx
│   │   │   │       ├── TrustScoreDisplay.tsx
│   │   │   │       └── ProgressTracker.tsx
│   │   │   │
│   │   │   ├── pages/
│   │   │   │   ├── Journey.tsx
│   │   │   │   ├── Market.tsx
│   │   │   │   └── Business.tsx
│   │   │   │
│   │   │   ├── services/
│   │   │   │   ├── journeyService.ts
│   │   │   │   ├── marketService.ts
│   │   │   │   └── businessService.ts
│   │   │   │
│   │   │   └── types/
│   │   │       ├── user.ts
│   │   │       ├── business.ts
│   │   │       └── journey.ts
│   │   │
│   │   └── package.json
│   │
│   └── grt-admin/
│       ├── src/
│       │   ├── pages/
│       │   │   ├── UserJourneyAnalytics.tsx
│       │   │   ├── BusinessManagement.tsx
│       │   │   ├── VerificationQueue.tsx
│       │   │   └── ReportsPage.tsx
│       │   │
│       │   └── components/
│       │       ├── JourneyVisualization.tsx
│       │       ├── VerificationWorkflow.tsx
│       │       └── ComplianceDashboard.tsx
│       │
│       └── package.json
│
├── 📁 mobile/
│   ├── grt-mobile/
│   │   ├── screens/
│   │   │   ├── JourneyScreen.tsx
│   │   │   ├── RegistrationScreen.tsx
│   │   │   ├── ProfileScreen.tsx
│   │   │   └── MarketScreen.tsx
│   │   │
│   │   └── package.json
│
├── 📁 database/
│   ├── schemas/
│   │   ├── mssql/
│   │   │   ├── 001_users.sql
│   │   │   ├── 002_registration.sql
│   │   │   ├── 003_identity.sql
│   │   │   ├── 004_profiles.sql
│   │   │   ├── 005_market_activation.sql
│   │   │   ├── 006_advanced_features.sql
│   │   │   ├── 007_business_accounts.sql
│   │   │   ├── 008_analytics.sql
│   │   │   └── 009_complete_schema.sql
│   │   │
│   │   └── migrations/
│   │       ├── 001_initial_schema.cs
│   │       └── 002_add_journey_tables.cs
│   │
│   └── seeds/
│       └── sample_data.sql
│
├── 📁 documentation/
│   ├── USER_JOURNEY.md
│   ├── BUSINESS_JOURNEY.md
│   ├── DATABASE_SCHEMA.md
│   ├── API_ENDPOINTS.md
│   ├── IMPLEMENTATION_GUIDE.md
│   └── MONETIZATION_STRATEGY.md
│
├── 📁 .github/
│   ├── workflows/
│   │   ├── ci-cd.yml
│   │   ├── database-migration.yml
│   │   └── security-audit.yml
│   │
│   ├── ISSUE_TEMPLATE/
│   │   ├── bug_report.md
│   │   ├── feature_request.md
│   │   └── user_journey_issue.md
│   │
│   └── pull_request_template.md
│
├── 📁 infrastructure/
│   ├── docker/
│   │   ├── Dockerfile.mssql
│   │   └── docker-compose.database.yml
│   │
│   └── kubernetes/
│       ├── database-deployment.yaml
│       └── migration-job.yaml
│
├── 📁 scripts/
│   ├── setup-database.sh
│   ├── migrate-database.sh
│   ├── seed-data.sh
│   ├── backup-database.sh
│   └── github-setup.sh
│
├── README.md
├── LICENSE
├── .gitignore
└── package.json
```

---

## 🎯 Target Metrics - AFTER State

| Aspect | Before | After | Change |
|--------|--------|-------|--------|
| **Folder Structure** | 1 (flat) | 12 (layered) | ✅ +1100% |
| **Backend Files (.cs)** | 20 (mixed) | 50+ (organized) | ✅ +150% |
| **Frontend Components** | 12 | 30+  | ✅ +150% |
| **Controllers** | 2/6 | 6/6 | ✅ 100% complete |
| **Services** | 6/13 | 13/13 | ✅ 100% complete |
| **Database Schemas** | 0 | 9 | ✅ Complete |
| **Scripts/Automation** | 0 | 5 | ✅ New |
| **Documentation** | 3 | 12 | ✅ +300% |
| **CI/CD Workflows** | 1 | 3 | ✅ +200% |
| **GitHub Templates** | 0 | 4 | ✅ New |

---

## 🏛️ Architectural Layers

### Backend Architecture
```
Layer 1: Controllers (HTTP Entry Points)
    ↓
Layer 2: Services (Business Logic)
    ↓
Layer 3: Models/DTOs (Data Transfer)
    ↓
Layer 4: Database (Persistence - EF Core)
    ↓
Layer 5: Middleware (Cross-Cutting Concerns)
```

### Frontend Architecture (Website)
```
pages/
    ↓ (Top-level route components)
components/
    ├── Registration (Feature Module)
    ├── Profile (Feature Module)
    ├── Market (Feature Module)
    └── Dashboard (Feature Module)
        ↓
services/ (API Integration)
        ↓
types/ (TypeScript Definitions)
```

---

## 📦 Backend Components - Target

### Controllers (6 total)
1. **RegistrationController.cs** - User registration flow
2. **IdentityController.cs** - KYC/Identity verification
3. **ProfileController.cs** - User profile management
4. **MarketController.cs** - Market/jobs/leads
5. **BusinessController.cs** - Business account management
6. **AnalyticsController.cs** - Analytics & reporting

### Services (13 total)
1. **UserJourneyService.cs** - Track user progression
2. **RegistrationService.cs** - Registration business logic
3. **IdentityVerificationService.cs** - KYC verification
4. **ProfileService.cs** - Profile management
5. **MarketActivationService.cs** - Market features
6. **BusinessService.cs** - Business operations
7. **TrustScoreService.cs** - Trust scoring engine
8. **RiskDetectionService.cs** - Risk assessment ✅ (exists)
9. **TrustEngineService.cs** - Trust calculation ✅ (exists)
10. **AuthenticationService.cs** - Auth logic ✅ (exists)
11. **IdentityService.cs** - Identity logic ✅ (exists)
12. **SecureEmailService.cs** - Email handling ✅ (exists)
13. **AuditService.cs** - Audit logging (NEW)

### Models (7 total)
1. **UserRegistration.cs** - Registration model
2. **IdentityVerification.cs** - Verification model
3. **UserProfile.cs** - Profile model
4. **MarketActivation.cs** - Market model
5. **AdvancedFeatures.cs** - Advanced features model
6. **BusinessAccount.cs** - Business model
7. **AuditLog.cs** - Audit log model

### Middleware (3 total)
1. **JourneyTrackingMiddleware.cs** - Track user journey
2. **AuditLoggingMiddleware.cs** - Log all operations
3. **ValidationMiddleware.cs** - Validate requests

---

## 🎨 Frontend Components - Target

### Website Application
**Location**: `/frontend/grt-website/src/`

#### Components by Feature Module
1. **Registration Module** (3 components)
   - RegistrationStep1.tsx - Email/password
   - RegistrationStep2.tsx - Personal info
   - RegistrationStep3.tsx - Verification

2. **Profile Module** (3 components)
   - ProfileBuilder.tsx - Create/edit profile
   - PortfolioManager.tsx - Manage portfolio
   - SkillsManager.tsx - Manage skills

3. **Market Module** (3 components)
   - JobsBoard.tsx - Browse jobs
   - LeadsManager.tsx - Manage leads
   - CollaborationHub.tsx - Collaborate

4. **Dashboard Module** (3 components)
   - UserJourneyDashboard.tsx - Journey visualization
   - TrustScoreDisplay.tsx - Show trust score
   - ProgressTracker.tsx - Track progress

#### Pages (3)
- Journey.tsx - Journey page template
- Market.tsx - Market page template
- Business.tsx - Business page template

#### Services (3)
- journeyService.ts - Journey API calls
- marketService.ts - Market API calls
- businessService.ts - Business API calls

#### Types (3)
- user.ts - User types
- business.ts - Business types
- journey.ts - Journey types

### Admin Portal
**Location**: `/frontend/grt-admin/src/`

#### Pages (4)
- UserJourneyAnalytics.tsx - User analytics
- BusinessManagement.tsx - Business admin
- VerificationQueue.tsx - Verification queue
- ReportsPage.tsx - Reports generation

#### Components (3)
- JourneyVisualization.tsx - Visualize journeys
- VerificationWorkflow.tsx - Verification UI
- ComplianceDashboard.tsx - Compliance monitoring

---

## 📱 Mobile App Structure (New)

**Location**: `/mobile/grt-mobile/`

#### Screens (4)
- JourneyScreen.tsx - User journey screen
- RegistrationScreen.tsx - Mobile registration
- ProfileScreen.tsx - Mobile profile
- MarketScreen.tsx - Mobile market

---

## 🗄️ Database Structure

### SQL Schemas (9 files)
1. **001_users.sql** - User management tables
2. **002_registration.sql** - Registration tables
3. **003_identity.sql** - Identity verification tables
4. **004_profiles.sql** - User profile tables
5. **005_market_activation.sql** - Market feature tables
6. **006_advanced_features.sql** - Advanced features tables
7. **007_business_accounts.sql** - Business account tables
8. **008_analytics.sql** - Analytics/audit tables
9. **009_complete_schema.sql** - All tables combined

### EF Core Migrations (2 files)
1. **001_initial_schema.cs** - Initial schema setup
2. **002_add_journey_tables.cs** - Add journey tracking

### Seed Data
- **sample_data.sql** - Test data

---

## 📚 Documentation (New Files)

1. **USER_JOURNEY.md** - User journey documentation
2. **BUSINESS_JOURNEY.md** - Business journey docs
3. **DATABASE_SCHEMA.md** - Database schema details
4. **API_ENDPOINTS.md** - API endpoint reference
5. **IMPLEMENTATION_GUIDE.md** - Implementation steps
6. **MONETIZATION_STRATEGY.md** - Revenue model

---

## 🛠️ Infrastructure & DevOps

### GitHub Workflows (3)
1. **ci-cd.yml** - CI/CD pipeline
2. **database-migration.yml** - Database migration
3. **security-audit.yml** - Security checks

### Docker
- **Dockerfile.mssql** - MSSQL container
- **docker-compose.database.yml** - Database compose

### Kubernetes
- **database-deployment.yaml** - K8s database deployment
- **migration-job.yaml** - K8s migration job

### Automation Scripts (5)
- **setup-database.sh** - Initial database setup
- **migrate-database.sh** - Run migrations
- **seed-data.sh** - Seed database
- **backup-database.sh** - Backup database
- **github-setup.sh** - GitHub configuration

---

## 🔐 Security Enhancements (In Target)

1. ✅ JWT Bearer Authentication (ALREADY DONE)
2. ✅ CORS Hardening (ALREADY DONE)
3. ✅ Security Headers (ALREADY DONE)
4. ✅ Serilog Logging (ALREADY DONE)
5. ✅ HTTPS/TLS Support (ALREADY DONE)
6. ✅ Swagger JWT Support (ALREADY DONE)
7. ❌ Rate Limiting Middleware (NEW)
8. ❌ Request Validation Middleware (NEW)
9. ❌ Audit Logging Middleware (NEW)
10. ❌ Journey Tracking Middleware (NEW)

---

## 📊 Summary - Target State

**Status**: 🟢 **ENTERPRISE-READY**

- ✅ **Clean Architecture** with clear layer separation
- ✅ **Scalability** through modular services
- ✅ **Maintainability** with organized structure
- ✅ **Documentation** comprehensive and complete
- ✅ **Testing** infrastructure ready for all layers
- ✅ **Deployment** automation and CI/CD setup
- ✅ **Security** hardened at all layers
- ✅ **DevOps** complete with scripts and containers
- ✅ **Mobile-Ready** with dedicated app structure
- ✅ **Admin Portal** for management and analytics

---

## 📋 Implementation Checklist

- [ ] Create backend folder structure
- [ ] Migrate existing backend files to new locations
- [ ] Create new backend services and controllers
- [ ] Create frontend folder structure
- [ ] Organize React components by feature modules
- [ ] Create mobile app structure
- [ ] Create database SQL schema files
- [ ] Create database seed files
- [ ] Create documentation files
- [ ] Create infrastructure files
- [ ] Create automation scripts
- [ ] Create GitHub templates
- [ ] Update root package.json
- [ ] Create root .gitignore
- [ ] Final validation and testing

---

## Next Steps
1. See `GAP_ANALYSIS.md` for detailed list of what to create
2. Begin implementation Phase 1: Backend Restructure
3. Follow with Phase 2: Frontend Restructure
4. Complete with Phase 3: Infrastructure & Docs

