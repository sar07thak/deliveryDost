# Cross-Role Interaction Testing Documentation

## Document Information
| Field | Value |
|-------|-------|
| **Document ID** | DD-TEST-CROSS-001 |
| **Version** | 1.0 |
| **Created Date** | 2025-12-24 |
| **Last Updated** | 2025-12-24 |
| **Author** | QA Team |
| **Test Type** | Manual Cross-Role Integration Testing |

---

## 1. Test Scope

This document covers manual testing of interactions between different user roles in the DeliveryDost platform:
- Admin ↔ DPCM (City Manager) Interactions
- DPCM ↔ Delivery Partner Interactions
- Consumer (EC/BC) ↔ Delivery Partner Interactions
- Business Consumer ↔ Admin Interactions
- Multi-Role Workflow Validations

---

## 2. Test Users Matrix

### All Roles Required for Cross-Role Testing

| Role | Test User | Mobile Number | Password | Email | Purpose |
|------|-----------|---------------|----------|-------|---------|
| Admin | admin_test | 9999000001 | Admin@123 | admin@deliverydost.com | Platform administration |
| DPCM | dpcm_test | 9999000002 | Dpcm@123 | dpcm@deliverydost.com | City management |
| Delivery Partner | dp_test | 9999000003 | Dp@123 | dp@deliverydost.com | Delivery operations |
| End Consumer | ec_test | 9999000004 | Ec@123 | ec@deliverydost.com | Consumer orders |
| Business Consumer | bc_test | 9999000005 | Bc@123 | bc@deliverydost.com | Bulk orders |

### Additional Test Users for Multi-Actor Scenarios

| Role | Test User | Mobile Number | Password | Purpose |
|------|-----------|---------------|----------|---------|
| DPCM 2 | dpcm_test2 | 9999000012 | Dpcm@123 | Secondary city manager |
| DP 2 | dp_test2 | 9999000013 | Dp@123 | Secondary delivery partner |
| EC 2 | ec_test2 | 9999000014 | Ec@123 | Secondary consumer |

---

## 3. Static/Hardcoded Data Declaration

### Cross-Role Static Data

| Data Element | Hardcoded Value | Location | Risk Level | Notes |
|-------------|-----------------|----------|------------|-------|
| OTP Verification | 123456 | All Controllers | CRITICAL | Same OTP for all roles |
| Session Timeout | 30 minutes | Web.config | MEDIUM | All sessions |
| Commission Rate | 10% | SettingsService | HIGH | Standard rate |
| Minimum Balance | 500 INR | WalletService | MEDIUM | Universal minimum |
| KYC Approval Delay | Instant (Mock) | KycService | HIGH | No actual verification |
| DigiLocker | Mock Response | DigiLockerService | CRITICAL | Fake verification |
| PAN Verification | Mock Response | PanService | CRITICAL | Fake verification |
| Bank Verification | Mock Response | BankService | CRITICAL | Fake verification |

### Role Visibility Matrix

| Data Type | Admin | DPCM | DP | EC | BC |
|-----------|-------|------|----|----|-----|
| All Users | Yes | City Only | Self | Self | Self |
| All Transactions | Yes | City Only | Self | Self | Self |
| All Complaints | Yes | City Only | Self | Self | Self |
| Financial Reports | Yes | City Only | Self | No | Limited |
| KYC Documents | Yes | City DPs | Self | No | No |
| Commission Structure | Yes | Yes | Self | No | No |
| Platform Settings | Yes | No | No | No | No |

---

## 4. Admin ↔ DPCM Interaction Testing

### 4.1 DPCM Registration Approval Flow

| Test ID | Test Case | Admin Action | DPCM Impact | Expected Result | Status |
|---------|-----------|--------------|-------------|-----------------|--------|
| CRI-AD-01 | DPCM Registration Request | View pending DPCM | DPCM submits registration | Request visible in Admin panel | |
| CRI-AD-02 | DPCM KYC Verification | Review KYC documents | DPCM waits | Documents accessible to Admin | |
| CRI-AD-03 | DPCM Approval | Approve DPCM | DPCM gets notification | DPCM status changes to Active | |
| CRI-AD-04 | DPCM Rejection | Reject with reason | DPCM gets notification | DPCM status changes to Rejected | |
| CRI-AD-05 | DPCM Resubmission | View resubmission | DPCM updates documents | New documents visible | |

### 4.2 Admin Actions Affecting DPCM

| Test ID | Test Case | Admin Action | Verification Point | Expected Result | Status |
|---------|-----------|--------------|-------------------|-----------------|--------|
| CRI-AD-06 | Block DPCM | Block DPCM account | DPCM login attempt | DPCM cannot login | |
| CRI-AD-07 | Unblock DPCM | Unblock DPCM account | DPCM login attempt | DPCM can login | |
| CRI-AD-08 | Change Commission | Update DPCM commission rate | DPCM dashboard | New rate reflected | |
| CRI-AD-09 | Force Settlement | Trigger settlement | DPCM wallet | Settlement processed | |
| CRI-AD-10 | Send Notification | Admin sends notification | DPCM notifications | Message received | |

### 4.3 DPCM Actions Visible to Admin

| Test ID | Test Case | DPCM Action | Admin Verification | Expected Result | Status |
|---------|-----------|-------------|-------------------|-----------------|--------|
| CRI-AD-11 | DP Approval | DPCM approves DP | Admin stakeholder list | DP status updated | |
| CRI-AD-12 | Complaint Response | DPCM responds to complaint | Admin complaints | Response visible | |
| CRI-AD-13 | Commission Dispute | DPCM raises dispute | Admin financial section | Dispute logged | |
| CRI-AD-14 | City Statistics | DPCM city operations | Admin dashboard | City stats aggregated | |

### Test Procedure: Admin-DPCM Workflow
```
PREREQUISITES:
- Admin logged in on Browser 1
- DPCM test user ready (not yet registered)

STEPS:
1. [Browser 2] Navigate to DPCM registration
2. [Browser 2] Complete 3-step registration with mobile 9999000002
3. [Browser 1] Admin navigates to Stakeholder Management
4. [Browser 1] Verify DPCM appears in pending list
5. [Browser 1] Click Review KYC
6. [Browser 1] Verify all uploaded documents visible
7. [Browser 1] Click Approve
8. [Browser 2] DPCM receives approval notification
9. [Browser 2] DPCM can now login and access dashboard

VERIFICATION:
- DPCM status changed from Pending to Approved
- DPCM can access all city management features
- Admin can see DPCM in active stakeholders list
```

---

## 5. DPCM ↔ Delivery Partner Interaction Testing

### 5.1 DP Registration Under DPCM

| Test ID | Test Case | DP Action | DPCM Action | Expected Result | Status |
|---------|-----------|-----------|-------------|-----------------|--------|
| CRI-DD-01 | DP Registration | DP registers in city | - | DP appears in DPCM's pending list | |
| CRI-DD-02 | DP KYC Review | DP submits KYC | DPCM reviews | Documents visible to DPCM | |
| CRI-DD-03 | DP Approval | - | DPCM approves DP | DP status Active | |
| CRI-DD-04 | DP Rejection | - | DPCM rejects DP | DP status Rejected with reason | |
| CRI-DD-05 | DP Resubmit | DP resubmits KYC | DPCM sees new submission | Updated documents visible | |

### 5.2 DPCM Managing Active DPs

| Test ID | Test Case | DPCM Action | DP Impact | Expected Result | Status |
|---------|-----------|-------------|-----------|-----------------|--------|
| CRI-DD-06 | View DP Performance | Access MyDPs dashboard | - | DP stats visible | |
| CRI-DD-07 | Block DP | Block DP account | DP cannot accept orders | DP login blocked | |
| CRI-DD-08 | Unblock DP | Unblock DP account | DP can work again | DP access restored | |
| CRI-DD-09 | Commission Adjustment | Adjust DP commission | DP earnings change | New rate applied | |
| CRI-DD-10 | Force Payout | Trigger DP payout | DP wallet updated | Settlement processed | |

### 5.3 DP Actions Visible to DPCM

| Test ID | Test Case | DP Action | DPCM Verification | Expected Result | Status |
|---------|-----------|-----------|-------------------|-----------------|--------|
| CRI-DD-11 | Delivery Completed | DP completes delivery | DPCM dashboard | Delivery count updated | |
| CRI-DD-12 | DP Goes Offline | DP toggles offline | DPCM MyDPs | Status shows offline | |
| CRI-DD-13 | Complaint Against DP | - | DPCM sees complaint | Complaint in list | |
| CRI-DD-14 | DP Earnings | DP earns commission | DPCM commission reports | Earnings visible | |

### Test Procedure: DPCM-DP Workflow
```
PREREQUISITES:
- DPCM logged in on Browser 1
- DP test user ready (not yet registered)

STEPS:
1. [Browser 2] Navigate to DP registration
2. [Browser 2] Complete 5-step registration with mobile 9999000003
3. [Browser 2] Select city managed by test DPCM
4. [Browser 2] Submit KYC documents
5. [Browser 1] DPCM navigates to MyDPs > Pending
6. [Browser 1] Verify DP appears in pending list
7. [Browser 1] Review KYC documents
8. [Browser 1] Approve DP
9. [Browser 2] DP receives approval notification
10. [Browser 2] DP can now accept deliveries

VERIFICATION:
- DP appears in DPCM's active DPs list
- DP can toggle online/offline
- DPCM can see DP's delivery statistics
```

---

## 6. Consumer ↔ Delivery Partner Interaction Testing

### 6.1 Order Assignment Flow

| Test ID | Test Case | Consumer Action | DP Action | Expected Result | Status |
|---------|-----------|-----------------|-----------|-----------------|--------|
| CRI-CD-01 | Order Creation | EC creates order | - | Order in system | |
| CRI-CD-02 | DP Assignment | - | DP receives notification | Order visible to DP | |
| CRI-CD-03 | DP Accepts | - | DP accepts order | Consumer sees DP assigned | |
| CRI-CD-04 | DP Rejects | - | DP rejects order | Reassigned to another DP | |
| CRI-CD-05 | No DP Available | EC creates order | No online DP | Order in pending queue | |

### 6.2 Delivery Lifecycle Interactions

| Test ID | Test Case | DP Action | Consumer Verification | Expected Result | Status |
|---------|-----------|-----------|----------------------|-----------------|--------|
| CRI-CD-06 | DP En Route | DP marks en route | Consumer tracking | Status: En Route to Pickup | |
| CRI-CD-07 | Pickup Confirmed | DP confirms pickup | Consumer tracking | Status: Picked Up | |
| CRI-CD-08 | In Transit | DP starts delivery | Consumer tracking | Status: In Transit | |
| CRI-CD-09 | Delivery Complete | DP marks delivered | Consumer receives notification | Status: Delivered | |
| CRI-CD-10 | OTP Verification | DP enters OTP | Consumer provides OTP | Delivery verified | |

### 6.3 Communication & Issues

| Test ID | Test Case | Actor | Action | Expected Result | Status |
|---------|-----------|-------|--------|-----------------|--------|
| CRI-CD-11 | Consumer Cancels | EC | Cancel order | DP notified, order removed | |
| CRI-CD-12 | DP Cancels | DP | Cancel assignment | Order reassigned | |
| CRI-CD-13 | Consumer Complaint | EC | File complaint against DP | Complaint created | |
| CRI-CD-14 | DP Issues | DP | Report delivery issue | Issue logged | |
| CRI-CD-15 | Rating System | EC | Rate DP | Rating recorded | |

### Test Procedure: Consumer-DP Delivery Flow
```
PREREQUISITES:
- EC logged in on Browser 1
- DP logged in on Browser 2 (Online status)

STEPS:
1. [Browser 1] EC navigates to New Delivery
2. [Browser 1] EC fills pickup address
3. [Browser 1] EC fills delivery address
4. [Browser 1] EC confirms order
5. [Browser 2] DP receives order notification
6. [Browser 2] DP accepts order
7. [Browser 1] EC sees DP assigned with details
8. [Browser 2] DP marks "En Route to Pickup"
9. [Browser 1] EC tracking shows updated status
10. [Browser 2] DP confirms pickup
11. [Browser 1] EC sees "Picked Up" status
12. [Browser 2] DP marks "In Transit"
13. [Browser 2] DP enters delivery OTP
14. [Browser 1] EC receives delivery confirmation
15. [Browser 1] EC rates DP

VERIFICATION:
- All status transitions visible to both parties
- Notifications received at each step
- Rating recorded in DP profile
```

---

## 7. Business Consumer ↔ Admin Interaction Testing

### 7.1 BC Registration & Approval

| Test ID | Test Case | BC Action | Admin Action | Expected Result | Status |
|---------|-----------|-----------|--------------|-----------------|--------|
| CRI-BA-01 | BC Registration | BC registers | - | BC in pending list | |
| CRI-BA-02 | Business KYC | BC submits GST, docs | Admin reviews | Documents visible | |
| CRI-BA-03 | BC Approval | - | Admin approves BC | BC can access features | |
| CRI-BA-04 | BC Rejection | - | Admin rejects BC | BC gets rejection reason | |
| CRI-BA-05 | Subscription Selection | BC selects plan | Admin sees subscription | Plan recorded | |

### 7.2 BC Operations Monitored by Admin

| Test ID | Test Case | BC Action | Admin Verification | Expected Result | Status |
|---------|-----------|-----------|-------------------|-----------------|--------|
| CRI-BA-06 | Bulk Order Upload | BC uploads CSV | Admin sees order volume | Orders in system | |
| CRI-BA-07 | API Usage | BC uses API | Admin API dashboard | Usage tracked | |
| CRI-BA-08 | Subscription Change | BC upgrades plan | Admin billing | Subscription updated | |
| CRI-BA-09 | Support Request | BC files ticket | Admin support queue | Ticket visible | |
| CRI-BA-10 | Invoice Request | BC requests invoice | Admin finance | Invoice generated | |

### 7.3 Admin Actions on BC

| Test ID | Test Case | Admin Action | BC Impact | Expected Result | Status |
|---------|-----------|--------------|-----------|-----------------|--------|
| CRI-BA-11 | Block BC | Admin blocks BC | BC cannot access | BC locked out | |
| CRI-BA-12 | Adjust Pricing | Admin sets custom rate | BC sees new rates | Pricing updated | |
| CRI-BA-13 | Priority Support | Admin enables priority | BC support faster | Flag set | |
| CRI-BA-14 | Credit Extension | Admin extends credit | BC credit limit up | Limit increased | |

---

## 8. Multi-Role Workflow Testing

### 8.1 Complete Delivery Workflow (All Roles)

| Step | Actor | Action | System Response | Verify By |
|------|-------|--------|-----------------|-----------|
| 1 | Admin | Setup platform | Platform configured | Admin |
| 2 | Admin | Approve DPCM | DPCM activated | Admin, DPCM |
| 3 | DPCM | Approve DP | DP activated | DPCM, DP |
| 4 | EC | Create account | Account created | EC |
| 5 | EC | Create order | Order in system | EC, System |
| 6 | System | Assign to DP | DP notified | DP |
| 7 | DP | Accept order | Consumer notified | DP, EC |
| 8 | DP | Complete delivery | All parties notified | All |
| 9 | System | Process commission | Wallets updated | DPCM, DP |
| 10 | Admin | View reports | Statistics updated | Admin |

### 8.2 Complaint Escalation Workflow

| Step | Actor | Action | Next Actor | Expected Behavior |
|------|-------|--------|------------|-------------------|
| 1 | EC | Files complaint | System | Complaint created |
| 2 | System | Notify DP | DP | DP sees complaint |
| 3 | DP | Responds | DPCM | Response logged |
| 4 | DPCM | Reviews | DPCM | Can resolve or escalate |
| 5 | DPCM | Escalates | Admin | Admin sees escalation |
| 6 | Admin | Resolves | EC | Consumer notified |

### 8.3 Financial Settlement Workflow

| Step | Actor | Action | Affected Parties | Verification |
|------|-------|--------|------------------|--------------|
| 1 | System | Calculate commissions | DP, DPCM | Amounts calculated |
| 2 | Admin | Initiate settlement | DP, DPCM | Settlement pending |
| 3 | System | Process payouts | DP, DPCM | Wallets updated |
| 4 | DP | Receives payout | DP | Balance increased |
| 5 | DPCM | Receives commission | DPCM | Balance increased |
| 6 | Admin | View settlement report | Admin | Report generated |

---

## 9. API Gap Analysis for Cross-Role Interactions

### Missing APIs Identified

| Gap ID | Interaction Type | Missing Functionality | Impact | Priority |
|--------|-----------------|----------------------|--------|----------|
| CRI-GAP-01 | Admin → DPCM | Real-time notification push | DPCM misses updates | HIGH |
| CRI-GAP-02 | DPCM → DP | Bulk DP status update | Manual one-by-one | MEDIUM |
| CRI-GAP-03 | EC → DP | Real-time location tracking | Mock locations | CRITICAL |
| CRI-GAP-04 | DP → EC | Delivery photo upload | No proof of delivery | HIGH |
| CRI-GAP-05 | BC → Admin | Automated invoice generation | Manual process | MEDIUM |
| CRI-GAP-06 | All Roles | Real-time chat/messaging | No in-app communication | HIGH |
| CRI-GAP-07 | All Roles | Push notification service | No mobile notifications | CRITICAL |
| CRI-GAP-08 | System | Automated DP assignment | Manual assignment | CRITICAL |
| CRI-GAP-09 | EC → System | Live order tracking | Static status updates | HIGH |
| CRI-GAP-10 | DP → System | GPS location updates | No location tracking | CRITICAL |

### Mock/Placeholder Implementations

| Feature | Current State | Production Requirement |
|---------|--------------|----------------------|
| OTP Verification | Static 123456 | SMS Gateway Integration |
| Payment Processing | Mock success | Payment Gateway Integration |
| KYC Verification | Instant mock approval | DigiLocker/PAN API Integration |
| Location Services | Mock coordinates | Google Maps/GPS Integration |
| Notifications | In-app only | Push notification service |
| Email Service | Mock sending | SMTP/Email service |

---

## 10. Cross-Role Edge Cases

### 10.1 Role Conflict Scenarios

| Test ID | Scenario | Actors | Expected Behavior | Status |
|---------|----------|--------|-------------------|--------|
| CRI-EDGE-01 | DP in multiple cities | DP, DPCM 1, DPCM 2 | DP assigned to primary city only | |
| CRI-EDGE-02 | Simultaneous order assignment | 2 DPs, 1 Order | Only one DP gets order | |
| CRI-EDGE-03 | DPCM approves own DP application | DPCM as DP | Should be blocked | |
| CRI-EDGE-04 | Admin and DPCM edit same DP | Admin, DPCM | Last write wins / conflict resolution | |
| CRI-EDGE-05 | Consumer rates cancelled order | EC, DP | Rating should be blocked | |

### 10.2 State Transition Conflicts

| Test ID | Scenario | Initial State | Conflicting Actions | Expected Behavior |
|---------|----------|---------------|---------------------|-------------------|
| CRI-EDGE-06 | Order cancelled during pickup | DP en route | EC cancels | DP notified, order voided |
| CRI-EDGE-07 | DP goes offline with active order | Order accepted | DP offline | Order reassigned |
| CRI-EDGE-08 | DPCM blocked with active DPs | DPCM active | Admin blocks | DPs remain active under new DPCM |
| CRI-EDGE-09 | Payment failure mid-delivery | Delivery in progress | Payment fails | Delivery continues, billing later |
| CRI-EDGE-10 | System crash during transaction | Transaction pending | System restart | Transaction rolled back |

### 10.3 Permission Boundary Testing

| Test ID | Scenario | Actor | Attempted Action | Expected Result |
|---------|----------|-------|------------------|-----------------|
| CRI-EDGE-11 | DPCM access other city | DPCM | View other city DPs | Access denied |
| CRI-EDGE-12 | DP view other DP data | DP | Access other DP profile | Access denied |
| CRI-EDGE-13 | EC access admin routes | EC | Navigate to /Admin/* | Redirect to login |
| CRI-EDGE-14 | BC access DPCM features | BC | Navigate to /Dpcm/* | Access denied |
| CRI-EDGE-15 | Expired session cross-role | Any | Action after logout | Session invalid error |

---

## 11. Data Consistency Testing

### 11.1 Cross-Database Consistency

| Test ID | Test Case | Action | Verification Points | Status |
|---------|-----------|--------|---------------------|--------|
| CRI-DATA-01 | Order creation | Create order | Order in EC view, DP view, Admin view | |
| CRI-DATA-02 | Wallet update | Complete delivery | EC wallet, DP wallet, DPCM wallet | |
| CRI-DATA-03 | Status change | Update order status | All role dashboards reflect change | |
| CRI-DATA-04 | Profile update | DP updates profile | Visible to DPCM and Admin | |
| CRI-DATA-05 | Complaint creation | EC files complaint | Visible to DP, DPCM, Admin | |

### 11.2 Cascading Updates

| Test ID | Trigger Action | Affected Entities | Expected Cascade |
|---------|----------------|-------------------|------------------|
| CRI-DATA-06 | Block DPCM | All DPs under DPCM | DPs should remain but flag warning |
| CRI-DATA-07 | Delete order | Wallet entries, notifications | Related records updated |
| CRI-DATA-08 | Change commission rate | Pending settlements | Recalculate pending amounts |
| CRI-DATA-09 | DP city change | DPCM assignment | Move to new DPCM |
| CRI-DATA-10 | BC subscription expire | Active orders | Orders continue, new blocked |

---

## 12. Concurrent Access Testing

### 12.1 Race Condition Tests

| Test ID | Scenario | Concurrent Actions | Expected Outcome |
|---------|----------|-------------------|------------------|
| CRI-CONC-01 | Double order acceptance | 2 DPs accept same order | Only 1 succeeds |
| CRI-CONC-02 | Simultaneous status update | DP and EC update status | Conflict handled |
| CRI-CONC-03 | Parallel wallet transactions | Multiple deliveries complete | All transactions recorded |
| CRI-CONC-04 | Same complaint response | DPCM and Admin respond | Both responses logged |
| CRI-CONC-05 | Registration collision | Same mobile, 2 browsers | Only 1 succeeds |

### 12.2 Session Management

| Test ID | Scenario | Test Steps | Expected Behavior |
|---------|----------|------------|-------------------|
| CRI-CONC-06 | Multi-device login | Login same user on 2 devices | Both sessions valid / or invalidate old |
| CRI-CONC-07 | Cross-role login | Same browser, 2 tabs, 2 roles | Sessions isolated |
| CRI-CONC-08 | Session hijack attempt | Copy session to another browser | Session IP validation |
| CRI-CONC-09 | Long running session | Keep session open 2+ hours | Session refresh or timeout |

---

## 13. Test Execution Checklist

### Pre-Execution Setup
- [ ] All test users created with correct mobile numbers
- [ ] All roles have verified accounts
- [ ] Test environment is clean (no pending orders)
- [ ] Multiple browsers ready for parallel testing
- [ ] Screen recording enabled for evidence

### Execution Order
1. [ ] Admin ↔ DPCM tests (Section 4)
2. [ ] DPCM ↔ DP tests (Section 5)
3. [ ] Consumer ↔ DP tests (Section 6)
4. [ ] BC ↔ Admin tests (Section 7)
5. [ ] Multi-role workflows (Section 8)
6. [ ] Edge cases (Section 10)
7. [ ] Data consistency (Section 11)
8. [ ] Concurrent access (Section 12)

### Post-Execution
- [ ] All test results documented
- [ ] Screenshots captured for failures
- [ ] Bugs logged with cross-role tag
- [ ] Clean up test data
- [ ] Update master test report

---

## 14. Sign-off

| Role | Name | Date | Signature |
|------|------|------|-----------|
| QA Lead | | | |
| Dev Lead | | | |
| Product Owner | | | |

---

## Appendix: Cross-Role Test Data

### Delivery Test Data for Multi-Role Testing

```
Pickup Address: 123 Test Street, Test City, 400001
Delivery Address: 456 Sample Road, Test City, 400002
Package Type: Document
Weight: 0.5 kg
Declared Value: 500 INR
Expected Delivery: Same Day
```

### Commission Structure for Testing

```
Platform Fee: 5%
DPCM Commission: 2%
DP Earnings: 93% of delivery fee
```

### Test Scenario IDs for Traceability

| Scenario | Primary Role | Secondary Role | Test IDs |
|----------|-------------|----------------|----------|
| Registration Approval | Admin | DPCM | CRI-AD-01 to CRI-AD-05 |
| DP Onboarding | DPCM | DP | CRI-DD-01 to CRI-DD-05 |
| Delivery Lifecycle | EC | DP | CRI-CD-01 to CRI-CD-15 |
| Business Operations | BC | Admin | CRI-BA-01 to CRI-BA-14 |
