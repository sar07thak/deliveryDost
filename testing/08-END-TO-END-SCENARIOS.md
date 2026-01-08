# End-to-End Testing Scenarios

## Document Information
| Field | Value |
|-------|-------|
| **Document ID** | DD-E2E-001 |
| **Version** | 1.0 |
| **Created Date** | 2025-12-24 |
| **Last Updated** | 2025-12-24 |
| **Author** | QA Team |
| **Document Type** | End-to-End Scenario Testing |

---

## 1. Test Scope

This document covers complete end-to-end testing scenarios that validate real-world user journeys across the DeliveryDost platform. Each scenario tests the full workflow from initiation to completion.

---

## 2. Test Users Matrix

| Role | Test User | Mobile Number | Password | Email |
|------|-----------|---------------|----------|-------|
| Admin | admin_test | 9999000001 | Admin@123 | admin@deliverydost.com |
| DPCM | dpcm_test | 9999000002 | Dpcm@123 | dpcm@deliverydost.com |
| Delivery Partner | dp_test | 9999000003 | Dp@123 | dp@deliverydost.com |
| End Consumer | ec_test | 9999000004 | Ec@123 | ec@deliverydost.com |
| Business Consumer | bc_test | 9999000005 | Bc@123 | bc@deliverydost.com |

### Secondary Test Users

| Role | Test User | Mobile Number | Purpose |
|------|-----------|---------------|---------|
| DPCM 2 | dpcm_delhi | 9999000012 | Multi-city testing |
| DP 2 | dp_backup | 9999000013 | Reassignment testing |
| EC 2 | ec_returncust | 9999000014 | Return customer flows |
| BC 2 | bc_enterprise | 9999000015 | Enterprise bulk testing |

---

## 3. Static/Hardcoded Data Declaration

| Data Element | Value | Impact on E2E Testing |
|-------------|-------|----------------------|
| OTP Code | 123456 | All verification steps use this |
| Session Timeout | 30 minutes | Long flows may require re-login |
| Mock Payment | Always Success | Payment failures can't be tested |
| Mock KYC | Instant Approval | KYC delays can't be tested |
| Mock Location | Static Coordinates | Tracking is simulated |
| Commission Rate | 10% | Standard for all calculations |

---

## 4. Happy Path Scenarios

### E2E-HP-001: Complete Delivery Lifecycle

**Scenario**: Order Placed → Assigned → Picked → Delivered

**Actors**: End Consumer (EC), Delivery Partner (DP)

**Pre-requisites**:
- EC has active account with verified mobile
- DP is online and available in EC's delivery zone
- Both users logged in on separate browsers

| Step | Actor | Action | Expected Result | Verification |
|------|-------|--------|-----------------|--------------|
| 1 | EC | Login to platform | Dashboard displayed | EC sees "New Delivery" option |
| 2 | EC | Click "New Delivery" | Delivery form opens | Form has pickup/delivery fields |
| 3 | EC | Enter pickup address | Address validated | Pin appears on map |
| 4 | EC | Enter delivery address | Distance calculated | Delivery fee displayed |
| 5 | EC | Select package details | - | Weight, type captured |
| 6 | EC | Confirm order | Order created | Order ID generated |
| 7 | System | Assign to DP | DP notification | DP sees order in queue |
| 8 | DP | View order details | Order info displayed | Pickup/delivery addresses visible |
| 9 | DP | Accept order | Status: Accepted | EC sees "DP Assigned" |
| 10 | DP | Start pickup journey | Status: En Route | EC sees DP on map |
| 11 | DP | Confirm pickup | Status: Picked Up | EC gets notification |
| 12 | DP | Start delivery | Status: In Transit | Real-time tracking active |
| 13 | DP | Request delivery OTP | OTP requested | EC sees OTP on screen |
| 14 | EC | Share OTP with DP | OTP: 123456 | EC provides to DP |
| 15 | DP | Enter delivery OTP | OTP verified | Delivery confirmed |
| 16 | System | Complete order | Status: Delivered | Both parties notified |
| 17 | EC | Rate DP | Rating submitted | Rating visible to DP |
| 18 | System | Process commission | Wallets updated | DP earnings credited |

**Test Data**:
```
Pickup: 123 MG Road, Bengaluru, 560001
Delivery: 456 Brigade Road, Bengaluru, 560025
Package: Document, 0.5 kg
Value: Rs. 500
Delivery Fee: Rs. 50
OTP: 123456
```

**Duration**: ~15 minutes to complete full scenario

---

### E2E-HP-002: Business Consumer Bulk Order Flow

**Scenario**: BC uploads CSV → Orders created → Multiple DPs assigned → All delivered

**Actors**: Business Consumer (BC), Multiple DPs, DPCM (monitoring)

| Step | Actor | Action | Expected Result |
|------|-------|--------|-----------------|
| 1 | BC | Login to platform | BC Dashboard |
| 2 | BC | Navigate to Bulk Upload | Upload interface shown |
| 3 | BC | Download CSV template | Template downloaded |
| 4 | BC | Fill 5 orders in CSV | File ready |
| 5 | BC | Upload CSV file | Validation results |
| 6 | BC | Review parsed orders | 5 orders displayed |
| 7 | BC | Confirm bulk order | Orders created |
| 8 | System | Assign to DPs | Multiple DPs notified |
| 9 | DPs | Accept orders | Orders in progress |
| 10 | DPs | Complete deliveries | All delivered |
| 11 | BC | View delivery report | 5/5 completed |
| 12 | System | Generate invoice | Invoice available |

**Test CSV Content**:
```csv
pickup_address,delivery_address,package_type,weight,value,recipient_phone
"Shop 1, Mall Road","House 1, Sector 5",Parcel,1.0,1000,9876543210
"Shop 1, Mall Road","House 2, Sector 6",Document,0.2,200,9876543211
"Shop 1, Mall Road","Office 3, IT Park",Parcel,2.0,2000,9876543212
"Shop 1, Mall Road","House 4, Sector 8",Document,0.3,300,9876543213
"Shop 1, Mall Road","Shop 5, Market",Parcel,1.5,1500,9876543214
```

---

### E2E-HP-003: DPCM Onboarding Complete Flow

**Scenario**: New DPCM registers → Admin approves → DPCM onboards DPs

**Actors**: DPCM (new), Admin, DP (new)

| Step | Actor | Action | Expected Result |
|------|-------|--------|-----------------|
| 1 | DPCM | Navigate to registration | Registration form |
| 2 | DPCM | Step 1: Mobile verification | OTP sent (123456) |
| 3 | DPCM | Enter OTP | Mobile verified |
| 4 | DPCM | Step 2: Personal details | Form accepted |
| 5 | DPCM | Step 3: KYC upload | Documents uploaded |
| 6 | DPCM | Submit registration | Pending status |
| 7 | Admin | Login to admin panel | Dashboard |
| 8 | Admin | Navigate to Stakeholders | DPCM in pending list |
| 9 | Admin | Review DPCM documents | Documents visible |
| 10 | Admin | Approve DPCM | DPCM activated |
| 11 | DPCM | Login (receives notification) | DPCM Dashboard |
| 12 | DP | Register under DPCM's city | DP pending |
| 13 | DPCM | Navigate to MyDPs | DP visible |
| 14 | DPCM | Review and approve DP | DP activated |
| 15 | DP | Login and go online | Ready for deliveries |

---

### E2E-HP-004: Delivery Partner Daily Workflow

**Scenario**: DP goes online → Accepts multiple orders → Earns commission → Views earnings

**Actors**: Delivery Partner (DP), Multiple ECs

| Step | Actor | Action | Expected Result |
|------|-------|--------|-----------------|
| 1 | DP | Login to platform | DP Dashboard |
| 2 | DP | Toggle status to Online | Status: Available |
| 3 | DP | Receive order notification | Order #1 visible |
| 4 | DP | Accept order #1 | Order assigned |
| 5 | DP | Complete delivery #1 | Rs. 45 earned |
| 6 | DP | Receive order #2 | Order visible |
| 7 | DP | Accept order #2 | Order assigned |
| 8 | DP | Complete delivery #2 | Rs. 50 earned |
| 9 | DP | Receive order #3 | Order visible |
| 10 | DP | Accept order #3 | Order assigned |
| 11 | DP | Complete delivery #3 | Rs. 55 earned |
| 12 | DP | Toggle status to Offline | No new orders |
| 13 | DP | Navigate to Earnings | Total: Rs. 150 |
| 14 | DP | View today's summary | 3 deliveries shown |

---

## 5. Edge Case Scenarios

### E2E-EDGE-001: Consumer Cancellation After DP Assignment

**Scenario**: Order assigned to DP → Consumer cancels → DP notified → Order voided

| Step | Actor | Action | Expected Result | Status |
|------|-------|--------|-----------------|--------|
| 1 | EC | Create order | Order placed | |
| 2 | DP | Accept order | Order assigned | |
| 3 | DP | Mark "En Route" | Status updated | |
| 4 | EC | Click "Cancel Order" | Confirmation dialog | |
| 5 | EC | Confirm cancellation | Cancel processed | |
| 6 | DP | Sees notification | "Order cancelled by customer" | |
| 7 | DP | Order removed | Order not in active list | |
| 8 | System | No commission deducted | DP wallet unchanged | |

**Expected Behavior**:
- DP receives push notification about cancellation
- Order status changes to "Cancelled"
- No payment processed
- DP is free to accept new orders
- EC may/may not be charged cancellation fee based on policy

---

### E2E-EDGE-002: DP Goes Offline During Active Delivery

**Scenario**: DP has active order → Goes offline → Order reassigned

| Step | Actor | Action | Expected Result |
|------|-------|--------|-----------------|
| 1 | EC | Create order | Order placed |
| 2 | DP 1 | Accept order | Order assigned |
| 3 | DP 1 | App crashes / Goes offline | Connection lost |
| 4 | System | Detect offline (5 min timeout) | DP marked unavailable |
| 5 | System | Find alternate DP | DP 2 available |
| 6 | DP 2 | Receive reassignment | Order visible |
| 7 | DP 2 | Accept order | Order reassigned |
| 8 | EC | See new DP assigned | DP 2 details shown |
| 9 | DP 2 | Complete delivery | Order completed |

**Expected Behavior**:
- System detects DP inactivity within 5 minutes
- Order is automatically reassigned
- Consumer is notified of DP change
- Original DP (DP 1) sees order removed when back online
- No penalty for first offline instance

---

### E2E-EDGE-003: Payment Failure During Order Creation

**Scenario**: Consumer creates order → Payment fails → Order not created

| Step | Actor | Action | Expected Result |
|------|-------|--------|-----------------|
| 1 | EC | Create order | Order form |
| 2 | EC | Enter all details | Ready to pay |
| 3 | EC | Proceed to payment | Payment gateway |
| 4 | System | Payment fails | Error message |
| 5 | EC | Sees failure message | "Payment failed" |
| 6 | System | Order NOT created | No order in system |
| 7 | EC | Retry payment | Payment gateway |
| 8 | System | Payment succeeds | Order created |

**Note**: Currently payment is mocked as always-success, so this scenario cannot be fully tested until payment gateway is integrated.

---

### E2E-EDGE-004: Wrong OTP Entry at Delivery

**Scenario**: DP attempts wrong OTP → Retry allowed → Correct OTP succeeds

| Step | Actor | Action | Expected Result |
|------|-------|--------|-----------------|
| 1 | DP | Complete pickup | Status: In Transit |
| 2 | DP | Arrive at delivery | Ready for OTP |
| 3 | DP | Enter wrong OTP (111111) | "Invalid OTP" error |
| 4 | System | Attempt 1 logged | 2 attempts remaining |
| 5 | DP | Enter wrong OTP (222222) | "Invalid OTP" error |
| 6 | System | Attempt 2 logged | 1 attempt remaining |
| 7 | DP | Enter correct OTP (123456) | OTP verified |
| 8 | System | Delivery completed | Status: Delivered |

**Expected Behavior**:
- System allows 3 OTP attempts
- After 3 failures, order is flagged for manual review
- Correct OTP clears attempt counter
- Each failed attempt is logged for security

---

### E2E-EDGE-005: Recipient Unavailable at Delivery

**Scenario**: DP arrives → Recipient not available → Order rescheduled

| Step | Actor | Action | Expected Result |
|------|-------|--------|-----------------|
| 1 | DP | Arrive at delivery location | Ready for delivery |
| 2 | DP | Cannot contact recipient | Mark as "Recipient Unavailable" |
| 3 | System | Order status updated | Status: Delivery Attempted |
| 4 | EC | Receives notification | "Delivery attempted" |
| 5 | System | Schedule retry | Next attempt time set |
| 6 | DP | Return to pickup/hub | Order held |
| 7 | EC | Contact support OR reschedule | New time selected |
| 8 | DP | Retry delivery | Second attempt |
| 9 | DP | Complete delivery | Status: Delivered |

---

### E2E-EDGE-006: KYC Rejection and Resubmission

**Scenario**: DP submits KYC → DPCM rejects → DP resubmits → Approved

| Step | Actor | Action | Expected Result |
|------|-------|--------|-----------------|
| 1 | DP | Complete registration Step 1-4 | At KYC step |
| 2 | DP | Upload blurry document | Document uploaded |
| 3 | DP | Submit KYC | Pending review |
| 4 | DPCM | Review KYC documents | Documents visible |
| 5 | DPCM | Reject with reason: "Blurry document" | DP notified |
| 6 | DP | Receive rejection notification | Reason shown |
| 7 | DP | Re-upload clear document | New document uploaded |
| 8 | DP | Resubmit KYC | Pending review |
| 9 | DPCM | Review new documents | Clear documents |
| 10 | DPCM | Approve KYC | DP activated |
| 11 | DP | Receive approval | Can start working |

---

## 6. Failure Scenarios

### E2E-FAIL-001: Complete System Unavailability

**Scenario**: Test system behavior during outage

| Test | Expected Behavior |
|------|-------------------|
| Database unavailable | Graceful error page, not crash |
| API timeout | Loading indicator, then error message |
| Session expired during order | Redirect to login, preserve order draft |
| Payment gateway down | Show payment unavailable, allow retry |

---

### E2E-FAIL-002: Concurrent Access Conflicts

**Scenario**: Two DPs try to accept same order simultaneously

| Step | Actor | Action | Expected Result |
|------|-------|--------|-----------------|
| 1 | System | Order available | Visible to DP1 and DP2 |
| 2 | DP1 | Click Accept | Processing... |
| 3 | DP2 | Click Accept (same time) | Processing... |
| 4 | System | DP1 accepted first | DP1 gets order |
| 5 | System | DP2 request rejected | "Order already assigned" |

---

### E2E-FAIL-003: Network Interruption During Transaction

**Scenario**: Network fails mid-transaction

| Transaction | Expected Behavior |
|-------------|-------------------|
| Order creation | Order saved as draft, can resume |
| Payment processing | Transaction rolled back, no charge |
| OTP verification | Can retry, same OTP valid |
| Status update | Queue update, sync when online |

---

## 7. Non-Functional E2E Scenarios

### E2E-PERF-001: Peak Load Simulation

**Scenario**: 100 concurrent orders during peak hours

| Metric | Threshold | Test Method |
|--------|-----------|-------------|
| Order creation time | < 3 seconds | Load test with 100 users |
| DP assignment time | < 5 seconds | Measure queue processing |
| Page load time | < 2 seconds | Monitor all dashboards |
| API response time | < 500ms | Monitor all endpoints |

---

### E2E-PERF-002: Extended Session Testing

**Scenario**: User session remains stable for 4+ hours

| Test Case | Expected Behavior |
|-----------|-------------------|
| 4 hour active session | No forced logout |
| Session token refresh | Automatic refresh |
| Multiple tabs open | Sessions synchronized |
| Background tab | Data refreshes on focus |

---

### E2E-SEC-001: Session Security Testing

**Scenario**: Validate session security across scenarios

| Test Case | Expected Behavior |
|-----------|-------------------|
| Login from new device | Previous session invalidated |
| Session token in URL | Not exposed |
| Cross-site request | CSRF token required |
| SQL injection attempt | Input sanitized, request blocked |

---

## 8. Multi-City E2E Scenarios

### E2E-CITY-001: Cross-City Order Rejection

**Scenario**: EC in Mumbai orders delivery to Delhi

| Step | Actor | Action | Expected Result |
|------|-------|--------|-----------------|
| 1 | EC | Login (Mumbai registered) | Dashboard |
| 2 | EC | Create order | Delivery form |
| 3 | EC | Enter Delhi delivery address | Address validated |
| 4 | System | Check serviceable area | Delhi not serviceable |
| 5 | EC | See error message | "Delivery area not serviceable" |

---

### E2E-CITY-002: DPCM City Boundary

**Scenario**: DPCM cannot see DPs from other cities

| Step | Actor | Action | Expected Result |
|------|-------|--------|-----------------|
| 1 | DPCM Mumbai | Login | Mumbai Dashboard |
| 2 | DPCM Mumbai | View MyDPs | Only Mumbai DPs shown |
| 3 | DP Delhi | Register in Delhi | Under Delhi DPCM |
| 4 | DPCM Mumbai | Refresh MyDPs | Delhi DP NOT visible |

---

## 9. End-to-End Data Validation

### 9.1 Financial Data Consistency

| Checkpoint | Validation |
|------------|------------|
| Order total | Pickup fee + Delivery fee + Tax = Total |
| DP earnings | Total - Platform fee - DPCM commission = DP earnings |
| DPCM commission | Total * Commission rate = DPCM earnings |
| Settlement total | Sum of all DP transactions = Settlement amount |

### 9.2 Status Transition Validation

```
Valid Order Status Flow:
Created → Assigned → Accepted → En Route → Picked Up → In Transit → Delivered
                  ↘ Rejected → Reassigned
Created → Cancelled (by EC before assignment)
Assigned → Cancelled (by EC, notify DP)
```

### 9.3 Notification Validation

| Event | Notification Recipients |
|-------|------------------------|
| Order created | EC (confirmation) |
| DP assigned | EC, DP |
| Order picked up | EC |
| Order delivered | EC, DP |
| Order cancelled | Affected parties |
| Payment received | EC |
| Payout processed | DP, DPCM |

---

## 10. Test Execution Matrix

### Browser/Device Combinations

| Browser | Desktop | Mobile | Priority |
|---------|---------|--------|----------|
| Chrome | Yes | Yes | HIGH |
| Firefox | Yes | No | MEDIUM |
| Safari | Yes | Yes | HIGH |
| Edge | Yes | No | LOW |

### Role-Browser Assignment

| Role | Recommended Browser | Alternative |
|------|--------------------| ------------|
| Admin | Chrome Desktop | Firefox |
| DPCM | Chrome Desktop | Safari |
| DP | Chrome Mobile | Safari Mobile |
| EC | Any Mobile | Any Desktop |
| BC | Chrome Desktop | Firefox |

---

## 11. Test Evidence Requirements

### For Each E2E Scenario

- [ ] Screenshot at each major step
- [ ] Console log for any errors
- [ ] Network tab recording for API calls
- [ ] Database state before/after
- [ ] Time taken for each step
- [ ] Final status verification

### Documentation Template

```
Scenario ID: E2E-HP-001
Execution Date: YYYY-MM-DD
Executed By: [Tester Name]
Browser: [Browser/Version]
Start Time: HH:MM
End Time: HH:MM
Total Duration: XX minutes

Step Results:
| Step | Status | Screenshot | Notes |
|------|--------|------------|-------|
| 1    | PASS   | step1.png  |       |
| 2    | PASS   | step2.png  |       |
...

Overall Result: PASS/FAIL
Defects Found: [Bug IDs if any]
```

---

## 12. Sign-off

| Role | Name | Date | Signature |
|------|------|------|-----------|
| QA Lead | | | |
| Dev Lead | | | |
| Product Owner | | | |

---

## Appendix: Quick Reference

### Static Test Data

```
OTP: 123456
Admin Login: 9999000001 / Admin@123
DPCM Login: 9999000002 / Dpcm@123
DP Login: 9999000003 / Dp@123
EC Login: 9999000004 / Ec@123
BC Login: 9999000005 / Bc@123

Test Addresses:
Pickup: 123 MG Road, Test City, 560001
Delivery: 456 Brigade Road, Test City, 560025

Package Types: Document, Parcel, Fragile
Weight Range: 0.1 - 10 kg
Value Range: Rs. 100 - Rs. 50,000
```

### Common Test Scenarios Quick List

| ID | Scenario | Primary Actor |
|----|----------|---------------|
| E2E-HP-001 | Complete delivery lifecycle | EC, DP |
| E2E-HP-002 | Bulk order flow | BC, DPs |
| E2E-HP-003 | DPCM onboarding | DPCM, Admin |
| E2E-HP-004 | DP daily workflow | DP |
| E2E-EDGE-001 | Consumer cancellation | EC, DP |
| E2E-EDGE-002 | DP goes offline | DP, System |
| E2E-EDGE-003 | Payment failure | EC |
| E2E-EDGE-004 | Wrong OTP entry | DP |
| E2E-EDGE-005 | Recipient unavailable | DP |
| E2E-EDGE-006 | KYC rejection flow | DP, DPCM |
