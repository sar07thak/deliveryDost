using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DeliveryDost.Application.Services;
using DeliveryDost.Application.DTOs.Business;
using DeliveryDost.Web.ViewModels.Business;

namespace DeliveryDost.Web.Controllers;

[Authorize(Roles = "BC,DBC")]
public class BusinessController : Controller
{
    private readonly ILogger<BusinessController> _logger;
    private readonly IBCPickupLocationService _pickupLocationService;
    private readonly IBCBankAccountService _bankAccountService;
    private readonly IBCSubscriptionService _subscriptionService;
    private readonly IBCApiService _apiService;

    public BusinessController(
        ILogger<BusinessController> logger,
        IBCPickupLocationService pickupLocationService,
        IBCBankAccountService bankAccountService,
        IBCSubscriptionService subscriptionService,
        IBCApiService apiService)
    {
        _logger = logger;
        _pickupLocationService = pickupLocationService;
        _bankAccountService = bankAccountService;
        _subscriptionService = subscriptionService;
        _apiService = apiService;
    }

    private Guid GetUserId() => Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? Guid.Empty.ToString());

    #region Pickup Locations

    [HttpGet]
    public async Task<IActionResult> PickupLocations()
    {
        var userId = GetUserId();
        var result = await _pickupLocationService.GetPickupLocationsAsync(userId);

        var model = new PickupLocationsViewModel
        {
            Locations = result.IsSuccess && result.Data != null
                ? result.Data.Locations.Select(l => new PickupLocationItem
                {
                    Id = l.Id,
                    Name = l.LocationName,
                    Address = l.FullAddress,
                    ContactName = l.ContactName ?? "",
                    ContactPhone = l.ContactPhone ?? "",
                    IsDefault = l.IsDefault
                }).ToList()
                : new List<PickupLocationItem>()
        };

        ViewData["Title"] = "Pickup Locations";
        return View(model);
    }

    [HttpGet]
    public IActionResult AddPickupLocation()
    {
        ViewData["Title"] = "Add Pickup Location";
        return View(new PickupLocationFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddPickupLocation(PickupLocationFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Add Pickup Location";
            return View(model);
        }

        var userId = GetUserId();
        var request = new CreatePickupLocationRequest
        {
            LocationName = model.Name,
            AddressLine1 = model.Address,
            City = model.City ?? "Unknown",
            State = model.State ?? "Unknown",
            Pincode = model.Pincode ?? "000000",
            ContactName = model.ContactName,
            ContactPhone = model.ContactPhone,
            IsDefault = model.IsDefault
        };

        var result = await _pickupLocationService.CreatePickupLocationAsync(userId, request);

        if (result.IsSuccess)
        {
            TempData["Success"] = "Pickup location added successfully!";
        }
        else
        {
            TempData["Error"] = result.ErrorMessage ?? "Failed to add pickup location";
        }

        return RedirectToAction(nameof(PickupLocations));
    }

    [HttpGet]
    public async Task<IActionResult> EditPickupLocation(Guid id)
    {
        var userId = GetUserId();
        var result = await _pickupLocationService.GetPickupLocationByIdAsync(id, userId);

        if (!result.IsSuccess || result.Data == null)
        {
            TempData["Error"] = "Pickup location not found";
            return RedirectToAction(nameof(PickupLocations));
        }

        var location = result.Data;
        var model = new PickupLocationFormViewModel
        {
            Id = location.Id,
            Name = location.LocationName,
            Address = location.AddressLine1,
            City = location.City,
            State = location.State,
            Pincode = location.Pincode,
            ContactName = location.ContactName,
            ContactPhone = location.ContactPhone,
            IsDefault = location.IsDefault
        };

        ViewData["Title"] = "Edit Pickup Location";
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditPickupLocation(PickupLocationFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Edit Pickup Location";
            return View(model);
        }

        var userId = GetUserId();
        var request = new UpdatePickupLocationRequest
        {
            Id = model.Id ?? Guid.Empty,
            LocationName = model.Name,
            AddressLine1 = model.Address,
            City = model.City ?? "Unknown",
            State = model.State ?? "Unknown",
            Pincode = model.Pincode ?? "000000",
            ContactName = model.ContactName,
            ContactPhone = model.ContactPhone,
            IsDefault = model.IsDefault
        };

        var result = await _pickupLocationService.UpdatePickupLocationAsync(userId, request);

        if (result.IsSuccess)
        {
            TempData["Success"] = "Pickup location updated successfully!";
        }
        else
        {
            TempData["Error"] = result.ErrorMessage ?? "Failed to update pickup location";
        }

        return RedirectToAction(nameof(PickupLocations));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePickupLocation(Guid id)
    {
        var userId = GetUserId();
        var result = await _pickupLocationService.DeletePickupLocationAsync(id, userId);

        if (result.IsSuccess)
        {
            TempData["Success"] = "Pickup location deleted successfully!";
        }
        else
        {
            TempData["Error"] = result.ErrorMessage ?? "Failed to delete pickup location";
        }

        return RedirectToAction(nameof(PickupLocations));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetDefaultPickupLocation(Guid id)
    {
        var userId = GetUserId();
        var result = await _pickupLocationService.SetDefaultPickupLocationAsync(id, userId);

        if (result.IsSuccess)
        {
            TempData["Success"] = "Default pickup location updated!";
        }
        else
        {
            TempData["Error"] = result.ErrorMessage ?? "Failed to set default pickup location";
        }

        return RedirectToAction(nameof(PickupLocations));
    }

    #endregion

    #region Bank Accounts

    [HttpGet]
    public async Task<IActionResult> BankAccounts()
    {
        var userId = GetUserId();
        var result = await _bankAccountService.GetBankAccountAsync(userId);

        var model = new BankAccountsViewModel
        {
            Accounts = new List<BankAccountItem>()
        };

        if (result.IsSuccess && result.Data != null)
        {
            model.Accounts.Add(new BankAccountItem
            {
                Id = Guid.NewGuid(), // BC only has one bank account in profile
                BankName = result.Data.BankName ?? "Unknown",
                AccountNumber = result.Data.AccountNumberMasked ?? "****",
                IFSCCode = result.Data.IFSCCode ?? "",
                AccountHolderName = result.Data.AccountHolderName ?? "",
                IsDefault = true,
                IsVerified = result.Data.IsVerified
            });
        }

        ViewData["Title"] = "Bank Accounts";
        return View(model);
    }

    [HttpGet]
    public IActionResult AddBankAccount()
    {
        ViewData["Title"] = "Add Bank Account";
        return View(new BankAccountFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddBankAccount(BankAccountFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Add Bank Account";
            return View(model);
        }

        var userId = GetUserId();
        var request = new UpdateBankAccountRequest
        {
            AccountNumber = model.AccountNumber,
            IFSCCode = model.IFSCCode,
            AccountHolderName = model.AccountHolderName,
            BankName = model.BankName
        };

        var result = await _bankAccountService.UpdateBankAccountAsync(userId, request);

        if (result.IsSuccess)
        {
            TempData["Success"] = "Bank account added. Verification pending.";
        }
        else
        {
            TempData["Error"] = result.ErrorMessage ?? "Failed to add bank account";
        }

        return RedirectToAction(nameof(BankAccounts));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteBankAccount(Guid id)
    {
        var userId = GetUserId();
        var result = await _bankAccountService.DeleteBankAccountAsync(userId);

        if (result.IsSuccess)
        {
            TempData["Success"] = "Bank account removed successfully!";
        }
        else
        {
            TempData["Error"] = result.ErrorMessage ?? "Failed to remove bank account";
        }

        return RedirectToAction(nameof(BankAccounts));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SetDefaultBankAccount(Guid id)
    {
        // BC only has one bank account, so this is always default
        TempData["Success"] = "Default bank account updated!";
        return RedirectToAction(nameof(BankAccounts));
    }

    #endregion

    #region Subscription

    [HttpGet]
    public async Task<IActionResult> Subscription()
    {
        var userId = GetUserId();
        var result = await _subscriptionService.GetSubscriptionStatusAsync(userId);

        var model = new BCSubscriptionPageViewModel
        {
            CurrentPlan = result.IsSuccess && result.Data != null ? result.Data.PlanName ?? "Free" : "Free",
            PlanExpiry = result.IsSuccess && result.Data != null ? result.Data.EndDate : null,
            DeliveriesUsed = result.IsSuccess && result.Data != null ? result.Data.DeliveriesUsed : 0,
            DeliveryQuota = result.IsSuccess && result.Data != null ? result.Data.DeliveryQuota : 50,
            AvailablePlans = result.IsSuccess && result.Data != null
                ? result.Data.AvailablePlans.Select(p => new BCSubscriptionPlan
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    DeliveriesPerMonth = p.DeliveryQuota,
                    Features = p.Features.ToArray()
                }).ToList()
                : new List<BCSubscriptionPlan>
                {
                    new() { Name = "Free", Price = 0, DeliveriesPerMonth = 50, Features = new[] { "50 deliveries/month", "Basic support", "Standard tracking" } },
                    new() { Name = "Starter", Price = 999, DeliveriesPerMonth = 200, Features = new[] { "200 deliveries/month", "Priority support", "Real-time tracking", "Bulk upload" } },
                    new() { Name = "Business", Price = 2999, DeliveriesPerMonth = 1000, Features = new[] { "1000 deliveries/month", "24/7 support", "API access", "Dedicated manager", "Custom branding" } },
                    new() { Name = "Enterprise", Price = 9999, DeliveriesPerMonth = -1, Features = new[] { "Unlimited deliveries", "Premium support", "Full API access", "SLA guarantee", "Custom integrations" } }
                },
            PaymentHistory = result.IsSuccess && result.Data != null
                ? result.Data.RecentInvoices.Select(i => new BCPaymentHistoryItem
                {
                    Date = i.PaidAt ?? i.DueDate,
                    Plan = result.Data.PlanName ?? "Unknown",
                    Amount = i.TotalAmount,
                    Status = i.Status
                }).ToList()
                : new List<BCPaymentHistoryItem>()
        };

        ViewData["Title"] = "Subscription";
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpgradePlan(Guid planId)
    {
        var userId = GetUserId();
        var result = await _subscriptionService.SubscribeToPlanAsync(userId, planId);

        if (result.IsSuccess)
        {
            TempData["Success"] = "Subscription upgraded successfully!";
        }
        else
        {
            TempData["Error"] = result.ErrorMessage ?? "Failed to upgrade subscription";
        }

        return RedirectToAction(nameof(Subscription));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelSubscription(string reason)
    {
        var userId = GetUserId();
        var result = await _subscriptionService.CancelSubscriptionAsync(userId, reason);

        if (result.IsSuccess)
        {
            TempData["Success"] = "Subscription cancelled.";
        }
        else
        {
            TempData["Error"] = result.ErrorMessage ?? "Failed to cancel subscription";
        }

        return RedirectToAction(nameof(Subscription));
    }

    #endregion

    #region API Settings

    [HttpGet]
    public async Task<IActionResult> ApiSettings()
    {
        var userId = GetUserId();
        var apiKeys = await _apiService.GetApiKeysAsync(userId);
        var activeKey = apiKeys.FirstOrDefault(k => k.IsActive);

        var model = new ApiSettingsViewModel
        {
            HasApiAccess = apiKeys.Any(),
            ApiKey = activeKey?.ApiKeyId,
            ApiSecret = null, // Never show secret after creation
            WebhookUrl = null, // Would come from webhook service
            WebhookSecret = null,
            ApiCalls = new List<ApiCallItem>(),
            Documentation = new ApiDocumentation
            {
                BaseUrl = "https://api.deliverydost.com/v1",
                Endpoints = new List<ApiEndpoint>
                {
                    new() { Method = "POST", Path = "/deliveries", Description = "Create a new delivery" },
                    new() { Method = "GET", Path = "/deliveries/{id}", Description = "Get delivery details" },
                    new() { Method = "GET", Path = "/deliveries", Description = "List all deliveries" },
                    new() { Method = "POST", Path = "/deliveries/{id}/cancel", Description = "Cancel a delivery" },
                    new() { Method = "GET", Path = "/pricing/estimate", Description = "Get price estimate" }
                }
            }
        };

        ViewData["Title"] = "API Settings";
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GenerateApiKey()
    {
        var userId = GetUserId();
        var request = new DeliveryDost.Application.DTOs.BCApi.CreateApiKeyRequest
        {
            Name = "Production Key",
            Environment = "PRODUCTION",
            Scopes = new List<string> { "delivery:read", "delivery:create", "delivery:update" }
        };

        var result = await _apiService.CreateApiKeyAsync(userId, request);

        if (result != null)
        {
            TempData["Success"] = $"API key generated: {result.ApiKeyId}. Please save your secret key securely.";
            TempData["ApiSecret"] = result.ApiKeySecret; // Show secret once
        }
        else
        {
            TempData["Error"] = "Failed to generate API key";
        }

        return RedirectToAction(nameof(ApiSettings));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegenerateApiKey(Guid keyId)
    {
        var result = await _apiService.RegenerateApiKeySecretAsync(keyId);

        if (result)
        {
            TempData["Warning"] = "API key regenerated. Update your integrations with the new key.";
        }
        else
        {
            TempData["Error"] = "Failed to regenerate API key";
        }

        return RedirectToAction(nameof(ApiSettings));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateWebhook(string webhookUrl)
    {
        var userId = GetUserId();
        var request = new DeliveryDost.Application.DTOs.BCApi.CreateWebhookRequest
        {
            WebhookUrl = webhookUrl,
            Events = new List<string> { "delivery.created", "delivery.picked_up", "delivery.delivered", "delivery.cancelled" }
        };

        var result = await _apiService.CreateWebhookAsync(userId, request);

        if (result != null)
        {
            TempData["Success"] = "Webhook URL updated successfully!";
        }
        else
        {
            TempData["Error"] = "Failed to update webhook";
        }

        return RedirectToAction(nameof(ApiSettings));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TestWebhook(Guid webhookId)
    {
        var result = await _apiService.TestWebhookAsync(webhookId);

        if (result)
        {
            TempData["Info"] = "Test webhook sent. Check your endpoint for the test payload.";
        }
        else
        {
            TempData["Error"] = "Failed to send test webhook";
        }

        return RedirectToAction(nameof(ApiSettings));
    }

    #endregion
}
