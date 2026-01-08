using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DeliveryDost.Web.ViewModels.Consumer;

public class SavedAddressesViewModel
{
    public List<SavedAddressItem> Addresses { get; set; } = new();
}

public class SavedAddressItem
{
    public Guid Id { get; set; }
    public string Label { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? Landmark { get; set; }
    public string? ContactName { get; set; }
    public string? ContactPhone { get; set; }
    public bool IsDefault { get; set; }
    public string AddressType { get; set; } = "Other"; // Home, Work, Other
    public DateTime CreatedAt { get; set; }
}

public class SavedAddressFormViewModel
{
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "Label is required")]
    [StringLength(50, ErrorMessage = "Label cannot exceed 50 characters")]
    [Display(Name = "Label")]
    public string Label { get; set; } = string.Empty;

    [Required(ErrorMessage = "Address is required")]
    [StringLength(500, ErrorMessage = "Address cannot exceed 500 characters")]
    [Display(Name = "Full Address")]
    public string Address { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "Landmark cannot exceed 200 characters")]
    [Display(Name = "Landmark (Optional)")]
    public string? Landmark { get; set; }

    [StringLength(100, ErrorMessage = "Contact name cannot exceed 100 characters")]
    [Display(Name = "Contact Name (Optional)")]
    public string? ContactName { get; set; }

    [Phone(ErrorMessage = "Please enter a valid phone number")]
    [Display(Name = "Contact Phone (Optional)")]
    public string? ContactPhone { get; set; }

    [Display(Name = "Set as Default")]
    public bool IsDefault { get; set; }

    [Required(ErrorMessage = "Address type is required")]
    [Display(Name = "Address Type")]
    public string AddressType { get; set; } = "Other";
}

#region Bank Accounts

public class ECBankAccountsViewModel
{
    public List<ECBankAccountItem> Accounts { get; set; } = new();
}

public class ECBankAccountItem
{
    public Guid Id { get; set; }
    public string BankName { get; set; } = string.Empty;
    public string AccountNumberMasked { get; set; } = string.Empty;
    public string IFSCCode { get; set; } = string.Empty;
    public string AccountHolderName { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
    public bool IsVerified { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ECBankAccountFormViewModel
{
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "Bank name is required")]
    [Display(Name = "Bank Name")]
    public string BankName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Account number is required")]
    [StringLength(20, MinimumLength = 9, ErrorMessage = "Account number must be 9-20 digits")]
    [RegularExpression(@"^\d{9,20}$", ErrorMessage = "Account number must contain only digits")]
    [Display(Name = "Account Number")]
    public string AccountNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please confirm account number")]
    [Compare(nameof(AccountNumber), ErrorMessage = "Account numbers do not match")]
    [Display(Name = "Confirm Account Number")]
    public string ConfirmAccountNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "IFSC code is required")]
    [RegularExpression(@"^[A-Z]{4}0[A-Z0-9]{6}$", ErrorMessage = "Invalid IFSC code format (e.g., SBIN0001234)")]
    [Display(Name = "IFSC Code")]
    public string IFSCCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Account holder name is required")]
    [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
    [Display(Name = "Account Holder Name")]
    public string AccountHolderName { get; set; } = string.Empty;

    [Display(Name = "Set as Default Account")]
    public bool IsDefault { get; set; }

    public static List<string> PopularBanks => new()
    {
        "State Bank of India",
        "HDFC Bank",
        "ICICI Bank",
        "Axis Bank",
        "Punjab National Bank",
        "Bank of Baroda",
        "Kotak Mahindra Bank",
        "IndusInd Bank",
        "Yes Bank",
        "Union Bank of India",
        "Canara Bank",
        "Bank of India",
        "Other"
    };
}

#endregion

#region Referral

public class ECReferralViewModel
{
    public string ReferralCode { get; set; } = string.Empty;
    public string ReferralLink { get; set; } = string.Empty;
    public int TotalReferrals { get; set; }
    public int SuccessfulReferrals { get; set; }
    public decimal TotalEarnings { get; set; }
    public decimal PendingEarnings { get; set; }
    public List<ReferralHistoryItem> RecentReferrals { get; set; } = new();
    public ReferralRewardsInfo Rewards { get; set; } = new();
}

public class ReferralHistoryItem
{
    public string ReferredName { get; set; } = string.Empty;
    public DateTime ReferredDate { get; set; }
    public string Status { get; set; } = string.Empty; // PENDING, COMPLETED, REWARDED
    public decimal? RewardAmount { get; set; }

    public string StatusBadgeClass => Status switch
    {
        "REWARDED" => "bg-success",
        "COMPLETED" => "bg-info",
        "PENDING" => "bg-warning text-dark",
        _ => "bg-secondary"
    };
}

public class ReferralRewardsInfo
{
    public decimal ReferrerReward { get; set; } = 50; // ₹50 for referrer
    public decimal RefereeReward { get; set; } = 25; // ₹25 for new user
    public int MinDeliveriesForReward { get; set; } = 1;
    public string? SpecialOffer { get; set; }
}

#endregion
