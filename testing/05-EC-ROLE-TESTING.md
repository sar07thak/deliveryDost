# End Consumer (EC) Role - Manual Testing Documentation

**Document Version:** 1.0
**Created:** December 24, 2024
**Role Under Test:** End Consumer (EC)
**Testing Type:** Manual Testing Only

---

## Test Scope

This document covers all manual testing for the **End Consumer (EC)** role including:
- Registration and login
- Dashboard and delivery overview
- Creating single deliveries
- Saved addresses management
- Bank accounts management
- Referral program
- Delivery tracking
- Wallet management

---

## Test Users

| Role | User Name | Mobile Number | Email | OTP | Environment |
|------|-----------|---------------|-------|-----|-------------|
| EC | End Consumer 1 | 9999000005 | ec@deliverydost.com | 123456 (Static) | Dev/Test |
| EC-2 | End Consumer 2 | 9999000015 | ec2@deliverydost.com | 123456 (Static) | Dev/Test |
| EC-NEW | New Consumer | 9999000025 | ecnew@deliverydost.com | 123456 (Static) | Dev/Test |

### Pre-requisites
- EC user must have `Role = "EC"`
- Saved addresses for testing address selection
- Active DPs in service area for delivery testing

---

## Static / Hardcoded Data

| Feature / Module | Static Data | Source | Reason | Risk | Replacement Plan |
|------------------|-------------|--------|--------|------|------------------|
| OTP Verification | Static OTP: 123456 | AccountController | Dev environment | HIGH | SMS Gateway |
| Price Calculation | ₹10/km base rate | Delivery creation | Business rule pending | MEDIUM | Dynamic pricing |
| Distance Calculation | Haversine formula | Local calculation | No API cost | LOW | Google Distance Matrix |
| Payment Gateway | Mock success | Wallet service | No Razorpay | HIGH | Razorpay integration |
| Referral Rewards | ₹50/₹25 fixed | ReferralRewardsInfo | Config pending | LOW | Admin configurable |
| Delivery OTP | Static: 123456 | POD verification | Dev environment | HIGH | Random OTP generation |
| Location Search | Static geocoding | Address forms | No Google API | MEDIUM | Google Places API |
| IFSC Lookup | Static validation | Bank account | No API | LOW | RazorpayX IFSC API |

---

## Test Cases

### 1. Authentication & Authorization

#### AUTH-EC-001: EC Login with Valid Credentials
| Attribute | Value |
|-----------|-------|
| **Test ID** | AUTH-EC-001 |
| **Priority** | HIGH |
| **Preconditions** | EC user exists |
| **Steps** | 1. Navigate to /Account/Login<br>2. Enter mobile: 9999000005<br>3. Submit<br>4. Enter OTP: 123456<br>5. Submit |
| **Expected Result** | Redirected to EC Dashboard |
| **Static Data Used** | OTP: 123456 |
| **Result** | PENDING |

#### AUTH-EC-002: EC Access Control
| Attribute | Value |
|-----------|-------|
| **Test ID** | AUTH-EC-002 |
| **Priority** | HIGH |
| **Preconditions** | Logged in as EC |
| **Steps** | 1. Access /Dashboard<br>2. Access /Consumer/SavedAddresses<br>3. Access /Delivery/Create<br>4. Try /Admin/Users (forbidden) |
| **Expected Result** | EC pages work, Admin pages blocked |
| **Static Data Used** | None |
| **Result** | PENDING |

---

### 2. EC Dashboard

#### DASH-EC-001: View Dashboard
| Attribute | Value |
|-----------|-------|
| **Test ID** | DASH-EC-001 |
| **Priority** | HIGH |
| **Preconditions** | EC logged in |
| **Steps** | 1. Navigate to /Dashboard |
| **Expected Result** | Shows recent deliveries, quick actions |
| **Static Data Used** | None |
| **Result** | PENDING |

#### DASH-EC-002: View Recent Deliveries
| Attribute | Value |
|-----------|-------|
| **Test ID** | DASH-EC-002 |
| **Priority** | HIGH |
| **Preconditions** | EC has delivery history |
| **Steps** | 1. View recent deliveries section |
| **Expected Result** | Shows last 5 deliveries with status |
| **Static Data Used** | None |
| **Result** | PENDING |

---

### 3. Create Delivery

#### DEL-EC-001: Create New Delivery
| Attribute | Value |
|-----------|-------|
| **Test ID** | DEL-EC-001 |
| **Priority** | HIGH |
| **Preconditions** | EC logged in, wallet has balance |
| **Steps** | 1. Click "Create Delivery"<br>2. Enter pickup address<br>3. Enter drop address<br>4. Select package type<br>5. Enter weight<br>6. Get price estimate<br>7. Submit |
| **Expected Result** | Delivery created, status = CREATED |
| **Static Data Used** | Price calculation is static |
| **Result** | PENDING |

#### DEL-EC-002: Use Saved Address for Pickup
| Attribute | Value |
|-----------|-------|
| **Test ID** | DEL-EC-002 |
| **Priority** | HIGH |
| **Preconditions** | Saved addresses exist |
| **Steps** | 1. Click "Select Saved Address"<br>2. Choose from list<br>3. Verify address populated |
| **Expected Result** | Address fields filled from saved |
| **Static Data Used** | None |
| **Result** | PENDING |

#### DEL-EC-003: Get Price Estimate
| Attribute | Value |
|-----------|-------|
| **Test ID** | DEL-EC-003 |
| **Priority** | HIGH |
| **Preconditions** | Pickup and drop entered |
| **Steps** | 1. Enter pickup location<br>2. Enter drop location<br>3. Click "Get Estimate" |
| **Expected Result** | Shows estimated price and distance |
| **Static Data Used** | **YES** - ₹10/km calculation |
| **Result** | PENDING |

#### DEL-EC-004: Insufficient Balance
| Attribute | Value |
|-----------|-------|
| **Test ID** | DEL-EC-004 |
| **Priority** | HIGH |
| **Preconditions** | Wallet balance < estimated price |
| **Steps** | 1. Create delivery with high price<br>2. Submit |
| **Expected Result** | Error: "Insufficient wallet balance" |
| **Static Data Used** | None |
| **Result** | PENDING |

---

### 4. Saved Addresses

#### ADDR-EC-001: View Saved Addresses
| Attribute | Value |
|-----------|-------|
| **Test ID** | ADDR-EC-001 |
| **Priority** | HIGH |
| **Preconditions** | EC logged in |
| **Steps** | 1. Navigate to /Consumer/SavedAddresses |
| **Expected Result** | List of saved addresses with labels |
| **Static Data Used** | None |
| **Result** | PENDING |

#### ADDR-EC-002: Add New Address
| Attribute | Value |
|-----------|-------|
| **Test ID** | ADDR-EC-002 |
| **Priority** | HIGH |
| **Preconditions** | On saved addresses page |
| **Steps** | 1. Click "Add Address"<br>2. Fill label (Home/Work/Other)<br>3. Fill full address<br>4. Enter contact name and phone<br>5. Save |
| **Expected Result** | Address saved, appears in list |
| **Static Data Used** | None |
| **Result** | PENDING |

#### ADDR-EC-003: Edit Address
| Attribute | Value |
|-----------|-------|
| **Test ID** | ADDR-EC-003 |
| **Priority** | MEDIUM |
| **Preconditions** | Address exists |
| **Steps** | 1. Click "Edit" on address<br>2. Modify fields<br>3. Save |
| **Expected Result** | Address updated |
| **Static Data Used** | None |
| **Result** | PENDING |

#### ADDR-EC-004: Delete Address
| Attribute | Value |
|-----------|-------|
| **Test ID** | ADDR-EC-004 |
| **Priority** | MEDIUM |
| **Preconditions** | Address exists |
| **Steps** | 1. Click "Delete"<br>2. Confirm |
| **Expected Result** | Address removed from list |
| **Static Data Used** | None |
| **Result** | PENDING |

#### ADDR-EC-005: Set Default Address
| Attribute | Value |
|-----------|-------|
| **Test ID** | ADDR-EC-005 |
| **Priority** | MEDIUM |
| **Preconditions** | Multiple addresses exist |
| **Steps** | 1. Click "Set as Default" |
| **Expected Result** | Address marked as default |
| **Static Data Used** | None |
| **Result** | PENDING |

---

### 5. Bank Accounts

#### BANK-EC-001: View Bank Accounts
| Attribute | Value |
|-----------|-------|
| **Test ID** | BANK-EC-001 |
| **Priority** | HIGH |
| **Preconditions** | EC logged in |
| **Steps** | 1. Navigate to /Consumer/BankAccounts |
| **Expected Result** | List of bank accounts with masked numbers |
| **Static Data Used** | None |
| **Result** | PENDING |

#### BANK-EC-002: Add Bank Account
| Attribute | Value |
|-----------|-------|
| **Test ID** | BANK-EC-002 |
| **Priority** | HIGH |
| **Preconditions** | On bank accounts page |
| **Steps** | 1. Click "Add Bank Account"<br>2. Select bank name<br>3. Enter account holder name<br>4. Enter account number<br>5. Confirm account number<br>6. Enter IFSC code<br>7. Save |
| **Expected Result** | Account saved |
| **Static Data Used** | IFSC validation is local |
| **Result** | PENDING |

#### BANK-EC-003: IFSC Code Validation
| Attribute | Value |
|-----------|-------|
| **Test ID** | BANK-EC-003 |
| **Priority** | HIGH |
| **Preconditions** | Adding bank account |
| **Steps** | 1. Enter invalid IFSC format<br>2. Try to save |
| **Expected Result** | Error: "Invalid IFSC code format" |
| **Static Data Used** | Format validation only |
| **Result** | PENDING |

#### BANK-EC-004: Account Number Match
| Attribute | Value |
|-----------|-------|
| **Test ID** | BANK-EC-004 |
| **Priority** | HIGH |
| **Preconditions** | Adding bank account |
| **Steps** | 1. Enter account number<br>2. Enter different confirmation<br>3. Try to save |
| **Expected Result** | Error: "Account numbers do not match" |
| **Static Data Used** | None |
| **Result** | PENDING |

#### BANK-EC-005: Set Default Bank Account
| Attribute | Value |
|-----------|-------|
| **Test ID** | BANK-EC-005 |
| **Priority** | MEDIUM |
| **Preconditions** | Multiple accounts exist |
| **Steps** | 1. Click "Set as Default" |
| **Expected Result** | Account marked as primary |
| **Static Data Used** | None |
| **Result** | PENDING |

#### BANK-EC-006: Remove Bank Account
| Attribute | Value |
|-----------|-------|
| **Test ID** | BANK-EC-006 |
| **Priority** | MEDIUM |
| **Preconditions** | Non-default account exists |
| **Steps** | 1. Click "Remove"<br>2. Confirm |
| **Expected Result** | Account removed |
| **Static Data Used** | None |
| **Result** | PENDING |

---

### 6. Delivery Tracking

#### TRK-EC-001: View Live Tracking
| Attribute | Value |
|-----------|-------|
| **Test ID** | TRK-EC-001 |
| **Priority** | HIGH |
| **Preconditions** | Active delivery in progress |
| **Steps** | 1. Navigate to /Delivery/Track/{id} |
| **Expected Result** | Map with DP location, timeline, ETA |
| **Static Data Used** | Location may be simulated |
| **Result** | PENDING |

#### TRK-EC-002: View Delivery Timeline
| Attribute | Value |
|-----------|-------|
| **Test ID** | TRK-EC-002 |
| **Priority** | HIGH |
| **Preconditions** | On tracking page |
| **Steps** | 1. View timeline section |
| **Expected Result** | Status history with timestamps |
| **Static Data Used** | None |
| **Result** | PENDING |

#### TRK-EC-003: View DP Information
| Attribute | Value |
|-----------|-------|
| **Test ID** | TRK-EC-003 |
| **Priority** | HIGH |
| **Preconditions** | DP assigned to delivery |
| **Steps** | 1. View DP card on tracking page |
| **Expected Result** | Shows DP name, photo, rating, vehicle |
| **Static Data Used** | None |
| **Result** | PENDING |

#### TRK-EC-004: Call DP Button
| Attribute | Value |
|-----------|-------|
| **Test ID** | TRK-EC-004 |
| **Priority** | MEDIUM |
| **Preconditions** | DP assigned |
| **Steps** | 1. Click "Call DP" button |
| **Expected Result** | Opens phone dialer with DP number |
| **Static Data Used** | None |
| **Result** | PENDING |

#### TRK-EC-005: Share Tracking Link
| Attribute | Value |
|-----------|-------|
| **Test ID** | TRK-EC-005 |
| **Priority** | MEDIUM |
| **Preconditions** | On tracking page |
| **Steps** | 1. Click "Share" button |
| **Expected Result** | Native share or copy link |
| **Static Data Used** | None |
| **Result** | PENDING |

#### TRK-EC-006: Copy Tracking Link
| Attribute | Value |
|-----------|-------|
| **Test ID** | TRK-EC-006 |
| **Priority** | MEDIUM |
| **Preconditions** | On tracking page |
| **Steps** | 1. Click copy icon |
| **Expected Result** | Link copied to clipboard, toast shown |
| **Static Data Used** | None |
| **Result** | PENDING |

#### TRK-EC-007: ETA Display
| Attribute | Value |
|-----------|-------|
| **Test ID** | TRK-EC-007 |
| **Priority** | MEDIUM |
| **Preconditions** | Delivery in transit |
| **Steps** | 1. View ETA on tracking page |
| **Expected Result** | Shows estimated time of arrival |
| **Static Data Used** | ETA may be estimated |
| **Result** | PENDING |

---

### 7. Referral Program

#### REF-EC-001: View Referral Page
| Attribute | Value |
|-----------|-------|
| **Test ID** | REF-EC-001 |
| **Priority** | HIGH |
| **Preconditions** | EC logged in |
| **Steps** | 1. Navigate to /Consumer/Referrals |
| **Expected Result** | Shows referral code, stats, rewards info |
| **Static Data Used** | Reward amounts are static |
| **Result** | PENDING |

#### REF-EC-002: View Referral Stats
| Attribute | Value |
|-----------|-------|
| **Test ID** | REF-EC-002 |
| **Priority** | HIGH |
| **Preconditions** | On referral page |
| **Steps** | 1. View stats cards |
| **Expected Result** | Total referrals, successful, earnings, pending |
| **Static Data Used** | None |
| **Result** | PENDING |

#### REF-EC-003: Copy Referral Code
| Attribute | Value |
|-----------|-------|
| **Test ID** | REF-EC-003 |
| **Priority** | HIGH |
| **Preconditions** | On referral page |
| **Steps** | 1. Click copy button on referral code |
| **Expected Result** | Code copied, toast shown |
| **Static Data Used** | None |
| **Result** | PENDING |

#### REF-EC-004: Copy Referral Link
| Attribute | Value |
|-----------|-------|
| **Test ID** | REF-EC-004 |
| **Priority** | HIGH |
| **Preconditions** | On referral page |
| **Steps** | 1. Click copy button on referral link |
| **Expected Result** | Link copied |
| **Static Data Used** | None |
| **Result** | PENDING |

#### REF-EC-005: Share via WhatsApp
| Attribute | Value |
|-----------|-------|
| **Test ID** | REF-EC-005 |
| **Priority** | MEDIUM |
| **Preconditions** | On referral page |
| **Steps** | 1. Click WhatsApp share button |
| **Expected Result** | Opens WhatsApp with pre-filled message |
| **Static Data Used** | None |
| **Result** | PENDING |

#### REF-EC-006: Share via Twitter
| Attribute | Value |
|-----------|-------|
| **Test ID** | REF-EC-006 |
| **Priority** | LOW |
| **Preconditions** | On referral page |
| **Steps** | 1. Click Twitter share button |
| **Expected Result** | Opens Twitter with pre-filled tweet |
| **Static Data Used** | None |
| **Result** | PENDING |

#### REF-EC-007: Share via Facebook
| Attribute | Value |
|-----------|-------|
| **Test ID** | REF-EC-007 |
| **Priority** | LOW |
| **Preconditions** | On referral page |
| **Steps** | 1. Click Facebook share button |
| **Expected Result** | Opens Facebook share dialog |
| **Static Data Used** | None |
| **Result** | PENDING |

#### REF-EC-008: View Referral History
| Attribute | Value |
|-----------|-------|
| **Test ID** | REF-EC-008 |
| **Priority** | HIGH |
| **Preconditions** | Has made referrals |
| **Steps** | 1. View referral history table |
| **Expected Result** | Shows referred users with status and rewards |
| **Static Data Used** | None |
| **Result** | PENDING |

---

### 8. Wallet

#### WAL-EC-001: View Wallet
| Attribute | Value |
|-----------|-------|
| **Test ID** | WAL-EC-001 |
| **Priority** | HIGH |
| **Preconditions** | EC logged in |
| **Steps** | 1. Navigate to /Wallet |
| **Expected Result** | Shows balance, top-up option, transactions |
| **Static Data Used** | None |
| **Result** | PENDING |

#### WAL-EC-002: Top Up Wallet
| Attribute | Value |
|-----------|-------|
| **Test ID** | WAL-EC-002 |
| **Priority** | HIGH |
| **Preconditions** | On wallet page |
| **Steps** | 1. Enter amount<br>2. Select payment method<br>3. Proceed to pay |
| **Expected Result** | Payment page opens |
| **Static Data Used** | **YES** - Payment is mock |
| **Result** | PENDING |

---

## Data Visibility Rules

### Data MUST Be Visible to EC

| Data Category | Visibility |
|---------------|------------|
| Own profile | Full access |
| Own wallet | Full access |
| Own deliveries | Full access |
| Own addresses | Full access |
| Own bank accounts | Full access |
| Assigned DP info | Limited (name, photo, contact) |
| Referral stats | Full access |

### Data MUST NOT Be Visible to EC

| Data Category | Reason |
|---------------|--------|
| Other users' data | Privacy |
| DP full profile | Privacy |
| DPCM/Admin data | Authorization |
| Platform revenue | Confidential |
| Pricing algorithms | Business logic |

---

## API Gap Analysis

| Feature | Current State | Required API | Priority |
|---------|---------------|--------------|----------|
| Payment Gateway | Mock | Razorpay/PhonePe | HIGH |
| Location Search | Static | Google Places | MEDIUM |
| Distance Calculation | Haversine | Google Distance Matrix | LOW |
| Push Notifications | None | FCM/OneSignal | HIGH |
| SMS OTP | Static | Twilio/MSG91 | HIGH |
| IFSC Lookup | Format only | RazorpayX IFSC | LOW |

---

## Edge Cases & Negative Testing

| Test ID | Scenario | Expected Behavior |
|---------|----------|-------------------|
| EDGE-EC-001 | Create delivery outside service area | Error or no DPs available |
| EDGE-EC-002 | Top up with payment failure | Error message, no balance change |
| EDGE-EC-003 | Refer self | Error: Cannot refer yourself |
| EDGE-EC-004 | Add duplicate bank account | Error or warning |
| EDGE-EC-005 | Track cancelled delivery | Shows cancelled status |

---

## FLAWS FOUND DURING TESTING

### Date: 2024-12-24

#### FLAW-EC-001: No Dedicated Registration Required

| Attribute | Details |
|-----------|---------|
| **Severity** | LOW |
| **Feature** | EC Registration |
| **Location** | `AuthService.cs` |
| **Status** | BY DESIGN |

**Description:**
End Consumers don't need a separate registration wizard. They are created on-the-fly when they login with OTP and select "EC" role.

**Behavior:**
- Login with any phone + "EC" role + OTP 123456
- User is automatically created and logged in
- Can immediately access Consumer dashboard

---

#### FLAW-EC-002: Mock Payment Gateway

| Attribute | Details |
|-----------|---------|
| **Severity** | HIGH |
| **Feature** | Wallet Top-up / Delivery Payment |
| **Location** | Payment Services |
| **Status** | KNOWN - DEV ONLY |

**Description:**
All payment transactions use mock service that always returns success.

**Impact:**
- No actual payment processing
- Wallet shows fake balance
- Cannot test payment failures

---

#### FLAW-EC-003: Mock Delivery Tracking

| Attribute | Details |
|-----------|---------|
| **Severity** | HIGH |
| **Feature** | Delivery Tracking |
| **Location** | Tracking Service |
| **Status** | KNOWN - DEV ONLY |

**Description:**
Delivery tracking shows static/mock location data. No real GPS tracking is implemented.

**Impact:**
- Cannot see actual DP location
- ETA is estimated, not real-time
- Share tracking link shows mock data

---

#### FLAW-EC-004: Static OTP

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
| FLAW-EC-001 | No registration wizard needed | LOW | BY DESIGN |
| FLAW-EC-002 | Mock payment gateway | HIGH | KNOWN |
| FLAW-EC-003 | Mock delivery tracking | HIGH | KNOWN |
| FLAW-EC-004 | Static OTP (dev only) | CRITICAL | KNOWN |

---

## Sign-off

| Role | Name | Date | Signature |
|------|------|------|-----------|
| QA Tester | | | |
| QA Lead | | | |

---

**Document End**
