# Database Schema Documentation

**Database**: MSSQL Server  
**Version**: 1.0.0  
**Last Updated**: April 4, 2026

---

## Overview

GRT Torch Bearer uses a comprehensive relational database schema designed for:
- User identity and authentication
- Registration journeys tracking
- Market activation and listings
- Business account management
- Audit logging and compliance
- Trust score calculation

---

## Database Tables

### Core Tables (8 categories)

#### 1. User Management (users.sql)
- **Users** - Base user records
- **ApiKeys** - API key management
- **LoginLogs** - Login attempt tracking

#### 2. Registration (registration.sql)
- **UserRegistrations** - Registration progress tracking

#### 3. Identity Verification (identity.sql)
- **IdentityVerifications** - KYC verification records
- **KycVerifications** - Alternative KYC format

#### 4. Profiles (profiles.sql)
- **UserProfiles** - User profile information
- **PortfolioItems** - Portfolio entries
- **UserSkills** - User skills and endorsements

#### 5. Market (market_activation.sql)
- **MarketActivations** - Feature activation tracking
- **MarketListings** - Service/product listings

#### 6. Business (business_accounts.sql)
- **BusinessAccounts** - Business account management
- **BusinessTransactions** - Transaction history

#### 7. Advanced Features (advanced_features.sql)
- **AdvancedFeatures** - Premium feature flags
- **VaultItems** - Secure storage vault

#### 8. Analytics & Audit (analytics_audit.sql)
- **AuditLogs** - Comprehensive audit trail
- **UserJourneyLogs** - User journey tracking
- **TrustScoreHistory** - Trust score changes
- **Complaints** - User complaints

---

## Table Relationships

```
Users (Primary Entity)
├── UserRegistrations (1:1)
├── IdentityVerifications (1:N)
├── UserProfiles (1:1)
│   ├── PortfolioItems (1:N)
│   └── UserSkills (1:N)
├── MarketActivations (1:N)
│   └── MarketListings (1:N)
├── BusinessAccounts (1:N)
│   └── BusinessTransactions (1:N)
├── AdvancedFeatures (1:1)
├── VaultItems (1:N)
├── AuditLogs (1:N)
├── UserJourneyLogs (1:N)
├── TrustScoreHistory (1:N)
└── LoginLogs (1:N)
```

---

## Total Database Metrics

- **Total Tables**: 18
- **Total Columns**: 200+
- **Total Indexes**: 20+
- **Estimated Storage**: 1-5GB per 1M users
- **Supported Users**: Billions (horizontal scaling ready)

---

## Performance Indexes

Key indexes for performance:

```sql
-- User/Auth Performance
IX_Users_Email
IX_Users_IsActive
IX_ApiKeys_UserId
IX_LoginLogs_UserId_Date

-- Profile Performance
IX_UserProfiles_UserId
IX_PortfolioItems_ProfileId
IX_UserSkills_ProfileId

-- Market Performance
IX_MarketActivations_UserId
IX_MarketListings_UserId
IX_MarketListings_Active_Category

-- Business Performance
IX_BusinessAccounts_OwnerId
IX_BusinessAccounts_Status
IX_BusinessTransactions_BusinessId_Date

-- Audit Performance
IX_AuditLogs_UserId_Date
IX_AuditLogs_EventType
IX_UserJourneyLogs_UserId
IX_TrustScoreHistory_UserId
```

---

## Execution Order

For fresh database setup, run scripts in order:

1. 001_users.sql
2. 002_registration.sql
3. 003_identity.sql
4. 004_profiles.sql
5. 005_market_activation.sql
6. 006_business_accounts.sql
7. 007_advanced_features.sql
8. 008_analytics_audit.sql
9. 009_complete_schema.sql (validation)

---

## Backup & Recovery

- **Backup Strategy**: Daily incremental + Weekly full
- **Retention**: 30 days
- **Recovery**: Point-in-time (up to 30 days)

---

## Security Considerations

1. **Encryption**: All PII encrypted at rest
2. **Audit Trail**: All changes tracked in AuditLogs
3. **Access Control**: Role-based access via application layer
4. **IP Tracking**: IpAddress tracked in LoginLogs and AuditLogs

---

## Future Enhancements

- [ ] Data warehouse for analytics
- [ ] Materialized views for reporting
- [ ] Archival strategy for old data
- [ ] Replication for high availability
- [ ] Partitioning for large tables

---

## Last Updated

April 4, 2026 - v1.0.0
