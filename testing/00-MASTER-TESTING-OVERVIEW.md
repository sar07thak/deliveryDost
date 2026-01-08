# DeliveryDost - Master Manual Testing Documentation

**Document Version:** 1.0
**Created:** December 24, 2024
**Last Updated:** December 24, 2024
**Document Type:** QA Master Plan
**Testing Type:** Manual Testing Only

---

## Executive Summary

This document serves as the master reference for all manual testing activities for the DeliveryDost hyperlocal delivery platform. The platform supports five distinct user roles with complex inter-role interactions.

### Platform Overview

DeliveryDost is a hyperlocal delivery platform that connects:
- **End Consumers (EC)** - Individual users requesting deliveries
- **Business Consumers (BC)** - Businesses with bulk delivery needs
- **Delivery Partners (DP)** - Individuals who fulfill delivery orders
- **DPCM (Delivery Partner Cluster Manager)** - Managers who onboard and manage DPs
- **Admin** - Platform administrators with full system control

---

## Test Users (MANDATORY - USE THESE ACROSS ALL TESTS)

### Production-Ready Test Credentials

| Role | User Name | Mobile Number | Email | Password/OTP | Environment | Status |
|------|-----------|---------------|-------|--------------|-------------|--------|
| Admin | Admin User | 9999000001 | admin@deliverydost.com | Static OTP: 123456 | Dev/Test | Active |
| DPCM | DPCM Manager | 9999000002 | dpcm@deliverydost.com | Static OTP: 123456 | Dev/Test | Active |
| DP | Delivery Partner | 9999000003 | dp@deliverydost.com | Static OTP: 123456 | Dev/Test | Active |
| BC | Business Consumer | 9999000004 | bc@deliverydost.com | Static OTP: 123456 | Dev/Test | Active |
| EC | End Consumer | 9999000005 | ec@deliverydost.com | Static OTP: 123456 | Dev/Test | Active |

### Secondary Test Users (For Cross-Role Testing)

| Role | User Name | Mobile Number | Purpose |
|------|-----------|---------------|---------|
| DP-2 | Delivery Partner 2 | 9999000013 | Multi-DP scenario testing |
| DP-3 | Delivery Partner 3 | 9999000023 | Unavailable DP testing |
| EC-2 | End Consumer 2 | 9999000015 | Concurrent order testing |
| BC-2 | Business Consumer 2 | 9999000014 | Bulk order testing |
| DPCM-2 | DPCM Manager 2 | 9999000012 | Multi-DPCM testing |

### OTP Configuration Note
> **IMPORTANT:** In development/test environment, OTP is static: `123456`
> This MUST be replaced with real SMS OTP service before production deployment.

---

## Testing Document Index

| Document | File Name | Description |
|----------|-----------|-------------|
| Admin Testing | `01-ADMIN-ROLE-TESTING.md` | Admin panel complete testing |
| DPCM Testing | `02-DPCM-ROLE-TESTING.md` | DPCM panel complete testing |
| DP Testing | `03-DP-ROLE-TESTING.md` | Delivery Partner testing |
| BC Testing | `04-BC-ROLE-TESTING.md` | Business Consumer testing |
| EC Testing | `05-EC-ROLE-TESTING.md` | End Consumer testing |
| Cross-Role | `06-CROSS-ROLE-INTERACTION-TESTING.md` | Inter-role workflow testing |
| API Gaps | `07-API-GAP-ANALYSIS.md` | Mock/Real API documentation |
| E2E Scenarios | `08-END-TO-END-SCENARIOS.md` | Complete workflow testing |
| Edge Cases | `09-EDGE-CASES-AND-FAILURES.md` | Failure and boundary testing |

---

## Application URLs

| Environment | Base URL | Purpose |
|-------------|----------|---------|
| Development | http://localhost:5000 | Local development testing |
| Development (HTTPS) | https://localhost:5001 | HTTPS local testing |
| Staging | TBD | Pre-production testing |
| Production | TBD | Live environment |

---

## Role-Based Access Control Matrix

### Page Access by Role

| Page/Feature | Admin | DPCM | DP | BC | EC |
|--------------|-------|------|----|----|----|
| Admin Dashboard | YES | NO | NO | NO | NO |
| DPCM Dashboard | NO | YES | NO | NO | NO |
| DP Dashboard | NO | NO | YES | NO | NO |
| BC Dashboard | NO | NO | NO | YES | NO |
| EC Dashboard | NO | NO | NO | NO | YES |
| Stakeholder Management | YES | NO | NO | NO | NO |
| KYC Approval | YES | NO | NO | NO | NO |
| My DPs List | NO | YES | NO | NO | NO |
| Available Deliveries | NO | NO | YES | NO | NO |
| Create Delivery | NO | NO | NO | YES | YES |
| Bulk Delivery | NO | NO | NO | YES | NO |
| API Settings | NO | NO | NO | YES | NO |
| Wallet | YES | YES | YES | YES | YES |
| Referrals | NO | NO | NO | NO | YES |
| Bank Accounts | NO | NO | YES | YES | YES |

---

## Global Static / Hardcoded Data Declaration

### Platform-Wide Static Data

| Feature / Module | Static Data | Source | Reason | Risk | Replacement Plan |
|------------------|-------------|--------|--------|------|------------------|
| OTP Verification | Static OTP: 123456 | Code hardcoded | Development ease | HIGH - Security risk | Integrate Twilio/MSG91 SMS API |
| Location Coordinates | Fixed lat/lng for Jaipur | Mock data | Google Maps API cost | MEDIUM | Integrate Google Maps/Here API |
| Distance Calculation | Haversine formula | Local calculation | API cost saving | LOW | Optional: Google Distance Matrix |
| Price Calculation | Static rate: ₹10/km | Hardcoded | Business rule pending | MEDIUM | Admin configurable pricing |
| Payment Gateway | Mock success response | No integration | Gateway pending | HIGH | Integrate Razorpay/PhonePe |
| KYC Verification | Manual approval only | No API | DigiLocker pending | MEDIUM | Integrate DigiLocker/Aadhaar |
| Bank IFSC Validation | Static validation | No API | RazorpayX pending | LOW | Integrate IFSC lookup API |
| Notifications | Console logging only | No SMS/Push | Cost saving | MEDIUM | Integrate FCM/OneSignal |
| Email Service | No email sending | Not configured | SMTP pending | MEDIUM | Configure SendGrid/AWS SES |

---

## Test Environment Requirements

### Prerequisites for Manual Testing

1. **Database**
   - SQL Server running locally or accessible
   - Latest migrations applied
   - Seed data loaded

2. **Application**
   - .NET 10.0 runtime installed
   - Application running on configured port
   - All dependencies restored

3. **Browser Requirements**
   - Chrome 120+ (Recommended)
   - Edge 120+
   - Firefox 120+
   - Mobile: Chrome Mobile, Safari

4. **Test Data**
   - Test users created per credentials table
   - Sample deliveries in various states
   - Wallet balances for payment testing

---

## Test Execution Workflow

### Daily Testing Routine

1. **Environment Verification**
   - [ ] Application is running
   - [ ] Database is accessible
   - [ ] Test users can log in

2. **Smoke Testing**
   - [ ] All dashboards load
   - [ ] Navigation works
   - [ ] No console errors

3. **Role-Based Testing**
   - [ ] Execute tests per role document
   - [ ] Document any failures
   - [ ] Update test results

4. **Cross-Role Testing**
   - [ ] Execute interaction scenarios
   - [ ] Verify data consistency
   - [ ] Check notifications

5. **Reporting**
   - [ ] Update test results
   - [ ] Log defects found
   - [ ] Update static data notes

---

## Test Result Status Legend

| Status | Symbol | Description |
|--------|--------|-------------|
| PASSED | PASS | Test executed successfully |
| FAILED | FAIL | Test failed - defect logged |
| BLOCKED | BLOCKED | Cannot execute - dependency issue |
| PENDING | PENDING | Not yet executed |
| PARTIAL | PARTIAL | Works with limitations |
| N/A | N/A | Not applicable for current build |

---

## Known Limitations

### Current Build Limitations

1. **Payment Processing**
   - All payments return mock success
   - No actual money movement
   - Wallet balance updates are simulated

2. **OTP/SMS**
   - Static OTP in dev environment
   - No actual SMS sent
   - Phone verification is bypassed

3. **Location Services**
   - GPS requires manual permission
   - Live tracking uses simulated updates
   - Distance is calculated, not from routing API

4. **Notifications**
   - Push notifications not integrated
   - SMS notifications disabled
   - Email notifications disabled

5. **KYC Verification**
   - No Aadhaar/DigiLocker integration
   - Document verification is manual
   - PAN validation is format-only

---

## Defect Logging Template

When logging defects, use this format:

```markdown
### Defect: [DEFECT-XXX]
- **Title:** Brief description
- **Severity:** Critical/High/Medium/Low
- **Role:** Affected role(s)
- **Steps to Reproduce:**
  1. Step 1
  2. Step 2
- **Expected Result:** What should happen
- **Actual Result:** What actually happened
- **Screenshot:** [If applicable]
- **Environment:** Dev/Test/Staging
- **Status:** Open/In Progress/Resolved
```

---

## Sign-off Section

| Role | Name | Date | Signature |
|------|------|------|-----------|
| QA Lead | | | |
| Developer | | | |
| Product Manager | | | |
| Project Manager | | | |

---

## Revision History

| Version | Date | Author | Changes |
|---------|------|--------|---------|
| 1.0 | Dec 24, 2024 | QA Team | Initial document creation |

---

**Document End**
