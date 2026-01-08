# DPCM Role - Manual Testing Documentation

**Document Version:** 1.0
**Created:** December 24, 2024
**Role Under Test:** Delivery Partner Cluster Manager (DPCM)
**Testing Type:** Manual Testing Only

---

## Test Scope

This document covers all manual testing for the **DPCM** role including:
- Registration and 3-step onboarding
- Dashboard with DP management
- Commission and wallet management
- Settlement reports
- DP recruitment and status management
- Notifications

---

## Test Users

| Role | User Name | Mobile Number | Email | OTP | Environment |
|------|-----------|---------------|-------|-----|-------------|
| DPCM | DPCM Manager 1 | 9999000002 | dpcm@deliverydost.com | 123456 (Static) | Dev/Test |
| DPCM-2 | DPCM Manager 2 | 9999000012 | dpcm2@deliverydost.com | 123456 (Static) | Dev/Test |
| DPCM-NEW | New DPCM (No Profile) | 9999000022 | dpcmnew@deliverydost.com | 123456 (Static) | Dev/Test |

### Pre-requisites
- DPCM user must have `Role = "DPCM"`
- New DPCM should have incomplete profile for registration testing
- DPs should exist linked to DPCM for management testing

---

## Static / Hardcoded Data

| Feature / Module | Static Data | Source | Reason | Risk | Replacement Plan |
|------------------|-------------|--------|--------|------|------------------|
| OTP Verification | Static OTP: 123456 | AccountController | Dev environment | HIGH | SMS Gateway |
| Bank Verification | Mock penny drop | BankVerificationService | No RazorpayX | MEDIUM | RazorpayX API |
| PAN Verification | Format validation only | PANVerificationService | No NSDL API | HIGH | NSDL API |
| Commission Trend | GenerateCommissionTrend() | DpcmController | Mock data | HIGH | Real analytics |
| Onboarding Trend | GenerateOnboardingTrend() | DpcmController | Mock data | MEDIUM | Real analytics |
| Settlement Data | GenerateDummySettlements() | DpcmController | Mock data | HIGH | Real settlement service |
| Transaction History | GenerateDummyTransactions() | DpcmController | Mock data | HIGH | Real wallet transactions |
| Notifications | GenerateDummyNotifications() | DpcmController | Mock data | MEDIUM | Real notification service |
| Commission Rate | Default 5% | DPCManager entity | Business default | LOW | Admin configurable |

---

## Test Cases

### 1. Authentication & Authorization

#### AUTH-DPCM-001: DPCM Login with Valid Credentials
| Attribute | Value |
|-----------|-------|
| **Test ID** | AUTH-DPCM-001 |
| **Priority** | HIGH |
| **Preconditions** | DPCM user exists with complete profile |
| **Steps** | 1. Navigate to /Account/Login<br>2. Enter mobile: 9999000002<br>3. Submit<br>4. Enter OTP: 123456<br>5. Submit |
| **Expected Result** | Redirected to DPCM Dashboard |
| **Static Data Used** | OTP: 123456 |
| **Result** | PENDING |

#### AUTH-DPCM-002: New DPCM Login (Incomplete Profile)
| Attribute | Value |
|-----------|-------|
| **Test ID** | AUTH-DPCM-002 |
| **Priority** | HIGH |
| **Preconditions** | DPCM user with incomplete profile |
| **Steps** | 1. Login as new DPCM |
| **Expected Result** | Redirected to /Dpcm/Register |
| **Static Data Used** | OTP: 123456 |
| **Result** | PENDING |

#### AUTH-DPCM-003: DPCM Access Control
| Attribute | Value |
|-----------|-------|
| **Test ID** | AUTH-DPCM-003 |
| **Priority** | HIGH |
| **Preconditions** | Logged in as DPCM |
| **Steps** | 1. Access /Dpcm/Dashboard<br>2. Access /Dpcm/MyDPs<br>3. Access /Dpcm/Wallet<br>4. Try /Admin/Users (forbidden) |
| **Expected Result** | DPCM pages work, Admin pages blocked |
| **Static Data Used** | None |
| **Result** | PENDING |

---

### 2. Registration (3 Steps)

#### REG-DPCM-001: Step 1 - Personal Information
| Attribute | Value |
|-----------|-------|
| **Test ID** | REG-DPCM-001 |
| **Priority** | HIGH |
| **Preconditions** | New DPCM with incomplete profile |
| **Steps** | 1. Go to /Dpcm/Register<br>2. Fill Full Name<br>3. Fill Email<br>4. Fill DOB (18+)<br>5. Select Gender<br>6. Fill Address<br>7. Click Next |
| **Expected Result** | Moves to Step 2 (Bank Details) |
| **Static Data Used** | None |
| **Result** | PENDING |

#### REG-DPCM-002: Step 1 - Age Validation (Under 18)
| Attribute | Value |
|-----------|-------|
| **Test ID** | REG-DPCM-002 |
| **Priority** | HIGH |
| **Preconditions** | Registration Step 1 |
| **Steps** | 1. Enter DOB for user under 18<br>2. Try to proceed |
| **Expected Result** | Error: "Must be at least 18 years old" |
| **Static Data Used** | None |
| **Result** | PENDING |

#### REG-DPCM-003: Step 2 - Bank Details
| Attribute | Value |
|-----------|-------|
| **Test ID** | REG-DPCM-003 |
| **Priority** | HIGH |
| **Preconditions** | Step 1 completed |
| **Steps** | 1. Enter Account Holder Name<br>2. Enter Account Number<br>3. Confirm Account Number<br>4. Enter IFSC Code<br>5. Click Next |
| **Expected Result** | Moves to Step 3 (KYC) |
| **Static Data Used** | Bank verification is mock |
| **Result** | PENDING |

#### REG-DPCM-004: Step 3 - KYC and Complete
| Attribute | Value |
|-----------|-------|
| **Test ID** | REG-DPCM-004 |
| **Priority** | HIGH |
| **Preconditions** | Step 2 completed |
| **Steps** | 1. Enter PAN number<br>2. Click Complete Registration |
| **Expected Result** | Profile created, wallet created, redirect to Dashboard |
| **Static Data Used** | PAN validation is format only |
| **Result** | PENDING |

#### REG-DPCM-005: Duplicate PAN Detection
| Attribute | Value |
|-----------|-------|
| **Test ID** | REG-DPCM-005 |
| **Priority** | HIGH |
| **Preconditions** | Another user has PAN registered |
| **Steps** | 1. Enter already registered PAN<br>2. Try to complete |
| **Expected Result** | Error: "This PAN is already registered" |
| **Static Data Used** | None |
| **Result** | PENDING |

---

### 3. DPCM Dashboard

#### DASH-DPCM-001: View Dashboard
| Attribute | Value |
|-----------|-------|
| **Test ID** | DASH-DPCM-001 |
| **Priority** | HIGH |
| **Preconditions** | DPCM logged in |
| **Steps** | 1. Navigate to /Dpcm/Dashboard |
| **Expected Result** | Shows stats, charts, recent DPs, pending actions |
| **Static Data Used** | Charts use mock trend generators |
| **Result** | PENDING |

#### DASH-DPCM-002: Dashboard Stats Cards
| Attribute | Value |
|-----------|-------|
| **Test ID** | DASH-DPCM-002 |
| **Priority** | HIGH |
| **Preconditions** | DPCM with linked DPs |
| **Steps** | 1. View Total DPs, Active DPs, Online Now, Pending KYC counts |
| **Expected Result** | Accurate counts matching database |
| **Static Data Used** | None - uses real data from service |
| **Result** | PENDING |

#### DASH-DPCM-003: Commission Charts
| Attribute | Value |
|-----------|-------|
| **Test ID** | DASH-DPCM-003 |
| **Priority** | MEDIUM |
| **Preconditions** | Dashboard loaded |
| **Steps** | 1. View commission trend chart<br>2. View onboarding trend chart |
| **Expected Result** | Charts render correctly |
| **Static Data Used** | **YES** - Mock data generators |
| **Result** | PENDING |

#### DASH-DPCM-004: Copy Referral Code
| Attribute | Value |
|-----------|-------|
| **Test ID** | DASH-DPCM-004 |
| **Priority** | MEDIUM |
| **Preconditions** | Dashboard visible |
| **Steps** | 1. Click copy button for referral code<br>2. Paste elsewhere |
| **Expected Result** | Code copied to clipboard |
| **Static Data Used** | None |
| **Result** | PENDING |

---

### 4. DP Management (My DPs)

#### MDP-DPCM-001: View My DPs List
| Attribute | Value |
|-----------|-------|
| **Test ID** | MDP-DPCM-001 |
| **Priority** | HIGH |
| **Preconditions** | DPCM has linked DPs |
| **Steps** | 1. Navigate to /Dpcm/MyDPs |
| **Expected Result** | List of DPs with status, KYC, ratings |
| **Static Data Used** | None |
| **Result** | PENDING |

#### MDP-DPCM-002: Filter DPs by Status
| Attribute | Value |
|-----------|-------|
| **Test ID** | MDP-DPCM-002 |
| **Priority** | HIGH |
| **Preconditions** | DPs in various statuses |
| **Steps** | 1. Select Status = ACTIVE<br>2. Apply filter |
| **Expected Result** | Only active DPs shown |
| **Static Data Used** | None |
| **Result** | PENDING |

#### MDP-DPCM-003: Search DPs by Name
| Attribute | Value |
|-----------|-------|
| **Test ID** | MDP-DPCM-003 |
| **Priority** | HIGH |
| **Preconditions** | Known DP exists |
| **Steps** | 1. Enter name in search<br>2. Submit |
| **Expected Result** | Matching DPs displayed |
| **Static Data Used** | None |
| **Result** | PENDING |

#### MDP-DPCM-004: Search DPs by Phone
| Attribute | Value |
|-----------|-------|
| **Test ID** | MDP-DPCM-004 |
| **Priority** | HIGH |
| **Preconditions** | Known DP exists |
| **Steps** | 1. Enter phone in search<br>2. Submit |
| **Expected Result** | Matching DP displayed |
| **Static Data Used** | None |
| **Result** | PENDING |

#### MDP-DPCM-005: Filter by KYC Status
| Attribute | Value |
|-----------|-------|
| **Test ID** | MDP-DPCM-005 |
| **Priority** | HIGH |
| **Preconditions** | DPs with various KYC statuses |
| **Steps** | 1. Filter by KYC = PENDING |
| **Expected Result** | Only pending KYC DPs shown |
| **Static Data Used** | None |
| **Result** | PENDING |

#### MDP-DPCM-006: Filter by Online Status
| Attribute | Value |
|-----------|-------|
| **Test ID** | MDP-DPCM-006 |
| **Priority** | MEDIUM |
| **Preconditions** | Online and offline DPs exist |
| **Steps** | 1. Filter by Online = true |
| **Expected Result** | Only online DPs shown |
| **Static Data Used** | None |
| **Result** | PENDING |

#### MDP-DPCM-007: Activate DP
| Attribute | Value |
|-----------|-------|
| **Test ID** | MDP-DPCM-007 |
| **Priority** | HIGH |
| **Preconditions** | Inactive DP exists under DPCM |
| **Steps** | 1. Click "Activate" on inactive DP |
| **Expected Result** | DP status = ACTIVE, success message |
| **Static Data Used** | None |
| **Result** | PENDING |

#### MDP-DPCM-008: Deactivate DP
| Attribute | Value |
|-----------|-------|
| **Test ID** | MDP-DPCM-008 |
| **Priority** | HIGH |
| **Preconditions** | Active DP exists under DPCM |
| **Steps** | 1. Click "Deactivate" on active DP |
| **Expected Result** | DP status = INACTIVE, success message |
| **Static Data Used** | None |
| **Result** | PENDING |

#### MDP-DPCM-009: Cannot Manage Other DPCM's DP
| Attribute | Value |
|-----------|-------|
| **Test ID** | MDP-DPCM-009 |
| **Priority** | HIGH |
| **Preconditions** | DP belongs to different DPCM |
| **Steps** | 1. Try to activate/deactivate DP from other DPCM |
| **Expected Result** | Error: "You can only manage DPs recruited by you" |
| **Static Data Used** | None |
| **Result** | PENDING |

#### MDP-DPCM-010: Clear All Filters
| Attribute | Value |
|-----------|-------|
| **Test ID** | MDP-DPCM-010 |
| **Priority** | MEDIUM |
| **Preconditions** | Filters applied |
| **Steps** | 1. Apply multiple filters<br>2. Click "Clear" |
| **Expected Result** | All filters reset, full list shown |
| **Static Data Used** | None |
| **Result** | PENDING |

---

### 5. Wallet & Commission

#### WAL-DPCM-001: View Wallet
| Attribute | Value |
|-----------|-------|
| **Test ID** | WAL-DPCM-001 |
| **Priority** | HIGH |
| **Preconditions** | DPCM logged in |
| **Steps** | 1. Navigate to /Dpcm/Wallet |
| **Expected Result** | Shows balance, transactions, bank details |
| **Static Data Used** | **YES** - Transactions are dummy |
| **Result** | PENDING |

#### WAL-DPCM-002: View Balance
| Attribute | Value |
|-----------|-------|
| **Test ID** | WAL-DPCM-002 |
| **Priority** | HIGH |
| **Preconditions** | Wallet exists |
| **Steps** | 1. View current balance and hold balance |
| **Expected Result** | Accurate balances displayed |
| **Static Data Used** | None - real wallet balance |
| **Result** | PENDING |

#### WAL-DPCM-003: Request Withdrawal
| Attribute | Value |
|-----------|-------|
| **Test ID** | WAL-DPCM-003 |
| **Priority** | HIGH |
| **Preconditions** | Balance >= minimum |
| **Steps** | 1. Enter withdrawal amount<br>2. Submit |
| **Expected Result** | Request submitted successfully |
| **Static Data Used** | **YES** - No actual transfer |
| **Result** | PENDING |

#### WAL-DPCM-004: View Transaction History
| Attribute | Value |
|-----------|-------|
| **Test ID** | WAL-DPCM-004 |
| **Priority** | MEDIUM |
| **Preconditions** | Wallet has transactions |
| **Steps** | 1. View transactions list |
| **Expected Result** | Shows all transactions with type, amount, date |
| **Static Data Used** | **YES** - Dummy transactions |
| **Result** | PENDING |

---

### 6. Commission Report

#### COM-DPCM-001: View Commission Report
| Attribute | Value |
|-----------|-------|
| **Test ID** | COM-DPCM-001 |
| **Priority** | HIGH |
| **Preconditions** | DPCM logged in |
| **Steps** | 1. Navigate to /Dpcm/CommissionReport |
| **Expected Result** | Shows commission summary, per-DP breakdown |
| **Static Data Used** | **YES** - Random amounts |
| **Result** | PENDING |

#### COM-DPCM-002: Commission by DP Breakdown
| Attribute | Value |
|-----------|-------|
| **Test ID** | COM-DPCM-002 |
| **Priority** | HIGH |
| **Preconditions** | DPs have deliveries |
| **Steps** | 1. View Commission by DP table |
| **Expected Result** | Each DP shows deliveries, revenue, commission |
| **Static Data Used** | **YES** - Random data |
| **Result** | PENDING |

#### COM-DPCM-003: Filter by Date Range
| Attribute | Value |
|-----------|-------|
| **Test ID** | COM-DPCM-003 |
| **Priority** | MEDIUM |
| **Preconditions** | On commission report |
| **Steps** | 1. Set From Date<br>2. Set To Date<br>3. Apply |
| **Expected Result** | Report filtered by date range |
| **Static Data Used** | None |
| **Result** | PENDING |

---

### 7. Settlement Report

#### SET-DPCM-001: View Settlement Report
| Attribute | Value |
|-----------|-------|
| **Test ID** | SET-DPCM-001 |
| **Priority** | HIGH |
| **Preconditions** | DPCM logged in |
| **Steps** | 1. Navigate to /Dpcm/SettlementReport |
| **Expected Result** | Shows settlement history, pending amount |
| **Static Data Used** | **YES** - GenerateDummySettlements() |
| **Result** | PENDING |

#### SET-DPCM-002: Filter by Status
| Attribute | Value |
|-----------|-------|
| **Test ID** | SET-DPCM-002 |
| **Priority** | MEDIUM |
| **Preconditions** | Settlements in various statuses |
| **Steps** | 1. Filter by Status = COMPLETED |
| **Expected Result** | Only completed settlements shown |
| **Static Data Used** | **YES** - Dummy data |
| **Result** | PENDING |

---

### 8. Notifications

#### NTF-DPCM-001: View Notifications
| Attribute | Value |
|-----------|-------|
| **Test ID** | NTF-DPCM-001 |
| **Priority** | HIGH |
| **Preconditions** | DPCM logged in |
| **Steps** | 1. Navigate to /Dpcm/Notifications |
| **Expected Result** | List of notifications with unread count |
| **Static Data Used** | **YES** - Dummy notifications |
| **Result** | PENDING |

#### NTF-DPCM-002: Mark Notification as Read
| Attribute | Value |
|-----------|-------|
| **Test ID** | NTF-DPCM-002 |
| **Priority** | MEDIUM |
| **Preconditions** | Unread notification exists |
| **Steps** | 1. Click "Mark as Read" |
| **Expected Result** | Notification marked read, unread count decreases |
| **Static Data Used** | None |
| **Result** | PENDING |

#### NTF-DPCM-003: Mark All as Read
| Attribute | Value |
|-----------|-------|
| **Test ID** | NTF-DPCM-003 |
| **Priority** | MEDIUM |
| **Preconditions** | Multiple unread notifications |
| **Steps** | 1. Click "Mark All as Read" |
| **Expected Result** | All notifications marked read |
| **Static Data Used** | None |
| **Result** | PENDING |

#### NTF-DPCM-004: Filter Unread Only
| Attribute | Value |
|-----------|-------|
| **Test ID** | NTF-DPCM-004 |
| **Priority** | LOW |
| **Preconditions** | Mixed read/unread notifications |
| **Steps** | 1. Click "Unread Only" filter |
| **Expected Result** | Only unread notifications shown |
| **Static Data Used** | None |
| **Result** | PENDING |

---

### 9. Seed Data (Dev Only)

#### SEED-DPCM-001: Seed Delivery Partners
| Attribute | Value |
|-----------|-------|
| **Test ID** | SEED-DPCM-001 |
| **Priority** | LOW |
| **Preconditions** | DPCM profile complete |
| **Steps** | 1. Click "Seed DPs" button<br>2. Confirm |
| **Expected Result** | New DPs created under this DPCM |
| **Static Data Used** | DummyDataSeeder |
| **Result** | PENDING |

---

## Data Visibility Rules

### Data MUST Be Visible to DPCM

| Data Category | Visibility | Notes |
|---------------|------------|-------|
| Own profile | Full access | Can edit limited fields |
| Own wallet | Full access | Balance, transactions |
| Linked DPs | Full access | Status, KYC, performance |
| Commission reports | Full access | Own earnings only |
| Settlement reports | Full access | Own settlements only |
| Referral code | Full access | For DP recruitment |

### Data MUST NOT Be Visible to DPCM

| Data Category | Reason |
|---------------|--------|
| Other DPCM profiles | Privacy |
| Other DPCM's DPs | Role isolation |
| Platform admin data | Authorization |
| Consumer details | Privacy |
| Platform-wide revenue | Business confidential |

---

## API Gap Analysis

| Feature | Current State | Required API | Priority |
|---------|---------------|--------------|----------|
| Bank Verification | Mock | RazorpayX Penny Drop | HIGH |
| PAN Verification | Format only | NSDL/UTIITSL API | HIGH |
| Commission Trends | Mock data | Analytics service | HIGH |
| Settlement Processing | Mock success | Payment service | HIGH |
| Notifications | Mock data | Real notification service | MEDIUM |
| SMS/Push | Not implemented | Twilio/FCM | HIGH |

---

## Edge Cases & Negative Testing

| Test ID | Scenario | Expected Behavior |
|---------|----------|-------------------|
| EDGE-DPCM-001 | Activate DP not under this DPCM | Error message |
| EDGE-DPCM-002 | Withdraw more than balance | Error message |
| EDGE-DPCM-003 | Register with invalid PAN format | Validation error |
| EDGE-DPCM-004 | Access wallet before profile complete | Redirect to registration |
| EDGE-DPCM-005 | Login when account suspended | Access denied |

---

## Test Execution Log

| Date | Tester | Tests Run | Passed | Failed | Blocked |
|------|--------|-----------|--------|--------|---------|
| | | | | | |

---

## Defects Found

| Defect ID | Test ID | Description | Severity | Status |
|-----------|---------|-------------|----------|--------|
| | | | | |

---

## FLAWS FOUND DURING TESTING

### Date: 2024-12-24

#### FLAW-DPCM-001: No Pre-Seeded DPCM Users

| Attribute | Details |
|-----------|---------|
| **Severity** | MEDIUM |
| **Feature** | Authentication |
| **Location** | Database / Seed Data |
| **Status** | OPEN |

**Description:**
No pre-seeded DPCM user exists in the database. Users must create a DPCM account by logging in with any phone number and selecting "DPCM" role.

**Root Cause:**
- `DummyDataSeeder.cs` does not seed any DPCM users by default
- System relies on on-the-fly user creation via OTP login

**Impact:**
- First-time setup requires manual DPCM creation
- Testing documentation references non-existent test users
- Need to complete 3-step registration before accessing dashboard

**Workaround:**
- Login with any phone number + "DPCM" role + OTP 123456
- Complete the 3-step registration wizard
- User becomes active DPCM

---

#### FLAW-DPCM-002: Mock Data in Dashboard Charts

| Attribute | Details |
|-----------|---------|
| **Severity** | HIGH |
| **Feature** | DPCM Dashboard |
| **Location** | `DpcmController.cs` - Dashboard action |
| **Status** | KNOWN - DEV ONLY |

**Description:**
Dashboard charts and reports use mock data generators instead of real data from database.

**Affected Data:**
- Commission Trend Chart: `GenerateCommissionTrend()`
- Settlement Reports: `GenerateDummySettlements()`
- Notifications: `GenerateDummyNotifications()`

**Impact:**
- Dashboard shows fake data
- Reports are not accurate
- Cannot validate actual business metrics

---

#### FLAW-DPCM-003: Bank Verification is Mock

| Attribute | Details |
|-----------|---------|
| **Severity** | HIGH |
| **Feature** | DPCM Registration - Step 2 |
| **Location** | `BankVerificationService` |
| **Status** | KNOWN - DEV ONLY |

**Description:**
Bank verification during Step 2 of DPCM registration uses mock service that always returns success.

**Impact:**
- Any bank account details are accepted
- No actual penny drop verification
- Invalid bank accounts can be registered

---

#### FLAW-DPCM-004: Static OTP (Same as Admin)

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
| FLAW-DPCM-001 | No pre-seeded DPCM users | MEDIUM | OPEN |
| FLAW-DPCM-002 | Mock data in dashboard | HIGH | KNOWN |
| FLAW-DPCM-003 | Bank verification is mock | HIGH | KNOWN |
| FLAW-DPCM-004 | Static OTP (dev only) | CRITICAL | KNOWN |

---

## Sign-off

| Role | Name | Date | Signature |
|------|------|------|-----------|
| QA Tester | | | |
| QA Lead | | | |

---

**Document End**
