namespace DeliveryDost.Web.ViewModels.Admin;

public class UsersListViewModel
{
    public List<UserItemViewModel> Users { get; set; } = new();
    public int CurrentPage { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
    public int TotalCount { get; set; }
    public string? RoleFilter { get; set; }
    public string? StatusFilter { get; set; }
}

public class UserItemViewModel
{
    public Guid Id { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
    public DateTime CreatedAt { get; set; }

    public string RoleBadgeClass => Role switch
    {
        "Admin" => "bg-danger",
        "DPCM" => "bg-purple",
        "DP" => "bg-warning text-dark",
        "BC" or "DBC" => "bg-info",
        "EC" => "bg-success",
        _ => "bg-secondary"
    };

    public string RoleDisplayName => Role switch
    {
        "Admin" => "Admin",
        "DPCM" => "Manager",
        "DP" => "Partner",
        "BC" or "DBC" => "Business",
        "EC" => "Consumer",
        _ => Role
    };
}

public class KycRequestsViewModel
{
    public List<KycRequestItemViewModel> Requests { get; set; } = new();
    public int CurrentPage { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
    public int TotalCount { get; set; }
    public string? StatusFilter { get; set; }
}

public class KycRequestItemViewModel
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string UserPhone { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string DocumentType { get; set; } = string.Empty;
    public string Status { get; set; } = "PENDING";
    public DateTime SubmittedAt { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? RejectionReason { get; set; }

    public string StatusBadgeClass => Status switch
    {
        "PENDING" => "bg-warning text-dark",
        "IN_PROGRESS" => "bg-info",
        "VERIFIED" => "bg-success",
        "APPROVED" => "bg-success",
        "REJECTED" => "bg-danger",
        _ => "bg-secondary"
    };
}

public class ComplaintsListViewModel
{
    public List<ComplaintItemViewModel> Complaints { get; set; } = new();
    public int CurrentPage { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
    public int TotalCount { get; set; }
    public string? StatusFilter { get; set; }
}

public class ComplaintItemViewModel
{
    public Guid Id { get; set; }
    public string TicketNumber { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Priority { get; set; } = "LOW";
    public string Status { get; set; } = "OPEN";
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string CreatedByPhone { get; set; } = string.Empty;

    public string StatusBadgeClass => Status switch
    {
        "OPEN" => "bg-warning text-dark",
        "IN_PROGRESS" => "bg-info",
        "RESOLVED" => "bg-success",
        "CLOSED" => "bg-secondary",
        _ => "bg-secondary"
    };

    public string PriorityBadgeClass => Priority switch
    {
        "HIGH" => "bg-danger",
        "MEDIUM" => "bg-warning text-dark",
        "LOW" => "bg-info",
        _ => "bg-secondary"
    };
}

// ===================================================
// STAKEHOLDER ONBOARDING VIEW MODELS
// ===================================================

public class StakeholderOnboardingViewModel
{
    public DeliveryDost.Application.DTOs.Dashboard.OnboardingStatsDto Stats { get; set; } = new();
    public List<DeliveryDost.Application.DTOs.Dashboard.AvailableDPCMDto> AvailableDPCMs { get; set; } = new();
}

public class RegisterStakeholderViewModel
{
    // Basic Info (Required)
    public string Phone { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }

    // Address
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Pincode { get; set; }

    // Business Details (for BC/DPCM)
    public string? BusinessName { get; set; }
    public string? BusinessType { get; set; }
    public string? GSTIN { get; set; }
    public string? BusinessPAN { get; set; }

    // DPCM Specific
    public string? CommissionType { get; set; }
    public decimal? CommissionValue { get; set; }
    public decimal? SecurityDeposit { get; set; }
    public string? ServiceRegions { get; set; } // Comma-separated

    // DP Specific
    public Guid? DPCMId { get; set; }
    public string? VehicleType { get; set; }
    public string? VehicleNumber { get; set; }
    public string? ServicePincodes { get; set; } // Comma-separated

    // Options
    public bool SendWelcomeSms { get; set; } = true;
    public bool AutoCreateWallet { get; set; } = true;
    public bool SkipKYC { get; set; } = false;
    public string? Notes { get; set; }
}

public class StakeholdersListViewModel
{
    public List<DeliveryDost.Application.DTOs.Dashboard.StakeholderListItemDto> Stakeholders { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public int TotalPages { get; set; }
    public string? RoleFilter { get; set; }
    public string? StatusFilter { get; set; }
    public string? SearchTerm { get; set; }

    // Summary counts
    public int TotalDPCMs { get; set; }
    public int TotalDPs { get; set; }
    public int TotalBCs { get; set; }
    public int TotalECs { get; set; }
    public int PendingKYC { get; set; }

    public string GetRoleBadgeClass(string role) => role switch
    {
        "Admin" => "bg-danger",
        "DPCM" => "bg-purple",
        "DP" => "bg-warning text-dark",
        "BC" or "DBC" => "bg-info",
        "EC" => "bg-success",
        _ => "bg-secondary"
    };

    public string GetStatusBadgeClass(string status) => status switch
    {
        "Active" => "bg-success",
        "Inactive" => "bg-danger",
        _ => "bg-secondary"
    };

    public string GetKYCBadgeClass(string kycStatus) => kycStatus switch
    {
        "VERIFIED" => "bg-success",
        "PENDING" => "bg-warning text-dark",
        "REJECTED" => "bg-danger",
        _ => "bg-secondary"
    };
}

// ===================================================
// FINANCIAL REPORTS VIEW MODELS
// ===================================================

public class WalletReportViewModel
{
    public List<WalletReportItemViewModel> Wallets { get; set; } = new();
    public int CurrentPage { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
    public int TotalCount { get; set; }
    public string? RoleFilter { get; set; }
    public decimal? MinBalance { get; set; }
    public decimal? MaxBalance { get; set; }

    // Summary
    public decimal TotalBalance { get; set; }
    public decimal TotalHoldBalance { get; set; }
    public int ActiveWallets { get; set; }
}

public class WalletReportItemViewModel
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string UserPhone { get; set; } = string.Empty;
    public string UserRole { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public decimal HoldBalance { get; set; }
    public decimal TotalCredits { get; set; }
    public decimal TotalDebits { get; set; }
    public DateTime? LastTransactionDate { get; set; }
    public string LastTransactionType { get; set; } = string.Empty;
    public bool IsActive { get; set; }

    public string RoleBadgeClass => UserRole switch
    {
        "Admin" => "bg-danger",
        "DPCM" => "bg-purple",
        "DP" => "bg-warning text-dark",
        "BC" or "DBC" => "bg-info",
        "EC" => "bg-success",
        _ => "bg-secondary"
    };
}

public class PaymentReportViewModel
{
    public List<PaymentReportItemViewModel> Payments { get; set; } = new();
    public int CurrentPage { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
    public int TotalCount { get; set; }
    public string? StatusFilter { get; set; }
    public string? TypeFilter { get; set; }
    public string? MethodFilter { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }

    // Summary
    public decimal TotalAmount { get; set; }
    public int CompletedCount { get; set; }
    public int PendingCount { get; set; }
    public int FailedCount { get; set; }
}

public class PaymentReportItemViewModel
{
    public Guid Id { get; set; }
    public string PaymentNumber { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string UserPhone { get; set; } = string.Empty;
    public string UserRole { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal PlatformFee { get; set; }
    public decimal Tax { get; set; }
    public decimal TotalAmount { get; set; }
    public string PaymentType { get; set; } = string.Empty; // DELIVERY, RECHARGE, SUBSCRIPTION
    public string PaymentMethod { get; set; } = string.Empty; // WALLET, UPI, CARD, NETBANKING, COD
    public string Gateway { get; set; } = string.Empty; // RAZORPAY, PHONEPE, PAYTM
    public string Status { get; set; } = "PENDING";
    public string? FailureReason { get; set; }
    public string? GatewayReference { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    public string StatusBadgeClass => Status switch
    {
        "COMPLETED" => "bg-success",
        "PENDING" => "bg-warning text-dark",
        "PROCESSING" => "bg-info",
        "FAILED" => "bg-danger",
        "REFUNDED" => "bg-secondary",
        _ => "bg-secondary"
    };

    public string TypeBadgeClass => PaymentType switch
    {
        "DELIVERY" => "bg-primary",
        "RECHARGE" => "bg-success",
        "SUBSCRIPTION" => "bg-info",
        _ => "bg-secondary"
    };
}

public class SettlementReportViewModel
{
    public List<SettlementReportItemViewModel> Settlements { get; set; } = new();
    public int CurrentPage { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
    public int TotalCount { get; set; }
    public string? StatusFilter { get; set; }
    public string? BeneficiaryTypeFilter { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }

    // Summary
    public decimal TotalGrossAmount { get; set; }
    public decimal TotalTdsAmount { get; set; }
    public decimal TotalNetAmount { get; set; }
    public int PendingCount { get; set; }
    public int ProcessedCount { get; set; }
}

public class SettlementReportItemViewModel
{
    public Guid Id { get; set; }
    public string SettlementNumber { get; set; } = string.Empty;
    public string BeneficiaryName { get; set; } = string.Empty;
    public string BeneficiaryPhone { get; set; } = string.Empty;
    public string BeneficiaryType { get; set; } = string.Empty; // DP, DPCM
    public decimal GrossAmount { get; set; }
    public decimal TdsAmount { get; set; }
    public decimal NetAmount { get; set; }
    public string PayoutMethod { get; set; } = string.Empty; // BANK_TRANSFER, UPI
    public string BankAccountMasked { get; set; } = string.Empty;
    public string BankIfsc { get; set; } = string.Empty;
    public string Status { get; set; } = "PENDING";
    public string? PayoutReference { get; set; }
    public string? FailureReason { get; set; }
    public DateTime RequestedAt { get; set; }
    public DateTime? ProcessedAt { get; set; }
    public int ItemCount { get; set; }

    public string StatusBadgeClass => Status switch
    {
        "COMPLETED" => "bg-success",
        "PENDING" => "bg-warning text-dark",
        "PROCESSING" => "bg-info",
        "FAILED" => "bg-danger",
        _ => "bg-secondary"
    };

    public string BeneficiaryBadgeClass => BeneficiaryType switch
    {
        "DP" => "bg-warning text-dark",
        "DPCM" => "bg-purple",
        _ => "bg-secondary"
    };
}

// ===================================================
// NOTIFICATION MANAGEMENT VIEW MODELS
// ===================================================

public class NotificationListViewModel
{
    public List<NotificationItemViewModel> Notifications { get; set; } = new();
    public int CurrentPage { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
    public int TotalCount { get; set; }
    public string? StatusFilter { get; set; }
    public string? TypeFilter { get; set; }
    public string? AudienceFilter { get; set; }

    // Summary
    public int TotalPublished { get; set; }
    public int TotalDraft { get; set; }
    public int TotalExpired { get; set; }
    public int TotalViews { get; set; }
}

public class NotificationItemViewModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public string Type { get; set; } = "GENERAL"; // GENERAL, UPDATE, PROMOTION, ALERT, POLICY
    public string TargetAudience { get; set; } = "ALL"; // ALL, DP, DPCM, BC, EC
    public int Priority { get; set; }
    public bool IsPinned { get; set; }
    public DateTime? ValidFrom { get; set; }
    public DateTime? ValidUntil { get; set; }
    public bool IsPublished { get; set; }
    public int ViewCount { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public string Status
    {
        get
        {
            if (!IsPublished) return "DRAFT";
            if (ValidUntil.HasValue && ValidUntil.Value < DateTime.UtcNow) return "EXPIRED";
            if (ValidFrom.HasValue && ValidFrom.Value > DateTime.UtcNow) return "SCHEDULED";
            return "PUBLISHED";
        }
    }

    public string StatusBadgeClass => Status switch
    {
        "PUBLISHED" => "bg-success",
        "DRAFT" => "bg-secondary",
        "SCHEDULED" => "bg-info",
        "EXPIRED" => "bg-warning text-dark",
        _ => "bg-secondary"
    };

    public string TypeBadgeClass => Type switch
    {
        "GENERAL" => "bg-primary",
        "UPDATE" => "bg-info",
        "PROMOTION" => "bg-success",
        "ALERT" => "bg-danger",
        "POLICY" => "bg-warning text-dark",
        _ => "bg-secondary"
    };

    public string AudienceBadgeClass => TargetAudience switch
    {
        "ALL" => "bg-dark",
        "DP" => "bg-warning text-dark",
        "DPCM" => "bg-purple",
        "BC" or "DBC" => "bg-info",
        "EC" => "bg-success",
        _ => "bg-secondary"
    };
}

public class CreateNotificationViewModel
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public string Type { get; set; } = "GENERAL";
    public string TargetAudience { get; set; } = "ALL";
    public int Priority { get; set; } = 1;
    public bool IsPinned { get; set; }
    public DateTime? ValidFrom { get; set; }
    public DateTime? ValidUntil { get; set; }
    public bool PublishImmediately { get; set; }
}

public class NotificationAnalyticsViewModel
{
    public int TotalSent { get; set; }
    public int TotalViews { get; set; }
    public decimal ViewRate { get; set; }
    public Dictionary<string, int> ByType { get; set; } = new();
    public Dictionary<string, int> ByAudience { get; set; } = new();
    public List<NotificationTrendItem> DailyTrend { get; set; } = new();
}

public class NotificationTrendItem
{
    public DateTime Date { get; set; }
    public int Sent { get; set; }
    public int Views { get; set; }
}

// ===================================================
// REVENUE DASHBOARD VIEW MODELS
// ===================================================

public class RevenueDashboardViewModel
{
    // Summary Metrics
    public decimal TotalRevenue { get; set; }
    public decimal TotalRevenueToday { get; set; }
    public decimal TotalRevenueThisWeek { get; set; }
    public decimal TotalRevenueThisMonth { get; set; }
    public decimal PlatformCommission { get; set; }
    public decimal DPCMCommission { get; set; }
    public decimal TaxCollected { get; set; }
    public int TotalDeliveries { get; set; }
    public int DeliveriesToday { get; set; }
    public decimal AverageOrderValue { get; set; }

    // Charts Data
    public List<RevenueTrendItem> DailyRevenue { get; set; } = new();
    public Dictionary<string, decimal> RevenueByPaymentMethod { get; set; } = new();
    public Dictionary<string, decimal> RevenueByUserType { get; set; } = new();
    public List<TopDPCMRevenue> TopDPCMs { get; set; } = new();
    public List<RecentTransaction> RecentTransactions { get; set; } = new();
}

public class RevenueTrendItem
{
    public DateTime Date { get; set; }
    public decimal Revenue { get; set; }
    public int Deliveries { get; set; }
}

public class TopDPCMRevenue
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public decimal TotalRevenue { get; set; }
    public int TotalDeliveries { get; set; }
    public decimal Commission { get; set; }
}

public class RecentTransaction
{
    public Guid Id { get; set; }
    public string TransactionNumber { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // DELIVERY, RECHARGE, SUBSCRIPTION
    public decimal Amount { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string UserRole { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string Status { get; set; } = string.Empty;

    public string TypeBadgeClass => Type switch
    {
        "DELIVERY" => "bg-primary",
        "RECHARGE" => "bg-success",
        "SUBSCRIPTION" => "bg-info",
        _ => "bg-secondary"
    };

    public string StatusBadgeClass => Status switch
    {
        "COMPLETED" => "bg-success",
        "PENDING" => "bg-warning text-dark",
        "FAILED" => "bg-danger",
        _ => "bg-secondary"
    };
}
