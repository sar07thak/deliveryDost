using System.ComponentModel.DataAnnotations;

namespace DeliveryDost.Web.ViewModels.Dpcm;

/// <summary>
/// DPCM (Delivery Partner Channel Manager) Registration ViewModel
/// Simpler than DP registration - no vehicle/delivery info needed
/// </summary>
public class DpcmRegistrationViewModel
{
    public int CurrentStep { get; set; } = 1;
    public int TotalSteps { get; } = 3;

    // Step 1: Personal Info
    public DpcmPersonalInfoViewModel PersonalInfo { get; set; } = new();

    // Step 2: Bank Details
    public DpcmBankDetailsViewModel BankDetails { get; set; } = new();

    // Step 3: KYC Documents
    public DpcmKycViewModel KycDocuments { get; set; } = new();
}

/// <summary>
/// Step 1: Personal Information for DPCM
/// </summary>
public class DpcmPersonalInfoViewModel
{
    [Required(ErrorMessage = "Full name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required for DPCM")]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    [Display(Name = "Email Address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Date of birth is required")]
    [DataType(DataType.Date)]
    [Display(Name = "Date of Birth")]
    public DateTime? DOB { get; set; }

    [Required(ErrorMessage = "Gender is required")]
    [Display(Name = "Gender")]
    public string Gender { get; set; } = string.Empty;

    [Display(Name = "Profile Photo")]
    public string? ProfilePhotoUrl { get; set; }

    // Address
    [Required(ErrorMessage = "Address line 1 is required")]
    [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters")]
    [Display(Name = "Address Line 1")]
    public string AddressLine1 { get; set; } = string.Empty;

    [StringLength(200)]
    [Display(Name = "Address Line 2")]
    public string? AddressLine2 { get; set; }

    [Required(ErrorMessage = "City is required")]
    [Display(Name = "City")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "State is required")]
    [Display(Name = "State")]
    public string State { get; set; } = string.Empty;

    [Required(ErrorMessage = "Pincode is required")]
    [RegularExpression(@"^\d{6}$", ErrorMessage = "Pincode must be 6 digits")]
    [Display(Name = "Pincode")]
    public string Pincode { get; set; } = string.Empty;

    // DPCM specific
    [Display(Name = "Operating Area")]
    public string? OperatingArea { get; set; }

    [Display(Name = "Target Number of DPs")]
    [Range(1, 1000, ErrorMessage = "Target must be between 1 and 1000")]
    public int TargetDPCount { get; set; } = 10;
}

/// <summary>
/// Step 2: Bank Details for DPCM Commission Payouts
/// </summary>
public class DpcmBankDetailsViewModel
{
    [Required(ErrorMessage = "Account holder name is required")]
    [StringLength(100)]
    [Display(Name = "Account Holder Name")]
    public string AccountHolderName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Account number is required")]
    [RegularExpression(@"^\d{9,18}$", ErrorMessage = "Account number must be between 9 and 18 digits")]
    [Display(Name = "Account Number")]
    public string AccountNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please confirm account number")]
    [Compare("AccountNumber", ErrorMessage = "Account numbers do not match")]
    [Display(Name = "Confirm Account Number")]
    public string ConfirmAccountNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "IFSC code is required")]
    [RegularExpression(@"^[A-Z]{4}0[A-Z0-9]{6}$", ErrorMessage = "Invalid IFSC code format")]
    [Display(Name = "IFSC Code")]
    public string IFSCCode { get; set; } = string.Empty;

    [Display(Name = "Bank Name")]
    public string? BankName { get; set; }

    [Display(Name = "Branch Name")]
    public string? BranchName { get; set; }
}

/// <summary>
/// Step 3: KYC for DPCM
/// </summary>
public class DpcmKycViewModel
{
    // Aadhaar
    [Display(Name = "Aadhaar Number (Last 4 digits)")]
    [RegularExpression(@"^\d{4}$", ErrorMessage = "Enter last 4 digits of Aadhaar")]
    public string? AadhaarLast4 { get; set; }

    [Display(Name = "Verification Method")]
    public string AadhaarMethod { get; set; } = "DIGILOCKER";

    [Display(Name = "Aadhaar Document (Front)")]
    public string? AadhaarFrontUrl { get; set; }

    [Display(Name = "Aadhaar Document (Back)")]
    public string? AadhaarBackUrl { get; set; }

    // PAN
    [Required(ErrorMessage = "PAN number is required")]
    [RegularExpression(@"^[A-Z]{5}\d{4}[A-Z]$", ErrorMessage = "Invalid PAN format")]
    [Display(Name = "PAN Number")]
    public string PAN { get; set; } = string.Empty;

    [Display(Name = "Name as per PAN")]
    public string? NameAsPerPan { get; set; }

    // Verification statuses
    public string? AadhaarStatus { get; set; }
    public string? PANStatus { get; set; }
    public string? BankStatus { get; set; }
}

/// <summary>
/// DPCM Dashboard Overview
/// </summary>
public class DpcmDashboardViewModel
{
    public Guid UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string ReferralCode { get; set; } = string.Empty;

    // Stats
    public int TotalDPs { get; set; }
    public int ActiveDPs { get; set; }
    public int PendingKYC { get; set; }
    public decimal TotalCommission { get; set; }
    public decimal MonthlyCommission { get; set; }

    // Recent DPs
    public List<DPSummaryItem> RecentDPs { get; set; } = new();

    // Pending Actions
    public List<PendingActionItem> PendingActions { get; set; } = new();
}

public class DPSummaryItem
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public bool IsOnline { get; set; }
    public string KycStatus { get; set; } = "PENDING";
    public DateTime JoinedAt { get; set; }
    public int DeliveriesCompleted { get; set; }
    public int TotalDeliveries { get; set; }
    public decimal Rating { get; set; }
    public decimal TotalEarnings { get; set; }
}

public class PendingActionItem
{
    public string Type { get; set; } = string.Empty; // KYC_REVIEW, DP_ISSUE, etc.
    public string Description { get; set; } = string.Empty;
    public string ActionUrl { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// Extended DPCM Dashboard with Charts
/// </summary>
public class DpcmDashboardExtendedViewModel : DpcmDashboardViewModel
{
    // Chart Data
    public List<DPOnboardingTrendItem> OnboardingTrend { get; set; } = new();
    public List<DeliveryPerformanceItem> DeliveryPerformance { get; set; } = new();
    public List<CommissionTrendItem> CommissionTrend { get; set; } = new();

    // Performance Metrics
    public decimal AverageRating { get; set; }
    public int TotalDeliveriesThisMonth { get; set; }
    public int OnlineNow { get; set; }

    // Top Performers
    public List<TopPerformerItem> TopPerformers { get; set; } = new();
}

public class DPOnboardingTrendItem
{
    public string Month { get; set; } = string.Empty;
    public int NewDPs { get; set; }
    public int ActiveDPs { get; set; }
}

public class DeliveryPerformanceItem
{
    public string Date { get; set; } = string.Empty;
    public int Completed { get; set; }
    public int Cancelled { get; set; }
}

public class CommissionTrendItem
{
    public string Month { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}

public class TopPerformerItem
{
    public Guid DPId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int DeliveriesCompleted { get; set; }
    public decimal Rating { get; set; }
    public decimal Earnings { get; set; }
}

/// <summary>
/// DPCM Commission Report ViewModel
/// </summary>
public class DpcmCommissionReportViewModel
{
    public Guid DPCMId { get; set; }
    public string DPCMName { get; set; } = string.Empty;

    // Summary
    public decimal TotalCommissionEarned { get; set; }
    public decimal CommissionThisMonth { get; set; }
    public decimal CommissionLastMonth { get; set; }
    public decimal PendingSettlement { get; set; }
    public decimal CommissionRate { get; set; } // Percentage

    // Commission Breakdown by DP
    public List<DPCommissionItem> CommissionByDP { get; set; } = new();

    // Monthly Trend
    public List<CommissionTrendItem> MonthlyTrend { get; set; } = new();

    // Filters
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}

public class DPCommissionItem
{
    public Guid DPId { get; set; }
    public string DPName { get; set; } = string.Empty;
    public string DPPhone { get; set; } = string.Empty;
    public int DeliveriesCompleted { get; set; }
    public decimal DeliveryRevenue { get; set; }
    public decimal CommissionEarned { get; set; }
    public decimal CommissionRate { get; set; }
}

/// <summary>
/// DPCM Wallet ViewModel
/// </summary>
public class DpcmWalletViewModel
{
    public Guid WalletId { get; set; }
    public decimal CurrentBalance { get; set; }
    public decimal HoldBalance { get; set; }
    public decimal AvailableBalance => CurrentBalance - HoldBalance;
    public decimal TotalWithdrawn { get; set; }
    public decimal TotalEarned { get; set; }

    // Bank Details
    public string BankAccountNumber { get; set; } = string.Empty;
    public string BankIFSC { get; set; } = string.Empty;
    public string BankName { get; set; } = string.Empty;

    // Recent Transactions
    public List<DpcmWalletTransaction> RecentTransactions { get; set; } = new();

    // Pending Withdrawals
    public List<DpcmWithdrawalRequest> PendingWithdrawals { get; set; } = new();
}

public class DpcmWalletTransaction
{
    public Guid TransactionId { get; set; }
    public string Type { get; set; } = string.Empty; // COMMISSION, WITHDRAWAL, BONUS, DEDUCTION
    public decimal Amount { get; set; }
    public decimal BalanceAfter { get; set; }
    public string Description { get; set; } = string.Empty;
    public string ReferenceId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class DpcmWithdrawalRequest
{
    public Guid RequestId { get; set; }
    public decimal Amount { get; set; }
    public string Status { get; set; } = string.Empty;
    public string BankAccount { get; set; } = string.Empty;
    public DateTime RequestedAt { get; set; }
    public DateTime? ProcessedAt { get; set; }
}

/// <summary>
/// DPCM Settlement Report ViewModel
/// </summary>
public class DpcmSettlementReportViewModel
{
    public Guid DPCMId { get; set; }

    // Summary
    public decimal TotalSettled { get; set; }
    public decimal PendingSettlement { get; set; }
    public decimal NextSettlementAmount { get; set; }
    public DateTime? NextSettlementDate { get; set; }

    // Settlement History
    public List<DpcmSettlementItem> Settlements { get; set; } = new();

    // Filters
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public string? Status { get; set; }
}

public class DpcmSettlementItem
{
    public Guid SettlementId { get; set; }
    public string SettlementNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Status { get; set; } = string.Empty;
    public string BankAccount { get; set; } = string.Empty;
    public string UTR { get; set; } = string.Empty;
    public DateTime PeriodStart { get; set; }
    public DateTime PeriodEnd { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ProcessedAt { get; set; }
}

/// <summary>
/// DPCM Notification ViewModel
/// </summary>
public class DpcmNotificationsViewModel
{
    public List<DpcmNotificationItem> Notifications { get; set; } = new();
    public int UnreadCount { get; set; }
    public int TotalCount { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public int TotalPages { get; set; }
}

public class DpcmNotificationItem
{
    public Guid Id { get; set; }
    public string Type { get; set; } = string.Empty; // INFO, WARNING, SUCCESS, ALERT
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? ActionUrl { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}
