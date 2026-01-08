-- =====================================================
-- DELIVERYDOST STORED PROCEDURES - FINANCIAL REPORTS
-- =====================================================
-- Version: 1.0
-- Date: 2025-12-23
-- Purpose: Financial reporting and analytics stored procedures
-- =====================================================

USE DeliveryDost_Dev;
GO

SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

-- =====================================================
-- PROCEDURE: Get Platform Revenue Summary
-- Comprehensive revenue report for admin
-- =====================================================

IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'usp_Report_PlatformRevenue')
    DROP PROCEDURE usp_Report_PlatformRevenue;
GO

CREATE PROCEDURE usp_Report_PlatformRevenue
    @FromDate DATE = NULL,
    @ToDate DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- Default to last 30 days if no dates provided
    IF @FromDate IS NULL SET @FromDate = DATEADD(DAY, -30, CAST(GETUTCDATE() AS DATE));
    IF @ToDate IS NULL SET @ToDate = CAST(GETUTCDATE() AS DATE);

    -- Summary Statistics
    SELECT
        -- Revenue from Deliveries
        (SELECT ISNULL(SUM(FinalPrice), 0) FROM Deliveries
         WHERE Status = 'DELIVERED' AND CompletedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)) AS DeliveryRevenue,

        -- Platform Fees Collected
        (SELECT ISNULL(SUM(PlatformFee), 0) FROM CommissionRecords
         WHERE CreatedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)) AS PlatformFees,

        -- DPCM Commissions Paid
        (SELECT ISNULL(SUM(DPCMCommission), 0) FROM CommissionRecords
         WHERE CreatedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)) AS DPCMCommissions,

        -- DP Earnings (Net after commissions)
        (SELECT ISNULL(SUM(DPEarnings), 0) FROM CommissionRecords
         WHERE CreatedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)) AS DPEarnings,

        -- Wallet Top-ups
        (SELECT ISNULL(SUM(Amount), 0) FROM WalletTransactions
         WHERE TransactionType = 'CREDIT' AND ReferenceType = 'TOPUP'
         AND CreatedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)) AS WalletTopups,

        -- Wallet Withdrawals
        (SELECT ISNULL(SUM(Amount), 0) FROM WalletTransactions
         WHERE TransactionType = 'DEBIT' AND ReferenceType = 'WITHDRAWAL'
         AND CreatedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)) AS WalletWithdrawals,

        -- Settlements Processed
        (SELECT ISNULL(SUM(NetAmount), 0) FROM Settlements
         WHERE Status = 'COMPLETED' AND ProcessedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)) AS SettlementsProcessed,

        -- Subscription Revenue
        (SELECT ISNULL(SUM(Amount), 0) FROM Payments
         WHERE Status = 'COMPLETED' AND PaymentFor = 'SUBSCRIPTION'
         AND CreatedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)) AS SubscriptionRevenue,

        -- Delivery Count
        (SELECT COUNT(*) FROM Deliveries
         WHERE Status = 'DELIVERED' AND CompletedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)) AS DeliveryCount;
END
GO

PRINT 'Created usp_Report_PlatformRevenue';

-- =====================================================
-- PROCEDURE: Get Daily Revenue Report
-- Daily breakdown of revenue
-- =====================================================

IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'usp_Report_DailyRevenue')
    DROP PROCEDURE usp_Report_DailyRevenue;
GO

CREATE PROCEDURE usp_Report_DailyRevenue
    @FromDate DATE = NULL,
    @ToDate DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @FromDate IS NULL SET @FromDate = DATEADD(DAY, -30, CAST(GETUTCDATE() AS DATE));
    IF @ToDate IS NULL SET @ToDate = CAST(GETUTCDATE() AS DATE);

    ;WITH DateRange AS (
        SELECT @FromDate AS ReportDate
        UNION ALL
        SELECT DATEADD(DAY, 1, ReportDate)
        FROM DateRange
        WHERE ReportDate < @ToDate
    )
    SELECT
        dr.ReportDate AS [Date],
        ISNULL(del.DeliveryRevenue, 0) AS DeliveryRevenue,
        ISNULL(del.DeliveryCount, 0) AS DeliveryCount,
        ISNULL(c.PlatformFees, 0) AS PlatformFees,
        ISNULL(c.DPCMCommissions, 0) AS DPCMCommissions,
        ISNULL(wt.Topups, 0) AS WalletTopups,
        ISNULL(sub.SubscriptionRevenue, 0) AS SubscriptionRevenue
    FROM DateRange dr
    LEFT JOIN (
        SELECT
            CAST(CompletedAt AS DATE) AS DeliveryDate,
            SUM(FinalPrice) AS DeliveryRevenue,
            COUNT(*) AS DeliveryCount
        FROM Deliveries
        WHERE Status = 'DELIVERED' AND CompletedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)
        GROUP BY CAST(CompletedAt AS DATE)
    ) del ON dr.ReportDate = del.DeliveryDate
    LEFT JOIN (
        SELECT
            CAST(CreatedAt AS DATE) AS CommissionDate,
            SUM(PlatformFee) AS PlatformFees,
            SUM(DPCMCommission) AS DPCMCommissions
        FROM CommissionRecords
        WHERE CreatedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)
        GROUP BY CAST(CreatedAt AS DATE)
    ) c ON dr.ReportDate = c.CommissionDate
    LEFT JOIN (
        SELECT
            CAST(CreatedAt AS DATE) AS TopupDate,
            SUM(Amount) AS Topups
        FROM WalletTransactions
        WHERE TransactionType = 'CREDIT' AND ReferenceType = 'TOPUP'
        AND CreatedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)
        GROUP BY CAST(CreatedAt AS DATE)
    ) wt ON dr.ReportDate = wt.TopupDate
    LEFT JOIN (
        SELECT
            CAST(CreatedAt AS DATE) AS SubDate,
            SUM(Amount) AS SubscriptionRevenue
        FROM Payments
        WHERE Status = 'COMPLETED' AND PaymentFor = 'SUBSCRIPTION'
        AND CreatedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)
        GROUP BY CAST(CreatedAt AS DATE)
    ) sub ON dr.ReportDate = sub.SubDate
    ORDER BY dr.ReportDate
    OPTION (MAXRECURSION 365);
END
GO

PRINT 'Created usp_Report_DailyRevenue';

-- =====================================================
-- PROCEDURE: Get Monthly Revenue Report
-- Monthly breakdown of revenue
-- =====================================================

IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'usp_Report_MonthlyRevenue')
    DROP PROCEDURE usp_Report_MonthlyRevenue;
GO

CREATE PROCEDURE usp_Report_MonthlyRevenue
    @Months INT = 12
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH Months AS (
        SELECT 0 AS MonthOffset, DATEFROMPARTS(YEAR(GETUTCDATE()), MONTH(GETUTCDATE()), 1) AS MonthStart
        UNION ALL
        SELECT MonthOffset + 1, DATEADD(MONTH, -1, MonthStart)
        FROM Months
        WHERE MonthOffset < @Months - 1
    )
    SELECT
        m.MonthStart AS [Month],
        FORMAT(m.MonthStart, 'MMM yyyy') AS MonthName,
        ISNULL(del.DeliveryRevenue, 0) AS DeliveryRevenue,
        ISNULL(del.DeliveryCount, 0) AS DeliveryCount,
        ISNULL(c.PlatformFees, 0) AS PlatformFees,
        ISNULL(c.DPCMCommissions, 0) AS DPCMCommissions,
        ISNULL(wt.Topups, 0) AS WalletTopups,
        ISNULL(sub.SubscriptionRevenue, 0) AS SubscriptionRevenue,
        ISNULL(u.NewUsers, 0) AS NewUsers
    FROM Months m
    LEFT JOIN (
        SELECT
            DATEFROMPARTS(YEAR(CompletedAt), MONTH(CompletedAt), 1) AS DeliveryMonth,
            SUM(FinalPrice) AS DeliveryRevenue,
            COUNT(*) AS DeliveryCount
        FROM Deliveries
        WHERE Status = 'DELIVERED'
        GROUP BY DATEFROMPARTS(YEAR(CompletedAt), MONTH(CompletedAt), 1)
    ) del ON m.MonthStart = del.DeliveryMonth
    LEFT JOIN (
        SELECT
            DATEFROMPARTS(YEAR(CreatedAt), MONTH(CreatedAt), 1) AS CommissionMonth,
            SUM(PlatformFee) AS PlatformFees,
            SUM(DPCMCommission) AS DPCMCommissions
        FROM CommissionRecords
        GROUP BY DATEFROMPARTS(YEAR(CreatedAt), MONTH(CreatedAt), 1)
    ) c ON m.MonthStart = c.CommissionMonth
    LEFT JOIN (
        SELECT
            DATEFROMPARTS(YEAR(CreatedAt), MONTH(CreatedAt), 1) AS TopupMonth,
            SUM(Amount) AS Topups
        FROM WalletTransactions
        WHERE TransactionType = 'CREDIT' AND ReferenceType = 'TOPUP'
        GROUP BY DATEFROMPARTS(YEAR(CreatedAt), MONTH(CreatedAt), 1)
    ) wt ON m.MonthStart = wt.TopupMonth
    LEFT JOIN (
        SELECT
            DATEFROMPARTS(YEAR(CreatedAt), MONTH(CreatedAt), 1) AS SubMonth,
            SUM(Amount) AS SubscriptionRevenue
        FROM Payments
        WHERE Status = 'COMPLETED' AND PaymentFor = 'SUBSCRIPTION'
        GROUP BY DATEFROMPARTS(YEAR(CreatedAt), MONTH(CreatedAt), 1)
    ) sub ON m.MonthStart = sub.SubMonth
    LEFT JOIN (
        SELECT
            DATEFROMPARTS(YEAR(CreatedAt), MONTH(CreatedAt), 1) AS UserMonth,
            COUNT(*) AS NewUsers
        FROM Users
        GROUP BY DATEFROMPARTS(YEAR(CreatedAt), MONTH(CreatedAt), 1)
    ) u ON m.MonthStart = u.UserMonth
    ORDER BY m.MonthStart
    OPTION (MAXRECURSION 100);
END
GO

PRINT 'Created usp_Report_MonthlyRevenue';

-- =====================================================
-- PROCEDURE: Get DPCM Commission Report
-- Detailed commission report for a DPCM
-- =====================================================

IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'usp_Report_DPCMCommissions')
    DROP PROCEDURE usp_Report_DPCMCommissions;
GO

CREATE PROCEDURE usp_Report_DPCMCommissions
    @DPCMUserId UNIQUEIDENTIFIER,
    @FromDate DATE = NULL,
    @ToDate DATE = NULL,
    @PageNumber INT = 1,
    @PageSize INT = 20
AS
BEGIN
    SET NOCOUNT ON;

    IF @FromDate IS NULL SET @FromDate = DATEFROMPARTS(YEAR(GETUTCDATE()), MONTH(GETUTCDATE()), 1);
    IF @ToDate IS NULL SET @ToDate = CAST(GETUTCDATE() AS DATE);

    -- Summary
    SELECT
        ISNULL(SUM(DPCMCommission), 0) AS TotalCommission,
        COUNT(*) AS TransactionCount,
        ISNULL(AVG(DPCMCommission), 0) AS AvgCommission,
        ISNULL(MAX(DPCMCommission), 0) AS MaxCommission
    FROM CommissionRecords
    WHERE DPCMId = @DPCMUserId
        AND CreatedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate);

    -- Detail Records
    SELECT
        cr.Id,
        cr.DeliveryId,
        d.TrackingCode,
        cr.DeliveryPrice,
        cr.DPCMCommission,
        cr.PlatformFee,
        cr.DPEarnings,
        dp.FullName AS DPName,
        cr.CreatedAt
    FROM CommissionRecords cr
    INNER JOIN Deliveries d ON d.Id = cr.DeliveryId
    LEFT JOIN DeliveryPartnerProfiles dp ON dp.UserId = d.AssignedDPId
    WHERE cr.DPCMId = @DPCMUserId
        AND cr.CreatedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)
    ORDER BY cr.CreatedAt DESC
    OFFSET (@PageNumber - 1) * @PageSize ROWS
    FETCH NEXT @PageSize ROWS ONLY;

    -- Total Count
    SELECT COUNT(*) AS TotalCount
    FROM CommissionRecords
    WHERE DPCMId = @DPCMUserId
        AND CreatedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate);
END
GO

PRINT 'Created usp_Report_DPCMCommissions';

-- =====================================================
-- PROCEDURE: Get DP Earnings Report
-- Detailed earnings report for a DP
-- =====================================================

IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'usp_Report_DPEarnings')
    DROP PROCEDURE usp_Report_DPEarnings;
GO

CREATE PROCEDURE usp_Report_DPEarnings
    @DPUserId UNIQUEIDENTIFIER,
    @FromDate DATE = NULL,
    @ToDate DATE = NULL,
    @PageNumber INT = 1,
    @PageSize INT = 20
AS
BEGIN
    SET NOCOUNT ON;

    IF @FromDate IS NULL SET @FromDate = DATEFROMPARTS(YEAR(GETUTCDATE()), MONTH(GETUTCDATE()), 1);
    IF @ToDate IS NULL SET @ToDate = CAST(GETUTCDATE() AS DATE);

    -- Summary
    SELECT
        (SELECT COUNT(*) FROM Deliveries
         WHERE AssignedDPId = @DPUserId AND Status = 'DELIVERED'
         AND CompletedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)) AS TotalDeliveries,

        (SELECT ISNULL(SUM(DPEarnings), 0) FROM CommissionRecords cr
         INNER JOIN Deliveries d ON d.Id = cr.DeliveryId
         WHERE d.AssignedDPId = @DPUserId
         AND cr.CreatedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)) AS TotalEarnings,

        (SELECT ISNULL(SUM(FinalPrice), 0) FROM Deliveries
         WHERE AssignedDPId = @DPUserId AND Status = 'DELIVERED'
         AND CompletedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)) AS TotalDeliveryValue,

        (SELECT ISNULL(AVG(FinalPrice), 0) FROM Deliveries
         WHERE AssignedDPId = @DPUserId AND Status = 'DELIVERED'
         AND CompletedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)) AS AvgDeliveryValue;

    -- Delivery Detail
    SELECT
        d.Id AS DeliveryId,
        d.TrackingCode,
        d.DropAddress,
        d.FinalPrice AS DeliveryPrice,
        ISNULL(cr.DPEarnings, d.FinalPrice) AS Earnings,
        ISNULL(cr.PlatformFee, 0) AS PlatformFee,
        ISNULL(cr.DPCMCommission, 0) AS DPCMCommission,
        d.CompletedAt,
        r.Name AS RequesterName
    FROM Deliveries d
    LEFT JOIN CommissionRecords cr ON cr.DeliveryId = d.Id
    LEFT JOIN Users r ON r.Id = d.RequesterId
    WHERE d.AssignedDPId = @DPUserId
        AND d.Status = 'DELIVERED'
        AND d.CompletedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)
    ORDER BY d.CompletedAt DESC
    OFFSET (@PageNumber - 1) * @PageSize ROWS
    FETCH NEXT @PageSize ROWS ONLY;

    -- Total Count
    SELECT COUNT(*) AS TotalCount
    FROM Deliveries
    WHERE AssignedDPId = @DPUserId
        AND Status = 'DELIVERED'
        AND CompletedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate);
END
GO

PRINT 'Created usp_Report_DPEarnings';

-- =====================================================
-- PROCEDURE: Get Settlement Report
-- Settlement history and pending settlements
-- =====================================================

IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'usp_Report_Settlements')
    DROP PROCEDURE usp_Report_Settlements;
GO

CREATE PROCEDURE usp_Report_Settlements
    @UserId UNIQUEIDENTIFIER = NULL, -- NULL for admin (all settlements)
    @Status NVARCHAR(20) = NULL, -- 'PENDING', 'COMPLETED', 'FAILED', NULL for all
    @FromDate DATE = NULL,
    @ToDate DATE = NULL,
    @PageNumber INT = 1,
    @PageSize INT = 20
AS
BEGIN
    SET NOCOUNT ON;

    IF @FromDate IS NULL SET @FromDate = DATEADD(DAY, -90, CAST(GETUTCDATE() AS DATE));
    IF @ToDate IS NULL SET @ToDate = CAST(GETUTCDATE() AS DATE);

    -- Summary
    SELECT
        (SELECT COUNT(*) FROM Settlements
         WHERE (@UserId IS NULL OR BeneficiaryId = @UserId)
         AND (@Status IS NULL OR Status = @Status)
         AND CreatedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)) AS TotalCount,

        (SELECT ISNULL(SUM(GrossAmount), 0) FROM Settlements
         WHERE (@UserId IS NULL OR BeneficiaryId = @UserId)
         AND Status = 'COMPLETED'
         AND CreatedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)) AS TotalSettled,

        (SELECT ISNULL(SUM(NetAmount), 0) FROM Settlements
         WHERE (@UserId IS NULL OR BeneficiaryId = @UserId)
         AND Status = 'PENDING'
         AND CreatedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)) AS PendingAmount;

    -- Detail Records
    SELECT
        s.Id,
        s.BeneficiaryId,
        u.Phone AS BeneficiaryPhone,
        u.Role AS BeneficiaryRole,
        dp.FullName AS BeneficiaryName,
        s.SettlementType,
        s.GrossAmount,
        s.TDSAmount,
        s.PlatformCharges,
        s.NetAmount,
        s.Status,
        s.PaymentMode,
        s.TransactionReference,
        s.FailureReason,
        s.CreatedAt,
        s.ProcessedAt
    FROM Settlements s
    INNER JOIN Users u ON u.Id = s.BeneficiaryId
    LEFT JOIN DeliveryPartnerProfiles dp ON dp.UserId = s.BeneficiaryId
    WHERE (@UserId IS NULL OR s.BeneficiaryId = @UserId)
        AND (@Status IS NULL OR s.Status = @Status)
        AND s.CreatedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)
    ORDER BY s.CreatedAt DESC
    OFFSET (@PageNumber - 1) * @PageSize ROWS
    FETCH NEXT @PageSize ROWS ONLY;

    -- Total Count
    SELECT COUNT(*) AS TotalCount
    FROM Settlements
    WHERE (@UserId IS NULL OR BeneficiaryId = @UserId)
        AND (@Status IS NULL OR Status = @Status)
        AND CreatedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate);
END
GO

PRINT 'Created usp_Report_Settlements';

-- =====================================================
-- PROCEDURE: Get Wallet Transaction Report
-- Wallet transaction history
-- =====================================================

IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'usp_Report_WalletTransactions')
    DROP PROCEDURE usp_Report_WalletTransactions;
GO

CREATE PROCEDURE usp_Report_WalletTransactions
    @UserId UNIQUEIDENTIFIER,
    @TransactionType NVARCHAR(20) = NULL, -- 'CREDIT', 'DEBIT', NULL for all
    @FromDate DATE = NULL,
    @ToDate DATE = NULL,
    @PageNumber INT = 1,
    @PageSize INT = 20
AS
BEGIN
    SET NOCOUNT ON;

    IF @FromDate IS NULL SET @FromDate = DATEADD(DAY, -30, CAST(GETUTCDATE() AS DATE));
    IF @ToDate IS NULL SET @ToDate = CAST(GETUTCDATE() AS DATE);

    -- Summary
    SELECT
        (SELECT ISNULL(Balance, 0) FROM Wallets WHERE UserId = @UserId) AS CurrentBalance,
        (SELECT ISNULL(SUM(Amount), 0) FROM WalletTransactions
         WHERE UserId = @UserId AND TransactionType = 'CREDIT'
         AND CreatedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)) AS TotalCredits,
        (SELECT ISNULL(SUM(Amount), 0) FROM WalletTransactions
         WHERE UserId = @UserId AND TransactionType = 'DEBIT'
         AND CreatedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)) AS TotalDebits;

    -- Transaction Detail
    SELECT
        wt.Id,
        wt.TransactionType,
        wt.Amount,
        wt.BalanceAfter,
        wt.ReferenceType,
        wt.ReferenceId,
        wt.Description,
        wt.CreatedAt
    FROM WalletTransactions wt
    WHERE wt.UserId = @UserId
        AND (@TransactionType IS NULL OR wt.TransactionType = @TransactionType)
        AND wt.CreatedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)
    ORDER BY wt.CreatedAt DESC
    OFFSET (@PageNumber - 1) * @PageSize ROWS
    FETCH NEXT @PageSize ROWS ONLY;

    -- Total Count
    SELECT COUNT(*) AS TotalCount
    FROM WalletTransactions
    WHERE UserId = @UserId
        AND (@TransactionType IS NULL OR TransactionType = @TransactionType)
        AND CreatedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate);
END
GO

PRINT 'Created usp_Report_WalletTransactions';

-- =====================================================
-- PROCEDURE: Get Subscription Revenue Report
-- Subscription sales and revenue
-- =====================================================

IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'usp_Report_SubscriptionRevenue')
    DROP PROCEDURE usp_Report_SubscriptionRevenue;
GO

CREATE PROCEDURE usp_Report_SubscriptionRevenue
    @FromDate DATE = NULL,
    @ToDate DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @FromDate IS NULL SET @FromDate = DATEFROMPARTS(YEAR(GETUTCDATE()), 1, 1);
    IF @ToDate IS NULL SET @ToDate = CAST(GETUTCDATE() AS DATE);

    -- Summary by Plan
    SELECT
        sp.PlanName,
        sp.MonthlyPrice,
        COUNT(us.Id) AS ActiveSubscriptions,
        (SELECT COUNT(*) FROM UserSubscriptions
         WHERE SubscriptionPlanId = sp.Id
         AND CreatedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)) AS NewSubscriptions,
        (SELECT ISNULL(SUM(TotalPaid), 0) FROM UserSubscriptions
         WHERE SubscriptionPlanId = sp.Id
         AND CreatedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)) AS Revenue
    FROM SubscriptionPlans sp
    LEFT JOIN UserSubscriptions us ON us.SubscriptionPlanId = sp.Id AND us.Status = 'ACTIVE'
    GROUP BY sp.Id, sp.PlanName, sp.MonthlyPrice
    ORDER BY Revenue DESC;

    -- Monthly Trend
    ;WITH Months AS (
        SELECT 0 AS MonthOffset
        UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3
        UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6
        UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9
        UNION ALL SELECT 10 UNION ALL SELECT 11
    )
    SELECT
        FORMAT(DATEADD(MONTH, -m.MonthOffset, GETUTCDATE()), 'MMM yyyy') AS MonthName,
        ISNULL(s.NewSubs, 0) AS NewSubscriptions,
        ISNULL(s.Revenue, 0) AS Revenue,
        ISNULL(s.Cancellations, 0) AS Cancellations
    FROM Months m
    LEFT JOIN (
        SELECT
            DATEFROMPARTS(YEAR(CreatedAt), MONTH(CreatedAt), 1) AS SubMonth,
            COUNT(*) AS NewSubs,
            SUM(TotalPaid) AS Revenue,
            SUM(CASE WHEN Status = 'CANCELLED' THEN 1 ELSE 0 END) AS Cancellations
        FROM UserSubscriptions
        GROUP BY DATEFROMPARTS(YEAR(CreatedAt), MONTH(CreatedAt), 1)
    ) s ON DATEFROMPARTS(YEAR(DATEADD(MONTH, -m.MonthOffset, GETUTCDATE())),
                         MONTH(DATEADD(MONTH, -m.MonthOffset, GETUTCDATE())), 1) = s.SubMonth
    ORDER BY DATEADD(MONTH, -m.MonthOffset, GETUTCDATE());
END
GO

PRINT 'Created usp_Report_SubscriptionRevenue';

-- =====================================================
-- PROCEDURE: Get Invoice List
-- Generate invoice list with filters
-- =====================================================

IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'usp_Report_Invoices')
    DROP PROCEDURE usp_Report_Invoices;
GO

CREATE PROCEDURE usp_Report_Invoices
    @UserId UNIQUEIDENTIFIER = NULL,
    @Status NVARCHAR(20) = NULL, -- 'DRAFT', 'SENT', 'PAID', 'OVERDUE', 'CANCELLED'
    @FromDate DATE = NULL,
    @ToDate DATE = NULL,
    @PageNumber INT = 1,
    @PageSize INT = 20
AS
BEGIN
    SET NOCOUNT ON;

    IF @FromDate IS NULL SET @FromDate = DATEADD(DAY, -90, CAST(GETUTCDATE() AS DATE));
    IF @ToDate IS NULL SET @ToDate = CAST(GETUTCDATE() AS DATE);

    -- Summary
    SELECT
        COUNT(*) AS TotalInvoices,
        ISNULL(SUM(TotalAmount), 0) AS TotalAmount,
        ISNULL(SUM(CASE WHEN Status = 'PAID' THEN TotalAmount ELSE 0 END), 0) AS PaidAmount,
        ISNULL(SUM(CASE WHEN Status IN ('SENT', 'OVERDUE') THEN TotalAmount ELSE 0 END), 0) AS OutstandingAmount
    FROM Invoices
    WHERE (@UserId IS NULL OR UserId = @UserId)
        AND (@Status IS NULL OR Status = @Status)
        AND CreatedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate);

    -- Invoice List
    SELECT
        i.Id,
        i.InvoiceNumber,
        i.UserId,
        u.Phone AS UserPhone,
        i.InvoiceType,
        i.Subtotal,
        i.TaxAmount,
        i.TotalAmount,
        i.Status,
        i.DueDate,
        i.PaidAt,
        i.CreatedAt
    FROM Invoices i
    INNER JOIN Users u ON u.Id = i.UserId
    WHERE (@UserId IS NULL OR i.UserId = @UserId)
        AND (@Status IS NULL OR i.Status = @Status)
        AND i.CreatedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)
    ORDER BY i.CreatedAt DESC
    OFFSET (@PageNumber - 1) * @PageSize ROWS
    FETCH NEXT @PageSize ROWS ONLY;

    -- Total Count
    SELECT COUNT(*) AS TotalCount
    FROM Invoices
    WHERE (@UserId IS NULL OR UserId = @UserId)
        AND (@Status IS NULL OR Status = @Status)
        AND CreatedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate);
END
GO

PRINT 'Created usp_Report_Invoices';

-- =====================================================
-- PROCEDURE: Get User Spending Report
-- Spending analytics for BC/EC users
-- =====================================================

IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'usp_Report_UserSpending')
    DROP PROCEDURE usp_Report_UserSpending;
GO

CREATE PROCEDURE usp_Report_UserSpending
    @UserId UNIQUEIDENTIFIER,
    @FromDate DATE = NULL,
    @ToDate DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @FromDate IS NULL SET @FromDate = DATEADD(MONTH, -6, CAST(GETUTCDATE() AS DATE));
    IF @ToDate IS NULL SET @ToDate = CAST(GETUTCDATE() AS DATE);

    -- Summary
    SELECT
        (SELECT ISNULL(SUM(FinalPrice), 0) FROM Deliveries
         WHERE RequesterId = @UserId AND Status = 'DELIVERED'
         AND CompletedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)) AS TotalSpent,

        (SELECT COUNT(*) FROM Deliveries
         WHERE RequesterId = @UserId AND Status = 'DELIVERED'
         AND CompletedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)) AS TotalDeliveries,

        (SELECT ISNULL(AVG(FinalPrice), 0) FROM Deliveries
         WHERE RequesterId = @UserId AND Status = 'DELIVERED'
         AND CompletedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)) AS AvgDeliveryPrice,

        (SELECT ISNULL(SUM(Amount), 0) FROM WalletTransactions
         WHERE UserId = @UserId AND TransactionType = 'CREDIT' AND ReferenceType = 'TOPUP'
         AND CreatedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)) AS TotalTopups;

    -- Monthly Breakdown
    ;WITH Months AS (
        SELECT 0 AS MonthOffset
        UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3
        UNION ALL SELECT 4 UNION ALL SELECT 5
    )
    SELECT
        FORMAT(DATEADD(MONTH, -m.MonthOffset, GETUTCDATE()), 'MMM yyyy') AS MonthName,
        ISNULL(d.Spending, 0) AS Spending,
        ISNULL(d.DeliveryCount, 0) AS DeliveryCount
    FROM Months m
    LEFT JOIN (
        SELECT
            DATEFROMPARTS(YEAR(CompletedAt), MONTH(CompletedAt), 1) AS DeliveryMonth,
            SUM(FinalPrice) AS Spending,
            COUNT(*) AS DeliveryCount
        FROM Deliveries
        WHERE RequesterId = @UserId AND Status = 'DELIVERED'
        GROUP BY DATEFROMPARTS(YEAR(CompletedAt), MONTH(CompletedAt), 1)
    ) d ON DATEFROMPARTS(YEAR(DATEADD(MONTH, -m.MonthOffset, GETUTCDATE())),
                         MONTH(DATEADD(MONTH, -m.MonthOffset, GETUTCDATE())), 1) = d.DeliveryMonth
    ORDER BY DATEADD(MONTH, -m.MonthOffset, GETUTCDATE());

    -- Top Destinations (for BC)
    SELECT TOP 5
        DropCity AS City,
        COUNT(*) AS DeliveryCount,
        SUM(FinalPrice) AS TotalSpent
    FROM Deliveries
    WHERE RequesterId = @UserId AND Status = 'DELIVERED'
        AND CompletedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)
    GROUP BY DropCity
    ORDER BY DeliveryCount DESC;
END
GO

PRINT 'Created usp_Report_UserSpending';

-- =====================================================
-- PROCEDURE: Export Delivery Report to CSV format
-- Returns delivery data in exportable format
-- =====================================================

IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'usp_Report_ExportDeliveries')
    DROP PROCEDURE usp_Report_ExportDeliveries;
GO

CREATE PROCEDURE usp_Report_ExportDeliveries
    @UserId UNIQUEIDENTIFIER = NULL,
    @UserRole NVARCHAR(20) = NULL, -- 'DP', 'BC', 'EC', 'DPCM', NULL for admin
    @Status NVARCHAR(20) = NULL,
    @FromDate DATE = NULL,
    @ToDate DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @FromDate IS NULL SET @FromDate = DATEFROMPARTS(YEAR(GETUTCDATE()), MONTH(GETUTCDATE()), 1);
    IF @ToDate IS NULL SET @ToDate = CAST(GETUTCDATE() AS DATE);

    SELECT
        d.Id,
        d.TrackingCode,
        d.Status,
        d.PickupAddress,
        d.PickupCity,
        d.PickupPincode,
        d.DropAddress,
        d.DropCity,
        d.DropPincode,
        d.PackageDescription,
        d.WeightKg,
        d.EstimatedPrice,
        d.FinalPrice,
        d.DistanceKm,
        req.Phone AS RequesterPhone,
        dp.FullName AS DPName,
        d.CreatedAt,
        d.AcceptedAt,
        d.PickedUpAt,
        d.CompletedAt,
        d.CancelledAt,
        d.CancellationReason
    FROM Deliveries d
    LEFT JOIN Users req ON req.Id = d.RequesterId
    LEFT JOIN DeliveryPartnerProfiles dp ON dp.UserId = d.AssignedDPId
    WHERE d.CreatedAt BETWEEN @FromDate AND DATEADD(DAY, 1, @ToDate)
        AND (@Status IS NULL OR d.Status = @Status)
        AND (
            @UserId IS NULL
            OR (@UserRole = 'DP' AND d.AssignedDPId = @UserId)
            OR (@UserRole IN ('BC', 'EC') AND d.RequesterId = @UserId)
            OR (@UserRole = 'DPCM' AND d.AssignedDPId IN (
                SELECT dp2.UserId FROM DeliveryPartnerProfiles dp2
                INNER JOIN DPCManagers dm ON dm.Id = dp2.DPCMId
                WHERE dm.UserId = @UserId
            ))
        )
    ORDER BY d.CreatedAt DESC;
END
GO

PRINT 'Created usp_Report_ExportDeliveries';

PRINT '=====================================================';
PRINT 'Financial report stored procedures created successfully!';
PRINT '=====================================================';
