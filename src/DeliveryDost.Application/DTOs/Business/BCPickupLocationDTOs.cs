using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DeliveryDost.Application.DTOs.Business;

/// <summary>
/// Response for getting pickup locations
/// </summary>
public class GetPickupLocationsResponse
{
    public List<PickupLocationDto> Locations { get; set; } = new();
    public int TotalCount { get; set; }
}

/// <summary>
/// Pickup location DTO
/// </summary>
public class PickupLocationDto
{
    public Guid Id { get; set; }
    public string LocationName { get; set; } = string.Empty;
    public string AddressLine1 { get; set; } = string.Empty;
    public string? AddressLine2 { get; set; }
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Pincode { get; set; } = string.Empty;
    public string FullAddress => $"{AddressLine1}{(string.IsNullOrEmpty(AddressLine2) ? "" : ", " + AddressLine2)}, {City}, {State} - {Pincode}";
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public string? ContactName { get; set; }
    public string? ContactPhone { get; set; }
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

/// <summary>
/// Request to create a pickup location
/// </summary>
public class CreatePickupLocationRequest
{
    [Required(ErrorMessage = "Location name is required")]
    [StringLength(100, ErrorMessage = "Location name cannot exceed 100 characters")]
    public string LocationName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Address is required")]
    [StringLength(500, ErrorMessage = "Address cannot exceed 500 characters")]
    public string AddressLine1 { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Address line 2 cannot exceed 500 characters")]
    public string? AddressLine2 { get; set; }

    [Required(ErrorMessage = "City is required")]
    [StringLength(100, ErrorMessage = "City cannot exceed 100 characters")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "State is required")]
    [StringLength(100, ErrorMessage = "State cannot exceed 100 characters")]
    public string State { get; set; } = string.Empty;

    [Required(ErrorMessage = "Pincode is required")]
    [RegularExpression(@"^\d{6}$", ErrorMessage = "Pincode must be 6 digits")]
    public string Pincode { get; set; } = string.Empty;

    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }

    [StringLength(100, ErrorMessage = "Contact name cannot exceed 100 characters")]
    public string? ContactName { get; set; }

    [Phone(ErrorMessage = "Invalid phone number")]
    public string? ContactPhone { get; set; }

    public bool IsDefault { get; set; }
}

/// <summary>
/// Request to update a pickup location
/// </summary>
public class UpdatePickupLocationRequest : CreatePickupLocationRequest
{
    [Required]
    public Guid Id { get; set; }
}

/// <summary>
/// BC Bank Account DTO (stored in BusinessConsumerProfile)
/// </summary>
public class BCBankAccountDto
{
    public string? AccountNumber { get; set; }
    public string? AccountNumberMasked => !string.IsNullOrEmpty(AccountNumber) && AccountNumber.Length > 4
        ? $"****{AccountNumber[^4..]}"
        : AccountNumber;
    public string? IFSCCode { get; set; }
    public string? AccountHolderName { get; set; }
    public string? BankName { get; set; }
    public bool IsVerified { get; set; }
}

/// <summary>
/// Request to update bank account
/// </summary>
public class UpdateBankAccountRequest
{
    [Required(ErrorMessage = "Account number is required")]
    [StringLength(20, MinimumLength = 9, ErrorMessage = "Account number must be between 9-20 digits")]
    public string AccountNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "IFSC code is required")]
    [RegularExpression(@"^[A-Z]{4}0[A-Z0-9]{6}$", ErrorMessage = "Invalid IFSC code format")]
    public string IFSCCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Account holder name is required")]
    [StringLength(100, ErrorMessage = "Account holder name cannot exceed 100 characters")]
    public string AccountHolderName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Bank name is required")]
    [StringLength(100, ErrorMessage = "Bank name cannot exceed 100 characters")]
    public string BankName { get; set; } = string.Empty;
}

/// <summary>
/// BC Subscription Status DTO
/// </summary>
public class BCSubscriptionStatusDto
{
    public Guid? SubscriptionId { get; set; }
    public string? PlanName { get; set; }
    public string? PlanType { get; set; }
    public string? Status { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public DateTime? NextBillingDate { get; set; }
    public int DeliveriesUsed { get; set; }
    public int DeliveryQuota { get; set; }
    public decimal AmountPaid { get; set; }
    public bool AutoRenew { get; set; }
    public List<SubscriptionPlanDto> AvailablePlans { get; set; } = new();
    public List<SubscriptionInvoiceDto> RecentInvoices { get; set; } = new();
}

/// <summary>
/// Subscription plan DTO
/// </summary>
public class SubscriptionPlanDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string BillingCycle { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? DiscountedPrice { get; set; }
    public int DeliveryQuota { get; set; }
    public decimal? PerDeliveryDiscount { get; set; }
    public bool PrioritySupport { get; set; }
    public bool AdvancedAnalytics { get; set; }
    public List<string> Features { get; set; } = new();
}

/// <summary>
/// Subscription invoice DTO
/// </summary>
public class SubscriptionInvoiceDto
{
    public Guid Id { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public string BillingPeriod { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime DueDate { get; set; }
    public DateTime? PaidAt { get; set; }
}
