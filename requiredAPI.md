# DeliveryDost API Documentation

## Overview
- **Base URL**: `/api/v1/`
- **Authentication**: JWT Bearer Token
- **Total Endpoints**: 120+
- **Total Controllers**: 16

---

## Table of Contents
1. [Authentication](#1-authentication---apiv1auth)
2. [Registration](#2-registration---apiv1registration)
3. [KYC](#3-kyc---apiv1kyc)
4. [Deliveries](#4-deliveries---apiv1deliveries)
5. [Service Area](#5-service-area---apiv1service-area)
6. [Complaints](#6-complaints---apiv1complaints)
7. [Ratings](#7-ratings---apiv1ratings)
8. [Referrals](#8-referrals---apiv1referrals)
9. [Donations](#9-donations---apiv1donations)
10. [Pricing](#10-pricing---apiv1pricing)
11. [Subscriptions](#11-subscriptions---apiv1subscriptions)
12. [Wallet](#12-wallet---apiv1wallet)
13. [Payments](#13-payments---apiv1payments)
14. [Settlements](#14-settlements---apiv1settlements)
15. [Admin](#15-admin---apiv1admin)
16. [DPCM](#16-dpcm---apiv1dpcm)

---

## 1. Authentication - `/api/v1/auth`

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| POST | `/api/v1/auth/otp/send` | Send OTP to phone number | No |
| POST | `/api/v1/auth/otp/verify` | Verify OTP and get tokens | No |
| POST | `/api/v1/auth/login` | Login with email/password | No |
| POST | `/api/v1/auth/refresh` | Refresh access token | No |
| POST | `/api/v1/auth/logout` | Logout user (revoke session) | Yes |
| GET | `/api/v1/auth/sessions` | Get all active sessions | Yes |
| DELETE | `/api/v1/auth/sessions/{sessionId}` | Revoke specific session | Yes |

### Request/Response Models

**POST `/auth/otp/send`**
```json
// Request
{ "phoneNumber": "+91XXXXXXXXXX" }

// Response
{ "success": true, "data": { "otpId": "guid", "expiresAt": "datetime" } }
```

**POST `/auth/otp/verify`**
```json
// Request
{ "otpId": "guid", "otp": "123456" }

// Response
{ "success": true, "data": { "accessToken": "jwt", "refreshToken": "token", "expiresIn": 3600 } }
```

**POST `/auth/login`**
```json
// Request
{ "email": "user@example.com", "password": "password123" }

// Response
{ "success": true, "data": { "accessToken": "jwt", "refreshToken": "token", "expiresIn": 3600 } }
```

---

## 2. Registration - `/api/v1/registration`

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| POST | `/api/v1/registration/dp/initiate` | Initiate DP registration | No |
| POST | `/api/v1/registration/dp/profile` | Complete DP profile | Yes |

### Request/Response Models

**POST `/registration/dp/initiate`**
```json
// Request
{ "phoneNumber": "+91XXXXXXXXXX", "referralCode": "ABC123" }

// Response
{ "success": true, "data": { "userId": "guid", "otpSent": true } }
```

**POST `/registration/dp/profile`**
```json
// Request
{
  "fullName": "John Doe",
  "email": "john@example.com",
  "dateOfBirth": "1990-01-15",
  "gender": "Male",
  "address": { "line1": "...", "city": "...", "state": "...", "pincode": "..." }
}
```

---

## 3. KYC - `/api/v1/kyc`

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| POST | `/api/v1/kyc/aadhaar/initiate` | Initiate Aadhaar verification | Yes |
| POST | `/api/v1/kyc/aadhaar/verify` | Complete Aadhaar verification | Yes |
| POST | `/api/v1/kyc/pan/verify` | Verify PAN | Yes |
| POST | `/api/v1/kyc/bank/verify` | Verify bank account | Yes |
| GET | `/api/v1/kyc/bank/{kycId}/status` | Get bank verification status | Yes |
| GET | `/api/v1/kyc/{userId}/status` | Get overall KYC status | Yes |

### Request/Response Models

**POST `/kyc/aadhaar/initiate`**
```json
// Request
{ "aadhaarNumber": "XXXXXXXXXXXX" }

// Response
{ "success": true, "data": { "verificationId": "guid", "digiLockerUrl": "url" } }
```

**POST `/kyc/pan/verify`**
```json
// Request
{ "panNumber": "ABCDE1234F", "nameAsPerPan": "John Doe" }
```

**POST `/kyc/bank/verify`**
```json
// Request
{
  "accountNumber": "1234567890",
  "ifscCode": "SBIN0001234",
  "accountHolderName": "John Doe"
}
```

---

## 4. Deliveries - `/api/v1/deliveries`

| Method | Endpoint | Description | Auth | Roles |
|--------|----------|-------------|------|-------|
| POST | `/api/v1/deliveries` | Create new delivery | Yes | All |
| GET | `/api/v1/deliveries` | Get deliveries list | Yes | All |
| GET | `/api/v1/deliveries/{deliveryId}` | Get delivery details | Yes | All |
| POST | `/api/v1/deliveries/{deliveryId}/match` | Trigger DP matching | Yes | All |
| POST | `/api/v1/deliveries/{deliveryId}/accept` | Accept delivery | Yes | DP |
| POST | `/api/v1/deliveries/{deliveryId}/reject` | Reject delivery | Yes | DP |
| POST | `/api/v1/deliveries/{deliveryId}/cancel` | Cancel delivery | Yes | All |
| GET | `/api/v1/deliveries/pending` | Get pending deliveries | Yes | DP |
| PUT | `/api/v1/deliveries/availability` | Update DP availability | Yes | DP |
| GET | `/api/v1/deliveries/availability` | Get DP availability | Yes | DP |
| PATCH | `/api/v1/deliveries/{deliveryId}/status` | Update delivery status | Yes | All |
| GET | `/api/v1/deliveries/{deliveryId}/state` | Get delivery state info | Yes | All |
| POST | `/api/v1/deliveries/{deliveryId}/pickup` | Mark as picked up | Yes | DP |
| POST | `/api/v1/deliveries/{deliveryId}/transit` | Mark as in transit | Yes | DP |
| POST | `/api/v1/deliveries/{deliveryId}/deliver` | Mark as delivered | Yes | DP |
| POST | `/api/v1/deliveries/{deliveryId}/close` | Close delivery order | Yes | All |
| GET | `/api/v1/deliveries/{deliveryId}/pod` | Get Proof of Delivery | Yes | All |
| POST | `/api/v1/deliveries/{deliveryId}/otp/send` | Send delivery OTP | Yes | DP |
| POST | `/api/v1/deliveries/{deliveryId}/otp/verify` | Verify delivery OTP | Yes | DP |

### Request/Response Models

**POST `/deliveries`**
```json
// Request
{
  "pickupAddress": {
    "line1": "123 Street",
    "city": "Delhi",
    "state": "Delhi",
    "pincode": "110001",
    "latitude": 28.6139,
    "longitude": 77.2090
  },
  "dropAddress": {
    "line1": "456 Avenue",
    "city": "Delhi",
    "state": "Delhi",
    "pincode": "110002",
    "latitude": 28.6200,
    "longitude": 77.2100
  },
  "packageDetails": {
    "weight": 2.5,
    "description": "Electronics",
    "value": 5000
  },
  "recipientName": "Jane Doe",
  "recipientPhone": "+91XXXXXXXXXX",
  "scheduledPickupTime": "2024-01-15T10:00:00Z"
}
```

**POST `/deliveries/{deliveryId}/pickup`**
```json
// Request
{
  "pickupPhotoUrl": "https://...",
  "remarks": "Package collected successfully"
}
```

**POST `/deliveries/{deliveryId}/deliver`**
```json
// Request
{
  "deliveryPhotoUrl": "https://...",
  "recipientSignatureUrl": "https://...",
  "otp": "123456",
  "remarks": "Delivered to recipient"
}
```

---

## 5. Service Area - `/api/v1/service-area`

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| POST | `/api/v1/service-area` | Set service area | Yes |
| POST | `/api/v1/service-area/match` | Find eligible DPs | Yes |
| GET | `/api/v1/service-area/{dpId?}` | Get service area details | Yes |
| POST | `/api/v1/service-area/check-coverage` | Check point coverage | Yes |
| DELETE | `/api/v1/service-area/{serviceAreaId}` | Deactivate service area | Yes |
| GET | `/api/v1/service-area/distance` | Calculate distance | No |

### Request/Response Models

**POST `/service-area`**
```json
// Request
{
  "centerLatitude": 28.6139,
  "centerLongitude": 77.2090,
  "radiusKm": 5.0,
  "areaName": "Central Delhi"
}
```

**POST `/service-area/match`**
```json
// Request
{
  "pickupLatitude": 28.6139,
  "pickupLongitude": 77.2090,
  "dropLatitude": 28.6200,
  "dropLongitude": 77.2100
}

// Response
{
  "success": true,
  "data": {
    "eligibleDPs": [
      { "dpId": "guid", "name": "DP Name", "rating": 4.5, "distanceKm": 2.3 }
    ]
  }
}
```

**GET `/service-area/distance?lat1=28.6&lng1=77.2&lat2=28.7&lng2=77.3`**
```json
// Response
{
  "from": { "lat": 28.6, "lng": 77.2 },
  "to": { "lat": 28.7, "lng": 77.3 },
  "distanceKm": 15.2,
  "distanceM": 15200
}
```

---

## 6. Complaints - `/api/v1/complaints`

| Method | Endpoint | Description | Auth | Roles |
|--------|----------|-------------|------|-------|
| POST | `/api/v1/complaints` | Create complaint | Yes | All |
| GET | `/api/v1/complaints` | Get complaints list | Yes | All |
| GET | `/api/v1/complaints/{complaintId}` | Get complaint by ID | Yes | All |
| GET | `/api/v1/complaints/number/{complaintNumber}` | Get by complaint number | Yes | All |
| GET | `/api/v1/complaints/my` | Get my complaints | Yes | All |
| POST | `/api/v1/complaints/{complaintId}/evidence` | Add evidence | Yes | All |
| POST | `/api/v1/complaints/{complaintId}/comments` | Add comment | Yes | All |
| POST | `/api/v1/complaints/{complaintId}/assign` | Assign to inspector | Yes | SA, DPCM, INSPECTOR |
| PATCH | `/api/v1/complaints/{complaintId}/status` | Update status | Yes | SA, DPCM, INSPECTOR |
| PATCH | `/api/v1/complaints/{complaintId}/severity` | Update severity | Yes | SA, DPCM, INSPECTOR |
| POST | `/api/v1/complaints/{complaintId}/resolve` | Resolve complaint | Yes | SA, DPCM, INSPECTOR |
| POST | `/api/v1/complaints/{complaintId}/close` | Close complaint | Yes | SA, DPCM, INSPECTOR |
| POST | `/api/v1/complaints/{complaintId}/reject` | Reject complaint | Yes | SA, DPCM, INSPECTOR |
| GET | `/api/v1/complaints/stats` | Get statistics | Yes | SA, DPCM, INSPECTOR |
| GET | `/api/v1/complaints/inspectors` | Get available inspectors | Yes | SA, DPCM |
| POST | `/api/v1/complaints/inspectors` | Create inspector | Yes | SA |
| GET | `/api/v1/complaints/inspectors/{inspectorId}` | Get inspector details | Yes | SA, DPCM |

### Request/Response Models

**POST `/complaints`**
```json
// Request
{
  "deliveryId": "guid",
  "subject": "Damaged Package",
  "description": "Package was received in damaged condition",
  "category": "DAMAGE",
  "severity": "MEDIUM"
}
```

**POST `/complaints/{complaintId}/resolve`**
```json
// Request
{
  "resolution": "Refund processed for damaged item",
  "compensationAmount": 500
}
```

---

## 7. Ratings - `/api/v1/ratings`

| Method | Endpoint | Description | Auth | Roles |
|--------|----------|-------------|------|-------|
| POST | `/api/v1/ratings` | Submit rating | Yes | All |
| GET | `/api/v1/ratings/summary/{targetId}` | Get rating summary | Yes | All |
| GET | `/api/v1/ratings/{targetId}` | Get ratings list | Yes | All |
| GET | `/api/v1/ratings/behavior-index` | Get my behavior index | Yes | All |
| GET | `/api/v1/ratings/behavior-index/{userId}` | Get user behavior index | Yes | All |
| GET | `/api/v1/ratings/check/{deliveryId}/{targetId}` | Check if rated | Yes | All |
| POST | `/api/v1/ratings/behavior-index/{userId}/recalculate` | Recalculate index | Yes | SA, DPCM |

### Request/Response Models

**POST `/ratings`**
```json
// Request
{
  "deliveryId": "guid",
  "targetId": "guid",
  "targetType": "DP",
  "rating": 5,
  "comment": "Excellent service!",
  "tags": ["ON_TIME", "POLITE", "CAREFUL_HANDLING"]
}
```

**GET `/ratings/summary/{targetId}`**
```json
// Response
{
  "averageRating": 4.5,
  "totalRatings": 150,
  "ratingDistribution": { "5": 80, "4": 45, "3": 15, "2": 7, "1": 3 }
}
```

---

## 8. Referrals - `/api/v1/referrals`

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/api/v1/referrals/my-code` | Get/create referral code | Yes |
| POST | `/api/v1/referrals/apply` | Apply referral code | Yes |
| GET | `/api/v1/referrals/stats` | Get referral statistics | Yes |

### Request/Response Models

**POST `/referrals/apply`**
```json
// Request
{ "referralCode": "ABC123XYZ" }
```

**GET `/referrals/stats`**
```json
// Response
{
  "totalReferrals": 15,
  "successfulReferrals": 12,
  "pendingReferrals": 3,
  "totalEarnings": 1200
}
```

---

## 9. Donations - `/api/v1/donations`

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/api/v1/donations/charities` | Get available charities | No |
| POST | `/api/v1/donations` | Make a donation | Yes |
| GET | `/api/v1/donations/stats` | Get donation statistics | Yes |
| GET | `/api/v1/donations/preferences` | Get donation preferences | Yes |
| PUT | `/api/v1/donations/preferences` | Update preferences | Yes |

### Request/Response Models

**POST `/donations`**
```json
// Request
{
  "charityId": "guid",
  "amount": 100,
  "isRecurring": false
}
```

---

## 10. Pricing - `/api/v1/pricing`

| Method | Endpoint | Description | Auth | Roles |
|--------|----------|-------------|------|-------|
| POST | `/api/v1/pricing/calculate` | Calculate delivery price | Yes | All |
| GET | `/api/v1/pricing/dp/{dpId}` | Get DP pricing config | Yes | All |
| PATCH | `/api/v1/pricing/dp/{dpId}` | Update DP pricing | Yes | Owner/Admin |
| PATCH | `/api/v1/pricing/platform/fees` | Update platform fees | Yes | Admin |
| POST | `/api/v1/pricing/commission` | Calculate commission | Yes | All |
| POST | `/api/v1/pricing/dp/{dpId}/initialize` | Initialize DP pricing | Yes | All |

### Request/Response Models

**POST `/pricing/calculate`**
```json
// Request
{
  "pickupLatitude": 28.6139,
  "pickupLongitude": 77.2090,
  "dropLatitude": 28.6200,
  "dropLongitude": 77.2100,
  "weight": 2.5,
  "packageValue": 5000
}

// Response
{
  "distanceKm": 5.2,
  "basePrice": 50,
  "distanceCharge": 52,
  "weightCharge": 25,
  "platformFee": 12.70,
  "gst": 25.15,
  "totalPrice": 164.85
}
```

---

## 11. Subscriptions - `/api/v1/subscriptions`

| Method | Endpoint | Description | Auth | Roles |
|--------|----------|-------------|------|-------|
| GET | `/api/v1/subscriptions/plans` | Get subscription plans | No | All |
| GET | `/api/v1/subscriptions/plans/{planId}` | Get plan details | No | All |
| GET | `/api/v1/subscriptions/my` | Get my subscription | Yes | All |
| POST | `/api/v1/subscriptions` | Subscribe to plan | Yes | All |
| POST | `/api/v1/subscriptions/cancel` | Cancel subscription | Yes | All |
| PUT | `/api/v1/subscriptions/auto-renew` | Toggle auto-renewal | Yes | All |
| GET | `/api/v1/subscriptions/invoices` | Get invoices | Yes | All |
| GET | `/api/v1/subscriptions/invoices/{invoiceId}` | Get invoice details | Yes | All |
| POST | `/api/v1/subscriptions/promo/validate` | Validate promo code | Yes | All |
| GET | `/api/v1/subscriptions/promo` | Get promo codes | Yes | SA |
| POST | `/api/v1/subscriptions/promo` | Create promo code | Yes | SA |

### Request/Response Models

**POST `/subscriptions`**
```json
// Request
{
  "planId": "guid",
  "promoCode": "SAVE20",
  "paymentMethod": "WALLET"
}
```

---

## 12. Wallet - `/api/v1/wallet`

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/api/v1/wallet` | Get wallet details | Yes |
| GET | `/api/v1/wallet/transactions` | Get transactions | Yes |
| POST | `/api/v1/wallet/recharge` | Recharge wallet | Yes |
| POST | `/api/v1/wallet/confirm-payment` | Confirm payment | No |
| GET | `/api/v1/wallet/earnings` | Get earnings (for DPs) | Yes |

### Request/Response Models

**GET `/wallet`**
```json
// Response
{
  "walletId": "guid",
  "balance": 5000.00,
  "currency": "INR",
  "lastUpdated": "2024-01-15T10:00:00Z"
}
```

**POST `/wallet/recharge`**
```json
// Request
{
  "amount": 1000,
  "paymentGateway": "RAZORPAY"
}

// Response
{
  "orderId": "order_xyz",
  "paymentUrl": "https://razorpay.com/...",
  "amount": 1000
}
```

---

## 13. Payments - `/api/v1/payments`

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| POST | `/api/v1/payments/delivery` | Initiate delivery payment | Yes |

### Request/Response Models

**POST `/payments/delivery`**
```json
// Request
{
  "deliveryId": "guid",
  "paymentMethod": "WALLET"
}
```

---

## 14. Settlements - `/api/v1/settlements`

| Method | Endpoint | Description | Auth | Roles |
|--------|----------|-------------|------|-------|
| GET | `/api/v1/settlements` | Get settlements | Yes | All |
| GET | `/api/v1/settlements/{settlementId}` | Get settlement details | Yes | All |
| POST | `/api/v1/settlements` | Create settlement | Yes | SA, DPCM |
| POST | `/api/v1/settlements/{settlementId}/process` | Process settlement | Yes | SA |

---

## 15. Admin - `/api/v1/admin`

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/api/v1/admin/dashboard` | Get admin dashboard | Yes |
| GET | `/api/v1/admin/stats/platform` | Get platform stats | Yes |
| GET | `/api/v1/admin/stats/revenue` | Get revenue stats | Yes |
| POST | `/api/v1/admin/reports` | Generate report | Yes |
| GET | `/api/v1/admin/users` | Get users list | Yes |
| GET | `/api/v1/admin/users/{userId}` | Get user details | Yes |
| PUT | `/api/v1/admin/users/{userId}/status` | Update user status | Yes |
| GET | `/api/v1/admin/kyc` | Get KYC requests | Yes |
| POST | `/api/v1/admin/kyc/{kycId}/approve` | Approve KYC | Yes |
| POST | `/api/v1/admin/kyc/{kycId}/reject` | Reject KYC | Yes |
| GET | `/api/v1/admin/audit-logs` | Get audit logs | Yes |
| GET | `/api/v1/admin/config` | Get system config | Yes |
| PUT | `/api/v1/admin/config` | Update system config | Yes |

---

## 16. DPCM - `/api/v1/dpcm`

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/api/v1/dpcm/dashboard` | Get DPCM dashboard | Yes |
| GET | `/api/v1/dpcm/partners` | Get managed DPs | Yes |
| PUT | `/api/v1/dpcm/partners/{dpId}/status` | Update DP status | Yes |
| GET | `/api/v1/dpcm/deliveries` | Get deliveries | Yes |
| GET | `/api/v1/dpcm/commission` | Get commission config | Yes |
| PUT | `/api/v1/dpcm/commission` | Update commission | Yes |
| GET | `/api/v1/dpcm/settlements` | Get settlements | Yes |
| POST | `/api/v1/dpcm/settlements/request` | Request settlement | Yes |

---

## Role-Based Access Summary

| Role | Code | Description | Primary Access |
|------|------|-------------|----------------|
| Super Admin | SA | Full platform control | Admin, KYC, Settlements, Users, Config |
| DPCM | DPCM | DP Center Manager | Partners, Deliveries, Commission, Complaints |
| Delivery Partner | DP | Delivery executor | Deliveries, Availability, Wallet, Service Area |
| E-commerce Client | EC | Service requester | Deliveries, Pricing, Ratings, Wallet |
| Inspector | INSPECTOR | Complaint handler | Complaints management |

---

## Authentication Headers

All authenticated endpoints require:
```
Authorization: Bearer <access_token>
Content-Type: application/json
```

---

## Common Response Format

```json
{
  "success": true,
  "data": { ... },
  "message": "Operation successful",
  "errors": []
}
```

### Error Response
```json
{
  "success": false,
  "data": null,
  "message": "Error description",
  "errors": [
    { "field": "email", "message": "Invalid email format" }
  ]
}
```

---

## HTTP Status Codes

| Code | Description |
|------|-------------|
| 200 | Success |
| 201 | Created |
| 400 | Bad Request |
| 401 | Unauthorized |
| 403 | Forbidden |
| 404 | Not Found |
| 422 | Validation Error |
| 500 | Internal Server Error |

---

## Delivery Status Flow

```
CREATED → MATCHED → ACCEPTED → PICKED_UP → IN_TRANSIT → DELIVERED → CLOSED
                  ↘ REJECTED
         ↘ CANCELLED
```

---

## Summary

- **Total Controllers**: 16
- **Total Endpoints**: 120+
- **Public Endpoints**: 5 (auth, charities, plans, distance)
- **Admin-Only**: 13 endpoints
- **DPCM-Specific**: 8 endpoints
- **DP-Specific**: 10 endpoints

---

*Generated on: December 2024*
*Project: DeliveryDost*
