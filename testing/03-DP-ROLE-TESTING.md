# Delivery Partner (DP) Role - Manual Testing Documentation

**Document Version:** 1.0
**Created:** December 24, 2024
**Role Under Test:** Delivery Partner (DP)
**Testing Type:** Manual Testing Only

---

## Test Scope

This document covers all manual testing for the **Delivery Partner (DP)** role including:
- Registration and multi-step onboarding
- KYC document verification
- Dashboard and availability management
- Delivery acceptance and workflow
- Earnings and wallet management
- Profile management

---

## Test Users

| Role | User Name | Mobile Number | Email | OTP | Environment | DPCM Link |
|------|-----------|---------------|-------|-----|-------------|-----------|
| DP | Delivery Partner 1 | 9999000003 | dp@deliverydost.com | 123456 (Static) | Dev/Test | DPCM-001 |
| DP-2 | Delivery Partner 2 | 9999000013 | dp2@deliverydost.com | 123456 (Static) | Dev/Test | DPCM-001 |
| DP-3 | Delivery Partner 3 | 9999000023 | dp3@deliverydost.com | 123456 (Static) | Dev/Test | DPCM-002 |
| DP-NEW | New DP (No Profile) | 9999000033 | dpnew@deliverydost.com | 123456 (Static) | Dev/Test | None |

### Pre-requisites
- DP user must have `Role = "DP"`
- New DP should have incomplete profile for registration testing
- At least one DPCM should exist for linking

---

## Static / Hardcoded Data

| Feature / Module | Static Data | Source | Reason | Risk | Replacement Plan |
|------------------|-------------|--------|--------|------|------------------|
| OTP Verification | Static OTP: 123456 | AccountController | Dev environment | HIGH | SMS Gateway |
| Bank Verification | Mock penny drop | BankVerificationService | No RazorpayX | MEDIUM | RazorpayX API |
| Aadhaar Verification | DigiLocker mock | AadhaarVerificationService | No DigiLocker | HIGH | DigiLocker API |
| PAN Verification | Format validation only | PANVerificationService | No NSDL API | HIGH | NSDL/UTIITSL API |
| Location Services | Static lat/lng | Registration form | No GPS | LOW | Browser geolocation |
| Service Area Radius | Fixed options | UI dropdown | Simplified | LOW | Custom input |
| Pricing Rates | Default values | Session | Demo purposes | MEDIUM | Admin configurable |
| Available Deliveries | Database + mock | DeliveryController | Partial mock | MEDIUM | Full delivery system |

---

## Test Cases

### 1. Authentication & Authorization

#### AUTH-DP-001: DP Login with Valid Credentials
| Attribute | Value |
|-----------|-------|
| **Test ID** | AUTH-DP-001 |
| **Priority** | HIGH |
| **Preconditions** | DP user exists with complete profile |
| **Steps** | 1. Navigate to /Account/Login<br>2. Enter mobile: 9999000003<br>3. Submit<br>4. Enter OTP: 123456<br>5. Submit |
| **Expected Result** | Redirected to DP Dashboard |
| **Static Data Used** | OTP: 123456 |
| **Result** | PENDING |

#### AUTH-DP-002: New DP Login (Incomplete Profile)
| Attribute | Value |
|-----------|-------|
| **Test ID** | AUTH-DP-002 |
| **Priority** | HIGH |
| **Preconditions** | DP user exists with incomplete profile |
| **Steps** | 1. Login as new DP<br>2. Verify redirect |
| **Expected Result** | Redirected to /Dp/Register (registration wizard) |
| **Static Data Used** | OTP: 123456 |
| **Result** | PENDING |

#### AUTH-DP-003: DP Access Control
| Attribute | Value |
|-----------|-------|
| **Test ID** | AUTH-DP-003 |
| **Priority** | HIGH |
| **Preconditions** | Logged in as DP |
| **Steps** | 1. Access /Dp/Register<br>2. Access /Dp/KycStatus<br>3. Access /Delivery/Available<br>4. Try /Admin/Users (forbidden) |
| **Expected Result** | DP pages work, Admin pages blocked |
| **Static Data Used** | None |
| **Result** | PENDING |

---

### 2. Registration Wizard

#### REG-DP-001: Step 1 - Personal Information
| Attribute | Value |
|-----------|-------|
| **Test ID** | REG-DP-001 |
| **Priority** | HIGH |
| **Preconditions** | New DP with incomplete profile |
| **Steps** | 1. Go to /Dp/Register<br>2. Fill Full Name<br>3. Fill Email<br>4. Fill DOB (18+)<br>5. Select Gender<br>6. Fill Address<br>7. Click Next |
| **Expected Result** | Moves to Step 2 (Vehicle Info) |
| **Static Data Used** | None |
| **Result** | PENDING |

#### REG-DP-002: Step 1 - Age Validation (Under 18)
| Attribute | Value |
|-----------|-------|
| **Test ID** | REG-DP-002 |
| **Priority** | HIGH |
| **Preconditions** | Registration Step 1 |
| **Steps** | 1. Enter DOB for user under 18<br>2. Try to proceed |
| **Expected Result** | Error: "Must be at least 18 years old" |
| **Static Data Used** | None |
| **Result** | PENDING |

#### REG-DP-003: Step 2 - Vehicle Information
| Attribute | Value |
|-----------|-------|
| **Test ID** | REG-DP-003 |
| **Priority** | HIGH |
| **Preconditions** | Step 1 completed |
| **Steps** | 1. Select Vehicle Type<br>2. Enter Vehicle Number<br>3. Click Next |
| **Expected Result** | Moves to Step 3 (Bank Details) |
| **Static Data Used** | None |
| **Result** | PENDING |

#### REG-DP-004: Step 3 - Bank Details
| Attribute | Value |
|-----------|-------|
| **Test ID** | REG-DP-004 |
| **Priority** | HIGH |
| **Preconditions** | Step 2 completed |
| **Steps** | 1. Enter Account Holder Name<br>2. Enter Account Number<br>3. Confirm Account Number<br>4. Enter IFSC Code<br>5. Click Next |
| **Expected Result** | Moves to Step 4 (KYC), bank verification initiated |
| **Static Data Used** | Bank verification is mock |
| **Result** | PENDING |

#### REG-DP-005: Step 3 - Account Number Mismatch
| Attribute | Value |
|-----------|-------|
| **Test ID** | REG-DP-005 |
| **Priority** | HIGH |
| **Preconditions** | Step 3 form visible |
| **Steps** | 1. Enter Account Number: 12345<br>2. Enter Confirm: 67890<br>3. Try to proceed |
| **Expected Result** | Error: "Account numbers do not match" |
| **Static Data Used** | None |
| **Result** | PENDING |

#### REG-DP-006: Step 4 - KYC Documents
| Attribute | Value |
|-----------|-------|
| **Test ID** | REG-DP-006 |
| **Priority** | HIGH |
| **Preconditions** | Step 3 completed |
| **Steps** | 1. Enter PAN number<br>2. Select Aadhaar method (DigiLocker/Manual)<br>3. Click Next |
| **Expected Result** | Moves to Step 5 (Service Area) |
| **Static Data Used** | PAN validation is format only |
| **Result** | PENDING |

#### REG-DP-007: Step 4 - Duplicate PAN Detection
| Attribute | Value |
|-----------|-------|
| **Test ID** | REG-DP-007 |
| **Priority** | HIGH |
| **Preconditions** | Another user has PAN registered |
| **Steps** | 1. Enter already registered PAN<br>2. Try to proceed |
| **Expected Result** | Error: "This PAN is already registered" |
| **Static Data Used** | None |
| **Result** | PENDING |

#### REG-DP-008: Step 5 - Service Area Configuration
| Attribute | Value |
|-----------|-------|
| **Test ID** | REG-DP-008 |
| **Priority** | HIGH |
| **Preconditions** | Step 4 completed |
| **Steps** | 1. Set service center location<br>2. Set radius<br>3. Set per km rate<br>4. Set per kg rate<br>5. Set minimum charge<br>6. Select availability<br>7. Click Complete |
| **Expected Result** | Registration complete, redirect to KYC Status |
| **Static Data Used** | Location may use browser geolocation or manual |
| **Result** | PENDING |

#### REG-DP-009: Step Navigation (Back)
| Attribute | Value |
|-----------|-------|
| **Test ID** | REG-DP-009 |
| **Priority** | MEDIUM |
| **Preconditions** | At Step 3 or later |
| **Steps** | 1. Click "Back" button<br>2. Verify previous step data preserved |
| **Expected Result** | Goes back, data preserved |
| **Static Data Used** | Session storage |
| **Result** | PENDING |

#### REG-DP-010: DPCM Referral Code
| Attribute | Value |
|-----------|-------|
| **Test ID** | REG-DP-010 |
| **Priority** | MEDIUM |
| **Preconditions** | DPCM exists with referral code |
| **Steps** | 1. Enter valid DPCM referral code in Step 1<br>2. Complete registration |
| **Expected Result** | DP linked to DPCM after registration |
| **Static Data Used** | None |
| **Result** | PENDING |

---

### 3. KYC Status Page

#### KYC-DP-001: View KYC Status
| Attribute | Value |
|-----------|-------|
| **Test ID** | KYC-DP-001 |
| **Priority** | HIGH |
| **Preconditions** | DP registration complete |
| **Steps** | 1. Navigate to /Dp/KycStatus |
| **Expected Result** | Shows verification status for Aadhaar, PAN, Bank |
| **Static Data Used** | None |
| **Result** | PENDING |

#### KYC-DP-002: Initiate DigiLocker
| Attribute | Value |
|-----------|-------|
| **Test ID** | KYC-DP-002 |
| **Priority** | HIGH |
| **Preconditions** | Aadhaar not verified |
| **Steps** | 1. Click "Verify with DigiLocker" |
| **Expected Result** | Redirect to DigiLocker (or mock in dev) |
| **Static Data Used** | **YES** - DigiLocker is mocked |
| **Result** | PENDING |

#### KYC-DP-003: KYC All Verified
| Attribute | Value |
|-----------|-------|
| **Test ID** | KYC-DP-003 |
| **Priority** | HIGH |
| **Preconditions** | All KYC items verified |
| **Steps** | 1. View KYC Status |
| **Expected Result** | All items show "VERIFIED" with green checkmarks |
| **Static Data Used** | None |
| **Result** | PENDING |

---

### 4. DP Dashboard

#### DASH-DP-001: View Dashboard
| Attribute | Value |
|-----------|-------|
| **Test ID** | DASH-DP-001 |
| **Priority** | HIGH |
| **Preconditions** | DP logged in, KYC complete |
| **Steps** | 1. Navigate to /Dashboard |
| **Expected Result** | Shows earnings, available deliveries, online toggle |
| **Static Data Used** | None |
| **Result** | PENDING |

#### DASH-DP-002: Toggle Online Status
| Attribute | Value |
|-----------|-------|
| **Test ID** | DASH-DP-002 |
| **Priority** | HIGH |
| **Preconditions** | On DP dashboard |
| **Steps** | 1. Click online/offline toggle<br>2. Verify status changes |
| **Expected Result** | Status toggles, reflected in UI |
| **Static Data Used** | None |
| **Result** | PENDING |

#### DASH-DP-003: View Today's Earnings
| Attribute | Value |
|-----------|-------|
| **Test ID** | DASH-DP-003 |
| **Priority** | MEDIUM |
| **Preconditions** | DP has completed deliveries today |
| **Steps** | 1. View earnings card on dashboard |
| **Expected Result** | Shows accurate today's earnings |
| **Static Data Used** | None |
| **Result** | PENDING |

---

### 5. Delivery Management

#### DEL-DP-001: View Available Deliveries
| Attribute | Value |
|-----------|-------|
| **Test ID** | DEL-DP-001 |
| **Priority** | HIGH |
| **Preconditions** | DP online, deliveries exist in service area |
| **Steps** | 1. Navigate to /Delivery/Available |
| **Expected Result** | List of available deliveries with details |
| **Static Data Used** | May use seeded deliveries |
| **Result** | PENDING |

#### DEL-DP-002: Accept Delivery Directly
| Attribute | Value |
|-----------|-------|
| **Test ID** | DEL-DP-002 |
| **Priority** | HIGH |
| **Preconditions** | Available delivery exists |
| **Steps** | 1. Click "Accept" on delivery |
| **Expected Result** | Delivery assigned to DP, status = ASSIGNED |
| **Static Data Used** | None |
| **Result** | PENDING |

#### DEL-DP-003: Place Bid on Delivery
| Attribute | Value |
|-----------|-------|
| **Test ID** | DEL-DP-003 |
| **Priority** | HIGH |
| **Preconditions** | Available delivery allows bidding |
| **Steps** | 1. Click "Place Bid"<br>2. Enter bid amount<br>3. Submit |
| **Expected Result** | Bid placed successfully |
| **Static Data Used** | None |
| **Result** | PENDING |

#### DEL-DP-004: Bid Validation (Below Minimum)
| Attribute | Value |
|-----------|-------|
| **Test ID** | DEL-DP-004 |
| **Priority** | HIGH |
| **Preconditions** | Delivery has minimum bid |
| **Steps** | 1. Enter bid below minimum<br>2. Submit |
| **Expected Result** | Error: "Bid must be at least ₹XX" |
| **Static Data Used** | None |
| **Result** | PENDING |

#### DEL-DP-005: Bid Validation (Above Maximum)
| Attribute | Value |
|-----------|-------|
| **Test ID** | DEL-DP-005 |
| **Priority** | HIGH |
| **Preconditions** | Delivery has maximum bid |
| **Steps** | 1. Enter bid above maximum<br>2. Submit |
| **Expected Result** | Error: "Bid cannot exceed ₹XX" |
| **Static Data Used** | None |
| **Result** | PENDING |

#### DEL-DP-006: View Active Delivery
| Attribute | Value |
|-----------|-------|
| **Test ID** | DEL-DP-006 |
| **Priority** | HIGH |
| **Preconditions** | DP has assigned delivery |
| **Steps** | 1. Navigate to /Delivery/CurrentDelivery |
| **Expected Result** | Shows pickup/drop details, status, actions |
| **Static Data Used** | None |
| **Result** | PENDING |

#### DEL-DP-007: Navigate to Pickup
| Attribute | Value |
|-----------|-------|
| **Test ID** | DEL-DP-007 |
| **Priority** | MEDIUM |
| **Preconditions** | Active delivery at ASSIGNED status |
| **Steps** | 1. Click "Navigate to Pickup" |
| **Expected Result** | Opens Google Maps with pickup location |
| **Static Data Used** | Uses lat/lng from delivery |
| **Result** | PENDING |

#### DEL-DP-008: Mark as Picked Up
| Attribute | Value |
|-----------|-------|
| **Test ID** | DEL-DP-008 |
| **Priority** | HIGH |
| **Preconditions** | At pickup location |
| **Steps** | 1. Click "Picked Up" button |
| **Expected Result** | Status changes to PICKED_UP |
| **Static Data Used** | None |
| **Result** | PENDING |

#### DEL-DP-009: Start Transit
| Attribute | Value |
|-----------|-------|
| **Test ID** | DEL-DP-009 |
| **Priority** | HIGH |
| **Preconditions** | Status = PICKED_UP |
| **Steps** | 1. Click "Start Transit" |
| **Expected Result** | Status changes to IN_TRANSIT |
| **Static Data Used** | None |
| **Result** | PENDING |

#### DEL-DP-010: POD - Enter OTP
| Attribute | Value |
|-----------|-------|
| **Test ID** | DEL-DP-010 |
| **Priority** | HIGH |
| **Preconditions** | At drop location, status = IN_TRANSIT |
| **Steps** | 1. Click "Complete Delivery"<br>2. Enter customer OTP<br>3. Submit |
| **Expected Result** | Delivery completed if OTP valid |
| **Static Data Used** | OTP may be static in dev |
| **Result** | PENDING |

#### DEL-DP-011: POD - Capture Photo
| Attribute | Value |
|-----------|-------|
| **Test ID** | DEL-DP-011 |
| **Priority** | HIGH |
| **Preconditions** | At drop location |
| **Steps** | 1. Click "Take Photo"<br>2. Capture delivery proof<br>3. Submit |
| **Expected Result** | Photo uploaded, delivery completed |
| **Static Data Used** | None |
| **Result** | PENDING |

#### DEL-DP-012: View Delivery History
| Attribute | Value |
|-----------|-------|
| **Test ID** | DEL-DP-012 |
| **Priority** | MEDIUM |
| **Preconditions** | DP has completed deliveries |
| **Steps** | 1. Navigate to /Delivery/MyDeliveries |
| **Expected Result** | List of past deliveries with details |
| **Static Data Used** | None |
| **Result** | PENDING |

---

### 6. Wallet Management

#### WAL-DP-001: View Wallet Balance
| Attribute | Value |
|-----------|-------|
| **Test ID** | WAL-DP-001 |
| **Priority** | HIGH |
| **Preconditions** | DP logged in |
| **Steps** | 1. Navigate to /Wallet |
| **Expected Result** | Shows current balance, transactions |
| **Static Data Used** | None |
| **Result** | PENDING |

#### WAL-DP-002: View Transaction History
| Attribute | Value |
|-----------|-------|
| **Test ID** | WAL-DP-002 |
| **Priority** | HIGH |
| **Preconditions** | Wallet has transactions |
| **Steps** | 1. View transactions list |
| **Expected Result** | All transactions listed with details |
| **Static Data Used** | None |
| **Result** | PENDING |

#### WAL-DP-003: Request Withdrawal
| Attribute | Value |
|-----------|-------|
| **Test ID** | WAL-DP-003 |
| **Priority** | HIGH |
| **Preconditions** | Balance >= minimum withdrawal |
| **Steps** | 1. Click "Withdraw"<br>2. Enter amount<br>3. Confirm |
| **Expected Result** | Withdrawal request created |
| **Static Data Used** | **YES** - No actual bank transfer |
| **Result** | PENDING |

---

## Data Visibility Rules

### Data MUST Be Visible to DP

| Data Category | Visibility | Notes |
|---------------|------------|-------|
| Own profile | Full access | Can edit limited fields |
| Own KYC status | View only | Cannot modify after submission |
| Own wallet | Full access | Balance, transactions |
| Assigned deliveries | Full access | All details |
| Available deliveries in area | List view | Limited details until accepted |
| Own earnings summary | Full access | Today, week, month |

### Data MUST NOT Be Visible to DP

| Data Category | Reason |
|---------------|--------|
| Other DP profiles | Privacy |
| Customer personal details | Privacy - only delivery contact |
| Admin/DPCM dashboards | Role isolation |
| Platform revenue | Business confidential |
| Other users' wallets | Privacy |

---

## API Gap Analysis

| Feature | Current State | Required API | Priority |
|---------|---------------|--------------|----------|
| Bank Verification | Mock success | RazorpayX Penny Drop | HIGH |
| Aadhaar/DigiLocker | Mock redirect | DigiLocker OAuth | HIGH |
| PAN Verification | Format only | NSDL/UTIITSL API | HIGH |
| GPS Location | Browser API | Works in production | LOW |
| Push Notifications | Not implemented | FCM/OneSignal | HIGH |

---

## Edge Cases & Negative Testing

| Test ID | Scenario | Expected Behavior |
|---------|----------|-------------------|
| EDGE-DP-001 | Accept delivery while offline | Error or auto-set online |
| EDGE-DP-002 | Complete delivery far from drop | GPS warning or allow |
| EDGE-DP-003 | Withdraw more than balance | Error message |
| EDGE-DP-004 | Register with invalid vehicle number | Validation error |
| EDGE-DP-005 | Login when account suspended | Access denied |
| EDGE-DP-006 | Multiple tabs with same session | Handle gracefully |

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

#### FLAW-DP-001: 5-Step Registration Complexity

| Attribute | Details |
|-----------|---------|
| **Severity** | LOW |
| **Feature** | DP Registration |
| **Location** | `DpController.cs` |
| **Status** | BY DESIGN |

**Description:**
DP registration requires 5 steps which is more complex than other roles. Session data is stored across steps.

**Potential Issues:**
- Session timeout may lose progress (default 20 minutes)
- Users may abandon registration mid-way
- All steps must be completed to access dashboard

---

#### FLAW-DP-002: Mock KYC Verification

| Attribute | Details |
|-----------|---------|
| **Severity** | HIGH |
| **Feature** | DP Registration - KYC |
| **Location** | KYC Services |
| **Status** | KNOWN - DEV ONLY |

**Description:**
All KYC verifications use mock services:
- DigiLocker: Always returns success
- PAN Verification: Always returns valid
- Bank Verification: Always returns verified

**Impact:**
- Any documents are accepted
- No actual verification happens
- Invalid KYC can be submitted

---

#### FLAW-DP-003: No GPS/Location Tracking

| Attribute | Details |
|-----------|---------|
| **Severity** | CRITICAL |
| **Feature** | Delivery Tracking |
| **Location** | Not Implemented |
| **Status** | MISSING |

**Description:**
Real-time GPS tracking for DP location is not implemented. The tracking page shows static/mock coordinates.

**Impact:**
- Consumers cannot track DP in real-time
- Route optimization not possible
- ETA calculations are estimates only

---

#### FLAW-DP-004: Static OTP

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
| FLAW-DP-001 | Complex 5-step registration | LOW | BY DESIGN |
| FLAW-DP-002 | Mock KYC verification | HIGH | KNOWN |
| FLAW-DP-003 | No GPS tracking | CRITICAL | MISSING |
| FLAW-DP-004 | Static OTP (dev only) | CRITICAL | KNOWN |

---

## Sign-off

| Role | Name | Date | Signature |
|------|------|------|-----------|
| QA Tester | | | |
| QA Lead | | | |

---

**Document End**
