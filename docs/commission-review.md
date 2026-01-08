# DeliveryDost - Commission & Accounting Review

This document contains the last 3 discussion topics for easy review.

---

## Table of Contents
1. [Operations & Accounting Tables in Stakeholder Chain](#1-operations--accounting-tables-in-stakeholder-chain)
2. [Commission Master Configuration](#2-commission-master-configuration)
3. [Page URLs for Commission Configuration](#3-page-urls-for-commission-configuration)

---

## 1. Operations & Accounting Tables in Stakeholder Chain

### STAKEHOLDER CHAIN ANALYSIS

#### 1.1 User & Stakeholder Tables ✅ Complete

| Table | Purpose | Stakeholders |
|-------|---------|--------------|
| `Users` | Central user store with Role (Admin, DPCM, DP, BC, EC, Inspector) | All |
| `DeliveryPartnerProfiles` | DP-specific data (vehicle, documents, earnings) | DP |
| `DPCManagers` | DPCM data (region, managed DPs, commission) | DPCM |
| `BusinessConsumerProfiles` | BC business data | BC/DBC |
| `Inspectors` | Inspector assignment, case handling | Inspector |

#### 1.2 KYC & Onboarding Tables ✅ Complete

| Table | Purpose |
|-------|---------|
| `KYCRequests` | KYC status tracking |
| `AadhaarVerifications` | Aadhaar verification |
| `PANVerifications` | PAN verification |
| `BankVerifications` | Bank account verification |
| `PoliceVerifications` | Police verification for DP |
| `VehicleLicenseVerifications` | Vehicle/license verification |

#### 1.3 Service Area & Pricing Tables ✅ Complete

| Table | Purpose | Accounting Impact |
|-------|---------|-------------------|
| `ServiceAreas` | Geofencing for DP/DPCM | Delivery matching |
| `DPPricingConfigs` | Per-DP pricing rules | DP earnings calculation |
| `DPCMCommissionConfigs` | DPCM commission rates | DPCM commission calculation |
| `PlatformFeeConfigs` | Platform fee structure | Platform revenue |
| `DeliveryPricings` | Delivery-specific pricing | Per-delivery cost breakdown |

#### 1.4 Delivery Lifecycle Tables ✅ Complete

| Table | Purpose | Accounting Impact |
|-------|---------|-------------------|
| `Deliveries` | Main delivery records | All transactions linked |
| `DeliveryEvents` | State machine history | Audit trail |
| `DeliveryMatchingHistories` | DP matching attempts | Matching analytics |
| `DPAvailabilities` | DP online/offline status | Matching eligibility |
| `ProofOfDeliveries` | POD photos, signatures | Delivery completion proof |
| `BCPickupLocations` | BC pickup addresses | Origin point |
| `SavedAddresses` | Reusable addresses | Quick delivery creation |

#### 1.5 Wallet & Financial Tables ✅ Complete

| Table | Purpose | Stakeholder Flow |
|-------|---------|------------------|
| `Wallets` | Each user's wallet | Admin→DPCM→DP, BC→Platform |
| `WalletTransactions` | All money movements | Complete ledger |
| `Payments` | Payment gateway transactions | BC payment→Platform |
| `Settlements` | Batch settlement records | Platform→DP, Platform→DPCM |
| `SettlementItems` | Individual settlement line items | Per-delivery settlement |
| `CommissionRecords` | Commission calculations | DPCM/Platform commission |

#### 1.6 Accounting Flow - Stakeholder Chain

```
BC/DBC (Creates Delivery)
    │
    ├──► Payment (BC pays platform)
    │         │
    │         ▼
    │    WalletTransactions (BC wallet debit)
    │         │
    │         ▼
    ├──► DeliveryPricings (Price breakdown)
    │         │
    │         ▼
    │    CommissionRecords (Platform fee, DPCM commission, DP earning)
    │         │
    │         ▼
    ├──► DP Completes Delivery
    │         │
    │         ▼
    │    Settlements (Batch settlement)
    │         │
    │         ├──► SettlementItems (DP earning credited)
    │         │         │
    │         │         ▼
    │         │    WalletTransactions (DP wallet credit)
    │         │
    │         └──► CommissionRecords (DPCM commission)
    │                   │
    │                   ▼
    │              WalletTransactions (DPCM wallet credit)
    │
    ▼
Platform Revenue (Platform fee retained)
```

#### 1.7 Complaint & Penalty Tables ✅ Complete

| Table | Purpose | Accounting Impact |
|-------|---------|-------------------|
| `Complaints` | Complaint records | Triggers investigation |
| `ComplaintEvidences` | Uploaded proof | Evidence storage |
| `ComplaintComments` | Discussion thread | Case history |
| `ComplaintSLAConfigs` | SLA rules | Breach penalties |
| `SLABreaches` | SLA violation records | Auto penalties |
| `FieldVisits` | Inspector field visits | Investigation costs |
| `FieldVisitEvidences` | Field evidence | Investigation proof |
| `InvestigationReports` | Final verdicts | Penalty decisions |

**Penalty Flow:**
```
Complaint Filed → Inspector Assigned → Investigation
         ↓
    Verdict: Penalty Applied
         ↓
    WalletTransactions (Penalty debit from DP/BC)
         ↓
    CommissionRecords (Compensation credit if applicable)
```

#### 1.8 Subscription & Billing Tables ✅ Complete

| Table | Purpose |
|-------|---------|
| `SubscriptionPlans` | Plan definitions |
| `UserSubscriptions` | User's active subscriptions |
| `SubscriptionInvoices` | Billing invoices |
| `PromoCodes` | Discount codes |
| `PromoCodeUsages` | Promo usage tracking |
| `Invoices` | BC invoices |
| `InvoiceItems` | Invoice line items |

#### 1.9 Audit & Compliance Tables ✅ Complete

| Table | Purpose |
|-------|---------|
| `AuthAuditLogs` | Login/logout events |
| `AdminAuditLogs` | Admin actions (KYC approval, bans, etc.) |
| `UserSessions` | Active sessions |
| `ApiKeyUsageLogs` | API usage tracking |

#### 1.10 Summary: All Required Tables Exist ✅

| Category | Table Count | Status |
|----------|-------------|--------|
| User & Auth | 7 | ✅ |
| KYC & Registration | 7 | ✅ |
| Profile Tables | 4 | ✅ |
| Service Area & Geo | 1 | ✅ |
| Pricing & Commission | 4 | ✅ |
| Delivery & Matching | 6 | ✅ |
| Wallet & Payments | 6 | ✅ |
| Complaints & Inspection | 10 | ✅ |
| Subscriptions & Billing | 7 | ✅ |
| Referrals & Donations | 5 | ✅ |
| Admin & Config | 2 | ✅ |
| Masters (Pincode/State) | 4 | ✅ |
| BC API Integration | 6 | ✅ |
| Pool Routes & Fleet | 7 | ✅ |
| Notifications | 7 | ✅ |
| Bidding & Courier | 6 | ✅ |

**Total: 87 Tables** - Full accounting chain from **Admin → DPCM → DP** and **BC → Platform → Settlement** is fully supported.

---

## 2. Commission Master Configuration

### 2.1 DPCMCommissionConfig (DPCM Commission Master)

**Table:** `DPCMCommissionConfigs`

| Field | Type | Description |
|-------|------|-------------|
| `DPCMId` | GUID | Links to specific DPCM |
| `CommissionType` | String | `PERCENTAGE` or `FLAT_PER_DELIVERY` |
| `CommissionValue` | Decimal | Rate (e.g., 5 = 5% or ₹5) |
| `MinCommissionAmount` | Decimal | Floor amount (e.g., ₹2 minimum) |
| `MaxCommissionAmount` | Decimal | Cap amount (e.g., ₹50 maximum) |
| `EffectiveFrom` | DateTime | Start date |
| `EffectiveTo` | DateTime | End date (null = active) |

**Example:**
- DPCM earns **5% commission** on each delivery in their cluster
- Minimum ₹2 per delivery, Maximum ₹50 per delivery

### 2.2 PlatformFeeConfig (Platform Fee Master)

**Table:** `PlatformFeeConfigs`

| Field | Type | Description |
|-------|------|-------------|
| `FeeType` | String | `PLATFORM_COMMISSION`, `GST`, `PEAK_SURCHARGE` |
| `FeeCalculationType` | String | `PERCENTAGE` or `FLAT` |
| `FeeValue` | Decimal | Rate value |
| `ApplicableRoles` | JSON | `["DP", "DPCM", "DBC"]` |
| `Conditions` | JSON | `{"timeRange": "18:00-21:00"}` for peak hours |
| `EffectiveFrom/To` | DateTime | Validity period |

**Example:**
- Platform takes **10% commission** on all deliveries
- **18% GST** applied to platform fee
- **₹10 Peak Surcharge** during 18:00-21:00

### 2.3 DPPricingConfig (DP Pricing Master)

**Table:** `DPPricingConfigs`

| Field | Type | Description |
|-------|------|-------------|
| `DPId` | GUID | Links to specific DP |
| `PerKmRate` | Decimal | Rate per kilometer (e.g., ₹8/km) |
| `PerKgRate` | Decimal | Rate per kilogram (e.g., ₹2/kg) |
| `MinCharge` | Decimal | Minimum delivery charge (e.g., ₹30) |
| `MaxDistanceKm` | Decimal | Maximum serviceable distance (default 20km) |
| `PrioritySurcharge` | Decimal | Extra for priority delivery |
| `PeakHourSurcharge` | Decimal | Extra during peak hours |

**Example:**
- DP charges ₹8/km + ₹2/kg
- Minimum charge ₹30
- ₹20 extra for priority delivery

### 2.4 DeliveryPricing (Per-Delivery Price Breakdown)

**Table:** `DeliveryPricings`

| Field | Description |
|-------|-------------|
| `DistanceKm` | Actual distance |
| `WeightKg` | Package weight |
| `Subtotal` | Base calculation |
| `Surcharges` | JSON: `[{"type": "PEAK_HOUR", "amount": 10.0}]` |
| `GSTPercentage/Amount` | Tax calculation |
| `TotalAmount` | Final BC payment |
| `DPEarning` | DP's share |
| `DPCMCommission` | DPCM's share |
| `PlatformFee` | Platform's share |

### 2.5 CommissionRecord (Actual Commission Tracking)

**Table:** `CommissionRecords`

| Field | Description |
|-------|-------------|
| `DeliveryId` | Links to delivery |
| `DPId` | Delivery Partner |
| `DPCMId` | Cluster Manager (nullable) |
| `DeliveryAmount` | Total delivery value |
| `DPEarning` | DP's actual earning |
| `DPCMCommission` | DPCM's actual commission |
| `PlatformFee` | Platform's actual fee |
| `Status` | `PENDING` or `SETTLED` |

### 2.6 Commission Calculation Flow

```
BC Pays ₹100 for Delivery
         │
         ▼
    ┌────────────────────────────────────┐
    │    COMMISSION BREAKDOWN            │
    ├────────────────────────────────────┤
    │  Platform Fee (10%)    = ₹10.00    │
    │  GST on Platform (18%) = ₹1.80     │
    │  DPCM Commission (5%)  = ₹5.00     │
    │  DP Earning (balance)  = ₹83.20    │
    └────────────────────────────────────┘
         │
         ▼
    CommissionRecord Created
    (Status: PENDING)
         │
         ▼
    Settlement Batch Run
         │
         ├─► DP Wallet Credit: ₹83.20
         ├─► DPCM Wallet Credit: ₹5.00
         └─► Platform Revenue: ₹11.80
         │
         ▼
    CommissionRecord Updated
    (Status: SETTLED)
```

### 2.7 Configuration Hierarchy

```
SystemConfigs (Global defaults)
      │
      ▼
PlatformFeeConfig (Platform-wide fees)
      │
      ▼
DPCMCommissionConfig (Per-DPCM rates)
      │
      ▼
DPPricingConfig (Per-DP rates)
      │
      ▼
DeliveryPricing (Actual per-delivery calculation)
      │
      ▼
CommissionRecord (Final distribution record)
```

The system supports **time-based effective dates**, so you can schedule commission changes in advance without disrupting current operations.

---

## 3. Page URLs for Commission Configuration

### 3.1 Current Pages (Implemented)

#### Admin Pages (`/Admin/...`)

| URL | Description | Commission Related |
|-----|-------------|-------------------|
| `/Admin/StakeholderOnboarding` | Register new stakeholders | Sets DPCM commission when registering |
| `/Admin/Stakeholders` | View all stakeholders | Shows commission info |
| `/Admin/StakeholderDetail/{id}` | Stakeholder details | View commission config |
| `/Admin/DPCMReport` | DPCM Report | Shows `CommissionType`, `CommissionValue`, `TotalEarnings` |
| `/Admin/DeliveryPartnerReport` | DP Report | Shows `PerKgRate`, `PerKmRate`, `MinCharge` |

#### DPCM Pages (`/Dpcm/...`)

| URL | Description | Commission Related |
|-----|-------------|-------------------|
| `/Dpcm/Register` | DPCM Registration | Sets default 5% commission |
| `/Dpcm/Dashboard` | DPCM Dashboard | Shows `TotalCommission`, `MonthlyCommission` |
| `/Dpcm/MyDPs` | Managed DPs | Shows DP earnings |

#### Wallet Pages (`/Wallet/...`)

| URL | Description | Commission Related |
|-----|-------------|-------------------|
| `/Wallet` | Wallet Dashboard | Shows earnings summary |
| `/Wallet/Transactions` | Transaction History | Shows `COMMISSION`, `PLATFORM_FEE` categories |
| `/Wallet/Settlements` | Settlements (DP only) | Shows commission deductions |
| `/Wallet/SettlementDetail/{id}` | Settlement Details | Shows per-delivery commission breakdown |

#### Delivery Pages (`/Delivery/...`)

| URL | Description | Commission Related |
|-----|-------------|-------------------|
| `/Delivery/Create` | Create Delivery | Uses pricing config for quote |
| `/Delivery/Details/{id}` | Delivery Details | Shows `EstimatedPrice`, `FinalPrice` |

### 3.2 Not Yet Implemented (Commission Master Pages)

The following pages are **NOT built yet** but are needed for commission configuration:

| Proposed URL | Purpose |
|--------------|---------|
| `/Admin/PlatformFees` | Manage Platform Fee Configs |
| `/Admin/PlatformFees/Create` | Add new platform fee |
| `/Admin/PlatformFees/Edit/{id}` | Edit platform fee |
| `/Admin/DPCMCommission` | Manage DPCM Commission Configs |
| `/Admin/DPCMCommission/Edit/{id}` | Edit DPCM commission |
| `/Admin/DPPricing` | Manage DP Pricing Configs |
| `/Admin/DPPricing/Edit/{id}` | Edit DP pricing |
| `/Admin/Settings` | System-wide settings |

### 3.3 Commission Flow Diagram

```
                    ┌──────────────────────────────────────┐
                    │     ADMIN CONFIGURATION (Missing)    │
                    │  /Admin/PlatformFees                 │
                    │  /Admin/DPCMCommission               │
                    │  /Admin/DPPricing                    │
                    └──────────────────┬───────────────────┘
                                       │
         ┌─────────────────────────────┼─────────────────────────────┐
         ▼                             ▼                             ▼
┌─────────────────┐         ┌─────────────────────┐       ┌─────────────────┐
│ DPCM Onboarding │         │  Stakeholder Reg    │       │   DP Pricing    │
│ /Dpcm/Register  │         │ /Admin/Stakeholder  │       │   (Per DP)      │
│ Sets 5% default │         │  Onboarding         │       │                 │
└────────┬────────┘         └──────────┬──────────┘       └────────┬────────┘
         │                             │                           │
         └─────────────────────────────┼───────────────────────────┘
                                       ▼
                           ┌───────────────────────┐
                           │  /Delivery/Create     │
                           │  (Price Calculation)  │
                           └───────────┬───────────┘
                                       │
                                       ▼
                           ┌───────────────────────┐
                           │  Commission Recorded  │
                           │  (DeliveryPricing)    │
                           │  (CommissionRecord)   │
                           └───────────┬───────────┘
                                       │
         ┌─────────────────────────────┼─────────────────────────────┐
         ▼                             ▼                             ▼
┌─────────────────┐         ┌─────────────────────┐       ┌─────────────────┐
│   DP Wallet     │         │   DPCM Wallet       │       │   BC Payment    │
│ /Wallet         │         │   /Dpcm/Dashboard   │       │   /Wallet       │
│ /Wallet/        │         │                     │       │                 │
│  Settlements    │         │                     │       │                 │
└─────────────────┘         └─────────────────────┘       └─────────────────┘
```

### 3.4 Implementation Status Summary

| Category | Status |
|----------|--------|
| **Admin Commission Master UI** | ❌ Not built |
| **DPCM Commission Display** | ✅ Working |
| **DP Pricing Display** | ✅ Working |
| **Wallet/Settlement Pages** | ✅ Working |
| **Delivery Pricing Calculation** | ✅ Working |

**Pages to Build:**
- `/Admin/PlatformFees` - CRUD for PlatformFeeConfig
- `/Admin/DPCMCommission` - CRUD for DPCMCommissionConfig
- `/Admin/DPPricing` - CRUD for DPPricingConfig

---

## Quick Reference

### Entity Files Location
- `src/DeliveryDost.Domain/Entities/DPCMCommissionConfig.cs`
- `src/DeliveryDost.Domain/Entities/PlatformFeeConfig.cs`
- `src/DeliveryDost.Domain/Entities/DPPricingConfig.cs`
- `src/DeliveryDost.Domain/Entities/DeliveryPricing.cs`
- `src/DeliveryDost.Domain/Entities/Wallet.cs` (Contains CommissionRecord)

### Controller Files Location
- `src/DeliveryDost.Web/Controllers/AdminController.cs`
- `src/DeliveryDost.Web/Controllers/DpcmController.cs`
- `src/DeliveryDost.Web/Controllers/WalletController.cs`
- `src/DeliveryDost.Web/Controllers/DeliveryController.cs`
---
*Document generated on: December 23, 2025*