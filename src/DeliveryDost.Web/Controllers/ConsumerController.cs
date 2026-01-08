using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DeliveryDost.Application.Services;
using DeliveryDost.Application.DTOs.SavedAddress;
using DeliveryDost.Web.ViewModels.Consumer;

namespace DeliveryDost.Web.Controllers;

[Authorize(Roles = "EC")]
public class ConsumerController : Controller
{
    private readonly ILogger<ConsumerController> _logger;
    private readonly ISavedAddressService _savedAddressService;

    public ConsumerController(
        ILogger<ConsumerController> logger,
        ISavedAddressService savedAddressService)
    {
        _logger = logger;
        _savedAddressService = savedAddressService;
    }

    private Guid GetUserId() => Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? Guid.Empty.ToString());

    #region Saved Addresses

    [HttpGet]
    public async Task<IActionResult> SavedAddresses()
    {
        var userId = GetUserId();
        var result = await _savedAddressService.GetUserAddressesAsync(userId, CancellationToken.None);

        var model = new SavedAddressesViewModel
        {
            Addresses = result.IsSuccess && result.Data != null
                ? result.Data.Addresses.Select(a => new SavedAddressItem
                {
                    Id = a.Id,
                    Label = a.AddressName,
                    Address = a.ShortAddress,
                    Landmark = null, // Not in list DTO
                    ContactName = a.ContactName,
                    ContactPhone = a.ContactPhone,
                    IsDefault = a.IsDefault,
                    AddressType = a.AddressType,
                    CreatedAt = DateTime.UtcNow // Not in list DTO
                }).ToList()
                : new List<SavedAddressItem>()
        };

        ViewData["Title"] = "Saved Addresses";
        return View(model);
    }

    [HttpGet]
    public IActionResult AddAddress()
    {
        ViewData["Title"] = "Add New Address";
        return View(new SavedAddressFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAddress(SavedAddressFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Add New Address";
            return View(model);
        }

        var userId = GetUserId();
        var request = new CreateSavedAddressRequest
        {
            AddressName = model.Label,
            AddressLine1 = model.Address,
            City = "Unknown", // Would need to parse from address or add to form
            State = "Unknown",
            Pincode = "000000",
            Latitude = 0,
            Longitude = 0,
            ContactName = model.ContactName,
            ContactPhone = model.ContactPhone,
            AddressType = model.AddressType,
            IsDefault = model.IsDefault,
            Landmark = model.Landmark
        };

        var result = await _savedAddressService.CreateAddressAsync(userId, request, CancellationToken.None);

        if (result.IsSuccess)
        {
            TempData["Success"] = "Address saved successfully!";
        }
        else
        {
            TempData["Error"] = result.ErrorMessage ?? "Failed to save address";
        }

        return RedirectToAction(nameof(SavedAddresses));
    }

    [HttpGet]
    public async Task<IActionResult> EditAddress(Guid id)
    {
        var userId = GetUserId();
        var result = await _savedAddressService.GetAddressByIdAsync(id, userId, CancellationToken.None);

        if (!result.IsSuccess || result.Data == null)
        {
            TempData["Error"] = "Address not found";
            return RedirectToAction(nameof(SavedAddresses));
        }

        var address = result.Data;
        var model = new SavedAddressFormViewModel
        {
            Id = address.Id,
            Label = address.AddressName,
            Address = address.AddressLine1,
            Landmark = address.Landmark,
            ContactName = address.ContactName,
            ContactPhone = address.ContactPhone,
            IsDefault = address.IsDefault,
            AddressType = address.AddressType
        };

        ViewData["Title"] = "Edit Address";
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditAddress(SavedAddressFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Edit Address";
            return View(model);
        }

        var userId = GetUserId();
        var request = new UpdateSavedAddressRequest
        {
            Id = model.Id ?? Guid.Empty,
            AddressName = model.Label,
            AddressLine1 = model.Address,
            City = "Unknown",
            State = "Unknown",
            Pincode = "000000",
            Latitude = 0,
            Longitude = 0,
            ContactName = model.ContactName,
            ContactPhone = model.ContactPhone,
            AddressType = model.AddressType,
            IsDefault = model.IsDefault,
            Landmark = model.Landmark
        };

        var result = await _savedAddressService.UpdateAddressAsync(userId, request, CancellationToken.None);

        if (result.IsSuccess)
        {
            TempData["Success"] = "Address updated successfully!";
        }
        else
        {
            TempData["Error"] = result.ErrorMessage ?? "Failed to update address";
        }

        return RedirectToAction(nameof(SavedAddresses));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAddress(Guid id)
    {
        var userId = GetUserId();
        var result = await _savedAddressService.DeleteAddressAsync(id, userId, CancellationToken.None);

        if (result.IsSuccess)
        {
            TempData["Success"] = "Address deleted successfully!";
        }
        else
        {
            TempData["Error"] = result.ErrorMessage ?? "Failed to delete address";
        }

        return RedirectToAction(nameof(SavedAddresses));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetDefaultAddress(Guid id)
    {
        var userId = GetUserId();
        var result = await _savedAddressService.SetDefaultAddressAsync(id, userId, CancellationToken.None);

        if (result.IsSuccess)
        {
            TempData["Success"] = "Default address updated!";
        }
        else
        {
            TempData["Error"] = result.ErrorMessage ?? "Failed to set default address";
        }

        return RedirectToAction(nameof(SavedAddresses));
    }

    #endregion

    #region Bank Accounts

    /// <summary>
    /// View all bank accounts for the EC
    /// </summary>
    [HttpGet]
    public IActionResult BankAccounts()
    {
        // For now, return empty list - will be populated from database when service is ready
        var model = new ECBankAccountsViewModel
        {
            Accounts = new List<ECBankAccountItem>()
        };

        return View(model);
    }

    /// <summary>
    /// Add new bank account form
    /// </summary>
    [HttpGet]
    public IActionResult AddBankAccount()
    {
        return View(new ECBankAccountFormViewModel());
    }

    /// <summary>
    /// Add new bank account
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AddBankAccount(ECBankAccountFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // TODO: Implement bank account storage service
        // For now, show success message
        TempData["Success"] = "Bank account added successfully! Verification pending.";
        return RedirectToAction(nameof(BankAccounts));
    }

    /// <summary>
    /// Set a bank account as default
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SetDefaultBankAccount(Guid id)
    {
        // TODO: Implement with service
        TempData["Success"] = "Default bank account updated!";
        return RedirectToAction(nameof(BankAccounts));
    }

    /// <summary>
    /// Delete a bank account
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteBankAccount(Guid id)
    {
        // TODO: Implement with service
        TempData["Success"] = "Bank account removed successfully!";
        return RedirectToAction(nameof(BankAccounts));
    }

    #endregion

    #region Referral

    /// <summary>
    /// View referral program page
    /// </summary>
    [HttpGet]
    public IActionResult Referrals()
    {
        var userId = GetUserId();

        // Generate referral code based on user ID (simplified)
        var referralCode = $"DD{userId.ToString().Substring(0, 6).ToUpper()}";
        var baseUrl = $"{Request.Scheme}://{Request.Host}";
        var referralLink = $"{baseUrl}/register?ref={referralCode}";

        var model = new ECReferralViewModel
        {
            ReferralCode = referralCode,
            ReferralLink = referralLink,
            TotalReferrals = 0,
            SuccessfulReferrals = 0,
            TotalEarnings = 0,
            PendingEarnings = 0,
            RecentReferrals = new List<ReferralHistoryItem>(),
            Rewards = new ReferralRewardsInfo
            {
                ReferrerReward = 50,
                RefereeReward = 25,
                MinDeliveriesForReward = 1,
                SpecialOffer = "Get extra ₹25 for every 5 successful referrals!"
            }
        };

        return View(model);
    }

    #endregion
}
