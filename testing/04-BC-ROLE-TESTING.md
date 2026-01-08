# Business Consumer (BC) Role - Manual Testing Documentation

**Document Version:** 1.0
**Created:** December 24, 2024
**Role Under Test:** Business Consumer (BC)
**Testing Type:** Manual Testing Only

---

## Test Scope

This document covers all manual testing for the **Business Consumer (BC)** role including:
- Registration and onboarding
- Dashboard with delivery statistics
- Single and bulk delivery creation
- Pickup locations management
- API settings and integration
- Subscription management
- Bank accounts management
- Wallet and payments

---

## Test Users

| Role | User Name | Mobile Number | Email | OTP | Environment |
|------|-----------|---------------|-------|-----|-------------|
| BC | Business Consumer 1 | 9999000004 | bc@deliverydost.com | 123456 (Static) | Dev/Test |
| BC-2 | Business Consumer 2 | 9999000014 | bc2@deliverydost.com | 123456 (Static) | Dev/Test |
| BC-NEW | New Business | 9999000024 | bcnew@deliverydost.com | 123456 (Static) | Dev/Test |

### Pre-requisites
- BC user must have `Role = "DBC"` (Delivery Business Consumer)
- Active subscription for API access testing
- Pickup locations for delivery testing

---

## Static / Hardcoded Data

| Feature / Module | Static Data | Source | Reason | Risk | Replacement Plan |
|------------------|-------------|--------|--------|------|------------------|
| OTP Verification | Static OTP: 123456 | AccountController | Dev environment | HIGH | SMS Gateway |
| API Keys | Mock generation | ApiSettings | No real API service | HIGH | Real API key service |
| API Analytics | Static counters | BusinessController | Mock data | HIGH | Real analytics |
| Subscription Plans | Hardcoded 3 plans | Subscription views | Config pending | MEDIUM | Admin configurable |
| Webhook Testing | Mock success | WebhookTest | No real endpoint | MEDIUM | Real webhook validation |
| Payment Gateway | Mock success | ProcessPayment | No Razorpay | HIGH | Razorpay integration |
| CSV Validation | Basic format check | BulkCreate | Minimal | LOW | Enhanced validation |
| Price Calculation | Static rates | DeliveryController | Business pending | MEDIUM | Dynamic pricing |

---

## Test Cases

### 1. Authentication & Authorization

#### AUTH-BC-001: BC Login
| Attribute | Value |
|-----------|-------|
| **Test ID** | AUTH-BC-001 |
| **Priority** | HIGH |
| **Preconditions** | BC user exists with complete profile |
| **Steps** | 1. Login with mobile 9999000004<br>2. Enter OTP 123456 |
| **Expected Result** | Redirected to BC Dashboard |
| **Static Data Used** | OTP: 123456 |
| **Result** | PENDING |

#### AUTH-BC-002: BC Access Control
| Attribute | Value |
|-----------|-------|
| **Test ID** | AUTH-BC-002 |
| **Priority** | HIGH |
| **Preconditions** | Logged in as BC |
| **Steps** | 1. Access /Dashboard<br>2. Access /Business/ApiSettings<br>3. Access /Delivery/BulkCreate<br>4. Try /Admin (forbidden) |
| **Expected Result** | BC pages work, others blocked |
| **Static Data Used** | None |
| **Result** | PENDING |

---

### 2. Registration (4 Steps)

#### REG-BC-001: Step 1 - Business Information
| Attribute | Value |
|-----------|-------|
| **Test ID** | REG-BC-001 |
| **Priority** | HIGH |
| **Preconditions** | New BC user |
| **Steps** | 1. Navigate to /Bc/Register<br>2. Fill business name<br>3. Fill owner name<br>4. Select business category<br>5. Enter GSTIN<br>6. Next |
| **Expected Result** | Moves to Step 2 |
| **Static Data Used** | None |
| **Result** | PENDING |

#### REG-BC-002: Step 2 - Bank Details
| Attribute | Value |
|-----------|-------|
| **Test ID** | REG-BC-002 |
| **Priority** | HIGH |
| **Preconditions** | Step 1 complete |
| **Steps** | 1. Enter account holder name<br>2. Enter account number<br>3. Confirm account<br>4. Enter IFSC<br>5. Next |
| **Expected Result** | Moves to Step 3 |
| **Static Data Used** | Bank verification mock |
| **Result** | PENDING |

#### REG-BC-003: Step 3 - Pickup Location
| Attribute | Value |
|-----------|-------|
| **Test ID** | REG-BC-003 |
| **Priority** | HIGH |
| **Preconditions** | Step 2 complete |
| **Steps** | 1. Enter pickup address<br>2. Enter contact name<br>3. Enter contact phone<br>4. Set operating hours<br>5. Next |
| **Expected Result** | Moves to Step 4 |
| **Static Data Used** | None |
| **Result** | PENDING |

#### REG-BC-004: Step 4 - Subscription Selection
| Attribute | Value |
|-----------|-------|
| **Test ID** | REG-BC-004 |
| **Priority** | HIGH |
| **Preconditions** | Step 3 complete |
| **Steps** | 1. View subscription plans<br>2. Select a plan<br>3. Complete registration |
| **Expected Result** | BC profile created, redirected |
| **Static Data Used** | Subscription plans are static |
| **Result** | PENDING |

---

### 3. BC Dashboard

#### DASH-BC-001: View Dashboard
| Attribute | Value |
|-----------|-------|
| **Test ID** | DASH-BC-001 |
| **Priority** | HIGH |
| **Preconditions** | BC logged in |
| **Steps** | 1. Navigate to /Dashboard |
| **Expected Result** | Shows delivery stats, spending, quick actions |
| **Static Data Used** | None |
| **Result** | PENDING |

#### DASH-BC-002: View Delivery Statistics
| Attribute | Value |
|-----------|-------|
| **Test ID** | DASH-BC-002 |
| **Priority** | HIGH |
| **Preconditions** | BC has delivery history |
| **Steps** | 1. View stats cards (today, week, month) |
| **Expected Result** | Accurate delivery counts |
| **Static Data Used** | None |
| **Result** | PENDING |

#### DASH-BC-003: View Spending Summary
| Attribute | Value |
|-----------|-------|
| **Test ID** | DASH-BC-003 |
| **Priority** | HIGH |
| **Preconditions** | BC has completed deliveries |
| **Steps** | 1. View spending summary card |
| **Expected Result** | Shows total spent this month |
| **Static Data Used** | None |
| **Result** | PENDING |

---

### 4. Single Delivery Creation

#### DEL-BC-001: Create Single Delivery
| Attribute | Value |
|-----------|-------|
| **Test ID** | DEL-BC-001 |
| **Priority** | HIGH |
| **Preconditions** | Pickup location exists, wallet has balance |
| **Steps** | 1. Click "Create Delivery"<br>2. Select pickup location<br>3. Enter drop details<br>4. Select package type<br>5. Get estimate<br>6. Submit |
| **Expected Result** | Delivery created |
| **Static Data Used** | Price calculation |
| **Result** | PENDING |

#### DEL-BC-002: Select from Saved Pickup Locations
| Attribute | Value |
|-----------|-------|
| **Test ID** | DEL-BC-002 |
| **Priority** | HIGH |
| **Preconditions** | Multiple pickup locations |
| **Steps** | 1. Open delivery form<br>2. Select pickup from dropdown |
| **Expected Result** | Pickup details populated |
| **Static Data Used** | None |
| **Result** | PENDING |

---

### 5. Bulk Delivery

#### BULK-BC-001: View Bulk Upload Page
| Attribute | Value |
|-----------|-------|
| **Test ID** | BULK-BC-001 |
| **Priority** | HIGH |
| **Preconditions** | BC with active subscription |
| **Steps** | 1. Navigate to /Delivery/BulkCreate |
| **Expected Result** | Shows upload form, template download |
| **Static Data Used** | None |
| **Result** | PENDING |

#### BULK-BC-002: Download CSV Template
| Attribute | Value |
|-----------|-------|
| **Test ID** | BULK-BC-002 |
| **Priority** | HIGH |
| **Preconditions** | On bulk upload page |
| **Steps** | 1. Click "Download Template" |
| **Expected Result** | CSV template file downloads |
| **Static Data Used** | Template is static |
| **Result** | PENDING |

#### BULK-BC-003: Upload Valid CSV
| Attribute | Value |
|-----------|-------|
| **Test ID** | BULK-BC-003 |
| **Priority** | HIGH |
| **Preconditions** | Valid CSV file prepared |
| **Steps** | 1. Select CSV file<br>2. Click Upload<br>3. Wait for validation |
| **Expected Result** | Preview page with parsed orders |
| **Static Data Used** | None |
| **Result** | PENDING |

#### BULK-BC-004: Validate CSV Format
| Attribute | Value |
|-----------|-------|
| **Test ID** | BULK-BC-004 |
| **Priority** | HIGH |
| **Preconditions** | Invalid CSV prepared |
| **Steps** | 1. Upload CSV with wrong columns |
| **Expected Result** | Error showing invalid columns |
| **Static Data Used** | None |
| **Result** | PENDING |

#### BULK-BC-005: Preview Bulk Deliveries
| Attribute | Value |
|-----------|-------|
| **Test ID** | BULK-BC-005 |
| **Priority** | HIGH |
| **Preconditions** | CSV uploaded successfully |
| **Steps** | 1. Review parsed deliveries<br>2. Check price estimates |
| **Expected Result** | All deliveries listed with prices |
| **Static Data Used** | Price calculation |
| **Result** | PENDING |

#### BULK-BC-006: Confirm Bulk Order
| Attribute | Value |
|-----------|-------|
| **Test ID** | BULK-BC-006 |
| **Priority** | HIGH |
| **Preconditions** | Preview confirmed, sufficient balance |
| **Steps** | 1. Click "Confirm Order" |
| **Expected Result** | All deliveries created, summary shown |
| **Static Data Used** | None |
| **Result** | PENDING |

#### BULK-BC-007: View Bulk History
| Attribute | Value |
|-----------|-------|
| **Test ID** | BULK-BC-007 |
| **Priority** | MEDIUM |
| **Preconditions** | Bulk orders exist |
| **Steps** | 1. Navigate to /Delivery/BulkHistory |
| **Expected Result** | List of bulk uploads with status |
| **Static Data Used** | None |
| **Result** | PENDING |

---

### 6. Pickup Locations

#### LOC-BC-001: View Pickup Locations
| Attribute | Value |
|-----------|-------|
| **Test ID** | LOC-BC-001 |
| **Priority** | HIGH |
| **Preconditions** | BC logged in |
| **Steps** | 1. Navigate to /Business/PickupLocations |
| **Expected Result** | List of pickup locations |
| **Static Data Used** | None |
| **Result** | PENDING |

#### LOC-BC-002: Add Pickup Location
| Attribute | Value |
|-----------|-------|
| **Test ID** | LOC-BC-002 |
| **Priority** | HIGH |
| **Preconditions** | On locations page |
| **Steps** | 1. Click "Add Location"<br>2. Fill name, address<br>3. Fill contact details<br>4. Set hours<br>5. Save |
| **Expected Result** | Location added to list |
| **Static Data Used** | None |
| **Result** | PENDING |

#### LOC-BC-003: Edit Pickup Location
| Attribute | Value |
|-----------|-------|
| **Test ID** | LOC-BC-003 |
| **Priority** | MEDIUM |
| **Preconditions** | Location exists |
| **Steps** | 1. Click "Edit"<br>2. Modify fields<br>3. Save |
| **Expected Result** | Location updated |
| **Static Data Used** | None |
| **Result** | PENDING |

#### LOC-BC-004: Delete Pickup Location
| Attribute | Value |
|-----------|-------|
| **Test ID** | LOC-BC-004 |
| **Priority** | MEDIUM |
| **Preconditions** | Non-default location exists |
| **Steps** | 1. Click "Delete"<br>2. Confirm |
| **Expected Result** | Location removed |
| **Static Data Used** | None |
| **Result** | PENDING |

#### LOC-BC-005: Set Default Location
| Attribute | Value |
|-----------|-------|
| **Test ID** | LOC-BC-005 |
| **Priority** | MEDIUM |
| **Preconditions** | Multiple locations |
| **Steps** | 1. Click "Set as Default" |
| **Expected Result** | Location marked default |
| **Static Data Used** | None |
| **Result** | PENDING |

---

### 7. API Settings

#### API-BC-001: View API Settings
| Attribute | Value |
|-----------|-------|
| **Test ID** | API-BC-001 |
| **Priority** | HIGH |
| **Preconditions** | BC with active subscription |
| **Steps** | 1. Navigate to /Business/ApiSettings |
| **Expected Result** | Shows API key (masked), usage, endpoints |
| **Static Data Used** | Analytics are mock |
| **Result** | PENDING |

#### API-BC-002: Generate API Key
| Attribute | Value |
|-----------|-------|
| **Test ID** | API-BC-002 |
| **Priority** | HIGH |
| **Preconditions** | No API key exists |
| **Steps** | 1. Click "Generate API Key" |
| **Expected Result** | New API key generated and shown |
| **Static Data Used** | **YES** - Mock generation |
| **Result** | PENDING |

#### API-BC-003: Regenerate API Key
| Attribute | Value |
|-----------|-------|
| **Test ID** | API-BC-003 |
| **Priority** | HIGH |
| **Preconditions** | API key exists |
| **Steps** | 1. Click "Regenerate"<br>2. Confirm warning |
| **Expected Result** | New key generated, old invalidated |
| **Static Data Used** | **YES** - Mock generation |
| **Result** | PENDING |

#### API-BC-004: Copy API Key
| Attribute | Value |
|-----------|-------|
| **Test ID** | API-BC-004 |
| **Priority** | HIGH |
| **Preconditions** | API key visible |
| **Steps** | 1. Click copy button |
| **Expected Result** | Key copied to clipboard |
| **Static Data Used** | None |
| **Result** | PENDING |

#### API-BC-005: View API Usage Analytics
| Attribute | Value |
|-----------|-------|
| **Test ID** | API-BC-005 |
| **Priority** | HIGH |
| **Preconditions** | On API settings page |
| **Steps** | 1. View usage stats section |
| **Expected Result** | Shows calls today, this month, rate limit |
| **Static Data Used** | **YES** - Mock analytics |
| **Result** | PENDING |

#### API-BC-006: View Rate Limit Usage
| Attribute | Value |
|-----------|-------|
| **Test ID** | API-BC-006 |
| **Priority** | MEDIUM |
| **Preconditions** | On API settings |
| **Steps** | 1. View rate limit progress bar |
| **Expected Result** | Shows current usage vs limit |
| **Static Data Used** | **YES** - Mock data |
| **Result** | PENDING |

#### API-BC-007: View Top Endpoints
| Attribute | Value |
|-----------|-------|
| **Test ID** | API-BC-007 |
| **Priority** | MEDIUM |
| **Preconditions** | On API settings |
| **Steps** | 1. View top endpoints section |
| **Expected Result** | Shows most called endpoints |
| **Static Data Used** | **YES** - Mock data |
| **Result** | PENDING |

#### API-BC-008: View Recent API Errors
| Attribute | Value |
|-----------|-------|
| **Test ID** | API-BC-008 |
| **Priority** | MEDIUM |
| **Preconditions** | On API settings |
| **Steps** | 1. View recent errors section |
| **Expected Result** | Shows recent 4xx/5xx errors |
| **Static Data Used** | **YES** - Mock data |
| **Result** | PENDING |

#### API-BC-009: Set Webhook URL
| Attribute | Value |
|-----------|-------|
| **Test ID** | API-BC-009 |
| **Priority** | HIGH |
| **Preconditions** | On API settings |
| **Steps** | 1. Enter webhook URL<br>2. Save |
| **Expected Result** | Webhook URL saved |
| **Static Data Used** | None |
| **Result** | PENDING |

#### API-BC-010: Test Webhook
| Attribute | Value |
|-----------|-------|
| **Test ID** | API-BC-010 |
| **Priority** | HIGH |
| **Preconditions** | Webhook URL set |
| **Steps** | 1. Click "Test Webhook" |
| **Expected Result** | Shows success/failure of test call |
| **Static Data Used** | **YES** - Mock test |
| **Result** | PENDING |

---

### 8. Subscription

#### SUB-BC-001: View Subscription Plans
| Attribute | Value |
|-----------|-------|
| **Test ID** | SUB-BC-001 |
| **Priority** | HIGH |
| **Preconditions** | BC logged in |
| **Steps** | 1. Navigate to /Subscription |
| **Expected Result** | Shows available plans with features |
| **Static Data Used** | Plans are static |
| **Result** | PENDING |

#### SUB-BC-002: Subscribe to Plan
| Attribute | Value |
|-----------|-------|
| **Test ID** | SUB-BC-002 |
| **Priority** | HIGH |
| **Preconditions** | No active subscription |
| **Steps** | 1. Select a plan<br>2. Proceed to payment<br>3. Complete payment |
| **Expected Result** | Subscription activated |
| **Static Data Used** | **YES** - Payment mock |
| **Result** | PENDING |

#### SUB-BC-003: View Current Subscription
| Attribute | Value |
|-----------|-------|
| **Test ID** | SUB-BC-003 |
| **Priority** | HIGH |
| **Preconditions** | Active subscription |
| **Steps** | 1. Navigate to /Subscription/MySubscription |
| **Expected Result** | Shows plan, expiry, features |
| **Static Data Used** | None |
| **Result** | PENDING |

#### SUB-BC-004: Cancel Subscription
| Attribute | Value |
|-----------|-------|
| **Test ID** | SUB-BC-004 |
| **Priority** | MEDIUM |
| **Preconditions** | Active subscription |
| **Steps** | 1. Click "Cancel Subscription"<br>2. Confirm |
| **Expected Result** | Subscription cancelled at end of period |
| **Static Data Used** | None |
| **Result** | PENDING |

#### SUB-BC-005: View Subscription History
| Attribute | Value |
|-----------|-------|
| **Test ID** | SUB-BC-005 |
| **Priority** | LOW |
| **Preconditions** | Past subscriptions |
| **Steps** | 1. Navigate to /Subscription/History |
| **Expected Result** | List of past subscriptions |
| **Static Data Used** | None |
| **Result** | PENDING |

---

### 9. Bank Accounts

#### BANK-BC-001: View Bank Accounts
| Attribute | Value |
|-----------|-------|
| **Test ID** | BANK-BC-001 |
| **Priority** | HIGH |
| **Preconditions** | BC logged in |
| **Steps** | 1. Navigate to /Business/BankAccounts |
| **Expected Result** | List of bank accounts |
| **Static Data Used** | None |
| **Result** | PENDING |

#### BANK-BC-002: Add Bank Account
| Attribute | Value |
|-----------|-------|
| **Test ID** | BANK-BC-002 |
| **Priority** | HIGH |
| **Preconditions** | On bank accounts page |
| **Steps** | 1. Click "Add Account"<br>2. Fill details<br>3. Save |
| **Expected Result** | Account added |
| **Static Data Used** | IFSC validation local |
| **Result** | PENDING |

---

## Data Visibility Rules

### Data MUST Be Visible to BC

| Data Category | Visibility |
|---------------|------------|
| Own profile | Full access |
| Own deliveries | Full access |
| Own wallet | Full access |
| Own pickup locations | Full access |
| Own API settings | Full access |
| Own subscription | Full access |
| Delivery DP info | Limited contact only |

### Data MUST NOT Be Visible to BC

| Data Category | Reason |
|---------------|--------|
| Other BC data | Privacy |
| DP full profiles | Privacy |
| Admin/DPCM data | Authorization |
| Platform pricing logic | Confidential |
| Other API keys | Security |

---

## API Gap Analysis

| Feature | Current State | Required API | Priority |
|---------|---------------|--------------|----------|
| API Key Management | Mock | Real API gateway | HIGH |
| API Analytics | Mock data | Real analytics | HIGH |
| Webhook Testing | Mock | Real HTTP calls | HIGH |
| Payment Gateway | Mock | Razorpay/PhonePe | HIGH |
| GSTIN Verification | Format only | GST API | MEDIUM |

---

## Edge Cases

| Test ID | Scenario | Expected Behavior |
|---------|----------|-------------------|
| EDGE-BC-001 | Bulk upload > 100 orders | Pagination or limit error |
| EDGE-BC-002 | API rate limit exceeded | 429 Too Many Requests |
| EDGE-BC-003 | Expired subscription API call | 403 with subscription error |
| EDGE-BC-004 | Delete default pickup location | Error or warning |
| EDGE-BC-005 | CSV with special characters | Handle encoding properly |

---

## FLAWS FOUND DURING TESTING

### Date: 2024-12-24

#### FLAW-BC-001: 4-Step Registration Required

| Attribute | Details |
|-----------|---------|
| **Severity** | MEDIUM |
| **Feature** | BC Registration |
| **Location** | `BcController.cs` |
| **Status** | BY DESIGN |

**Description:**
Business Consumers require a 4-step registration wizard with business verification before accessing features.

**Steps Required:**
1. Business Details (Company name, type, GSTIN)
2. Bank Details
3. Documents Upload
4. Review & Submit

**Potential Issues:**
- Session timeout during registration
- GST verification is format-only (mock)
- No actual business verification

---

#### FLAW-BC-002: Mock API Key System

| Attribute | Details |
|-----------|---------|
| **Severity** | HIGH |
| **Feature** | API Settings |
| **Location** | `BcController.cs` |
| **Status** | KNOWN - DEV ONLY |

**Description:**
API key generation and management is mock. No actual API gateway integration.

**Impact:**
- Generated API keys are not validated
- API analytics show mock data
- Webhooks don't actually trigger

---

#### FLAW-BC-003: Mock Subscription System

| Attribute | Details |
|-----------|---------|
| **Severity** | HIGH |
| **Feature** | Subscription Management |
| **Location** | Subscription Services |
| **Status** | KNOWN - DEV ONLY |

**Description:**
Subscription selection and payment processing use mock services.

**Impact:**
- Any subscription can be selected without payment
- Features are not actually gated by subscription
- Billing is not processed

---

#### FLAW-BC-004: Bulk Upload CSV Validation

| Attribute | Details |
|-----------|---------|
| **Severity** | MEDIUM |
| **Feature** | Bulk Delivery Upload |
| **Location** | `BcController.cs` |
| **Status** | NEEDS TESTING |

**Description:**
CSV bulk upload needs thorough testing for:
- File size limits
- Row limits
- Invalid data handling
- Special character encoding

---

#### FLAW-BC-005: Static OTP

| Attribute | Details |
|-----------|---------|
| **Severity** | CRITICAL |
| **Feature** | Authentication |
| **Location** | OtpService |
| **Status** | KNOWN - DEV ONLY |

**Description:**
OTP is hardcoded as `123456` for all users in development environment.

---

### Testing Summary

| Flaw ID | Description | Severity | Status |
|---------|-------------|----------|--------|
| FLAW-BC-001 | 4-step registration required | MEDIUM | BY DESIGN |
| FLAW-BC-002 | Mock API key system | HIGH | KNOWN |
| FLAW-BC-003 | Mock subscription system | HIGH | KNOWN |
| FLAW-BC-004 | Bulk CSV validation needed | MEDIUM | NEEDS TESTING |
| FLAW-BC-005 | Static OTP (dev only) | CRITICAL | KNOWN |

---

## Sign-off

| Role | Name | Date | Signature |
|------|------|------|-----------|
| QA Tester | | | |
| QA Lead | | | |

---

**Document End**
