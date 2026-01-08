using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace DeliveryDost.Web.ViewModels.Business;

#region Bulk Delivery ViewModels

public class BulkDeliveryViewModel
{
    public List<BulkDeliveryItemViewModel> Deliveries { get; set; } = new();
    public int TotalCount { get; set; }
    public int SuccessCount { get; set; }
    public int FailedCount { get; set; }
    public decimal TotalEstimatedCost { get; set; }
    public List<BulkDeliveryError> Errors { get; set; } = new();
}

public class BulkUploadViewModel
{
    [Display(Name = "Upload CSV File")]
    public IFormFile? CsvFile { get; set; }

    public string? SampleCsvUrl => "/sample/bulk-delivery-template.csv";
}

public class BulkDeliveryItemViewModel
{
    public int RowNumber { get; set; }
    public string PickupAddress { get; set; } = string.Empty;
    public string PickupContactName { get; set; } = string.Empty;
    public string PickupContactPhone { get; set; } = string.Empty;
    public string DropAddress { get; set; } = string.Empty;
    public string DropContactName { get; set; } = string.Empty;
    public string DropContactPhone { get; set; } = string.Empty;
    public decimal WeightKg { get; set; }
    public string PackageType { get; set; } = "PARCEL";
    public string Priority { get; set; } = "STANDARD";
    public string? SpecialInstructions { get; set; }
    public decimal EstimatedPrice { get; set; }
    public bool IsValid { get; set; }
    public string? ValidationError { get; set; }
}

public class BulkDeliveryError
{
    public int RowNumber { get; set; }
    public string Field { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

public class BulkDeliveryConfirmViewModel
{
    public List<BulkDeliveryItemViewModel> ValidDeliveries { get; set; } = new();
    public int TotalCount { get; set; }
    public decimal TotalEstimatedCost { get; set; }
    public decimal WalletBalance { get; set; }
    public bool HasSufficientBalance => WalletBalance >= TotalEstimatedCost;
    public string? SessionKey { get; set; }
}

public class BulkDeliveryResultViewModel
{
    public int TotalRequested { get; set; }
    public int SuccessCount { get; set; }
    public int FailedCount { get; set; }
    public List<BulkDeliveryCreatedItem> CreatedDeliveries { get; set; } = new();
    public List<BulkDeliveryError> Errors { get; set; } = new();
}

public class BulkDeliveryCreatedItem
{
    public Guid DeliveryId { get; set; }
    public int RowNumber { get; set; }
    public string DropAddress { get; set; } = string.Empty;
    public string Status { get; set; } = "CREATED";
}

public class BulkDeliveryHistoryViewModel
{
    public List<BulkDeliveryBatchItem> Batches { get; set; } = new();
    public int TotalBatches { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalBatches / PageSize);
}

public class BulkDeliveryBatchItem
{
    public Guid BatchId { get; set; }
    public DateTime CreatedAt { get; set; }
    public int TotalDeliveries { get; set; }
    public int CompletedDeliveries { get; set; }
    public int InProgressDeliveries { get; set; }
    public int FailedDeliveries { get; set; }
    public decimal TotalCost { get; set; }
    public string Status { get; set; } = string.Empty;

    public string StatusBadgeClass => Status switch
    {
        "COMPLETED" => "bg-success",
        "IN_PROGRESS" => "bg-info",
        "PARTIAL" => "bg-warning",
        "FAILED" => "bg-danger",
        _ => "bg-secondary"
    };
}

#endregion

#region Subscription ViewModels

public class SubscriptionListViewModel
{
    public List<SubscriptionPlanViewModel> Plans { get; set; } = new();
    public SubscriptionViewModel? CurrentSubscription { get; set; }
    public bool HasActiveSubscription => CurrentSubscription != null && CurrentSubscription.IsActive;
}

public class SubscriptionPlanViewModel
{
    public string PlanId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal MonthlyPrice { get; set; }
    public decimal AnnualPrice { get; set; }
    public decimal DiscountPercent { get; set; }
    public List<string> Features { get; set; } = new();
    public bool IsPopular { get; set; }
    public bool IsCurrentPlan { get; set; }
    public int MaxDeliveriesPerMonth { get; set; }
    public decimal DiscountOnDeliveries { get; set; }
    public bool HasPrioritySupport { get; set; }
    public bool HasDedicatedManager { get; set; }
    public bool HasApiAccess { get; set; }
}

public class SubscriptionViewModel
{
    public Guid Id { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public string PlanId { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsActive { get; set; }
    public bool IsAutoRenew { get; set; }
    public string BillingCycle { get; set; } = "MONTHLY";
    public decimal PricePerCycle { get; set; }
    public int DeliveriesUsed { get; set; }
    public int DeliveriesLimit { get; set; }
    public decimal DeliveryDiscount { get; set; }
    public int DaysRemaining => (EndDate - DateTime.UtcNow).Days;
    public decimal UsagePercent => DeliveriesLimit > 0 ? (decimal)DeliveriesUsed / DeliveriesLimit * 100 : 0;

    public string StatusBadgeClass => IsActive ? "bg-success" : "bg-secondary";
    public string StatusText => IsActive ? "Active" : "Expired";
}

public class SubscribeViewModel
{
    public string PlanId { get; set; } = string.Empty;
    public string PlanName { get; set; } = string.Empty;

    [Display(Name = "Billing Cycle")]
    public string BillingCycle { get; set; } = "MONTHLY";

    public decimal Price { get; set; }
    public decimal WalletBalance { get; set; }
    public bool HasSufficientBalance => WalletBalance >= Price;

    [Display(Name = "Auto-Renew")]
    public bool AutoRenew { get; set; } = true;

    [Display(Name = "I agree to the terms and conditions")]
    [Required(ErrorMessage = "You must agree to the terms and conditions")]
    public bool AgreeToTerms { get; set; }
}

public class SubscriptionHistoryViewModel
{
    public List<SubscriptionHistoryItem> History { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}

public class SubscriptionHistoryItem
{
    public Guid Id { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal AmountPaid { get; set; }
    public string PaymentStatus { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}

#endregion

#region Pickup Locations

public class PickupLocationsViewModel
{
    public List<PickupLocationItem> Locations { get; set; } = new();
}

public class PickupLocationItem
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string ContactName { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
}

public class PickupLocationFormViewModel
{
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "Location name is required")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Address is required")]
    [StringLength(500)]
    public string Address { get; set; } = string.Empty;

    [StringLength(100)]
    public string? City { get; set; }

    [StringLength(100)]
    public string? State { get; set; }

    [StringLength(6)]
    public string? Pincode { get; set; }

    [StringLength(100)]
    public string? ContactName { get; set; }

    [Phone(ErrorMessage = "Invalid phone number")]
    public string? ContactPhone { get; set; }

    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public bool IsDefault { get; set; }
}

#endregion

#region Bank Accounts

public class BankAccountsViewModel
{
    public List<BankAccountItem> Accounts { get; set; } = new();
}

public class BankAccountItem
{
    public Guid Id { get; set; }
    public string BankName { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;
    public string IFSCCode { get; set; } = string.Empty;
    public string AccountHolderName { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
    public bool IsVerified { get; set; }
}

public class BankAccountFormViewModel
{
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "Bank name is required")]
    public string BankName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Account number is required")]
    [StringLength(20, MinimumLength = 9)]
    public string AccountNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirm account number")]
    [Compare(nameof(AccountNumber), ErrorMessage = "Account numbers do not match")]
    public string ConfirmAccountNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "IFSC code is required")]
    [RegularExpression(@"^[A-Z]{4}0[A-Z0-9]{6}$", ErrorMessage = "Invalid IFSC code format")]
    public string IFSCCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Account holder name is required")]
    public string AccountHolderName { get; set; } = string.Empty;

    public bool IsDefault { get; set; }
}

#endregion

#region BC Subscription Page

public class BCSubscriptionPageViewModel
{
    public string CurrentPlan { get; set; } = "Free";
    public DateTime? PlanExpiry { get; set; }
    public int UsedDeliveries { get; set; }
    public int AllowedDeliveries { get; set; }
    public int DeliveriesUsed { get; set; }
    public int DeliveryQuota { get; set; }
    public List<BCSubscriptionPlan> AvailablePlans { get; set; } = new();
    public List<BCPaymentHistoryItem> PaymentHistory { get; set; } = new();
}

public class BCSubscriptionPlan
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int DeliveriesPerMonth { get; set; } // -1 for unlimited
    public string[] Features { get; set; } = Array.Empty<string>();

    public string DeliveryLimit => DeliveriesPerMonth == -1 ? "Unlimited" : $"{DeliveriesPerMonth:N0}/month";
}

public class BCPaymentHistoryItem
{
    public Guid Id { get; set; }
    public string TransactionId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Plan { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime PaymentDate { get; set; }
    public DateTime Date { get; set; }

    public string StatusBadgeClass => Status switch
    {
        "SUCCESS" or "PAID" => "bg-success",
        "PENDING" => "bg-warning",
        "FAILED" => "bg-danger",
        _ => "bg-secondary"
    };
}

#endregion

#region API Settings

public class ApiSettingsViewModel
{
    public bool HasApiAccess { get; set; }
    public string? ApiKey { get; set; }
    public string? ApiSecret { get; set; }
    public string? WebhookUrl { get; set; }
    public string? WebhookSecret { get; set; }
    public DateTime? ApiKeyCreatedAt { get; set; }
    public List<ApiCallItem> ApiCalls { get; set; } = new();
    public ApiDocumentation Documentation { get; set; } = new();

    // API Usage Analytics
    public ApiUsageAnalytics Analytics { get; set; } = new();
}

/// <summary>
/// API Usage Analytics for BC dashboard
/// </summary>
public class ApiUsageAnalytics
{
    // Current period stats
    public int TotalCallsToday { get; set; }
    public int TotalCallsThisMonth { get; set; }
    public int SuccessfulCalls { get; set; }
    public int FailedCalls { get; set; }
    public int RateLimitHits { get; set; }
    public double AverageResponseTimeMs { get; set; }

    // Rate limits
    public int DailyLimit { get; set; } = 1000;
    public int MonthlyLimit { get; set; } = 30000;
    public int CurrentDailyUsage { get; set; }
    public int CurrentMonthlyUsage { get; set; }

    // Calculated properties
    public decimal DailyUsagePercent => DailyLimit > 0 ? (decimal)CurrentDailyUsage / DailyLimit * 100 : 0;
    public decimal MonthlyUsagePercent => MonthlyLimit > 0 ? (decimal)CurrentMonthlyUsage / MonthlyLimit * 100 : 0;
    public decimal SuccessRate => TotalCallsThisMonth > 0 ? (decimal)SuccessfulCalls / TotalCallsThisMonth * 100 : 100;

    // Trend data for charts (last 7 days)
    public List<ApiDailyStats> DailyStats { get; set; } = new();

    // Top endpoints
    public List<ApiEndpointUsage> TopEndpoints { get; set; } = new();

    // Recent errors
    public List<ApiErrorItem> RecentErrors { get; set; } = new();
}

public class ApiDailyStats
{
    public DateTime Date { get; set; }
    public int Calls { get; set; }
    public int Errors { get; set; }
    public double AvgResponseTime { get; set; }
}

public class ApiEndpointUsage
{
    public string Endpoint { get; set; } = string.Empty;
    public string Method { get; set; } = string.Empty;
    public int CallCount { get; set; }
    public decimal SuccessRate { get; set; }
    public double AvgResponseTimeMs { get; set; }

    public string MethodBadgeClass => Method switch
    {
        "GET" => "bg-success",
        "POST" => "bg-primary",
        "PUT" => "bg-warning",
        "DELETE" => "bg-danger",
        _ => "bg-secondary"
    };
}

public class ApiErrorItem
{
    public DateTime Timestamp { get; set; }
    public string Endpoint { get; set; } = string.Empty;
    public int StatusCode { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
    public string RequestId { get; set; } = string.Empty;

    public string StatusBadgeClass => StatusCode switch
    {
        >= 500 => "bg-danger",
        >= 400 => "bg-warning",
        _ => "bg-secondary"
    };
}

public class ApiCallItem
{
    public string Endpoint { get; set; } = string.Empty;
    public string Method { get; set; } = string.Empty;
    public int StatusCode { get; set; }
    public DateTime Timestamp { get; set; }
    public int ResponseTimeMs { get; set; }
}

public class ApiDocumentation
{
    public string BaseUrl { get; set; } = string.Empty;
    public List<ApiEndpoint> Endpoints { get; set; } = new();
}

public class ApiEndpoint
{
    public string Method { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public string MethodBadgeClass => Method switch
    {
        "GET" => "bg-success",
        "POST" => "bg-primary",
        "PUT" => "bg-warning",
        "DELETE" => "bg-danger",
        _ => "bg-secondary"
    };
}

#endregion
