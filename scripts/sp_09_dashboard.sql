-- =====================================================
-- DELIVERYDOST STORED PROCEDURES - DASHBOARD MODULE
-- =====================================================
-- Version: 1.0
-- Date: 2025-12-23
-- Purpose: Dashboard metrics and analytics stored procedures
-- =====================================================

USE DeliveryDost_Dev;
GO

SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

-- =====================================================
-- PROCEDURE: Get Admin Platform Stats
-- Returns all platform-wide statistics for admin dashboard
-- =====================================================

IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'usp_Dashboard_GetAdminStats')
    DROP PROCEDURE usp_Dashboard_GetAdminStats;
GO

CREATE PROCEDURE usp_Dashboard_GetAdminStats
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Today DATE = CAST(GETUTCDATE() AS DATE);
    DECLARE @WeekStart DATE = DATEADD(DAY, -DATEPART(WEEKDAY, @Today) + 1, @Today);
    DECLARE @MonthStart DATE = DATEFROMPARTS(YEAR(@Today), MONTH(@Today), 1);

    -- User Statistics
    SELECT
        -- Total Users by Role
        (SELECT COUNT(*) FROM Users WHERE IsActive = 1) AS TotalUsers,
        (SELECT COUNT(*) FROM Users WHERE IsActive = 1) AS ActiveUsers,
        (SELECT COUNT(*) FROM Users WHERE Role = 'DP') AS TotalDPs,
        (SELECT COUNT(*) FROM Users WHERE Role = 'DPCM') AS TotalDPCMs,
        (SELECT COUNT(*) FROM Users WHERE Role = 'BC' OR Role = 'DBC') AS TotalBCs,
        (SELECT COUNT(*) FROM Users WHERE Role = 'EC') AS TotalECs,

        -- Active DPs (those currently online)
        (SELECT COUNT(*) FROM DPAvailabilities WHERE Status = 'AVAILABLE') AS ActiveDPs,

        -- Delivery Statistics
        (SELECT COUNT(*) FROM Deliveries) AS TotalDeliveries,
        (SELECT COUNT(*) FROM Deliveries WHERE CAST(CreatedAt AS DATE) = @Today) AS DeliveriesToday,
        (SELECT COUNT(*) FROM Deliveries WHERE CreatedAt >= @WeekStart) AS DeliveriesThisWeek,
        (SELECT COUNT(*) FROM Deliveries WHERE CreatedAt >= @MonthStart) AS DeliveriesThisMonth,
        (SELECT COUNT(*) FROM Deliveries WHERE Status = 'DELIVERED') AS CompletedDeliveries,
        (SELECT COUNT(*) FROM Deliveries WHERE Status IN ('IN_TRANSIT', 'PICKED_UP', 'ASSIGNED', 'ACCEPTED')) AS ActiveDeliveries,
        (SELECT COUNT(*) FROM Deliveries WHERE Status = 'CANCELLED') AS CancelledDeliveries,

        -- KYC & Complaints
        (SELECT COUNT(*) FROM KYCRequests WHERE Status IN ('PENDING', 'IN_PROGRESS')) AS PendingKYC,
        (SELECT COUNT(*) FROM Complaints WHERE Status IN ('OPEN', 'IN_PROGRESS')) AS OpenComplaints,

        -- Average Rating
        (SELECT ISNULL(AVG(CAST(Score AS DECIMAL(3,2))), 0) FROM Ratings) AS AvgRating,

        -- New Users Today
        (SELECT COUNT(*) FROM Users WHERE CAST(CreatedAt AS DATE) = @Today) AS NewUsersToday;
END
GO

PRINT 'Created usp_Dashboard_GetAdminStats';

-- =====================================================
-- PROCEDURE: Get Revenue Statistics
-- Returns revenue metrics for admin dashboard
-- =====================================================

IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'usp_Dashboard_GetRevenueStats')
    DROP PROCEDURE usp_Dashboard_GetRevenueStats;
GO

CREATE PROCEDURE usp_Dashboard_GetRevenueStats
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Today DATE = CAST(GETUTCDATE() AS DATE);
    DECLARE @WeekStart DATE = DATEADD(DAY, -DATEPART(WEEKDAY, @Today) + 1, @Today);
    DECLARE @MonthStart DATE = DATEFROMPARTS(YEAR(@Today), MONTH(@Today), 1);

    SELECT
        -- Total Revenue from completed payments
        (SELECT ISNULL(SUM(Amount), 0) FROM Payments WHERE Status = 'COMPLETED') AS TotalRevenue,
        (SELECT ISNULL(SUM(Amount), 0) FROM Payments WHERE Status = 'COMPLETED' AND CAST(CreatedAt AS DATE) = @Today) AS RevenueToday,
        (SELECT ISNULL(SUM(Amount), 0) FROM Payments WHERE Status = 'COMPLETED' AND CreatedAt >= @WeekStart) AS RevenueThisWeek,
        (SELECT ISNULL(SUM(Amount), 0) FROM Payments WHERE Status = 'COMPLETED' AND CreatedAt >= @MonthStart) AS RevenueThisMonth,

        -- Commissions
        (SELECT ISNULL(SUM(PlatformFee + DPCMCommission), 0) FROM CommissionRecords) AS TotalCommissions,
        (SELECT ISNULL(SUM(PlatformFee), 0) FROM CommissionRecords) AS TotalPlatformFees,
        (SELECT ISNULL(SUM(DPCMCommission), 0) FROM CommissionRecords) AS TotalDPCMCommissions,

        -- Settlements
        (SELECT ISNULL(SUM(NetAmount), 0) FROM Settlements WHERE Status = 'COMPLETED') AS TotalSettlements,
        (SELECT ISNULL(SUM(NetAmount), 0) FROM Settlements WHERE Status = 'PENDING') AS PendingSettlements,

        -- Wallet Balance (Platform Total)
        (SELECT ISNULL(SUM(Balance), 0) FROM Wallets) AS TotalWalletBalance;
END
GO

PRINT 'Created usp_Dashboard_GetRevenueStats';

-- =====================================================
-- PROCEDURE: Get Daily Metrics for Charts
-- Returns daily delivery and revenue data for last N days
-- =====================================================

IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'usp_Dashboard_GetDailyMetrics')
    DROP PROCEDURE usp_Dashboard_GetDailyMetrics;
GO

CREATE PROCEDURE usp_Dashboard_GetDailyMetrics
    @Days INT = 30
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @StartDate DATE = DATEADD(DAY, -@Days, CAST(GETUTCDATE() AS DATE));

    -- Generate date range
    ;WITH DateRange AS (
        SELECT @StartDate AS MetricDate
        UNION ALL
        SELECT DATEADD(DAY, 1, MetricDate)
        FROM DateRange
        WHERE MetricDate < CAST(GETUTCDATE() AS DATE)
    )
    SELECT
        dr.MetricDate AS [Date],
        ISNULL(d.DeliveryCount, 0) AS Deliveries,
        ISNULL(d.CompletedCount, 0) AS CompletedDeliveries,
        ISNULL(d.CancelledCount, 0) AS CancelledDeliveries,
        ISNULL(p.Revenue, 0) AS Revenue,
        ISNULL(u.NewUsers, 0) AS NewUsers
    FROM DateRange dr
    LEFT JOIN (
        SELECT
            CAST(CreatedAt AS DATE) AS DeliveryDate,
            COUNT(*) AS DeliveryCount,
            SUM(CASE WHEN Status = 'DELIVERED' THEN 1 ELSE 0 END) AS CompletedCount,
            SUM(CASE WHEN Status = 'CANCELLED' THEN 1 ELSE 0 END) AS CancelledCount
        FROM Deliveries
        WHERE CreatedAt >= @StartDate
        GROUP BY CAST(CreatedAt AS DATE)
    ) d ON dr.MetricDate = d.DeliveryDate
    LEFT JOIN (
        SELECT
            CAST(CreatedAt AS DATE) AS PaymentDate,
            SUM(Amount) AS Revenue
        FROM Payments
        WHERE Status = 'COMPLETED' AND CreatedAt >= @StartDate
        GROUP BY CAST(CreatedAt AS DATE)
    ) p ON dr.MetricDate = p.PaymentDate
    LEFT JOIN (
        SELECT
            CAST(CreatedAt AS DATE) AS UserDate,
            COUNT(*) AS NewUsers
        FROM Users
        WHERE CreatedAt >= @StartDate
        GROUP BY CAST(CreatedAt AS DATE)
    ) u ON dr.MetricDate = u.UserDate
    ORDER BY dr.MetricDate
    OPTION (MAXRECURSION 365);
END
GO

PRINT 'Created usp_Dashboard_GetDailyMetrics';

-- =====================================================
-- PROCEDURE: Get DPCM Dashboard Stats
-- Returns statistics for a specific DPCM
-- =====================================================

IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'usp_Dashboard_GetDPCMStats')
    DROP PROCEDURE usp_Dashboard_GetDPCMStats;
GO

CREATE PROCEDURE usp_Dashboard_GetDPCMStats
    @UserId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Today DATE = CAST(GETUTCDATE() AS DATE);
    DECLARE @MonthStart DATE = DATEFROMPARTS(YEAR(@Today), MONTH(@Today), 1);
    DECLARE @DPCMId UNIQUEIDENTIFIER;

    -- Get DPCM Manager ID
    SELECT @DPCMId = Id FROM DPCManagers WHERE UserId = @UserId;

    IF @DPCMId IS NULL
    BEGIN
        -- Return empty result for non-DPCM users
        SELECT
            0 AS TotalManagedDPs, 0 AS ActiveDPs, 0 AS InactiveDPs, 0 AS PendingOnboarding,
            0 AS TotalDeliveries, 0 AS DeliveriesToday, 0 AS DeliveriesThisMonth,
            0 AS OpenComplaints, 0.0 AS AvgDPRating;
        RETURN;
    END

    -- Get managed DP user IDs
    DECLARE @ManagedDPIds TABLE (UserId UNIQUEIDENTIFIER);
    INSERT INTO @ManagedDPIds
    SELECT UserId FROM DeliveryPartnerProfiles WHERE DPCMId = @DPCMId;

    SELECT
        -- DP Counts
        (SELECT COUNT(*) FROM DeliveryPartnerProfiles WHERE DPCMId = @DPCMId) AS TotalManagedDPs,
        (SELECT COUNT(*) FROM DPAvailabilities a
         INNER JOIN @ManagedDPIds m ON a.DPId = m.UserId
         WHERE a.Status = 'AVAILABLE') AS ActiveDPs,
        (SELECT COUNT(*) FROM DeliveryPartnerProfiles WHERE DPCMId = @DPCMId AND IsActive = 1)
            - (SELECT COUNT(*) FROM DPAvailabilities a
               INNER JOIN @ManagedDPIds m ON a.DPId = m.UserId
               WHERE a.Status = 'AVAILABLE') AS InactiveDPs,
        (SELECT COUNT(*) FROM DeliveryPartnerProfiles WHERE DPCMId = @DPCMId AND IsActive = 0) AS PendingOnboarding,

        -- Delivery Counts
        (SELECT COUNT(*) FROM Deliveries d
         WHERE d.AssignedDPId IN (SELECT UserId FROM @ManagedDPIds)) AS TotalDeliveries,
        (SELECT COUNT(*) FROM Deliveries d
         WHERE d.AssignedDPId IN (SELECT UserId FROM @ManagedDPIds)
         AND CAST(d.CreatedAt AS DATE) = @Today) AS DeliveriesToday,
        (SELECT COUNT(*) FROM Deliveries d
         WHERE d.AssignedDPId IN (SELECT UserId FROM @ManagedDPIds)
         AND d.CreatedAt >= @MonthStart) AS DeliveriesThisMonth,

        -- Complaints
        (SELECT COUNT(*) FROM Complaints c
         WHERE c.AgainstId IN (SELECT UserId FROM @ManagedDPIds)
         AND c.Status IN ('OPEN', 'IN_PROGRESS')) AS OpenComplaints,

        -- Average Rating
        (SELECT ISNULL(AVG(CAST(AverageRating AS DECIMAL(3,2))), 0)
         FROM BehaviorIndexes b
         WHERE b.UserId IN (SELECT UserId FROM @ManagedDPIds)) AS AvgDPRating;
END
GO

PRINT 'Created usp_Dashboard_GetDPCMStats';

-- =====================================================
-- PROCEDURE: Get DPCM Earnings
-- Returns earnings data for a specific DPCM
-- =====================================================

IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'usp_Dashboard_GetDPCMEarnings')
    DROP PROCEDURE usp_Dashboard_GetDPCMEarnings;
GO

CREATE PROCEDURE usp_Dashboard_GetDPCMEarnings
    @UserId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MonthStart DATE = DATEFROMPARTS(YEAR(GETUTCDATE()), MONTH(GETUTCDATE()), 1);
    DECLARE @DPCMId UNIQUEIDENTIFIER;

    SELECT @DPCMId = Id FROM DPCManagers WHERE UserId = @UserId;

    SELECT
        -- Total Earnings
        (SELECT ISNULL(SUM(DPCMCommission), 0) FROM CommissionRecords WHERE DPCMId = @UserId) AS TotalEarnings,

        -- This Month
        (SELECT ISNULL(SUM(DPCMCommission), 0) FROM CommissionRecords
         WHERE DPCMId = @UserId AND CreatedAt >= @MonthStart) AS EarningsThisMonth,

        -- Pending Settlement
        (SELECT ISNULL(SUM(NetAmount), 0) FROM Settlements
         WHERE BeneficiaryId = @UserId AND Status = 'PENDING') AS PendingSettlement,

        -- Commission Rate
        (SELECT ISNULL(CommissionValue, 0) FROM DPCMCommissionConfigs
         WHERE DPCMId = @DPCMId AND (EffectiveTo IS NULL OR EffectiveTo > GETUTCDATE())) AS CommissionRate;
END
GO

PRINT 'Created usp_Dashboard_GetDPCMEarnings';

-- =====================================================
-- PROCEDURE: Get DPCM Managed DPs List
-- Returns list of DPs managed by a DPCM with stats
-- =====================================================

IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'usp_Dashboard_GetDPCMManagedDPs')
    DROP PROCEDURE usp_Dashboard_GetDPCMManagedDPs;
GO

CREATE PROCEDURE usp_Dashboard_GetDPCMManagedDPs
    @UserId UNIQUEIDENTIFIER,
    @PageNumber INT = 1,
    @PageSize INT = 20,
    @SearchTerm NVARCHAR(100) = NULL,
    @StatusFilter NVARCHAR(20) = NULL -- 'ACTIVE', 'INACTIVE', 'ONLINE', 'OFFLINE'
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @DPCMId UNIQUEIDENTIFIER;
    SELECT @DPCMId = Id FROM DPCManagers WHERE UserId = @UserId;

    IF @DPCMId IS NULL
    BEGIN
        SELECT 0 AS TotalCount;
        RETURN;
    END

    -- Build query
    SELECT
        dp.UserId AS DPId,
        dp.FullName AS Name,
        u.Phone,
        CASE WHEN dp.IsActive = 1 THEN 'ACTIVE' ELSE 'INACTIVE' END AS Status,
        ISNULL((SELECT COUNT(*) FROM Deliveries d WHERE d.AssignedDPId = dp.UserId AND d.Status = 'DELIVERED'), 0) AS TotalDeliveries,
        ISNULL(bi.AverageRating, 0) AS Rating,
        ISNULL(bi.BehaviorScore, 0) AS BehaviorIndex,
        CASE WHEN av.Status = 'AVAILABLE' THEN 1 ELSE 0 END AS IsOnline,
        av.UpdatedAt AS LastActive
    FROM DeliveryPartnerProfiles dp
    INNER JOIN Users u ON u.Id = dp.UserId
    LEFT JOIN BehaviorIndexes bi ON bi.UserId = dp.UserId
    LEFT JOIN DPAvailabilities av ON av.DPId = dp.UserId
    WHERE dp.DPCMId = @DPCMId
        AND (@SearchTerm IS NULL OR dp.FullName LIKE '%' + @SearchTerm + '%' OR u.Phone LIKE '%' + @SearchTerm + '%')
        AND (@StatusFilter IS NULL
             OR (@StatusFilter = 'ACTIVE' AND dp.IsActive = 1)
             OR (@StatusFilter = 'INACTIVE' AND dp.IsActive = 0)
             OR (@StatusFilter = 'ONLINE' AND av.Status = 'AVAILABLE')
             OR (@StatusFilter = 'OFFLINE' AND (av.Status IS NULL OR av.Status != 'AVAILABLE')))
    ORDER BY dp.FullName
    OFFSET (@PageNumber - 1) * @PageSize ROWS
    FETCH NEXT @PageSize ROWS ONLY;

    -- Return total count
    SELECT COUNT(*) AS TotalCount
    FROM DeliveryPartnerProfiles dp
    INNER JOIN Users u ON u.Id = dp.UserId
    LEFT JOIN DPAvailabilities av ON av.DPId = dp.UserId
    WHERE dp.DPCMId = @DPCMId
        AND (@SearchTerm IS NULL OR dp.FullName LIKE '%' + @SearchTerm + '%' OR u.Phone LIKE '%' + @SearchTerm + '%')
        AND (@StatusFilter IS NULL
             OR (@StatusFilter = 'ACTIVE' AND dp.IsActive = 1)
             OR (@StatusFilter = 'INACTIVE' AND dp.IsActive = 0)
             OR (@StatusFilter = 'ONLINE' AND av.Status = 'AVAILABLE')
             OR (@StatusFilter = 'OFFLINE' AND (av.Status IS NULL OR av.Status != 'AVAILABLE')));
END
GO

PRINT 'Created usp_Dashboard_GetDPCMManagedDPs';

-- =====================================================
-- PROCEDURE: Get DP Dashboard Stats
-- Returns statistics for a specific Delivery Partner
-- =====================================================

IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'usp_Dashboard_GetDPStats')
    DROP PROCEDURE usp_Dashboard_GetDPStats;
GO

CREATE PROCEDURE usp_Dashboard_GetDPStats
    @UserId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Today DATE = CAST(GETUTCDATE() AS DATE);
    DECLARE @WeekStart DATE = DATEADD(DAY, -DATEPART(WEEKDAY, @Today) + 1, @Today);
    DECLARE @MonthStart DATE = DATEFROMPARTS(YEAR(@Today), MONTH(@Today), 1);

    SELECT
        -- Delivery Counts
        (SELECT COUNT(*) FROM Deliveries WHERE AssignedDPId = @UserId) AS TotalDeliveries,
        (SELECT COUNT(*) FROM Deliveries WHERE AssignedDPId = @UserId AND CAST(CreatedAt AS DATE) = @Today) AS DeliveriesToday,
        (SELECT COUNT(*) FROM Deliveries WHERE AssignedDPId = @UserId AND CreatedAt >= @WeekStart) AS DeliveriesThisWeek,
        (SELECT COUNT(*) FROM Deliveries WHERE AssignedDPId = @UserId AND CreatedAt >= @MonthStart) AS DeliveriesThisMonth,
        (SELECT COUNT(*) FROM Deliveries WHERE AssignedDPId = @UserId AND Status = 'DELIVERED') AS CompletedDeliveries,
        (SELECT COUNT(*) FROM Deliveries WHERE AssignedDPId = @UserId AND Status IN ('ASSIGNED', 'ACCEPTED', 'PICKED_UP', 'IN_TRANSIT')) AS ActiveDeliveries,

        -- Performance Metrics
        (SELECT ISNULL(AverageRating, 0) FROM BehaviorIndexes WHERE UserId = @UserId) AS Rating,
        (SELECT ISNULL(BehaviorScore, 0) FROM BehaviorIndexes WHERE UserId = @UserId) AS BehaviorScore,
        (SELECT COUNT(*) FROM Ratings WHERE RatedId = @UserId) AS TotalReviews,

        -- Availability Status
        (SELECT CASE WHEN Status = 'AVAILABLE' THEN 1 ELSE 0 END FROM DPAvailabilities WHERE DPId = @UserId) AS IsOnline,

        -- Wallet Balance
        (SELECT ISNULL(Balance, 0) FROM Wallets WHERE UserId = @UserId) AS WalletBalance;
END
GO

PRINT 'Created usp_Dashboard_GetDPStats';

-- =====================================================
-- PROCEDURE: Get DP Earnings Summary
-- Returns earnings data for a specific DP
-- =====================================================

IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'usp_Dashboard_GetDPEarnings')
    DROP PROCEDURE usp_Dashboard_GetDPEarnings;
GO

CREATE PROCEDURE usp_Dashboard_GetDPEarnings
    @UserId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Today DATE = CAST(GETUTCDATE() AS DATE);
    DECLARE @WeekStart DATE = DATEADD(DAY, -DATEPART(WEEKDAY, @Today) + 1, @Today);
    DECLARE @MonthStart DATE = DATEFROMPARTS(YEAR(@Today), MONTH(@Today), 1);

    -- Get earnings from delivered deliveries
    SELECT
        (SELECT ISNULL(SUM(w.Amount), 0)
         FROM WalletTransactions w
         WHERE w.UserId = @UserId AND w.TransactionType = 'CREDIT' AND w.Description LIKE '%delivery%') AS TotalEarnings,

        (SELECT ISNULL(SUM(w.Amount), 0)
         FROM WalletTransactions w
         WHERE w.UserId = @UserId AND w.TransactionType = 'CREDIT' AND w.Description LIKE '%delivery%'
         AND CAST(w.CreatedAt AS DATE) = @Today) AS TodayEarnings,

        (SELECT ISNULL(SUM(w.Amount), 0)
         FROM WalletTransactions w
         WHERE w.UserId = @UserId AND w.TransactionType = 'CREDIT' AND w.Description LIKE '%delivery%'
         AND w.CreatedAt >= @WeekStart) AS WeekEarnings,

        (SELECT ISNULL(SUM(w.Amount), 0)
         FROM WalletTransactions w
         WHERE w.UserId = @UserId AND w.TransactionType = 'CREDIT' AND w.Description LIKE '%delivery%'
         AND w.CreatedAt >= @MonthStart) AS MonthEarnings,

        -- Pending Settlement
        (SELECT ISNULL(SUM(NetAmount), 0) FROM Settlements
         WHERE BeneficiaryId = @UserId AND Status = 'PENDING') AS PendingSettlement;
END
GO

PRINT 'Created usp_Dashboard_GetDPEarnings';

-- =====================================================
-- PROCEDURE: Get Weekly Earnings Chart Data for DP
-- Returns earnings by day for last 7 days
-- =====================================================

IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'usp_Dashboard_GetDPWeeklyEarnings')
    DROP PROCEDURE usp_Dashboard_GetDPWeeklyEarnings;
GO

CREATE PROCEDURE usp_Dashboard_GetDPWeeklyEarnings
    @UserId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @StartDate DATE = DATEADD(DAY, -6, CAST(GETUTCDATE() AS DATE));

    ;WITH DateRange AS (
        SELECT @StartDate AS EarningDate
        UNION ALL
        SELECT DATEADD(DAY, 1, EarningDate)
        FROM DateRange
        WHERE EarningDate < CAST(GETUTCDATE() AS DATE)
    )
    SELECT
        dr.EarningDate AS [Date],
        DATENAME(WEEKDAY, dr.EarningDate) AS DayName,
        ISNULL(e.Amount, 0) AS Earnings
    FROM DateRange dr
    LEFT JOIN (
        SELECT
            CAST(CreatedAt AS DATE) AS EarningDate,
            SUM(Amount) AS Amount
        FROM WalletTransactions
        WHERE UserId = @UserId
            AND TransactionType = 'CREDIT'
            AND Description LIKE '%delivery%'
            AND CreatedAt >= @StartDate
        GROUP BY CAST(CreatedAt AS DATE)
    ) e ON dr.EarningDate = e.EarningDate
    ORDER BY dr.EarningDate;
END
GO

PRINT 'Created usp_Dashboard_GetDPWeeklyEarnings';

-- =====================================================
-- PROCEDURE: Get User (BC/EC) Delivery Stats
-- Returns delivery statistics for business/end consumers
-- =====================================================

IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'usp_Dashboard_GetUserDeliveryStats')
    DROP PROCEDURE usp_Dashboard_GetUserDeliveryStats;
GO

CREATE PROCEDURE usp_Dashboard_GetUserDeliveryStats
    @UserId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Today DATE = CAST(GETUTCDATE() AS DATE);
    DECLARE @MonthStart DATE = DATEFROMPARTS(YEAR(@Today), MONTH(@Today), 1);

    SELECT
        -- Delivery Counts
        (SELECT COUNT(*) FROM Deliveries WHERE RequesterId = @UserId) AS TotalDeliveries,
        (SELECT COUNT(*) FROM Deliveries WHERE RequesterId = @UserId AND CAST(CreatedAt AS DATE) = @Today) AS TodayDeliveries,
        (SELECT COUNT(*) FROM Deliveries WHERE RequesterId = @UserId AND CreatedAt >= @MonthStart) AS MonthDeliveries,
        (SELECT COUNT(*) FROM Deliveries WHERE RequesterId = @UserId AND Status = 'DELIVERED') AS CompletedDeliveries,
        (SELECT COUNT(*) FROM Deliveries WHERE RequesterId = @UserId AND Status IN ('PENDING', 'ASSIGNED', 'ACCEPTED', 'PICKED_UP', 'IN_TRANSIT')) AS ActiveDeliveries,
        (SELECT COUNT(*) FROM Deliveries WHERE RequesterId = @UserId AND Status = 'PENDING') AS PendingDeliveries,
        (SELECT COUNT(*) FROM Deliveries WHERE RequesterId = @UserId AND Status = 'CANCELLED') AS CancelledDeliveries,

        -- Spending
        (SELECT ISNULL(SUM(FinalPrice), 0) FROM Deliveries WHERE RequesterId = @UserId AND Status = 'DELIVERED') AS TotalSpent,
        (SELECT ISNULL(SUM(FinalPrice), 0) FROM Deliveries WHERE RequesterId = @UserId AND Status = 'DELIVERED' AND CreatedAt >= @MonthStart) AS MonthSpent,

        -- Wallet Balance
        (SELECT ISNULL(Balance, 0) FROM Wallets WHERE UserId = @UserId) AS WalletBalance,

        -- Saved Addresses Count
        (SELECT COUNT(*) FROM SavedAddresses WHERE UserId = @UserId AND IsActive = 1) AS SavedAddresses;
END
GO

PRINT 'Created usp_Dashboard_GetUserDeliveryStats';

-- =====================================================
-- PROCEDURE: Get User Monthly Delivery Chart Data
-- Returns deliveries by month for last 6 months
-- =====================================================

IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'usp_Dashboard_GetUserMonthlyDeliveries')
    DROP PROCEDURE usp_Dashboard_GetUserMonthlyDeliveries;
GO

CREATE PROCEDURE usp_Dashboard_GetUserMonthlyDeliveries
    @UserId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH Months AS (
        SELECT 0 AS MonthOffset
        UNION ALL SELECT 1 UNION ALL SELECT 2
        UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5
    )
    SELECT
        DATEFROMPARTS(YEAR(DATEADD(MONTH, -m.MonthOffset, GETUTCDATE())),
                      MONTH(DATEADD(MONTH, -m.MonthOffset, GETUTCDATE())), 1) AS [Month],
        FORMAT(DATEADD(MONTH, -m.MonthOffset, GETUTCDATE()), 'MMM') AS MonthName,
        ISNULL(d.DeliveryCount, 0) AS Deliveries,
        ISNULL(d.TotalSpent, 0) AS TotalSpent
    FROM Months m
    LEFT JOIN (
        SELECT
            DATEFROMPARTS(YEAR(CreatedAt), MONTH(CreatedAt), 1) AS DeliveryMonth,
            COUNT(*) AS DeliveryCount,
            SUM(ISNULL(FinalPrice, 0)) AS TotalSpent
        FROM Deliveries
        WHERE RequesterId = @UserId
        GROUP BY DATEFROMPARTS(YEAR(CreatedAt), MONTH(CreatedAt), 1)
    ) d ON DATEFROMPARTS(YEAR(DATEADD(MONTH, -m.MonthOffset, GETUTCDATE())),
                         MONTH(DATEADD(MONTH, -m.MonthOffset, GETUTCDATE())), 1) = d.DeliveryMonth
    ORDER BY [Month];
END
GO

PRINT 'Created usp_Dashboard_GetUserMonthlyDeliveries';

-- =====================================================
-- PROCEDURE: Get Top Performers (DPs) for Admin
-- Returns top performing DPs by delivery count
-- =====================================================

IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'usp_Dashboard_GetTopDPs')
    DROP PROCEDURE usp_Dashboard_GetTopDPs;
GO

CREATE PROCEDURE usp_Dashboard_GetTopDPs
    @TopN INT = 10,
    @Period NVARCHAR(20) = 'ALL' -- 'TODAY', 'WEEK', 'MONTH', 'ALL'
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @StartDate DATE = NULL;

    IF @Period = 'TODAY'
        SET @StartDate = CAST(GETUTCDATE() AS DATE);
    ELSE IF @Period = 'WEEK'
        SET @StartDate = DATEADD(DAY, -DATEPART(WEEKDAY, GETUTCDATE()) + 1, CAST(GETUTCDATE() AS DATE));
    ELSE IF @Period = 'MONTH'
        SET @StartDate = DATEFROMPARTS(YEAR(GETUTCDATE()), MONTH(GETUTCDATE()), 1);

    SELECT TOP (@TopN)
        dp.UserId,
        dp.FullName AS Name,
        u.Phone,
        COUNT(d.Id) AS TotalDeliveries,
        ISNULL(bi.AverageRating, 0) AS Rating,
        ISNULL(SUM(d.FinalPrice), 0) AS TotalEarnings
    FROM DeliveryPartnerProfiles dp
    INNER JOIN Users u ON u.Id = dp.UserId
    INNER JOIN Deliveries d ON d.AssignedDPId = dp.UserId AND d.Status = 'DELIVERED'
        AND (@StartDate IS NULL OR d.CompletedAt >= @StartDate)
    LEFT JOIN BehaviorIndexes bi ON bi.UserId = dp.UserId
    GROUP BY dp.UserId, dp.FullName, u.Phone, bi.AverageRating
    ORDER BY COUNT(d.Id) DESC;
END
GO

PRINT 'Created usp_Dashboard_GetTopDPs';

-- =====================================================
-- PROCEDURE: Get Delivery Status Breakdown
-- Returns count of deliveries by status
-- =====================================================

IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'usp_Dashboard_GetDeliveryStatusBreakdown')
    DROP PROCEDURE usp_Dashboard_GetDeliveryStatusBreakdown;
GO

CREATE PROCEDURE usp_Dashboard_GetDeliveryStatusBreakdown
    @UserId UNIQUEIDENTIFIER = NULL, -- NULL for admin/all deliveries
    @UserRole NVARCHAR(20) = NULL -- 'DP', 'BC', 'EC', NULL for admin
AS
BEGIN
    SET NOCOUNT ON;

    IF @UserId IS NULL OR @UserRole IS NULL
    BEGIN
        -- Admin view - all deliveries
        SELECT
            Status,
            COUNT(*) AS Count
        FROM Deliveries
        GROUP BY Status
        ORDER BY Count DESC;
    END
    ELSE IF @UserRole = 'DP'
    BEGIN
        SELECT
            Status,
            COUNT(*) AS Count
        FROM Deliveries
        WHERE AssignedDPId = @UserId
        GROUP BY Status
        ORDER BY Count DESC;
    END
    ELSE -- BC or EC
    BEGIN
        SELECT
            Status,
            COUNT(*) AS Count
        FROM Deliveries
        WHERE RequesterId = @UserId
        GROUP BY Status
        ORDER BY Count DESC;
    END
END
GO

PRINT 'Created usp_Dashboard_GetDeliveryStatusBreakdown';

-- =====================================================
-- PROCEDURE: Get BC-Specific Dashboard Stats
-- Returns business consumer specific statistics
-- =====================================================

IF EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'usp_Dashboard_GetBCStats')
    DROP PROCEDURE usp_Dashboard_GetBCStats;
GO

CREATE PROCEDURE usp_Dashboard_GetBCStats
    @UserId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MonthStart DATE = DATEFROMPARTS(YEAR(GETUTCDATE()), MONTH(GETUTCDATE()), 1);

    -- Get BC Profile
    DECLARE @BCProfileId UNIQUEIDENTIFIER;
    SELECT @BCProfileId = Id FROM BusinessConsumerProfiles WHERE UserId = @UserId;

    SELECT
        -- Delivery Stats
        (SELECT COUNT(*) FROM Deliveries WHERE RequesterId = @UserId) AS TotalDeliveries,
        (SELECT COUNT(*) FROM Deliveries WHERE RequesterId = @UserId AND CreatedAt >= @MonthStart) AS MonthDeliveries,
        (SELECT COUNT(*) FROM Deliveries WHERE RequesterId = @UserId AND Status IN ('PENDING', 'ASSIGNED', 'ACCEPTED', 'PICKED_UP', 'IN_TRANSIT')) AS ActiveDeliveries,

        -- Pickup Locations
        (SELECT COUNT(*) FROM BCPickupLocations WHERE BusinessConsumerProfileId = @BCProfileId AND IsActive = 1) AS SavedPickupLocations,

        -- Subscription Info
        (SELECT TOP 1 sp.PlanName FROM UserSubscriptions us
         INNER JOIN SubscriptionPlans sp ON sp.Id = us.SubscriptionPlanId
         WHERE us.UserId = @UserId AND us.Status = 'ACTIVE'
         ORDER BY us.EndDate DESC) AS SubscriptionPlan,

        (SELECT TOP 1 us.EndDate FROM UserSubscriptions us
         WHERE us.UserId = @UserId AND us.Status = 'ACTIVE'
         ORDER BY us.EndDate DESC) AS SubscriptionExpiry,

        -- API Access (based on subscription)
        CASE WHEN EXISTS (
            SELECT 1 FROM UserSubscriptions us
            INNER JOIN SubscriptionPlans sp ON sp.Id = us.SubscriptionPlanId
            WHERE us.UserId = @UserId AND us.Status = 'ACTIVE' AND sp.HasAPIAccess = 1
        ) THEN 1 ELSE 0 END AS HasAPIAccess,

        -- Spending
        (SELECT ISNULL(SUM(FinalPrice), 0) FROM Deliveries WHERE RequesterId = @UserId AND Status = 'DELIVERED') AS TotalSpent,
        (SELECT ISNULL(SUM(FinalPrice), 0) FROM Deliveries WHERE RequesterId = @UserId AND Status = 'DELIVERED' AND CreatedAt >= @MonthStart) AS MonthSpent,

        -- Wallet
        (SELECT ISNULL(Balance, 0) FROM Wallets WHERE UserId = @UserId) AS WalletBalance;
END
GO

PRINT 'Created usp_Dashboard_GetBCStats';

PRINT '=====================================================';
PRINT 'Dashboard stored procedures created successfully!';
PRINT '=====================================================';
