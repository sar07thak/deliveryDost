# Software Requirements Specification (SRS)
# DeliveryDost Platform - Version 2.0

**Document Version:** 2.0
**Date:** December 23, 2024
**Project:** DeliveryDost - Last-Mile Delivery Management Platform
**Client:** Finnid Technologies

---

## Table of Contents

1. [Introduction](#1-introduction)
2. [Overall Description](#2-overall-description)
3. [System Features & Requirements](#3-system-features--requirements)
4. [External Interface Requirements](#4-external-interface-requirements)
5. [Non-Functional Requirements](#5-non-functional-requirements)
6. [Appendix](#6-appendix)

---

## 1. Introduction

### 1.1 Purpose
This Software Requirements Specification (SRS) document describes the functional and non-functional requirements for DeliveryDost Platform Version 2.0 enhancements. It captures all modifications requested by stakeholders for the Admin Panel, DPCM Panel, Delivery Partner Panel, Business Consumer Panel, and Consumer Panel.

### 1.2 Scope
DeliveryDost is a multi-stakeholder logistics management platform that connects:
- **End Consumers (EC)** - Individual users requiring delivery services
- **Business Consumers (BC/DBC)** - Businesses with bulk delivery needs
- **Delivery Partners (DP)** - Gig workers fulfilling deliveries
- **Delivery Partner Channel Managers (DPCM)** - Regional managers overseeing DP networks
- **Administrators** - Platform operators managing the ecosystem
- **Inspectors** - Quality and dispute resolution personnel

### 1.3 Definitions, Acronyms, and Abbreviations

| Term | Definition |
|------|------------|
| DP | Delivery Partner |
| DPCM | Delivery Partner Channel Manager |
| EC | End Consumer |
| BC/DBC | Business Consumer / Direct Business Consumer |
| KYC | Know Your Customer |
| POD | Proof of Delivery |
| SLA | Service Level Agreement |
| COD | Cash on Delivery |
| AWB | Airway Bill (Tracking Number) |

### 1.4 References
- Existing DeliveryDost v1.0 Documentation
- requirement2.0.md - Client Requirements Document
- Industry best practices for logistics management platforms

### 1.5 Document Overview
This SRS is organized into sections covering system overview, detailed functional requirements per user role, interface requirements, and non-functional requirements.

---

## 2. Overall Description

### 2.1 Product Perspective
DeliveryDost v2.0 builds upon the existing v1.0 platform with the following enhancement categories:
1. **UI/UX Improvements** - Dashboard redesign, navigation optimization
2. **Feature Consolidation** - Merging redundant pages for better usability
3. **Missing Reports** - Adding wallet, payments, settlements, and financial reports
4. **Notification Management** - Adding notification broadcasting with validity dates
5. **Data Visualization** - Adding dummy data for demonstration purposes
6. **Role-Specific Enhancements** - Tailored features per user type

### 2.2 Product Features Summary

| User Role | Key Enhancements |
|-----------|------------------|
| Admin | Consolidated stakeholder management, financial reports, notification broadcasting |
| DPCM | Dashboard redesign, DP network reports, notification management |
| DP | Unified delivery view with bidding, earnings reports |
| BC | API management, separate location/bank/subscription pages |
| EC | Simplified navigation, pickup location management |

### 2.3 User Classes and Characteristics

#### 2.3.1 Administrator
- **Profile**: Platform operators with full system access
- **Technical Expertise**: High
- **Frequency of Use**: Daily, multiple hours
- **Primary Activities**: User management, KYC approval, dispute resolution, reporting

#### 2.3.2 DPCM (Delivery Partner Channel Manager)
- **Profile**: Regional managers overseeing DP networks
- **Technical Expertise**: Medium
- **Frequency of Use**: Daily
- **Primary Activities**: DP onboarding, performance monitoring, commission tracking

#### 2.3.3 Delivery Partner (DP)
- **Profile**: Gig workers fulfilling deliveries
- **Technical Expertise**: Low to Medium
- **Frequency of Use**: Multiple times daily
- **Primary Activities**: Accepting deliveries, updating status, managing earnings

#### 2.3.4 Business Consumer (BC)
- **Profile**: Business users with bulk delivery needs
- **Technical Expertise**: Medium
- **Frequency of Use**: Daily
- **Primary Activities**: Creating deliveries, managing pickups, API integration

#### 2.3.5 End Consumer (EC)
- **Profile**: Individual users requiring delivery services
- **Technical Expertise**: Low
- **Frequency of Use**: Occasional
- **Primary Activities**: Booking deliveries, tracking shipments

### 2.4 Operating Environment
- **Server**: .NET 10.0, ASP.NET Core MVC/API
- **Database**: MS SQL Server 2019+
- **Frontend**: Razor Views with Bootstrap
- **Authentication**: JWT Bearer Tokens
- **Hosting**: Cloud-based infrastructure

### 2.5 Design and Implementation Constraints
- Must maintain backward compatibility with existing data
- Must use existing authentication infrastructure
- Must follow Clean Architecture principles
- Must support mobile-responsive design

### 2.6 Assumptions and Dependencies
- Existing database schema remains intact
- Payment gateway integrations continue unchanged
- SMS/Email notification services remain operational

---

## 3. System Features & Requirements

---

### 3.1 ADMIN PANEL REQUIREMENTS

#### 3.1.1 REQ-ADM-001: Consolidated Stakeholder Management

**Priority:** High
**Category:** Feature Consolidation

**Description:**
Merge the following three existing reports into a single unified "Stakeholders" page:
- Admin/Stakeholders
- Admin/Users
- Admin/KycRequests

**Current State:**
- Three separate pages with overlapping functionality
- Users must navigate between multiple pages for complete user management

**Proposed Solution:**

**3.1.1.1 Unified Stakeholders Page**

| Feature | Requirement |
|---------|-------------|
| Single Entry Point | Access all stakeholder data from one page |
| Tab-Based Navigation | Tabs for: All Stakeholders, Pending KYC, Active Users, Inactive Users |
| Advanced Filtering | Filter by: Role, KYC Status, Registration Date, Status, Region |
| Quick Actions | Inline actions: View Details, Approve/Reject KYC, Activate/Deactivate |
| Bulk Operations | Select multiple stakeholders for bulk actions |
| Export Functionality | Export filtered data to Excel/CSV |

**3.1.1.2 Stakeholder Detail View**

| Section | Data Fields |
|---------|-------------|
| Personal Information | Name, Phone, Email, Role, Registration Date |
| KYC Status | Document Type, Status, Submitted Date, Verified Date, Verifier |
| Account Status | Active/Inactive, Last Login, Activation Date |
| Financial Summary | Wallet Balance, Total Transactions, Pending Settlements |
| Activity Log | Recent actions, Login history, Status changes |

**3.1.1.3 KYC Management Integration**

| Feature | Description |
|---------|-------------|
| Document Preview | View uploaded KYC documents inline |
| Approval Workflow | Approve/Reject with comments |
| Rejection Reasons | Predefined rejection reasons with custom option |
| Re-submission Request | Request specific documents to be re-uploaded |
| Audit Trail | Track all KYC decisions with timestamps |

**Acceptance Criteria:**
- AC1: User can view all stakeholders in a single table
- AC2: User can filter by role, KYC status, and account status
- AC3: User can approve/reject KYC from the same page
- AC4: User can activate/deactivate accounts inline
- AC5: Admin/Users and Admin/KycRequests pages are deprecated

---

#### 3.1.2 REQ-ADM-002: Complaints Page with Dummy Data

**Priority:** Medium
**Category:** Data Visualization

**Description:**
Add realistic dummy data to Admin/Complaints page to demonstrate functionality.

**Dummy Data Specifications:**

| Field | Sample Values |
|-------|---------------|
| Complaint Number | CMP-20241223-0001 to CMP-20241223-0010 |
| Delivery ID | DEL-20241220-XXXX format |
| Raised By | Mix of EC, BC users |
| Against | Mix of DP users |
| Category | DAMAGE, THEFT, DELAY, BEHAVIOR, FRAUD |
| Severity | LOW (3), MEDIUM (4), HIGH (2), CRITICAL (1) |
| Status | OPEN (4), ASSIGNED (3), IN_PROGRESS (2), RESOLVED (1) |
| Created Date | Last 30 days distribution |

**Sample Complaints (10 records):**

1. **CMP-20241223-0001**
   - Category: DAMAGE
   - Severity: HIGH
   - Description: "Package arrived with visible damage. Contents broken."
   - Status: ASSIGNED
   - Evidence: 2 photos attached

2. **CMP-20241222-0002**
   - Category: DELAY
   - Severity: MEDIUM
   - Description: "Delivery was 3 hours late despite urgent priority."
   - Status: IN_PROGRESS

3. **CMP-20241221-0003**
   - Category: BEHAVIOR
   - Severity: LOW
   - Description: "Delivery partner was rude during handover."
   - Status: OPEN

... (Continue for 10 records)

**Acceptance Criteria:**
- AC1: 10 realistic complaint records are visible
- AC2: Complaints cover all categories and severities
- AC3: Status distribution shows workflow progression
- AC4: Clicking any complaint shows full details

---

#### 3.1.3 REQ-ADM-003: Financial Reports - Wallets, Payments, Payouts

**Priority:** High
**Category:** New Feature

**Description:**
Add comprehensive financial reporting section with the following reports:

**3.1.3.1 Wallet Report**

| Column | Description |
|--------|-------------|
| User ID | Unique identifier |
| User Name | Full name |
| Role | EC, BC, DP, DPCM |
| Wallet Balance | Current balance |
| Hold Balance | Pending/blocked amount |
| Total Credits | Lifetime credits |
| Total Debits | Lifetime debits |
| Last Transaction | Date and type |

**Features:**
- Filter by role, balance range, date range
- Sort by balance, last transaction
- Export to Excel
- View transaction history popup

**3.1.3.2 Payment Requests Report**

| Column | Description |
|--------|-------------|
| Payment ID | PAY-YYYYMMDD-XXXX |
| User | Name and role |
| Amount | Payment amount |
| Type | DELIVERY, RECHARGE, SUBSCRIPTION |
| Method | WALLET, UPI, CARD, NETBANKING, COD |
| Gateway | RAZORPAY, PHONEPE, PAYTM |
| Status | PENDING, PROCESSING, COMPLETED, FAILED, REFUNDED |
| Created Date | Request timestamp |
| Completed Date | Completion timestamp |
| Failure Reason | If applicable |

**Features:**
- Filter by status, payment type, method, date range
- View payment details
- Retry failed payments (where applicable)
- Initiate refunds
- Export to Excel

**3.1.3.3 Payouts/Settlements Report**

| Column | Description |
|--------|-------------|
| Settlement ID | STL-YYYYMMDD-XXXX |
| Beneficiary | Name (DP/DPCM) |
| Role | DP or DPCM |
| Gross Amount | Before deductions |
| TDS Amount | Tax deducted |
| Net Amount | Final payout |
| Payout Method | BANK_TRANSFER, UPI |
| Bank Details | Account ending XXXX, IFSC |
| Status | PENDING, PROCESSING, COMPLETED, FAILED |
| Requested Date | Request timestamp |
| Processed Date | Processing timestamp |
| UTR/Reference | Bank reference number |

**Features:**
- Filter by beneficiary type, status, date range
- Process pending settlements
- View settlement items breakdown
- Retry failed settlements
- Generate payout batches
- Export for bank upload

**3.1.3.4 Revenue Dashboard**

| Metric | Description |
|--------|-------------|
| Total Revenue | Sum of all delivery payments |
| Platform Commission | Platform's share |
| DPCM Commission | Total DPCM commissions |
| DP Earnings | Total DP earnings |
| Pending Settlements | Unsettled amounts |
| Today's Collection | Current day revenue |
| This Week | Weekly comparison |
| This Month | Monthly comparison |

**Charts:**
- Revenue trend (daily/weekly/monthly)
- Revenue by region
- Revenue by payment method
- Commission breakdown pie chart

**Acceptance Criteria:**
- AC1: Wallet report shows all user wallets with filtering
- AC2: Payment requests show all payment history
- AC3: Settlements report shows payout history
- AC4: Revenue dashboard shows real-time metrics
- AC5: All reports exportable to Excel

---

#### 3.1.4 REQ-ADM-004: Notification Management

**Priority:** High
**Category:** New Feature

**Description:**
Create a notification management system for broadcasting messages to stakeholders with validity periods.

**3.1.4.1 Notification Types**

| Type | Description | Target Audience |
|------|-------------|-----------------|
| GENERAL | Platform updates, news | All users |
| UPDATE | Feature updates, changes | Specific roles |
| PROMOTION | Offers, discounts | EC, BC |
| ALERT | Important warnings | All users |
| POLICY | Policy changes, compliance | All users |

**3.1.4.2 Create Notification Form**

| Field | Type | Validation |
|-------|------|------------|
| Title | Text | Required, max 100 chars |
| Content | Rich Text | Required, max 2000 chars |
| Image URL | URL | Optional |
| Type | Dropdown | Required |
| Target Audience | Multi-select | DP, DPCM, BC, EC, ALL |
| Priority | Dropdown | LOW, NORMAL, HIGH |
| Valid From | DateTime | Required, >= today |
| Valid Until | DateTime | Required, > Valid From |
| Is Pinned | Checkbox | Default: false |
| Publish Immediately | Checkbox | Default: false |

**3.1.4.3 Notification List View**

| Column | Description |
|--------|-------------|
| Title | Notification title |
| Type | Category badge |
| Audience | Target roles |
| Valid Period | From - Until dates |
| Status | DRAFT, SCHEDULED, PUBLISHED, EXPIRED |
| Views | View count |
| Actions | Edit, Delete, Publish, Unpublish |

**3.1.4.4 Notification Analytics**

| Metric | Description |
|--------|-------------|
| Total Sent | Number of notifications sent |
| Total Views | Aggregate view count |
| View Rate | Views / Recipients percentage |
| By Type | Breakdown by notification type |
| By Audience | Breakdown by target audience |

**Acceptance Criteria:**
- AC1: Admin can create notifications with validity dates
- AC2: Admin can target specific user roles
- AC3: Notifications auto-expire after validity period
- AC4: View count tracked for each notification
- AC5: Admin can pin important notifications

---

#### 3.1.5 REQ-ADM-005: Admin Dropdown Menu Simplification

**Priority:** Low
**Category:** UI/UX Improvement

**Description:**
Remove Wallet and Profile options from the Admin user's logout dropdown menu.

**Current State:**
- Dropdown contains: Wallet, Profile, Logout

**Proposed State:**
- Dropdown contains: Settings (optional), Logout

**Rationale:**
- Admin users do not have personal wallets
- Admin profile management should be separate from operational dashboard

**Acceptance Criteria:**
- AC1: Wallet option removed from admin dropdown
- AC2: Profile option removed or relocated
- AC3: Only Logout (and optionally Settings) remains

---

#### 3.1.6 REQ-ADM-006: Additional Suggested Reports

**Priority:** Medium
**Category:** Enhancement (Expert Recommendation)

Based on logistics industry best practices, the following additional reports are recommended:

**3.1.6.1 Operational Reports**

| Report | Description |
|--------|-------------|
| Daily Operations Summary | Deliveries created, completed, cancelled per day |
| Peak Hours Analysis | Delivery volume by hour of day |
| Service Area Coverage | Geographic coverage analysis |
| DP Utilization Report | Active vs idle time per DP |
| Delivery SLA Report | On-time vs delayed deliveries |
| Failed Deliveries Report | Reasons for failures |
| Route Optimization Report | Distance vs actual traveled |

**3.1.6.2 Financial Reports**

| Report | Description |
|--------|-------------|
| GST Report | Tax collected, payable, input credit |
| TDS Report | Tax deducted at source for settlements |
| Outstanding Payments | Overdue payments by user |
| Refunds Report | Refunds processed, pending |
| Commission Reconciliation | Expected vs actual commissions |
| Revenue Leakage Report | Missed charges, discounts applied |

**3.1.6.3 Quality Reports**

| Report | Description |
|--------|-------------|
| Customer Satisfaction Score | NPS and CSAT metrics |
| DP Performance Scorecard | Ratings, completion rate, complaints |
| Complaint Resolution Time | Average time to resolution |
| Fraud Detection Report | Suspicious activity patterns |

**3.1.6.4 Growth Reports**

| Report | Description |
|--------|-------------|
| User Acquisition Report | New registrations by source |
| User Retention Report | Active users month-over-month |
| Churn Analysis | Users who stopped using platform |
| Referral Performance | Successful referrals, conversions |

**Acceptance Criteria:**
- AC1: At least 5 new operational reports implemented
- AC2: GST and TDS reports available
- AC3: Quality metrics dashboard created
- AC4: Reports exportable to Excel

---

### 3.2 DPCM PANEL REQUIREMENTS

#### 3.2.1 REQ-DPCM-001: Dashboard Redesign

**Priority:** High
**Category:** UI/UX Improvement

**Description:**
Fix the profile form auto-opening issue after login and redesign the DPCM dashboard.

**Current Issue:**
- Profile form automatically opens upon login
- Dashboard is not the first screen visible

**Proposed Solution:**

**3.2.1.1 Login Flow**
1. DPCM logs in
2. Redirect to Dashboard (not profile)
3. Profile accessible via:
   - Dashboard profile card/button
   - Logout dropdown menu
   - Sidebar navigation

**3.2.1.2 Dashboard Layout**

```
+------------------------------------------+
|  DPCM DASHBOARD                   [Profile Icon]
+------------------------------------------+
|  +--------+ +--------+ +--------+ +--------+
|  | Total  | | Active | | Today's| | Monthly|
|  | DPs    | | DPs    | | Rev.   | | Rev.   |
|  |  25    | |  18    | | ₹45K   | | ₹1.2L  |
|  +--------+ +--------+ +--------+ +--------+
|
|  +-------------------+ +-------------------+
|  | Monthly Deliveries| | Top Performers    |
|  | [Line Chart]      | | 1. DP Name - 45   |
|  |                   | | 2. DP Name - 38   |
|  |                   | | 3. DP Name - 32   |
|  +-------------------+ +-------------------+
|
|  +-------------------+ +-------------------+
|  | Recent Complaints | | Quick Actions     |
|  | [Table with 5     | | [+ Add DP]        |
|  |  recent items]    | | [View All DPs]    |
|  |                   | | [Settlements]     |
|  +-------------------+ +-------------------+
+------------------------------------------+
```

**3.2.1.3 Dashboard Metrics**

| Metric | Description |
|--------|-------------|
| Total DPs | Count of all DPs under DPCM |
| Active DPs | Currently online DPs |
| KYC Pending | DPs awaiting KYC approval |
| Today's Revenue | Revenue generated today |
| Monthly Revenue | Current month revenue |
| Total Revenue | Lifetime revenue |
| Today's Deliveries | Deliveries completed today |
| Pending Complaints | Open complaints |

**Acceptance Criteria:**
- AC1: Dashboard opens by default after login (not profile)
- AC2: Profile accessible from dashboard button and dropdown
- AC3: Dashboard shows all key metrics
- AC4: Charts render correctly with real/dummy data

---

#### 3.2.2 REQ-DPCM-002: My DPs Page with Dummy Data

**Priority:** Medium
**Category:** Data Visualization

**Description:**
Add realistic dummy data to Dpcm/MyDPs page.

**Dummy Data Specifications (15 DPs):**

| Field | Sample Distribution |
|-------|---------------------|
| DP Name | Indian names |
| Phone | +91 XXXXXXXXXX format |
| Status | Active (10), Inactive (3), Pending KYC (2) |
| KYC Status | Verified (10), Pending (3), Rejected (2) |
| Deliveries This Month | 20-80 range |
| Rating | 3.5-5.0 range |
| Service Area | Various localities |
| Joined Date | Last 6 months |

**Sample DPs:**

1. **Rajesh Kumar**
   - Phone: +91 98765 43210
   - Status: Active
   - KYC: Verified
   - Deliveries: 45
   - Rating: 4.5
   - Area: Sector 15, Noida

2. **Amit Singh**
   - Phone: +91 87654 32109
   - Status: Active
   - KYC: Verified
   - Deliveries: 67
   - Rating: 4.8
   - Area: Sector 62, Noida

... (Continue for 15 DPs)

**Page Features:**
- Grid/List toggle view
- Search by name/phone
- Filter by status, KYC status
- Sort by deliveries, rating, join date
- Quick actions: View, Activate/Deactivate

**Acceptance Criteria:**
- AC1: 15 DP records visible with realistic data
- AC2: Search functionality works
- AC3: Filters apply correctly
- AC4: DP details page accessible

---

#### 3.2.3 REQ-DPCM-003: Remove Users & KYC Requests Pages

**Priority:** Medium
**Category:** Feature Removal

**Description:**
Remove the following pages from DPCM panel as they are not required:
- Users page
- KYC Requests page

**Rationale:**
- DPCMs should only manage their assigned DPs
- User and KYC management is admin-level functionality
- DP KYC status visible in My DPs page

**Implementation:**
1. Remove menu items from sidebar
2. Remove controller actions (or restrict access)
3. Keep views for potential future use (don't delete)

**Acceptance Criteria:**
- AC1: Users link removed from DPCM sidebar
- AC2: KYC Requests link removed from DPCM sidebar
- AC3: Direct URL access returns 404 or redirects to dashboard

---

#### 3.2.4 REQ-DPCM-004: Complaint Page with Dummy Data

**Priority:** Medium
**Category:** Data Visualization

**Description:**
Add realistic dummy data to DPCM Complaint page.

**Dummy Data (8 complaints - related to DPs under this DPCM):**

Similar structure to Admin complaints but:
- Only shows complaints involving DPs managed by this DPCM
- DPCM-specific actions available

**Acceptance Criteria:**
- AC1: 8 complaint records visible
- AC2: All complaints related to managed DPs
- AC3: Complaint details accessible

---

#### 3.2.5 REQ-DPCM-005: Financial Reports

**Priority:** High
**Category:** New Feature

**Description:**
Add wallet, payment requests, and payout reports for DPCM.

**3.2.5.1 My Wallet**

| Section | Content |
|---------|---------|
| Balance | Current wallet balance |
| Hold Balance | Pending amount |
| Recent Transactions | Last 10 transactions |
| Add Money | Top-up wallet |

**3.2.5.2 Commission Report**

| Column | Description |
|--------|-------------|
| Delivery ID | Reference |
| DP Name | Delivery partner |
| Delivery Amount | Total amount |
| My Commission | DPCM share |
| Date | Transaction date |
| Status | PENDING, SETTLED |

**3.2.5.3 Settlement History**

| Column | Description |
|--------|-------------|
| Settlement ID | Reference |
| Amount | Net payout |
| TDS | Tax deducted |
| Bank Details | Account info |
| Status | Status |
| Date | Settlement date |
| UTR | Bank reference |

**3.2.5.4 Request Settlement**
- Form to request settlement
- Minimum amount: ₹500
- Bank account selection
- Settlement history view

**Acceptance Criteria:**
- AC1: DPCM can view wallet balance
- AC2: Commission report shows per-delivery commission
- AC3: Settlement request functional
- AC4: Settlement history viewable

---

#### 3.2.6 REQ-DPCM-006: Notification Management

**Priority:** Medium
**Category:** New Feature

**Description:**
Enable DPCM to broadcast notifications to DPs under their management.

**Scope:**
- Target audience limited to DPs under this DPCM
- Cannot send to other roles (EC, BC, other DPCMs)

**Features:**
- Same notification form as Admin (REQ-ADM-004)
- Target dropdown auto-limited to "My DPs"
- Can select individual DPs or all
- View notification analytics for sent notifications

**Acceptance Criteria:**
- AC1: DPCM can create notifications for their DPs
- AC2: Target audience limited to managed DPs
- AC3: Notifications visible to targeted DPs
- AC4: Analytics show delivery and read status

---

#### 3.2.7 REQ-DPCM-007: Additional Suggested Reports

**Priority:** Medium
**Category:** Enhancement (Expert Recommendation)

**Recommended Reports:**

| Report | Description |
|--------|-------------|
| DP Performance Dashboard | Individual DP metrics |
| DP Attendance Report | Online hours per DP |
| Delivery Heat Map | Geographic distribution |
| Earnings Summary | DP-wise earnings |
| Complaint Trend | Complaints over time |
| DP Onboarding Pipeline | Registration status |
| Service Area Coverage | Pincodes served |
| Peak Hour Analysis | Busy times |

**Acceptance Criteria:**
- AC1: At least 4 new reports implemented
- AC2: Reports show data specific to managed DPs

---

### 3.3 DELIVERY PARTNER PANEL REQUIREMENTS

#### 3.3.1 REQ-DP-001: Dashboard Redesign

**Priority:** High
**Category:** UI/UX Improvement

**Description:**
Fix the profile form auto-opening issue after login and redesign the DP dashboard.

**Proposed Solution:**

**3.3.1.1 Login Flow**
1. DP logs in
2. Redirect to Dashboard
3. Profile accessible via:
   - Dashboard profile card
   - Logout dropdown
   - Sidebar navigation

**3.3.1.2 Dashboard Layout**

```
+------------------------------------------+
|  DP DASHBOARD                    [Profile]
+------------------------------------------+
|  +--------+ +--------+ +--------+ +--------+
|  | Today's| | Wallet | | Total  | | Rating |
|  | Earning| | Balance| | Deliv. | |        |
|  | ₹1,250 | | ₹5,430 | | 156    | | 4.5★   |
|  +--------+ +--------+ +--------+ +--------+
|
|  +-------------------------------------------+
|  | [Toggle: Go Online / Go Offline]          |
|  +-------------------------------------------+
|
|  +-------------------+ +-------------------+
|  | Weekly Earnings   | | Recent Deliveries |
|  | [Bar Chart]       | | [Table - 5 items] |
|  +-------------------+ +-------------------+
|
|  +-------------------------------------------+
|  | Quick Actions:                            |
|  | [Available Deliveries] [My Earnings]      |
|  | [Service Area] [Support]                  |
|  +-------------------------------------------+
+------------------------------------------+
```

**3.3.1.3 Dashboard Metrics**

| Metric | Description |
|--------|-------------|
| Today's Earnings | Earnings for current day |
| Wallet Balance | Current balance |
| Total Deliveries | Lifetime completed |
| Rating | Average rating |
| Online Status | Current availability |
| Current Delivery | Active delivery (if any) |
| Pending Earnings | Unsettled amount |

**Acceptance Criteria:**
- AC1: Dashboard opens by default after login
- AC2: Profile accessible from multiple locations
- AC3: Online/Offline toggle prominent
- AC4: Quick access to available deliveries

---

#### 3.3.2 REQ-DP-002: Unified Deliveries Page with Bidding

**Priority:** High
**Category:** Feature Consolidation

**Description:**
Merge "Delivery/Available" and "Delivery/Active" into a single unified page with bidding functionality.

**Current State:**
- Delivery/Available: Shows available deliveries for acceptance
- Delivery/Active: Shows current active deliveries
- Separate navigation required

**Proposed Solution:**

**3.3.2.1 Unified Page Layout**

```
+------------------------------------------+
|  MY DELIVERIES                           |
+------------------------------------------+
|  [Tab: Available (5)] [Tab: Active (2)] [Tab: History]
+------------------------------------------+

Available Tab:
+------------------------------------------+
| +--------------------------------------+ |
| | DEL-20241223-0001                    | |
| | Pickup: Sector 15, Noida             | |
| | Drop: Sector 62, Noida               | |
| | Distance: 8.5 km | Est: ₹150-200     | |
| | Package: Document, 0.5 kg            | |
| | [View Details] [Place Bid]           | |
| +--------------------------------------+ |
|                                          |
| +--------------------------------------+ |
| | DEL-20241223-0002                    | |
| | ... (similar structure)              | |
| +--------------------------------------+ |
+------------------------------------------+

Active Tab:
+------------------------------------------+
| +--------------------------------------+ |
| | DEL-20241223-0005 - IN PROGRESS      | |
| | Status: PICKED_UP                    | |
| | Drop: Sector 18, Noida               | |
| | [Update Status] [Navigate]           | |
| +--------------------------------------+ |
+------------------------------------------+
```

**3.3.2.2 Bidding Modal/Popup**

When DP clicks "Place Bid":

```
+------------------------------------------+
|  PLACE YOUR BID                    [X]   |
+------------------------------------------+
|  Delivery: DEL-20241223-0001             |
|  Pickup: Sector 15, Noida                |
|  Drop: Sector 62, Noida                  |
|  Distance: 8.5 km                        |
|  Estimated Price: ₹150 - ₹200            |
|                                          |
|  Your Bid Amount: [₹____]                |
|  (Min: ₹75 | Max: ₹300)                  |
|                                          |
|  Estimated Pickup Time: [__] minutes     |
|                                          |
|  [Cancel] [Submit Bid]                   |
+------------------------------------------+
```

**3.3.2.3 Bidding Rules**

| Rule | Value |
|------|-------|
| Min Bid | 50% of estimated price |
| Max Bid | 150% of estimated price |
| Bid Validity | 15 minutes |
| Max Active Bids | 5 per DP |
| Auto-Select | Lowest bid after window closes |

**Acceptance Criteria:**
- AC1: Single "My Deliveries" page with tabs
- AC2: Available and Active deliveries in respective tabs
- AC3: Bidding modal opens on "Place Bid" click
- AC4: Bid validation enforced (min/max)
- AC5: Bid confirmation shown after submission

---

#### 3.3.3 REQ-DP-003: Dummy Data for Available Deliveries

**Priority:** Medium
**Category:** Data Visualization

**Description:**
Add realistic dummy data to Available Deliveries.

**Dummy Data (8 available deliveries):**

| Field | Sample Values |
|-------|---------------|
| Delivery ID | DEL-20241223-XXXX |
| Pickup Location | Various Noida sectors |
| Drop Location | Various Delhi/Noida locations |
| Distance | 3-20 km range |
| Package Type | Document, Parcel, Food |
| Weight | 0.5-10 kg |
| Priority | ASAP (5), SCHEDULED (3) |
| Estimated Price | ₹50-500 range |

**Acceptance Criteria:**
- AC1: 8 delivery records visible
- AC2: Clicking shows full details
- AC3: Bid placement functional

---

#### 3.3.4 REQ-DP-004: Additional Suggested Reports & Pages

**Priority:** Medium
**Category:** Enhancement (Expert Recommendation)

**Recommended Pages:**

| Page | Description |
|------|-------------|
| My Earnings | Detailed earnings breakdown |
| Settlement History | Payout history |
| Performance Stats | Rating trends, completion rate |
| Support/Help | FAQs, contact support |
| Documents | Uploaded KYC documents |
| Incentives | Bonus earnings, targets |
| Referrals | Referral code, earnings |

**Earnings Page Layout:**

```
+------------------------------------------+
|  MY EARNINGS                             |
+------------------------------------------+
|  +--------+ +--------+ +--------+        |
|  | Today  | | This   | | Total  |        |
|  | ₹1,250 | | Week   | | Pending|        |
|  |        | | ₹8,500 | | ₹3,200 |        |
|  +--------+ +--------+ +--------+        |
|                                          |
|  [Request Settlement]                    |
|                                          |
|  Earnings History:                       |
|  +--------------------------------------+|
|  | Date | Deliveries | Amount | Status  ||
|  | 23 Dec | 5 | ₹1,250 | Pending        ||
|  | 22 Dec | 7 | ₹1,800 | Settled        ||
|  +--------------------------------------+|
+------------------------------------------+
```

**Acceptance Criteria:**
- AC1: Earnings page shows detailed breakdown
- AC2: Settlement request functional
- AC3: Performance metrics displayed

---

### 3.4 BUSINESS CONSUMER PANEL REQUIREMENTS

#### 3.4.1 REQ-BC-001: Dashboard Redesign

**Priority:** High
**Category:** UI/UX Improvement

**Description:**
Fix the profile form auto-opening issue and reorganize menu structure.

**3.4.1.1 Login Flow**
1. BC logs in
2. Redirect to Dashboard
3. Profile accessible via dropdown/sidebar

**3.4.1.2 Dashboard Layout**

```
+------------------------------------------+
|  BUSINESS DASHBOARD              [Profile]
+------------------------------------------+
|  +--------+ +--------+ +--------+ +--------+
|  | Active | | Today  | | This   | | Wallet |
|  | Deliv. | | Deliv. | | Month  | | Balance|
|  |   3    | |   12   | |  156   | | ₹25K   |
|  +--------+ +--------+ +--------+ +--------+
|
|  +-------------------------------------------+
|  | Quick Actions:                            |
|  | [+ New Delivery] [Bulk Upload] [API Docs] |
|  +-------------------------------------------+
|
|  +-------------------+ +-------------------+
|  | Recent Deliveries | | Delivery Stats    |
|  | [Table - 5 items] | | [Pie Chart]       |
|  +-------------------+ +-------------------+
+------------------------------------------+
```

**Acceptance Criteria:**
- AC1: Dashboard opens by default after login
- AC2: Quick actions easily accessible
- AC3: Key metrics visible

---

#### 3.4.2 REQ-BC-002: Separate Menu Items for Pickup, Bank, Subscription

**Priority:** High
**Category:** UI/UX Improvement

**Description:**
Create separate menu items in left sidebar for:
1. Pickup Locations (with add/edit/delete)
2. Bank Accounts (with active account indicator)
3. Subscriptions (with history)

**3.4.2.1 Menu Structure**

```
SIDEBAR:
├── Dashboard
├── Deliveries
│   ├── New Delivery
│   ├── My Deliveries
│   └── Bulk Upload
├── Pickup Locations  ← NEW
├── Bank Accounts     ← NEW
├── Subscription      ← NEW
├── Wallet
├── Complaints
├── API Settings      ← NEW
└── Support
```

**3.4.2.2 Pickup Locations Page**

| Feature | Description |
|---------|-------------|
| List View | All saved pickup locations |
| Add Location | Form to add new location |
| Edit | Update existing location |
| Delete | Remove location |
| Set Default | Mark one as default |
| Location Types | Warehouse, Office, Store, Other |

**Location Card:**
```
+------------------------------------------+
| [★] Main Warehouse                       |
| 123, Industrial Area, Sector 63, Noida   |
| Pincode: 201301                          |
| Contact: Rahul - 9876543210              |
| [Edit] [Delete] [Set as Default]         |
+------------------------------------------+
```

**3.4.2.3 Bank Accounts Page**

| Feature | Description |
|---------|-------------|
| List View | All linked bank accounts |
| Add Account | Form with verification |
| Delete | Remove account |
| Set Active | One active for settlements |
| Verification Status | Verified/Pending badge |

**Bank Card:**
```
+------------------------------------------+
| HDFC Bank - Savings Account    [ACTIVE]  |
| A/C: XXXX XXXX 1234                      |
| IFSC: HDFC0001234                        |
| Name: ABC Enterprises                    |
| Status: ✓ Verified                       |
| [Set as Active] [Delete]                 |
+------------------------------------------+
```

**3.4.2.4 Subscription Page**

| Section | Content |
|---------|---------|
| Current Plan | Plan name, validity, usage |
| Upgrade Options | Available plans |
| Subscription History | Past subscriptions |
| Invoices | Download invoices |

**Acceptance Criteria:**
- AC1: Pickup Locations accessible from sidebar
- AC2: Bank Accounts accessible from sidebar
- AC3: Subscription accessible from sidebar
- AC4: All CRUD operations functional

---

#### 3.4.3 REQ-BC-003: API Integration Page

**Priority:** High
**Category:** New Feature

**Description:**
Add API management page for business consumers to integrate their systems.

**3.4.3.1 API Credentials Section**

| Feature | Description |
|---------|-------------|
| Generate API Key | Create new API credentials |
| View API Key | Show API key (masked) |
| Regenerate | Generate new key (invalidates old) |
| Environment | Sandbox / Production toggle |
| Allowed IPs | Whitelist IPs |
| Rate Limits | Show limits (60/min, 10000/day) |

**3.4.3.2 API Documentation**

| Section | Content |
|---------|---------|
| Getting Started | Authentication, base URL |
| Endpoints | List of available endpoints |
| Create Delivery | POST /api/v1/deliveries |
| Track Delivery | GET /api/v1/deliveries/{id} |
| Cancel Delivery | POST /api/v1/deliveries/{id}/cancel |
| Webhooks | Webhook configuration |

**3.4.3.3 Webhook Configuration**

| Field | Description |
|-------|-------------|
| Webhook URL | Endpoint to receive events |
| Events | delivery.created, delivery.picked_up, delivery.delivered |
| Secret | For signature verification |
| Test | Send test webhook |

**3.4.3.4 API Usage Analytics**

| Metric | Description |
|--------|-------------|
| Total Requests | Lifetime API calls |
| Today's Requests | Current day usage |
| Success Rate | Successful calls percentage |
| Error Breakdown | Errors by type |
| Usage Graph | Requests over time |

**Acceptance Criteria:**
- AC1: BC can generate API credentials
- AC2: API documentation accessible
- AC3: Webhook configuration functional
- AC4: Usage analytics visible

---

#### 3.4.4 REQ-BC-004: Additional Suggested Reports & Pages

**Priority:** Medium
**Category:** Enhancement (Expert Recommendation)

**Recommended:**

| Feature | Description |
|---------|-------------|
| Bulk Upload History | Past bulk uploads with status |
| Invoice History | All invoices downloadable |
| Delivery Analytics | Charts and trends |
| COD Remittance | Cash collection tracking |
| Rate Card | Pricing structure |
| Promo Codes | Available discounts |

**Acceptance Criteria:**
- AC1: At least 3 additional features implemented
- AC2: Invoice download functional

---

### 3.5 CONSUMER (EC) PANEL REQUIREMENTS

#### 3.5.1 REQ-EC-001: Dashboard Redesign

**Priority:** High
**Category:** UI/UX Improvement

**Description:**
Fix the profile form auto-opening issue and improve dashboard design.

**3.5.1.1 Login Flow**
1. Consumer logs in
2. Redirect to Dashboard
3. Profile accessible via dropdown

**3.5.1.2 Dashboard Layout**

```
+------------------------------------------+
|  WELCOME BACK, [Name]            [Profile]
+------------------------------------------+
|  +--------+ +--------+ +--------+        |
|  | Active | | Total  | | Wallet |        |
|  | Deliv. | | Deliv. | | Balance|        |
|  |   1    | |   23   | | ₹500   |        |
|  +--------+ +--------+ +--------+        |
|
|  +-------------------------------------------+
|  | [+ New Delivery]                          |
|  +-------------------------------------------+
|
|  Recent Deliveries:                          |
|  +--------------------------------------+    |
|  | DEL-001 | Delivered | Dec 20        |    |
|  | DEL-002 | In Transit | Dec 22       |    |
|  +--------------------------------------+    |
+------------------------------------------+
```

**Acceptance Criteria:**
- AC1: Dashboard opens by default after login
- AC2: New delivery button prominent
- AC3: Recent deliveries visible

---

#### 3.5.2 REQ-EC-002: Separate Menu Items for Pickup Locations & Bank Accounts

**Priority:** Medium
**Category:** UI/UX Improvement

**Description:**
Create separate menu items in left sidebar.

**Menu Structure:**

```
SIDEBAR:
├── Dashboard
├── New Delivery
├── My Deliveries
├── Saved Addresses   ← NEW (Pickup & Drop)
├── Bank Accounts     ← NEW (for refunds)
├── Wallet
├── Complaints
└── Support
```

**3.5.2.1 Saved Addresses Page**

| Feature | Description |
|---------|-------------|
| List View | All saved addresses |
| Add Address | Form to add new |
| Edit | Update existing |
| Delete | Remove address |
| Labels | Home, Office, Other |
| Type | Pickup, Drop, Both |

**Acceptance Criteria:**
- AC1: Saved Addresses accessible from sidebar
- AC2: Bank Accounts accessible from sidebar
- AC3: CRUD operations functional

---

#### 3.5.3 REQ-EC-003: Additional Suggested Features

**Priority:** Low
**Category:** Enhancement (Expert Recommendation)

**Recommended:**

| Feature | Description |
|---------|-------------|
| Delivery Tracking | Real-time tracking page |
| Ratings History | Past ratings given/received |
| Referral Program | Invite friends, earn rewards |
| Notifications | View all notifications |
| Help Center | FAQs, contact support |

**Acceptance Criteria:**
- AC1: At least 2 additional features implemented

---

## 4. External Interface Requirements

### 4.1 User Interfaces

#### 4.1.1 General UI Requirements

| Requirement | Description |
|-------------|-------------|
| Responsive Design | Support desktop, tablet, mobile |
| Consistent Navigation | Sidebar + top navigation |
| Loading States | Show loading indicators |
| Error Messages | Clear, actionable error messages |
| Success Feedback | Confirmation messages for actions |
| Accessibility | WCAG 2.1 AA compliance |

#### 4.1.2 Role-Based Layouts

| Role | Layout Focus |
|------|--------------|
| Admin | Data-dense tables, analytics charts |
| DPCM | DP management focus, performance metrics |
| DP | Mobile-first, quick actions |
| BC | Operational efficiency, bulk actions |
| EC | Simple, minimal steps |

### 4.2 Hardware Interfaces
- Standard web browsers (Chrome, Firefox, Safari, Edge)
- Mobile devices (iOS, Android) via responsive web

### 4.3 Software Interfaces

| System | Interface |
|--------|-----------|
| Payment Gateway | Razorpay, PhonePe, Paytm APIs |
| SMS Gateway | OTP delivery |
| Email Service | Transactional emails |
| Push Notification | FCM for mobile notifications |
| Maps | Google Maps API for distance |

### 4.4 Communication Interfaces
- HTTPS for all communications
- REST API for integrations
- WebSocket for real-time updates (future)

---

## 5. Non-Functional Requirements

### 5.1 Performance Requirements

| Metric | Requirement |
|--------|-------------|
| Page Load Time | < 3 seconds |
| API Response Time | < 500ms (95th percentile) |
| Concurrent Users | Support 1000+ simultaneous users |
| Database Query | < 100ms for simple queries |

### 5.2 Security Requirements

| Requirement | Implementation |
|-------------|----------------|
| Authentication | JWT with refresh tokens |
| Authorization | Role-based access control |
| Data Encryption | TLS 1.3 in transit, AES-256 at rest |
| Password Policy | BCrypt hashing, 8+ characters |
| Session Management | Automatic timeout, device tracking |
| Audit Logging | All admin actions logged |

### 5.3 Reliability Requirements

| Metric | Target |
|--------|--------|
| Uptime | 99.9% availability |
| MTTR | < 4 hours |
| Backup | Daily automated backups |
| Disaster Recovery | RPO < 1 hour, RTO < 4 hours |

### 5.4 Scalability Requirements

| Aspect | Approach |
|--------|----------|
| Horizontal Scaling | Stateless application servers |
| Database Scaling | Read replicas, connection pooling |
| Caching | Redis for session, frequently accessed data |
| CDN | Static assets via CDN |

### 5.5 Maintainability Requirements

| Requirement | Description |
|-------------|-------------|
| Code Standards | Clean Architecture, SOLID principles |
| Documentation | API documentation, code comments |
| Logging | Structured logging with correlation IDs |
| Monitoring | Application and infrastructure monitoring |

---

## 6. Appendix

### 6.1 Requirement Traceability Matrix

| Req ID | Description | Priority | Module |
|--------|-------------|----------|--------|
| REQ-ADM-001 | Consolidated Stakeholders | High | Admin |
| REQ-ADM-002 | Complaints Dummy Data | Medium | Admin |
| REQ-ADM-003 | Financial Reports | High | Admin |
| REQ-ADM-004 | Notification Management | High | Admin |
| REQ-ADM-005 | Dropdown Simplification | Low | Admin |
| REQ-ADM-006 | Additional Reports | Medium | Admin |
| REQ-DPCM-001 | Dashboard Redesign | High | DPCM |
| REQ-DPCM-002 | My DPs Dummy Data | Medium | DPCM |
| REQ-DPCM-003 | Remove Users/KYC Pages | Medium | DPCM |
| REQ-DPCM-004 | Complaints Dummy Data | Medium | DPCM |
| REQ-DPCM-005 | Financial Reports | High | DPCM |
| REQ-DPCM-006 | Notification Management | Medium | DPCM |
| REQ-DPCM-007 | Additional Reports | Medium | DPCM |
| REQ-DP-001 | Dashboard Redesign | High | DP |
| REQ-DP-002 | Unified Deliveries + Bidding | High | DP |
| REQ-DP-003 | Available Deliveries Dummy Data | Medium | DP |
| REQ-DP-004 | Additional Reports | Medium | DP |
| REQ-BC-001 | Dashboard Redesign | High | BC |
| REQ-BC-002 | Separate Menu Items | High | BC |
| REQ-BC-003 | API Integration Page | High | BC |
| REQ-BC-004 | Additional Features | Medium | BC |
| REQ-EC-001 | Dashboard Redesign | High | EC |
| REQ-EC-002 | Separate Menu Items | Medium | EC |
| REQ-EC-003 | Additional Features | Low | EC |

### 6.2 Glossary

| Term | Definition |
|------|------------|
| Stakeholder | Any user of the platform (EC, BC, DP, DPCM, Admin) |
| Settlement | Payment transfer to DP/DPCM bank account |
| Bidding | Process where DPs compete for deliveries by offering prices |
| Service Area | Geographic region served by a DP |
| KYC | Know Your Customer - identity verification process |
| POD | Proof of Delivery - confirmation of delivery completion |
| COD | Cash on Delivery - payment collected at delivery |

### 6.3 Document Revision History

| Version | Date | Author | Changes |
|---------|------|--------|---------|
| 1.0 | Dec 23, 2024 | Claude AI | Initial SRS document |

---

**End of Document**
