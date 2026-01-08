# Test Cases Document
# DeliveryDost Platform - Version 2.0

**Document Version:** 1.0
**Date:** December 23, 2024
**Project:** DeliveryDost Enhancement v2.0

---

## Table of Contents

1. [Test Case Summary](#1-test-case-summary)
2. [Admin Panel Test Cases](#2-admin-panel-test-cases)
3. [DPCM Panel Test Cases](#3-dpcm-panel-test-cases)
4. [Delivery Partner Panel Test Cases](#4-delivery-partner-panel-test-cases)
5. [Business Consumer Panel Test Cases](#5-business-consumer-panel-test-cases)
6. [End Consumer Panel Test Cases](#6-end-consumer-panel-test-cases)
7. [Integration Test Cases](#7-integration-test-cases)
8. [Performance Test Cases](#8-performance-test-cases)
9. [Security Test Cases](#9-security-test-cases)

---

## 1. Test Case Summary

### 1.1 Test Coverage Matrix

| Module | Functional | Integration | Performance | Security | Total |
|--------|------------|-------------|-------------|----------|-------|
| Admin Panel | 45 | 8 | 3 | 4 | 60 |
| DPCM Panel | 35 | 6 | 2 | 3 | 46 |
| DP Panel | 30 | 5 | 2 | 3 | 40 |
| BC Panel | 35 | 6 | 2 | 3 | 46 |
| EC Panel | 20 | 4 | 2 | 2 | 28 |
| Cross-Module | - | 15 | 5 | 5 | 25 |
| **TOTAL** | **165** | **44** | **16** | **20** | **245** |

### 1.2 Priority Distribution

| Priority | Count | Percentage |
|----------|-------|------------|
| Critical | 45 | 18% |
| High | 85 | 35% |
| Medium | 80 | 33% |
| Low | 35 | 14% |

---

## 2. Admin Panel Test Cases

### 2.1 Consolidated Stakeholder Management (REQ-ADM-001)

#### TC-ADM-001: Stakeholder List View

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-ADM-001 |
| **Title** | Verify consolidated stakeholder list displays all users |
| **Module** | Admin > Stakeholders |
| **Priority** | Critical |
| **Preconditions** | Admin logged in, users exist in database |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Navigate to Admin > Stakeholders | Stakeholders page loads |
| 2 | Observe the stakeholder table | All users (EC, BC, DP, DPCM) displayed |
| 3 | Verify columns displayed | Name, Phone, Email, Role, KYC Status, Account Status, Actions visible |
| 4 | Verify pagination | Pagination controls displayed, default 25 records per page |

**Expected Result:** All stakeholders displayed in unified table with proper columns

---

#### TC-ADM-002: Stakeholder Tab Navigation

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-ADM-002 |
| **Title** | Verify tab navigation filters stakeholders correctly |
| **Module** | Admin > Stakeholders |
| **Priority** | High |
| **Preconditions** | Admin logged in, mixed status users exist |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Click "All Stakeholders" tab | All stakeholders displayed |
| 2 | Click "Pending KYC" tab | Only users with KYC status PENDING displayed |
| 3 | Click "Active Users" tab | Only users with status ACTIVE displayed |
| 4 | Click "Inactive Users" tab | Only users with status INACTIVE displayed |
| 5 | Verify count badges on tabs | Counts match actual filtered results |

**Expected Result:** Each tab correctly filters stakeholders based on criteria

---

#### TC-ADM-003: Stakeholder Search Functionality

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-ADM-003 |
| **Title** | Verify search functionality works correctly |
| **Module** | Admin > Stakeholders |
| **Priority** | High |
| **Preconditions** | Admin logged in, multiple users exist |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Enter user name in search box | Results filter to matching names |
| 2 | Enter phone number in search box | Results filter to matching phone |
| 3 | Enter email in search box | Results filter to matching email |
| 4 | Enter partial text | Results show partial matches |
| 5 | Clear search box | All stakeholders displayed again |

**Expected Result:** Search correctly filters by name, phone, and email

---

#### TC-ADM-004: Stakeholder Filter by Role

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-ADM-004 |
| **Title** | Verify role filter works correctly |
| **Module** | Admin > Stakeholders |
| **Priority** | High |
| **Preconditions** | Admin logged in, users of all roles exist |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Select "EC" from role dropdown | Only End Consumers displayed |
| 2 | Select "BC" from role dropdown | Only Business Consumers displayed |
| 3 | Select "DP" from role dropdown | Only Delivery Partners displayed |
| 4 | Select "DPCM" from role dropdown | Only DPCMs displayed |
| 5 | Select "All" from role dropdown | All roles displayed |

**Expected Result:** Role filter correctly filters stakeholders by selected role

---

#### TC-ADM-005: Inline KYC Approval

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-ADM-005 |
| **Title** | Verify KYC can be approved inline |
| **Module** | Admin > Stakeholders |
| **Priority** | Critical |
| **Preconditions** | Admin logged in, user with PENDING KYC exists |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Find user with Pending KYC status | User displayed with KYC badge PENDING |
| 2 | Click "View KYC" button | KYC documents popup/modal opens |
| 3 | Review KYC documents | Documents visible (Aadhaar, PAN, etc.) |
| 4 | Click "Approve" button | Confirmation dialog appears |
| 5 | Enter approval comments | Comment field accepts input |
| 6 | Confirm approval | KYC status changes to VERIFIED |
| 7 | Verify audit log | Approval action logged with admin ID and timestamp |

**Expected Result:** KYC approved successfully, status updated, audit trail created

---

#### TC-ADM-006: Inline KYC Rejection

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-ADM-006 |
| **Title** | Verify KYC can be rejected inline with reason |
| **Module** | Admin > Stakeholders |
| **Priority** | Critical |
| **Preconditions** | Admin logged in, user with PENDING KYC exists |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Find user with Pending KYC status | User displayed |
| 2 | Click "View KYC" button | KYC documents modal opens |
| 3 | Click "Reject" button | Rejection dialog appears |
| 4 | Select rejection reason from dropdown | Predefined reasons available |
| 5 | Enter additional comments | Comment field accepts input |
| 6 | Confirm rejection | KYC status changes to REJECTED |
| 7 | Verify user notified | Notification sent to user |

**Expected Result:** KYC rejected with reason, user notified

---

#### TC-ADM-007: User Activation/Deactivation

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-ADM-007 |
| **Title** | Verify user can be activated/deactivated inline |
| **Module** | Admin > Stakeholders |
| **Priority** | High |
| **Preconditions** | Admin logged in, active and inactive users exist |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Find active user | Status shows ACTIVE |
| 2 | Click "Deactivate" action | Confirmation dialog appears |
| 3 | Enter deactivation reason | Reason field accepts input |
| 4 | Confirm deactivation | Status changes to INACTIVE |
| 5 | Find inactive user | Status shows INACTIVE |
| 6 | Click "Activate" action | Confirmation dialog appears |
| 7 | Confirm activation | Status changes to ACTIVE |

**Expected Result:** Users can be activated/deactivated with proper confirmation

---

#### TC-ADM-008: Stakeholder Detail View

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-ADM-008 |
| **Title** | Verify stakeholder detail view displays complete information |
| **Module** | Admin > Stakeholders |
| **Priority** | Medium |
| **Preconditions** | Admin logged in, stakeholders exist |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Click on stakeholder row or "View Details" | Detail view opens |
| 2 | Verify Personal Information section | Name, Phone, Email, Role, Registration Date displayed |
| 3 | Verify KYC Section | Documents, Status, Dates displayed |
| 4 | Verify Account Status section | Active/Inactive, Last Login displayed |
| 5 | Verify Financial Summary | Wallet balance, Total transactions displayed |
| 6 | Verify Activity Log | Recent actions visible |

**Expected Result:** Complete stakeholder information displayed in detail view

---

#### TC-ADM-009: Bulk Selection

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-ADM-009 |
| **Title** | Verify bulk selection functionality |
| **Module** | Admin > Stakeholders |
| **Priority** | Medium |
| **Preconditions** | Admin logged in, multiple users exist |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Click "Select All" checkbox | All visible rows selected |
| 2 | Click individual checkboxes | Individual rows selected |
| 3 | Verify selection count | Count displayed in toolbar |
| 4 | Click "Deselect All" | All selections cleared |

**Expected Result:** Bulk selection works correctly

---

#### TC-ADM-010: Export to Excel

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-ADM-010 |
| **Title** | Verify stakeholder export to Excel |
| **Module** | Admin > Stakeholders |
| **Priority** | Medium |
| **Preconditions** | Admin logged in, stakeholders exist |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Apply filters (optional) | Filtered data displayed |
| 2 | Click "Export to Excel" button | Download starts |
| 3 | Open downloaded file | Excel file opens correctly |
| 4 | Verify data columns | All columns from table present |
| 5 | Verify data rows | Matches filtered results |

**Expected Result:** Excel file downloaded with correct data

---

### 2.2 Complaints Dummy Data (REQ-ADM-002)

#### TC-ADM-011: Complaints Display with Dummy Data

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-ADM-011 |
| **Title** | Verify complaints page displays dummy data |
| **Module** | Admin > Complaints |
| **Priority** | Medium |
| **Preconditions** | Admin logged in, dummy data seeded |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Navigate to Admin > Complaints | Complaints page loads |
| 2 | Verify complaint count | At least 10 complaints displayed |
| 3 | Verify complaint variety | Mix of categories (DAMAGE, THEFT, DELAY, etc.) |
| 4 | Verify status distribution | Mix of statuses (OPEN, ASSIGNED, IN_PROGRESS, etc.) |
| 5 | Verify severity levels | Mix of severities (LOW, MEDIUM, HIGH, CRITICAL) |

**Expected Result:** Realistic dummy complaint data visible

---

#### TC-ADM-012: Complaint Detail View

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-ADM-012 |
| **Title** | Verify complaint detail view |
| **Module** | Admin > Complaints |
| **Priority** | Medium |
| **Preconditions** | Complaints exist |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Click on a complaint | Detail page opens |
| 2 | Verify complaint information | Number, category, severity, description visible |
| 3 | Verify parties information | Raised by, Against details visible |
| 4 | Verify delivery link | Associated delivery clickable |
| 5 | Verify evidence section | Attached evidence visible |

**Expected Result:** Complete complaint details displayed

---

### 2.3 Financial Reports (REQ-ADM-003)

#### TC-ADM-013: Wallet Report

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-ADM-013 |
| **Title** | Verify wallet report displays all user wallets |
| **Module** | Admin > Reports > Wallets |
| **Priority** | High |
| **Preconditions** | Admin logged in, wallets exist |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Navigate to Reports > Wallets | Wallet report page loads |
| 2 | Verify table columns | User ID, Name, Role, Balance, Hold Balance, etc. |
| 3 | Filter by role | Results filter correctly |
| 4 | Filter by balance range | Results filter correctly |
| 5 | Sort by balance | Table sorts correctly |
| 6 | Click "View Transactions" | Transaction popup/page opens |

**Expected Result:** Wallet report displays complete data with filtering

---

#### TC-ADM-014: Payment Requests Report

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-ADM-014 |
| **Title** | Verify payment requests report |
| **Module** | Admin > Reports > Payments |
| **Priority** | High |
| **Preconditions** | Admin logged in, payments exist |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Navigate to Reports > Payments | Payment report page loads |
| 2 | Verify table columns | Payment ID, User, Amount, Type, Status, etc. |
| 3 | Filter by status | Results filter correctly |
| 4 | Filter by payment type | Results filter correctly |
| 5 | Filter by date range | Results filter correctly |
| 6 | View payment details | Details popup opens |

**Expected Result:** Payment requests report displays complete data

---

#### TC-ADM-015: Settlements Report

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-ADM-015 |
| **Title** | Verify settlements report |
| **Module** | Admin > Reports > Settlements |
| **Priority** | High |
| **Preconditions** | Admin logged in, settlements exist |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Navigate to Reports > Settlements | Settlements report page loads |
| 2 | Verify table columns | Settlement ID, Beneficiary, Amount, Status, etc. |
| 3 | Filter by beneficiary type | DP/DPCM filter works |
| 4 | Filter by status | Results filter correctly |
| 5 | View settlement items | Breakdown visible |
| 6 | Process pending settlement | Status updates to PROCESSING |

**Expected Result:** Settlements report displays and allows processing

---

#### TC-ADM-016: Revenue Dashboard

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-ADM-016 |
| **Title** | Verify revenue dashboard metrics |
| **Module** | Admin > Reports > Revenue |
| **Priority** | High |
| **Preconditions** | Admin logged in, transactions exist |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Navigate to Reports > Revenue | Revenue dashboard loads |
| 2 | Verify metric cards | Total Revenue, Platform Commission, etc. displayed |
| 3 | Verify revenue trend chart | Daily/weekly/monthly chart renders |
| 4 | Verify region breakdown | Revenue by region visible |
| 5 | Verify commission breakdown | Pie chart renders correctly |
| 6 | Change date range | Charts update accordingly |

**Expected Result:** Revenue dashboard shows real-time metrics

---

### 2.4 Notification Management (REQ-ADM-004)

#### TC-ADM-017: Create Notification

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-ADM-017 |
| **Title** | Verify notification creation |
| **Module** | Admin > Notifications |
| **Priority** | High |
| **Preconditions** | Admin logged in |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Navigate to Notifications > Create | Create notification form opens |
| 2 | Enter title | Title field accepts input (max 100 chars) |
| 3 | Enter content | Rich text editor works |
| 4 | Select type | Dropdown with GENERAL, UPDATE, etc. |
| 5 | Select target audience | Multi-select for DP, EC, BC, etc. |
| 6 | Set validity dates | Date pickers work, validation enforced |
| 7 | Click "Save as Draft" | Notification saved with DRAFT status |
| 8 | Click "Publish Now" | Notification published immediately |

**Expected Result:** Notification created successfully

---

#### TC-ADM-018: Notification Validity Dates

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-ADM-018 |
| **Title** | Verify notification validity dates enforcement |
| **Module** | Admin > Notifications |
| **Priority** | High |
| **Preconditions** | Notifications created with different validity periods |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Create notification with future Valid From | Notification not visible to users until Valid From |
| 2 | Create notification with past Valid Until | Notification shows as EXPIRED |
| 3 | Verify active notification | Visible during validity period |
| 4 | Wait for notification to expire | Status changes to EXPIRED |
| 5 | Verify expired notification | Not visible to target users |

**Expected Result:** Validity dates enforced correctly

---

#### TC-ADM-019: Notification Target Audience

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-ADM-019 |
| **Title** | Verify notification reaches correct audience |
| **Module** | Admin > Notifications |
| **Priority** | Critical |
| **Preconditions** | Users of all roles exist |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Create notification targeting only DP | Publish notification |
| 2 | Login as DP | Notification visible |
| 3 | Login as EC | Notification NOT visible |
| 4 | Login as BC | Notification NOT visible |
| 5 | Create notification targeting ALL | All users can see notification |

**Expected Result:** Notifications reach only targeted users

---

#### TC-ADM-020: Notification Analytics

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-ADM-020 |
| **Title** | Verify notification analytics tracking |
| **Module** | Admin > Notifications |
| **Priority** | Medium |
| **Preconditions** | Published notifications exist |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Navigate to Notification Analytics | Analytics page loads |
| 2 | Verify total sent count | Matches published notifications |
| 3 | Verify view count | Increments when users view notifications |
| 4 | Verify view rate percentage | Correctly calculated |
| 5 | Verify breakdown by type | Type-wise statistics shown |

**Expected Result:** Analytics tracked correctly

---

### 2.5 Admin Dropdown Simplification (REQ-ADM-005)

#### TC-ADM-021: Admin Dropdown Menu

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-ADM-021 |
| **Title** | Verify Admin dropdown doesn't have wallet/profile |
| **Module** | Admin > Layout |
| **Priority** | Low |
| **Preconditions** | Admin logged in |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Click on profile/user icon dropdown | Dropdown opens |
| 2 | Verify "Wallet" option | Wallet option NOT present |
| 3 | Verify "Profile" option | Profile option NOT present (or relocated) |
| 4 | Verify "Logout" option | Logout option present |
| 5 | Verify "Settings" option (optional) | Settings option may be present |

**Expected Result:** Wallet and Profile removed from Admin dropdown

---

### 2.6 Additional Reports (REQ-ADM-006)

#### TC-ADM-022: Daily Operations Report

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-ADM-022 |
| **Title** | Verify daily operations summary report |
| **Module** | Admin > Reports > Operations |
| **Priority** | Medium |
| **Preconditions** | Admin logged in, deliveries exist |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Navigate to Reports > Operations | Operations report page loads |
| 2 | Verify daily metrics | Created, Completed, Cancelled counts |
| 3 | Select date range | Report updates for selected period |
| 4 | Verify chart | Trend chart renders |
| 5 | Export report | Excel download works |

**Expected Result:** Operations report displays daily summary

---

#### TC-ADM-023: GST Report

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-ADM-023 |
| **Title** | Verify GST report for compliance |
| **Module** | Admin > Reports > GST |
| **Priority** | High |
| **Preconditions** | Admin logged in, taxable transactions exist |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Navigate to Reports > GST | GST report page loads |
| 2 | Verify tax collected | CGST, SGST, IGST breakdown |
| 3 | Filter by month | Monthly data displayed |
| 4 | Verify HSN-wise summary | HSN code breakdown shown |
| 5 | Export for GST filing | Proper format exported |

**Expected Result:** GST report provides compliance-ready data

---

## 3. DPCM Panel Test Cases

### 3.1 Dashboard Redesign (REQ-DPCM-001)

#### TC-DPCM-001: Dashboard Default on Login

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-DPCM-001 |
| **Title** | Verify DPCM dashboard opens on login (not profile) |
| **Module** | DPCM > Login |
| **Priority** | Critical |
| **Preconditions** | Valid DPCM credentials |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Navigate to login page | Login form displayed |
| 2 | Enter DPCM credentials | Credentials accepted |
| 3 | Click Login | Login successful |
| 4 | Verify landing page | Dashboard page opens (NOT profile) |
| 5 | Verify dashboard content | Metrics and charts visible |

**Expected Result:** Dashboard is the default landing page after login

---

#### TC-DPCM-002: Profile Access from Dashboard

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-DPCM-002 |
| **Title** | Verify profile accessible from dashboard |
| **Module** | DPCM > Dashboard |
| **Priority** | High |
| **Preconditions** | DPCM logged in |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Look for profile button on dashboard | Profile button/card visible |
| 2 | Click profile button | Profile page opens |
| 3 | Navigate back to dashboard | Dashboard accessible |
| 4 | Click profile in dropdown | Profile page opens |

**Expected Result:** Profile accessible via button and dropdown

---

#### TC-DPCM-003: Dashboard Metrics Accuracy

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-DPCM-003 |
| **Title** | Verify DPCM dashboard metrics are accurate |
| **Module** | DPCM > Dashboard |
| **Priority** | High |
| **Preconditions** | DPCM logged in, DPs assigned, deliveries exist |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | View Total DPs metric | Matches count of assigned DPs |
| 2 | View Active DPs metric | Matches currently online DPs |
| 3 | View Today's Revenue | Matches sum of today's deliveries |
| 4 | View Monthly Revenue | Matches current month total |
| 5 | View Pending Complaints | Matches open complaints count |

**Expected Result:** All dashboard metrics accurate

---

#### TC-DPCM-004: Dashboard Charts Rendering

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-DPCM-004 |
| **Title** | Verify dashboard charts render correctly |
| **Module** | DPCM > Dashboard |
| **Priority** | Medium |
| **Preconditions** | DPCM logged in, data exists |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | View Monthly Deliveries chart | Line chart renders with data |
| 2 | Hover over chart points | Tooltips show values |
| 3 | View Top Performers list | Sorted by delivery count |
| 4 | View Recent Complaints | Latest complaints visible |

**Expected Result:** All charts and lists render correctly

---

### 3.2 My DPs Page (REQ-DPCM-002)

#### TC-DPCM-005: My DPs List with Dummy Data

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-DPCM-005 |
| **Title** | Verify My DPs page displays dummy data |
| **Module** | DPCM > My DPs |
| **Priority** | Medium |
| **Preconditions** | DPCM logged in, dummy data seeded |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Navigate to My DPs | Page loads |
| 2 | Verify DP count | At least 15 DPs displayed |
| 3 | Verify DP information | Name, Phone, Status, KYC, Deliveries, Rating |
| 4 | Verify status mix | Active, Inactive, Pending KYC |
| 5 | Verify service areas | Different localities shown |

**Expected Result:** Realistic DP dummy data displayed

---

#### TC-DPCM-006: My DPs Search and Filter

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-DPCM-006 |
| **Title** | Verify My DPs search and filter functionality |
| **Module** | DPCM > My DPs |
| **Priority** | High |
| **Preconditions** | DPs assigned to DPCM |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Search by DP name | Results filter correctly |
| 2 | Search by phone number | Results filter correctly |
| 3 | Filter by status (Active) | Only active DPs shown |
| 4 | Filter by KYC status | Results filter correctly |
| 5 | Sort by rating | DPs sorted by rating |
| 6 | Sort by deliveries | DPs sorted by delivery count |

**Expected Result:** Search and filters work correctly

---

### 3.3 Remove Users/KYC Pages (REQ-DPCM-003)

#### TC-DPCM-007: Users Page Removed

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-DPCM-007 |
| **Title** | Verify Users page not accessible for DPCM |
| **Module** | DPCM > Navigation |
| **Priority** | Medium |
| **Preconditions** | DPCM logged in |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Check sidebar navigation | "Users" link not present |
| 2 | Try direct URL access to /Dpcm/Users | 404 or redirect to dashboard |

**Expected Result:** Users page not accessible

---

#### TC-DPCM-008: KYC Requests Page Removed

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-DPCM-008 |
| **Title** | Verify KYC Requests page not accessible for DPCM |
| **Module** | DPCM > Navigation |
| **Priority** | Medium |
| **Preconditions** | DPCM logged in |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Check sidebar navigation | "KYC Requests" link not present |
| 2 | Try direct URL access to /Dpcm/KycRequests | 404 or redirect to dashboard |

**Expected Result:** KYC Requests page not accessible

---

### 3.4 DPCM Financial Reports (REQ-DPCM-005)

#### TC-DPCM-009: Commission Report

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-DPCM-009 |
| **Title** | Verify DPCM commission report |
| **Module** | DPCM > Reports > Commission |
| **Priority** | High |
| **Preconditions** | DPCM logged in, deliveries completed |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Navigate to Commission Report | Page loads |
| 2 | Verify columns | Delivery ID, DP, Amount, Commission, Status |
| 3 | Filter by date range | Results filter correctly |
| 4 | Filter by status | PENDING/SETTLED filter works |
| 5 | Verify commission calculation | Matches configured percentage |
| 6 | Export report | Excel download works |

**Expected Result:** Commission report accurate and functional

---

#### TC-DPCM-010: Settlement Request

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-DPCM-010 |
| **Title** | Verify DPCM can request settlement |
| **Module** | DPCM > Settlements |
| **Priority** | High |
| **Preconditions** | DPCM logged in, pending earnings exist |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Navigate to Request Settlement | Form loads |
| 2 | View pending earnings | Total pending amount displayed |
| 3 | Select bank account | Bank accounts dropdown |
| 4 | Enter amount less than minimum | Error: Minimum amount required |
| 5 | Enter valid amount | Accepted |
| 6 | Submit settlement request | Request created with PENDING status |

**Expected Result:** Settlement request submitted successfully

---

### 3.5 DPCM Notification Management (REQ-DPCM-006)

#### TC-DPCM-011: Create Notification for DPs

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-DPCM-011 |
| **Title** | Verify DPCM can create notification for their DPs |
| **Module** | DPCM > Notifications |
| **Priority** | Medium |
| **Preconditions** | DPCM logged in, DPs assigned |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Navigate to Notifications > Create | Create form opens |
| 2 | Verify target audience options | Only "My DPs" or individual DP selection |
| 3 | Cannot select EC, BC, other DPCMs | Options not available |
| 4 | Create notification for all DPs | Notification created |
| 5 | Create notification for specific DP | Notification targeted correctly |

**Expected Result:** DPCM can only notify their managed DPs

---

## 4. Delivery Partner Panel Test Cases

### 4.1 Dashboard Redesign (REQ-DP-001)

#### TC-DP-001: Dashboard Default on Login

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-DP-001 |
| **Title** | Verify DP dashboard opens on login |
| **Module** | DP > Login |
| **Priority** | Critical |
| **Preconditions** | Valid DP credentials |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Enter DP credentials | Credentials accepted |
| 2 | Click Login | Login successful |
| 3 | Verify landing page | Dashboard opens (NOT profile) |
| 4 | Verify dashboard content | Earnings, wallet, deliveries, rating visible |

**Expected Result:** Dashboard is default landing page

---

#### TC-DP-002: Online/Offline Toggle

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-DP-002 |
| **Title** | Verify DP can toggle online/offline status |
| **Module** | DP > Dashboard |
| **Priority** | High |
| **Preconditions** | DP logged in |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | View current status | Status shown (Online/Offline) |
| 2 | Click toggle to go Online | Status changes to Online |
| 3 | Verify availability updated | Can receive delivery notifications |
| 4 | Click toggle to go Offline | Status changes to Offline |
| 5 | Verify availability updated | No longer receives delivery notifications |

**Expected Result:** Online/Offline toggle works correctly

---

### 4.2 Unified Deliveries Page (REQ-DP-002)

#### TC-DP-003: Unified Deliveries Page Structure

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-DP-003 |
| **Title** | Verify unified deliveries page has correct tabs |
| **Module** | DP > My Deliveries |
| **Priority** | Critical |
| **Preconditions** | DP logged in |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Navigate to My Deliveries | Page loads |
| 2 | Verify Available tab | Tab present with count badge |
| 3 | Verify Active tab | Tab present with count badge |
| 4 | Verify History tab | Tab present |
| 5 | Default tab is Available | Available tab active by default |

**Expected Result:** Three tabs present on unified page

---

#### TC-DP-004: Available Deliveries Tab

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-DP-004 |
| **Title** | Verify Available deliveries tab displays correctly |
| **Module** | DP > My Deliveries > Available |
| **Priority** | High |
| **Preconditions** | DP logged in, available deliveries exist |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Click Available tab | Available deliveries displayed |
| 2 | Verify delivery cards | Pickup, Drop, Distance, Est. Price visible |
| 3 | Verify delivery count | Matches tab badge |
| 4 | Click View Details | Full delivery details shown |
| 5 | Verify Place Bid button | Button present on each card |

**Expected Result:** Available deliveries displayed with bid option

---

#### TC-DP-005: Bidding Modal

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-DP-005 |
| **Title** | Verify bidding modal functionality |
| **Module** | DP > My Deliveries > Bidding |
| **Priority** | Critical |
| **Preconditions** | DP logged in, available delivery exists |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Click "Place Bid" on delivery | Bidding modal opens |
| 2 | Verify delivery info displayed | Pickup, Drop, Distance, Est. Price shown |
| 3 | View min/max bid limits | Limits displayed clearly |
| 4 | Enter bid below minimum | Error: "Bid too low" |
| 5 | Enter bid above maximum | Error: "Bid too high" |
| 6 | Enter valid bid amount | Accepted |
| 7 | Enter estimated pickup time | Time field accepts input |
| 8 | Click Submit Bid | Bid submitted, confirmation shown |
| 9 | Verify delivery moves to pending bids | Not in available anymore |

**Expected Result:** Bidding works with validation

---

#### TC-DP-006: Bid Validation Rules

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-DP-006 |
| **Title** | Verify bid validation rules enforced |
| **Module** | DP > Bidding |
| **Priority** | High |
| **Preconditions** | DP logged in |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Try placing 6th active bid | Error: "Max 5 active bids allowed" |
| 2 | Bid on same delivery twice | Error: "Already bid on this delivery" |
| 3 | Bid after window closed | Error: "Bidding window closed" |
| 4 | Verify bid 50% of estimated | Minimum accepted |
| 5 | Verify bid 150% of estimated | Maximum accepted |

**Expected Result:** All bid validation rules enforced

---

#### TC-DP-007: Active Deliveries Tab

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-DP-007 |
| **Title** | Verify Active deliveries tab |
| **Module** | DP > My Deliveries > Active |
| **Priority** | High |
| **Preconditions** | DP has accepted delivery |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Click Active tab | Active deliveries displayed |
| 2 | Verify delivery status | Shows ACCEPTED, PICKED_UP, or IN_TRANSIT |
| 3 | Verify Update Status button | Button present |
| 4 | Verify Navigate button | Opens maps/navigation |
| 5 | Click delivery for details | Full details page opens |

**Expected Result:** Active deliveries displayed with action buttons

---

### 4.3 Dummy Data (REQ-DP-003)

#### TC-DP-008: Available Deliveries Dummy Data

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-DP-008 |
| **Title** | Verify available deliveries dummy data |
| **Module** | DP > My Deliveries |
| **Priority** | Medium |
| **Preconditions** | Dummy data seeded |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Navigate to Available deliveries | Page loads |
| 2 | Verify delivery count | At least 8 deliveries displayed |
| 3 | Verify location variety | Different pickup/drop locations |
| 4 | Verify package types | Mix of Document, Parcel, Food |
| 5 | Verify price range | Varied estimated prices |

**Expected Result:** Realistic delivery dummy data displayed

---

## 5. Business Consumer Panel Test Cases

### 5.1 Dashboard Redesign (REQ-BC-001)

#### TC-BC-001: Dashboard Default on Login

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-BC-001 |
| **Title** | Verify BC dashboard opens on login |
| **Module** | BC > Login |
| **Priority** | Critical |
| **Preconditions** | Valid BC credentials |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Enter BC credentials | Credentials accepted |
| 2 | Click Login | Login successful |
| 3 | Verify landing page | Dashboard opens (NOT profile) |
| 4 | Verify quick actions | New Delivery, Bulk Upload, API Docs visible |

**Expected Result:** Dashboard is default landing page

---

### 5.2 Separate Menu Items (REQ-BC-002)

#### TC-BC-002: Sidebar Navigation Structure

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-BC-002 |
| **Title** | Verify BC sidebar has separate menu items |
| **Module** | BC > Navigation |
| **Priority** | High |
| **Preconditions** | BC logged in |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | View sidebar navigation | Sidebar visible |
| 2 | Verify "Pickup Locations" menu item | Present as separate item |
| 3 | Verify "Bank Accounts" menu item | Present as separate item |
| 4 | Verify "Subscription" menu item | Present as separate item |
| 5 | Verify "API Settings" menu item | Present as separate item |
| 6 | Click each menu item | Respective pages open |

**Expected Result:** All menu items present and functional

---

#### TC-BC-003: Pickup Locations Page

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-BC-003 |
| **Title** | Verify Pickup Locations page functionality |
| **Module** | BC > Pickup Locations |
| **Priority** | High |
| **Preconditions** | BC logged in |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Navigate to Pickup Locations | Page loads with list of locations |
| 2 | Click "Add Location" | Add form opens |
| 3 | Fill location details | All fields accept input |
| 4 | Submit form | Location added to list |
| 5 | Click "Edit" on location | Edit form opens with data |
| 6 | Update and save | Changes saved |
| 7 | Click "Delete" on location | Confirmation dialog |
| 8 | Confirm delete | Location removed |
| 9 | Set one as default | Default indicator shown |

**Expected Result:** Full CRUD functionality for pickup locations

---

#### TC-BC-004: Bank Accounts Page

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-BC-004 |
| **Title** | Verify Bank Accounts page functionality |
| **Module** | BC > Bank Accounts |
| **Priority** | High |
| **Preconditions** | BC logged in |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Navigate to Bank Accounts | Page loads with list of accounts |
| 2 | Click "Add Account" | Add form opens |
| 3 | Enter bank details | Account number, IFSC, holder name |
| 4 | Submit for verification | Account added with PENDING status |
| 5 | Verify verified account | Shows VERIFIED status |
| 6 | Set as active account | Active indicator shown |
| 7 | Delete account | Account removed |

**Expected Result:** Full functionality for bank account management

---

#### TC-BC-005: Subscription Page

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-BC-005 |
| **Title** | Verify Subscription page functionality |
| **Module** | BC > Subscription |
| **Priority** | High |
| **Preconditions** | BC logged in |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Navigate to Subscription | Page loads |
| 2 | View current subscription | Plan name, validity, usage shown |
| 3 | View upgrade options | Available plans displayed |
| 4 | View subscription history | Past subscriptions listed |
| 5 | Download invoice | PDF downloads |

**Expected Result:** Subscription management fully functional

---

### 5.3 API Integration Page (REQ-BC-003)

#### TC-BC-006: API Credentials Generation

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-BC-006 |
| **Title** | Verify API credentials can be generated |
| **Module** | BC > API Settings |
| **Priority** | High |
| **Preconditions** | BC logged in, no existing credentials |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Navigate to API Settings | Page loads |
| 2 | Click "Generate API Key" | Key generated and displayed |
| 3 | View API Key | Key shown (masked with reveal option) |
| 4 | Copy API Key | Copied to clipboard |
| 5 | Select environment | Sandbox/Production toggle works |
| 6 | View rate limits | Limits displayed (60/min, 10000/day) |

**Expected Result:** API credentials generated successfully

---

#### TC-BC-007: API Key Regeneration

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-BC-007 |
| **Title** | Verify API key can be regenerated |
| **Module** | BC > API Settings |
| **Priority** | Medium |
| **Preconditions** | BC logged in, existing API key |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Click "Regenerate API Key" | Confirmation dialog appears |
| 2 | Confirm regeneration | New key generated |
| 3 | Verify old key invalidated | Old key no longer works |
| 4 | New key is different | Key value changed |

**Expected Result:** Key regenerated, old key invalidated

---

#### TC-BC-008: Webhook Configuration

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-BC-008 |
| **Title** | Verify webhook configuration |
| **Module** | BC > API Settings > Webhooks |
| **Priority** | Medium |
| **Preconditions** | BC logged in |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Navigate to Webhooks section | Webhook configuration visible |
| 2 | Enter webhook URL | URL field accepts input |
| 3 | Select events | delivery.created, delivery.delivered, etc. |
| 4 | Save webhook | Configuration saved |
| 5 | Click "Test Webhook" | Test event sent |
| 6 | Verify test response | Success/failure shown |

**Expected Result:** Webhook configuration functional

---

#### TC-BC-009: API Usage Analytics

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-BC-009 |
| **Title** | Verify API usage analytics |
| **Module** | BC > API Settings > Usage |
| **Priority** | Medium |
| **Preconditions** | BC logged in, API usage exists |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | View API usage section | Analytics displayed |
| 2 | Verify total requests | Count matches logs |
| 3 | Verify today's requests | Current day count |
| 4 | Verify success rate | Percentage calculated correctly |
| 5 | View usage graph | Chart renders with data |

**Expected Result:** API usage analytics accurate

---

## 6. End Consumer Panel Test Cases

### 6.1 Dashboard Redesign (REQ-EC-001)

#### TC-EC-001: Dashboard Default on Login

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-EC-001 |
| **Title** | Verify EC dashboard opens on login |
| **Module** | EC > Login |
| **Priority** | Critical |
| **Preconditions** | Valid EC credentials |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Enter EC credentials | Credentials accepted |
| 2 | Click Login | Login successful |
| 3 | Verify landing page | Dashboard opens (NOT profile) |
| 4 | Verify dashboard content | Deliveries, wallet visible |

**Expected Result:** Dashboard is default landing page

---

### 6.2 Separate Menu Items (REQ-EC-002)

#### TC-EC-002: Sidebar Navigation Structure

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-EC-002 |
| **Title** | Verify EC sidebar has separate menu items |
| **Module** | EC > Navigation |
| **Priority** | Medium |
| **Preconditions** | EC logged in |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | View sidebar navigation | Sidebar visible |
| 2 | Verify "Saved Addresses" menu item | Present as separate item |
| 3 | Verify "Bank Accounts" menu item | Present as separate item |
| 4 | Click each menu item | Respective pages open |

**Expected Result:** Menu items present and functional

---

#### TC-EC-003: Saved Addresses Page

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-EC-003 |
| **Title** | Verify Saved Addresses page functionality |
| **Module** | EC > Saved Addresses |
| **Priority** | Medium |
| **Preconditions** | EC logged in |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Navigate to Saved Addresses | Page loads |
| 2 | Add new address | Address added |
| 3 | Set labels (Home, Office, Other) | Labels saved |
| 4 | Mark as pickup/drop address | Type saved |
| 5 | Edit address | Changes saved |
| 6 | Delete address | Address removed |
| 7 | Set as default | Default indicator shown |

**Expected Result:** Full CRUD for saved addresses

---

## 7. Integration Test Cases

### 7.1 Cross-Module Integration

#### TC-INT-001: Admin KYC Approval Reflects in User Status

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-INT-001 |
| **Title** | Verify KYC approval updates user status system-wide |
| **Module** | Admin + All Users |
| **Priority** | Critical |
| **Preconditions** | User with pending KYC exists |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Admin approves KYC | KYC status = VERIFIED |
| 2 | User logs in | Can access full features |
| 3 | User profile shows verified | KYC badge shows verified |
| 4 | User can create deliveries | No KYC warning |

**Expected Result:** KYC approval reflects system-wide

---

#### TC-INT-002: DP Bid Acceptance Workflow

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-INT-002 |
| **Title** | Verify complete bid acceptance workflow |
| **Module** | DP + BC/EC |
| **Priority** | Critical |
| **Preconditions** | BC creates delivery, DP exists |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | BC creates delivery | Delivery in MATCHING state |
| 2 | DP sees delivery in Available | Delivery visible to eligible DPs |
| 3 | DP places bid | Bid created with PENDING status |
| 4 | Bid window closes | Auto-selection triggered |
| 5 | Lowest bid selected | Winning DP notified |
| 6 | DP accepts | Delivery moves to ASSIGNED |
| 7 | BC sees assigned DP | DP details visible to BC |

**Expected Result:** Complete bid workflow executes correctly

---

#### TC-INT-003: Notification Delivery to Target Audience

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-INT-003 |
| **Title** | Verify notifications reach only target audience |
| **Module** | Notifications |
| **Priority** | High |
| **Preconditions** | Users of all roles exist |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Admin creates notification for DPs only | Notification published |
| 2 | DP logs in | Notification visible |
| 3 | EC logs in | Notification NOT visible |
| 4 | BC logs in | Notification NOT visible |
| 5 | DPCM logs in | Notification NOT visible |

**Expected Result:** Notifications correctly targeted

---

#### TC-INT-004: Settlement Reflects in Wallet

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-INT-004 |
| **Title** | Verify settlement updates wallet and transactions |
| **Module** | Settlements + Wallet |
| **Priority** | High |
| **Preconditions** | DP/DPCM has pending earnings |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | DP requests settlement | Request created |
| 2 | Admin processes settlement | Status = COMPLETED |
| 3 | Check DP wallet | Balance reduced by settlement amount |
| 4 | Check wallet transactions | Settlement transaction logged |
| 5 | Check settlement history | Completed settlement visible |

**Expected Result:** Settlement correctly updates wallet

---

#### TC-INT-005: Delivery Flow End-to-End

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-INT-005 |
| **Title** | Verify complete delivery flow from creation to completion |
| **Module** | All Delivery Modules |
| **Priority** | Critical |
| **Preconditions** | BC and DP accounts active |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | BC creates delivery | Delivery created, status CREATED |
| 2 | Matching triggered | Status changes to MATCHING |
| 3 | DP bids | Bid recorded |
| 4 | DP assigned | Status changes to ASSIGNED |
| 5 | DP accepts | Status changes to ACCEPTED |
| 6 | DP picks up | Status changes to PICKED_UP |
| 7 | DP in transit | Status changes to IN_TRANSIT |
| 8 | DP delivers | Status changes to DELIVERED |
| 9 | BC/EC confirms | Delivery closed |
| 10 | Wallet charged | BC wallet debited, DP earnings credited |

**Expected Result:** Complete delivery flow executes correctly

---

## 8. Performance Test Cases

#### TC-PERF-001: Dashboard Load Time

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-PERF-001 |
| **Title** | Verify dashboard loads within acceptable time |
| **Module** | All Dashboards |
| **Priority** | High |
| **Acceptance Criteria** | Load time < 3 seconds |

| Scenario | User Count | Expected Load Time |
|----------|------------|-------------------|
| Admin Dashboard | Single user | < 2s |
| Admin Dashboard | 50 concurrent | < 3s |
| DPCM Dashboard | Single user | < 2s |
| DP Dashboard | Single user | < 2s |
| BC Dashboard | Single user | < 2s |

---

#### TC-PERF-002: Report Generation Time

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-PERF-002 |
| **Title** | Verify reports generate within acceptable time |
| **Module** | All Reports |
| **Priority** | Medium |
| **Acceptance Criteria** | Generation time < 10 seconds |

| Report | Records | Expected Time |
|--------|---------|---------------|
| Wallet Report | 10,000 | < 5s |
| Payment Report | 50,000 | < 8s |
| Settlement Report | 10,000 | < 5s |
| Export to Excel | 10,000 | < 10s |

---

#### TC-PERF-003: Concurrent User Load

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-PERF-003 |
| **Title** | Verify system handles concurrent users |
| **Module** | System |
| **Priority** | High |
| **Acceptance Criteria** | No degradation up to 500 concurrent users |

| Scenario | Users | Response Time | Error Rate |
|----------|-------|---------------|------------|
| Login | 100 | < 2s | 0% |
| Dashboard view | 200 | < 3s | 0% |
| Delivery creation | 100 | < 3s | 0% |
| Report generation | 50 | < 10s | 0% |

---

## 9. Security Test Cases

#### TC-SEC-001: Role-Based Access Control

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-SEC-001 |
| **Title** | Verify users cannot access unauthorized pages |
| **Module** | Authorization |
| **Priority** | Critical |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | DP tries to access /Admin/Users | Access denied (403 or redirect) |
| 2 | EC tries to access /Dpcm/Dashboard | Access denied |
| 3 | BC tries to access /Admin/Stakeholders | Access denied |
| 4 | DPCM tries to access /Admin/Notifications | Access denied |

**Expected Result:** Unauthorized access blocked

---

#### TC-SEC-002: Session Security

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-SEC-002 |
| **Title** | Verify session security measures |
| **Module** | Authentication |
| **Priority** | Critical |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Login and capture JWT | Token received |
| 2 | Use expired token | Access denied (401) |
| 3 | Use tampered token | Access denied |
| 4 | Logout | Token invalidated |
| 5 | Use invalidated token | Access denied |

**Expected Result:** Session security enforced

---

#### TC-SEC-003: Data Isolation

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-SEC-003 |
| **Title** | Verify users can only see their own data |
| **Module** | Data Access |
| **Priority** | Critical |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | BC views their deliveries | Only their deliveries shown |
| 2 | BC tries to access another BC's delivery | Access denied |
| 3 | DP views their earnings | Only their earnings shown |
| 4 | DPCM views My DPs | Only assigned DPs shown |

**Expected Result:** Data properly isolated per user

---

#### TC-SEC-004: API Security

| Field | Value |
|-------|-------|
| **Test Case ID** | TC-SEC-004 |
| **Title** | Verify API security measures |
| **Module** | BC API |
| **Priority** | High |

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Call API without key | 401 Unauthorized |
| 2 | Call API with invalid key | 401 Unauthorized |
| 3 | Exceed rate limit | 429 Too Many Requests |
| 4 | Call from non-whitelisted IP | 403 Forbidden |
| 5 | Call with valid credentials | 200 OK |

**Expected Result:** API properly secured

---

## Test Execution Summary Template

### Test Cycle: [VERSION]
### Date: [DATE]
### Environment: [ENV]

| Module | Total | Passed | Failed | Blocked | Not Run | Pass % |
|--------|-------|--------|--------|---------|---------|--------|
| Admin | 60 | - | - | - | - | - |
| DPCM | 46 | - | - | - | - | - |
| DP | 40 | - | - | - | - | - |
| BC | 46 | - | - | - | - | - |
| EC | 28 | - | - | - | - | - |
| Integration | 25 | - | - | - | - | - |
| **TOTAL** | **245** | - | - | - | - | - |

### Defects Found

| Defect ID | Severity | Module | Description | Status |
|-----------|----------|--------|-------------|--------|
| - | - | - | - | - |

### Sign-off

| Role | Name | Date | Signature |
|------|------|------|-----------|
| QA Lead | - | - | - |
| Dev Lead | - | - | - |
| Project Manager | - | - | - |

---

**End of Test Cases Document**
