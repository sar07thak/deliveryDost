# Admin Role - Manual Testing Documentation

**Document Version:** 1.0
**Created:** December 24, 2024
**Role Under Test:** Admin
**Testing Type:** Manual Testing Only

---

## Test Scope

This document covers all manual testing for the **Admin** role including:
- Authentication and session management
- Dashboard and analytics
- Stakeholder management (DPCM, DP, BC, EC)
- KYC approval workflow
- Complaint management
- Financial reports (Wallet, Payment, Settlement)
- Notification management
- System configuration

---

## Test Users

| Role | User Name | Mobile Number | Email | OTP | Environment |
|------|-----------|---------------|-------|-----|-------------|
| Admin | Admin User | 9999000001 | admin@deliverydost.com | 123456 (Static) | Dev/Test |
| Admin-2 | Admin Backup | 9999000011 | admin2@deliverydost.com | 123456 (Static) | Dev/Test |

### Pre-requisites
- Admin user must be pre-seeded in database
- Admin role must have `Role = "Admin"`
- User must be `IsActive = true`

---

## Static / Hardcoded Data

| Feature / Module | Static Data | Source | Reason | Risk | Replacement Plan |
|------------------|-------------|--------|--------|------|------------------|
| OTP Verification | Static OTP: 123456 | AccountController | Dev environment | HIGH | SMS Gateway integration |
| Financial Reports | Dummy data generators | AdminController | Service not ready | HIGH | Real database queries |
| Wallet Report | GenerateDummyWalletData() | AdminController | Mock implementation | HIGH | WalletService integration |
| Payment Report | GenerateDummyPaymentData() | AdminController | Mock implementation | HIGH | PaymentService integration |
| Settlement Report | GenerateDummySettlementData() | AdminController | Mock implementation | HIGH | SettlementService integration |
| Revenue Dashboard | GenerateDummyRevenueData() | AdminController | Mock implementation | HIGH | Analytics service |
| Data Seeding | DummyDataSeeder service | Admin actions | Testing only | LOW | Remove in production |

---

## Test Cases

### 1. Authentication & Authorization

#### AUTH-ADM-001: Admin Login with Valid Credentials
| Attribute | Value |
|-----------|-------|
| **Test ID** | AUTH-ADM-001 |
| **Priority** | HIGH |
| **Preconditions** | Admin user exists in database |
| **Steps** | 1. Navigate to /Account/Login<br>2. Enter mobile: 9999000001<br>3. Submit<br>4. Enter OTP: 123456<br>5. Submit |
| **Expected Result** | Redirected to /Dashboard with Admin dashboard visible |
| **Static Data Used** | OTP: 123456 |
| **Result** | PENDING |
| **Notes** | |

#### AUTH-ADM-002: Admin Login with Invalid OTP
| Attribute | Value |
|-----------|-------|
| **Test ID** | AUTH-ADM-002 |
| **Priority** | HIGH |
| **Preconditions** | Admin user exists in database |
| **Steps** | 1. Navigate to /Account/Login<br>2. Enter mobile: 9999000001<br>3. Submit<br>4. Enter OTP: 999999 (wrong)<br>5. Submit |
| **Expected Result** | Error message "Invalid OTP", stay on OTP page |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | |

#### AUTH-ADM-003: Admin Access to Admin Pages
| Attribute | Value |
|-----------|-------|
| **Test ID** | AUTH-ADM-003 |
| **Priority** | HIGH |
| **Preconditions** | Admin logged in |
| **Steps** | 1. Access /Admin/Users<br>2. Access /Admin/KycRequests<br>3. Access /Admin/Stakeholders<br>4. Access /Admin/Complaints |
| **Expected Result** | All pages load successfully |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | |

#### AUTH-ADM-004: Non-Admin Access to Admin Pages
| Attribute | Value |
|-----------|-------|
| **Test ID** | AUTH-ADM-004 |
| **Priority** | HIGH |
| **Preconditions** | Logged in as DP/DPCM/EC/BC |
| **Steps** | 1. Try to access /Admin/Users directly<br>2. Try /Admin/KycRequests<br>3. Try /Admin/Stakeholders |
| **Expected Result** | 403 Forbidden or redirect to AccessDenied |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | |

#### AUTH-ADM-005: Admin Session Timeout
| Attribute | Value |
|-----------|-------|
| **Test ID** | AUTH-ADM-005 |
| **Priority** | MEDIUM |
| **Preconditions** | Admin logged in |
| **Steps** | 1. Login as Admin<br>2. Wait for session timeout (30 min default)<br>3. Try to access /Admin/Users |
| **Expected Result** | Redirect to login page |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | Session timeout may be configurable |

#### AUTH-ADM-006: Admin Logout
| Attribute | Value |
|-----------|-------|
| **Test ID** | AUTH-ADM-006 |
| **Priority** | HIGH |
| **Preconditions** | Admin logged in |
| **Steps** | 1. Click Logout button<br>2. Try to access /Admin/Users |
| **Expected Result** | Redirect to login page |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | |

---

### 2. Dashboard

#### DASH-ADM-001: View Admin Dashboard
| Attribute | Value |
|-----------|-------|
| **Test ID** | DASH-ADM-001 |
| **Priority** | HIGH |
| **Preconditions** | Admin logged in |
| **Steps** | 1. Navigate to /Dashboard |
| **Expected Result** | Admin dashboard with stats cards, charts, recent activity |
| **Static Data Used** | Dashboard uses real data from services |
| **Result** | PENDING |
| **Notes** | |

#### DASH-ADM-002: Dashboard Stats Accuracy
| Attribute | Value |
|-----------|-------|
| **Test ID** | DASH-ADM-002 |
| **Priority** | MEDIUM |
| **Preconditions** | Known count of users in each role |
| **Steps** | 1. Count users in DB by role<br>2. Compare with dashboard stats |
| **Expected Result** | Stats match database counts |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | |

---

### 3. Stakeholder Management

#### STK-ADM-001: View Stakeholders List
| Attribute | Value |
|-----------|-------|
| **Test ID** | STK-ADM-001 |
| **Priority** | HIGH |
| **Preconditions** | Admin logged in, stakeholders exist |
| **Steps** | 1. Navigate to /Admin/Stakeholders |
| **Expected Result** | List with all stakeholders, pagination, filters |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | |

#### STK-ADM-002: Filter Stakeholders by Role
| Attribute | Value |
|-----------|-------|
| **Test ID** | STK-ADM-002 |
| **Priority** | HIGH |
| **Preconditions** | Multiple stakeholder types exist |
| **Steps** | 1. Select Role = "DPCM" from dropdown<br>2. Click Filter |
| **Expected Result** | Only DPCM users displayed |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | Test all roles: DPCM, DP, BC, EC |

#### STK-ADM-003: Filter Stakeholders by Status
| Attribute | Value |
|-----------|-------|
| **Test ID** | STK-ADM-003 |
| **Priority** | HIGH |
| **Preconditions** | Active and inactive users exist |
| **Steps** | 1. Select Status = "Active"<br>2. Click Filter |
| **Expected Result** | Only active users displayed |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | |

#### STK-ADM-004: Search Stakeholders by Phone
| Attribute | Value |
|-----------|-------|
| **Test ID** | STK-ADM-004 |
| **Priority** | HIGH |
| **Preconditions** | User with known phone exists |
| **Steps** | 1. Enter phone in search box<br>2. Press Enter or click Search |
| **Expected Result** | Matching user(s) displayed |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | |

#### STK-ADM-005: Search Stakeholders by Name
| Attribute | Value |
|-----------|-------|
| **Test ID** | STK-ADM-005 |
| **Priority** | HIGH |
| **Preconditions** | User with known name exists |
| **Steps** | 1. Enter name in search box<br>2. Press Enter |
| **Expected Result** | Matching user(s) displayed |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | |

#### STK-ADM-006: View Stakeholder Details
| Attribute | Value |
|-----------|-------|
| **Test ID** | STK-ADM-006 |
| **Priority** | HIGH |
| **Preconditions** | Stakeholder exists |
| **Steps** | 1. Click on stakeholder row or "View" button |
| **Expected Result** | Detail page with full profile, KYC status, activity |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | |

#### STK-ADM-007: Bulk Select Stakeholders
| Attribute | Value |
|-----------|-------|
| **Test ID** | STK-ADM-007 |
| **Priority** | HIGH |
| **Preconditions** | Multiple stakeholders displayed |
| **Steps** | 1. Click individual checkboxes<br>2. Verify selected count updates<br>3. Click "Select All" |
| **Expected Result** | Checkboxes work, count accurate |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | |

#### STK-ADM-008: Bulk Activate Stakeholders
| Attribute | Value |
|-----------|-------|
| **Test ID** | STK-ADM-008 |
| **Priority** | HIGH |
| **Preconditions** | Inactive stakeholders exist |
| **Steps** | 1. Select inactive stakeholders<br>2. Click "Bulk Activate"<br>3. Confirm action |
| **Expected Result** | Selected stakeholders status = Active |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | |

#### STK-ADM-009: Bulk Deactivate Stakeholders
| Attribute | Value |
|-----------|-------|
| **Test ID** | STK-ADM-009 |
| **Priority** | HIGH |
| **Preconditions** | Active stakeholders exist |
| **Steps** | 1. Select active stakeholders<br>2. Click "Bulk Deactivate"<br>3. Confirm action |
| **Expected Result** | Selected stakeholders status = Inactive |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | |

#### STK-ADM-010: Export Stakeholders to CSV
| Attribute | Value |
|-----------|-------|
| **Test ID** | STK-ADM-010 |
| **Priority** | HIGH |
| **Preconditions** | Stakeholders exist |
| **Steps** | 1. Click "Export to CSV" button |
| **Expected Result** | CSV file downloads with stakeholder data |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | Verify CSV contains: ID, Name, Phone, Email, Role, Status, KYC |

#### STK-ADM-011: Clear Filters
| Attribute | Value |
|-----------|-------|
| **Test ID** | STK-ADM-011 |
| **Priority** | MEDIUM |
| **Preconditions** | Filters applied |
| **Steps** | 1. Apply role and status filters<br>2. Click "Clear" |
| **Expected Result** | All filters reset, full list displayed |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | |

---

### 4. Stakeholder Onboarding

#### ONB-ADM-001: View Onboarding Page
| Attribute | Value |
|-----------|-------|
| **Test ID** | ONB-ADM-001 |
| **Priority** | HIGH |
| **Preconditions** | Admin logged in |
| **Steps** | 1. Navigate to /Admin/StakeholderOnboarding |
| **Expected Result** | Onboarding stats and registration forms visible |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | |

#### ONB-ADM-002: Register New DPCM
| Attribute | Value |
|-----------|-------|
| **Test ID** | ONB-ADM-002 |
| **Priority** | HIGH |
| **Preconditions** | Admin logged in |
| **Steps** | 1. Select Role = DPCM<br>2. Fill phone, name, email<br>3. Fill business details<br>4. Fill commission settings<br>5. Submit |
| **Expected Result** | DPCM created with success message |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | Verify wallet auto-created if option checked |

#### ONB-ADM-003: Register New DP
| Attribute | Value |
|-----------|-------|
| **Test ID** | ONB-ADM-003 |
| **Priority** | HIGH |
| **Preconditions** | Admin logged in, DPCM exists |
| **Steps** | 1. Select Role = DP<br>2. Fill phone, name<br>3. Select DPCM<br>4. Fill vehicle details<br>5. Submit |
| **Expected Result** | DP created, linked to DPCM |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | |

#### ONB-ADM-004: Register New BC
| Attribute | Value |
|-----------|-------|
| **Test ID** | ONB-ADM-004 |
| **Priority** | HIGH |
| **Preconditions** | Admin logged in |
| **Steps** | 1. Select Role = BC<br>2. Fill phone, name, email<br>3. Fill business name, GSTIN<br>4. Submit |
| **Expected Result** | BC created with success message |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | |

#### ONB-ADM-005: Register New EC
| Attribute | Value |
|-----------|-------|
| **Test ID** | ONB-ADM-005 |
| **Priority** | HIGH |
| **Preconditions** | Admin logged in |
| **Steps** | 1. Select Role = EC<br>2. Fill phone, name<br>3. Fill address<br>4. Submit |
| **Expected Result** | EC created with success message |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | |

#### ONB-ADM-006: Duplicate Phone Validation
| Attribute | Value |
|-----------|-------|
| **Test ID** | ONB-ADM-006 |
| **Priority** | HIGH |
| **Preconditions** | User with phone exists |
| **Steps** | 1. Try to register with existing phone |
| **Expected Result** | Error: Phone already registered |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | |

#### ONB-ADM-007: Required Fields Validation
| Attribute | Value |
|-----------|-------|
| **Test ID** | ONB-ADM-007 |
| **Priority** | HIGH |
| **Preconditions** | Admin logged in |
| **Steps** | 1. Leave phone empty<br>2. Submit |
| **Expected Result** | Validation error for required fields |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | |

---

### 5. KYC Management

#### KYC-ADM-001: View KYC Requests List
| Attribute | Value |
|-----------|-------|
| **Test ID** | KYC-ADM-001 |
| **Priority** | HIGH |
| **Preconditions** | KYC requests exist |
| **Steps** | 1. Navigate to /Admin/KycRequests |
| **Expected Result** | List of KYC requests with status, filters |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | |

#### KYC-ADM-002: Filter KYC by Status
| Attribute | Value |
|-----------|-------|
| **Test ID** | KYC-ADM-002 |
| **Priority** | HIGH |
| **Preconditions** | KYC requests in various statuses |
| **Steps** | 1. Select Status = PENDING<br>2. Click Filter |
| **Expected Result** | Only pending KYC requests shown |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | Test: PENDING, APPROVED, REJECTED |

#### KYC-ADM-003: Approve KYC Request (Inline)
| Attribute | Value |
|-----------|-------|
| **Test ID** | KYC-ADM-003 |
| **Priority** | HIGH |
| **Preconditions** | Pending KYC request exists |
| **Steps** | 1. Click "Approve" button on KYC row |
| **Expected Result** | Status changes to APPROVED, success message |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | User's IsActive should update |

#### KYC-ADM-004: Reject KYC Request with Reason
| Attribute | Value |
|-----------|-------|
| **Test ID** | KYC-ADM-004 |
| **Priority** | HIGH |
| **Preconditions** | Pending KYC request exists |
| **Steps** | 1. Click "Reject" button<br>2. Enter rejection reason<br>3. Submit |
| **Expected Result** | Status = REJECTED, reason saved |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | |

#### KYC-ADM-005: View KYC Documents
| Attribute | Value |
|-----------|-------|
| **Test ID** | KYC-ADM-005 |
| **Priority** | MEDIUM |
| **Preconditions** | KYC with uploaded documents |
| **Steps** | 1. Click "View Documents" or expand row |
| **Expected Result** | Document images/PDFs viewable |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | Depends on document upload feature |

---

### 6. Complaint Management

#### CMP-ADM-001: View Complaints List
| Attribute | Value |
|-----------|-------|
| **Test ID** | CMP-ADM-001 |
| **Priority** | HIGH |
| **Preconditions** | Complaints exist in system |
| **Steps** | 1. Navigate to /Admin/Complaints |
| **Expected Result** | List with ticket number, category, status, priority |
| **Static Data Used** | May use seeded dummy complaints |
| **Result** | PENDING |
| **Notes** | |

#### CMP-ADM-002: Filter Complaints by Status
| Attribute | Value |
|-----------|-------|
| **Test ID** | CMP-ADM-002 |
| **Priority** | HIGH |
| **Preconditions** | Complaints in various statuses |
| **Steps** | 1. Select Status = OPEN<br>2. Filter |
| **Expected Result** | Only open complaints shown |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | |

#### CMP-ADM-003: View Complaint Details
| Attribute | Value |
|-----------|-------|
| **Test ID** | CMP-ADM-003 |
| **Priority** | HIGH |
| **Preconditions** | Complaint exists |
| **Steps** | 1. Click on complaint row |
| **Expected Result** | Full complaint details with history |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | |

#### CMP-ADM-004: Seed Dummy Complaints
| Attribute | Value |
|-----------|-------|
| **Test ID** | CMP-ADM-004 |
| **Priority** | LOW |
| **Preconditions** | Admin logged in |
| **Steps** | 1. Click "Seed Complaints" button |
| **Expected Result** | Dummy complaints created |
| **Static Data Used** | DummyDataSeeder service |
| **Result** | PENDING |
| **Notes** | Development feature only |

---

### 7. Financial Reports

#### FIN-ADM-001: View Wallet Report
| Attribute | Value |
|-----------|-------|
| **Test ID** | FIN-ADM-001 |
| **Priority** | HIGH |
| **Preconditions** | Admin logged in |
| **Steps** | 1. Navigate to /Admin/WalletReport |
| **Expected Result** | Wallet list with balances, filters by role |
| **Static Data Used** | **YES** - GenerateDummyWalletData() |
| **Result** | PENDING |
| **Notes** | Currently showing DUMMY data |

#### FIN-ADM-002: Filter Wallet by Role
| Attribute | Value |
|-----------|-------|
| **Test ID** | FIN-ADM-002 |
| **Priority** | MEDIUM |
| **Preconditions** | Wallet report page loaded |
| **Steps** | 1. Select Role = DP<br>2. Apply filter |
| **Expected Result** | Only DP wallets shown |
| **Static Data Used** | **YES** - Dummy data filtered |
| **Result** | PENDING |
| **Notes** | |

#### FIN-ADM-003: View Payment Report
| Attribute | Value |
|-----------|-------|
| **Test ID** | FIN-ADM-003 |
| **Priority** | HIGH |
| **Preconditions** | Admin logged in |
| **Steps** | 1. Navigate to /Admin/PaymentReport |
| **Expected Result** | Payment list with amounts, status, gateway |
| **Static Data Used** | **YES** - GenerateDummyPaymentData() |
| **Result** | PENDING |
| **Notes** | Currently showing DUMMY data |

#### FIN-ADM-004: View Settlement Report
| Attribute | Value |
|-----------|-------|
| **Test ID** | FIN-ADM-004 |
| **Priority** | HIGH |
| **Preconditions** | Admin logged in |
| **Steps** | 1. Navigate to /Admin/SettlementReport |
| **Expected Result** | Settlement list with gross/TDS/net amounts |
| **Static Data Used** | **YES** - GenerateDummySettlementData() |
| **Result** | PENDING |
| **Notes** | Currently showing DUMMY data |

#### FIN-ADM-005: View Revenue Dashboard
| Attribute | Value |
|-----------|-------|
| **Test ID** | FIN-ADM-005 |
| **Priority** | HIGH |
| **Preconditions** | Admin logged in |
| **Steps** | 1. Navigate to /Admin/RevenueDashboard |
| **Expected Result** | Revenue charts, trends, top DPCMs |
| **Static Data Used** | **YES** - GenerateDummyRevenueData() |
| **Result** | PENDING |
| **Notes** | Currently showing DUMMY data |

---

### 8. Reports

#### RPT-ADM-001: End Consumer Report
| Attribute | Value |
|-----------|-------|
| **Test ID** | RPT-ADM-001 |
| **Priority** | HIGH |
| **Preconditions** | EC users exist |
| **Steps** | 1. Navigate to /Admin/EndConsumerReport |
| **Expected Result** | List with EC details, masked PII |
| **Static Data Used** | None - uses real data |
| **Result** | PENDING |
| **Notes** | |

#### RPT-ADM-002: Business Consumer Report
| Attribute | Value |
|-----------|-------|
| **Test ID** | RPT-ADM-002 |
| **Priority** | HIGH |
| **Preconditions** | BC users exist |
| **Steps** | 1. Navigate to /Admin/BusinessConsumerReport |
| **Expected Result** | List with BC details, business info, masked PII |
| **Static Data Used** | None - uses real data |
| **Result** | PENDING |
| **Notes** | |

#### RPT-ADM-003: Delivery Partner Report
| Attribute | Value |
|-----------|-------|
| **Test ID** | RPT-ADM-003 |
| **Priority** | HIGH |
| **Preconditions** | DP users exist |
| **Steps** | 1. Navigate to /Admin/DeliveryPartnerReport |
| **Expected Result** | List with DP details, vehicle info, DPCM link |
| **Static Data Used** | None - uses real data |
| **Result** | PENDING |
| **Notes** | |

#### RPT-ADM-004: DPCM Report
| Attribute | Value |
|-----------|-------|
| **Test ID** | RPT-ADM-004 |
| **Priority** | HIGH |
| **Preconditions** | DPCM users exist |
| **Steps** | 1. Navigate to /Admin/DPCMReport |
| **Expected Result** | List with DPCM details, DP count, earnings |
| **Static Data Used** | None - uses real data |
| **Result** | PENDING |
| **Notes** | |

---

### 9. Notification Management

#### NTF-ADM-001: View Notifications List
| Attribute | Value |
|-----------|-------|
| **Test ID** | NTF-ADM-001 |
| **Priority** | HIGH |
| **Preconditions** | Admin logged in |
| **Steps** | 1. Navigate to /Admin/Notifications |
| **Expected Result** | List of notifications with status, type, audience |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | |

#### NTF-ADM-002: Create Notification
| Attribute | Value |
|-----------|-------|
| **Test ID** | NTF-ADM-002 |
| **Priority** | HIGH |
| **Preconditions** | Admin logged in |
| **Steps** | 1. Click "Create"<br>2. Fill title, content<br>3. Select audience<br>4. Submit |
| **Expected Result** | Notification created (draft or published) |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | |

#### NTF-ADM-003: Publish Notification
| Attribute | Value |
|-----------|-------|
| **Test ID** | NTF-ADM-003 |
| **Priority** | HIGH |
| **Preconditions** | Draft notification exists |
| **Steps** | 1. Click "Publish" on draft notification |
| **Expected Result** | Status changes to Published |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | |

#### NTF-ADM-004: Unpublish Notification
| Attribute | Value |
|-----------|-------|
| **Test ID** | NTF-ADM-004 |
| **Priority** | MEDIUM |
| **Preconditions** | Published notification exists |
| **Steps** | 1. Click "Unpublish" on notification |
| **Expected Result** | Status changes to Draft |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | |

#### NTF-ADM-005: Delete Notification
| Attribute | Value |
|-----------|-------|
| **Test ID** | NTF-ADM-005 |
| **Priority** | MEDIUM |
| **Preconditions** | Notification exists |
| **Steps** | 1. Click "Delete"<br>2. Confirm |
| **Expected Result** | Notification removed |
| **Static Data Used** | None |
| **Result** | PENDING |
| **Notes** | |

---

## Data Visibility Rules

### Data MUST Be Visible to Admin

| Data Category | Visibility | Notes |
|---------------|------------|-------|
| All user profiles | Full access | Including PII with masking option |
| All KYC documents | Full access | For approval workflow |
| All delivery records | Full access | Across all users |
| All wallet balances | Full access | Read-only |
| All complaints | Full access | Can assign, resolve |
| All notifications | Full access | Can create, manage |
| System configuration | Full access | Feature flags, settings |

### Data MUST NOT Be Visible to Admin (Security)

| Data Category | Reason |
|---------------|--------|
| User passwords/hashes | Security - never exposed |
| Payment gateway credentials | Security - system only |
| API secret keys | Security - encrypted storage |
| Session tokens | Security - server side only |

---

## API Gap Analysis

| Feature | Current State | Required API | Priority |
|---------|---------------|--------------|----------|
| Wallet Report | Dummy data | Real WalletService queries | HIGH |
| Payment Report | Dummy data | Real PaymentService queries | HIGH |
| Settlement Report | Dummy data | Real SettlementService queries | HIGH |
| Revenue Dashboard | Dummy data | Real Analytics/Metrics service | HIGH |
| KYC Document Verification | Manual only | DigiLocker/Aadhaar API | MEDIUM |
| SMS Notifications | Disabled | Twilio/MSG91 integration | HIGH |
| Email Notifications | Disabled | SendGrid/AWS SES | MEDIUM |

---

## Edge Cases & Negative Testing

| Test ID | Scenario | Expected Behavior |
|---------|----------|-------------------|
| EDGE-ADM-001 | Approve already approved KYC | Error or no-op |
| EDGE-ADM-002 | Bulk activate 1000+ users | Pagination or rate limiting |
| EDGE-ADM-003 | Export empty stakeholder list | Empty CSV or message |
| EDGE-ADM-004 | Create notification with past date | Validation error |
| EDGE-ADM-005 | Login with disabled admin account | Access denied |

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

#### FLAW-ADMIN-001: Stakeholder Registration Not Working

| Attribute | Details |
|-----------|---------|
| **Severity** | HIGH |
| **Feature** | Admin > Register Stakeholder |
| **Location** | `/Admin/StakeholderOnboarding` |
| **Status** | OPEN |

**Description:**
Admin cannot create new stakeholders (DPCM, DP, BC, EC) through the StakeholderOnboarding page.

**Root Cause Analysis:**

1. **Missing Server-Side Validation Attributes**
   - File: `AdminViewModels.cs` (Line 123-160)
   - The `RegisterStakeholderViewModel` class lacks `[Required]` attributes on mandatory fields
   - Fields `Phone`, `Role`, `FullName` should have `[Required]` validation

   ```csharp
   // Current (Missing validation):
   public string Phone { get; set; } = string.Empty;
   public string Role { get; set; } = string.Empty;
   public string FullName { get; set; } = string.Empty;

   // Should be:
   [Required(ErrorMessage = "Phone is required")]
   public string Phone { get; set; } = string.Empty;

   [Required(ErrorMessage = "Role is required")]
   public string Role { get; set; } = string.Empty;

   [Required(ErrorMessage = "Full name is required")]
   public string FullName { get; set; } = string.Empty;
   ```

2. **Radio Button Default Value Issue**
   - File: `StakeholderOnboarding.cshtml` (Line 133-153)
   - Role radio buttons have no default selection
   - If user doesn't explicitly click a role, the form submits with empty Role

3. **Model Binding Issue**
   - The POST action returns to GET with TempData error but doesn't show what failed
   - Need to return the View with model to show validation errors

**Reproduction Steps:**
1. Login as Admin (Phone: any, Role: Admin, OTP: 123456)
2. Navigate to Admin Dashboard > Register Stakeholder
3. Fill in Phone, Full Name
4. Click "Register Stakeholder" without selecting a Role
5. Form redirects to same page with error "Please fill all required fields"

**Expected Behavior:**
- Form should show inline validation errors
- Role selection should be visually required (asterisk)
- One role should be pre-selected as default

**Workaround:**
- Ensure you select a Role before submitting the form
- Fill in all required fields including Phone, Full Name, and select a Role

**Fix Required:**
1. Add `[Required]` attributes to ViewModel
2. Set default radio button selection in view
3. Return View(model) instead of RedirectToAction on validation failure

---

#### FLAW-ADMIN-002: Admin User Not Pre-Seeded

| Attribute | Details |
|-----------|---------|
| **Severity** | MEDIUM |
| **Feature** | Authentication |
| **Location** | Database / Seed Data |
| **Status** | OPEN |

**Description:**
No pre-seeded Admin user exists in the database. Users must create an Admin account by logging in with any phone number and selecting "Admin" role.

**Root Cause:**
- `DummyDataSeeder.cs` does not seed any Admin users
- No database migration creates default Admin user
- System relies on on-the-fly user creation via OTP login

**Impact:**
- First-time setup requires manual Admin creation
- Testing documentation references non-existent test users
- Security concern: Anyone can create Admin account

**Reproduction Steps:**
1. Fresh database with no users
2. Try to login as Admin with documented test number 9999000001
3. OTP is sent (123456 in dev mode)
4. After OTP verification, a NEW Admin user is created

**Expected Behavior:**
- At least one Admin user should be pre-seeded
- Admin creation should require approval from existing Admin

**Workaround:**
- Login with any phone number + "Admin" role + OTP 123456
- This creates a new Admin user automatically

**Fix Required:**
1. Add Admin user seed in database migration or startup
2. Implement Admin approval workflow for new Admin creation

---

#### FLAW-ADMIN-003: Validation Errors Not Displayed

| Attribute | Details |
|-----------|---------|
| **Severity** | MEDIUM |
| **Feature** | Admin > Register Stakeholder |
| **Location** | `AdminController.cs` Line 600-604 |
| **Status** | OPEN |

**Description:**
When form validation fails, the controller redirects with TempData instead of returning the view with model state errors. This prevents users from seeing which fields failed validation.

**Root Cause:**
```csharp
// Current behavior (Line 600-604):
if (!ModelState.IsValid)
{
    TempData["Error"] = "Please fill all required fields";
    return RedirectToAction(nameof(StakeholderOnboarding));
}

// Should be:
if (!ModelState.IsValid)
{
    // Reload required data
    var stats = await _dashboardService.GetOnboardingStatsAsync(CancellationToken.None);
    var availableDPCMs = await _dashboardService.GetAvailableDPCMsAsync(CancellationToken.None);

    var viewModel = new StakeholderOnboardingViewModel
    {
        Stats = stats,
        AvailableDPCMs = availableDPCMs
    };

    return View(nameof(StakeholderOnboarding), viewModel);
}
```

**Impact:**
- Users don't know which field caused the error
- Poor user experience
- Debugging is difficult

---

#### FLAW-ADMIN-004: OTP Security Risk (Static OTP)

| Attribute | Details |
|-----------|---------|
| **Severity** | CRITICAL |
| **Feature** | Authentication |
| **Location** | OtpService |
| **Status** | KNOWN - DEV ONLY |

**Description:**
OTP is hardcoded as `123456` for all users in development environment.

**Impact:**
- Any user can access any account by entering 123456
- Security vulnerability if used in production
- Must be replaced with SMS gateway before deployment

**Note:** This is a known development limitation, not a bug.

---

### Testing Summary

| Flaw ID | Description | Severity | Status |
|---------|-------------|----------|--------|
| FLAW-ADMIN-001 | Stakeholder registration failing | HIGH | OPEN |
| FLAW-ADMIN-002 | Admin user not pre-seeded | MEDIUM | OPEN |
| FLAW-ADMIN-003 | Validation errors not displayed | MEDIUM | OPEN |
| FLAW-ADMIN-004 | Static OTP (dev only) | CRITICAL | KNOWN |

---

## Sign-off

| Role | Name | Date | Signature |
|------|------|------|-----------|
| QA Tester | | | |
| QA Lead | | | |

---

**Document End**
