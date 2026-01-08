using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using DeliveryDost.Application.Common;
using DeliveryDost.Application.DTOs.Business;
using DeliveryDost.Application.Services;
using DeliveryDost.Domain.Entities;
using DeliveryDost.Infrastructure.Data;

namespace DeliveryDost.Infrastructure.Services;

public class BCPickupLocationService : IBCPickupLocationService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<BCPickupLocationService> _logger;

    public BCPickupLocationService(ApplicationDbContext context, ILogger<BCPickupLocationService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<GetPickupLocationsResponse>> GetPickupLocationsAsync(Guid userId, CancellationToken ct = default)
    {
        try
        {
            var bcProfile = await _context.BusinessConsumerProfiles
                .FirstOrDefaultAsync(p => p.UserId == userId, ct);

            if (bcProfile == null)
                return Result<GetPickupLocationsResponse>.Failure("Business profile not found");

            var locations = await _context.BCPickupLocations
                .Where(l => l.BusinessConsumerProfileId == bcProfile.Id && l.IsActive)
                .OrderByDescending(l => l.IsDefault)
                .ThenByDescending(l => l.CreatedAt)
                .ToListAsync(ct);

            var response = new GetPickupLocationsResponse
            {
                Locations = locations.Select(MapToDto).ToList(),
                TotalCount = locations.Count
            };

            return Result<GetPickupLocationsResponse>.Success(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting pickup locations for user {UserId}", userId);
            return Result<GetPickupLocationsResponse>.Failure("Failed to retrieve pickup locations");
        }
    }

    public async Task<Result<PickupLocationDto>> GetPickupLocationByIdAsync(Guid locationId, Guid userId, CancellationToken ct = default)
    {
        try
        {
            var bcProfile = await _context.BusinessConsumerProfiles
                .FirstOrDefaultAsync(p => p.UserId == userId, ct);

            if (bcProfile == null)
                return Result<PickupLocationDto>.Failure("Business profile not found");

            var location = await _context.BCPickupLocations
                .FirstOrDefaultAsync(l => l.Id == locationId && l.BusinessConsumerProfileId == bcProfile.Id, ct);

            if (location == null)
                return Result<PickupLocationDto>.Failure("Pickup location not found");

            return Result<PickupLocationDto>.Success(MapToDto(location));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting pickup location {LocationId} for user {UserId}", locationId, userId);
            return Result<PickupLocationDto>.Failure("Failed to retrieve pickup location");
        }
    }

    public async Task<Result<PickupLocationDto>> CreatePickupLocationAsync(Guid userId, CreatePickupLocationRequest request, CancellationToken ct = default)
    {
        try
        {
            var bcProfile = await _context.BusinessConsumerProfiles
                .FirstOrDefaultAsync(p => p.UserId == userId, ct);

            if (bcProfile == null)
                return Result<PickupLocationDto>.Failure("Business profile not found");

            // If this is set as default, unset other defaults
            if (request.IsDefault)
            {
                var existingDefaults = await _context.BCPickupLocations
                    .Where(l => l.BusinessConsumerProfileId == bcProfile.Id && l.IsDefault)
                    .ToListAsync(ct);

                foreach (var existing in existingDefaults)
                {
                    existing.IsDefault = false;
                    existing.UpdatedAt = DateTime.UtcNow;
                }
            }

            var location = new BCPickupLocation
            {
                Id = Guid.NewGuid(),
                BusinessConsumerProfileId = bcProfile.Id,
                LocationName = request.LocationName,
                AddressLine1 = request.AddressLine1,
                AddressLine2 = request.AddressLine2,
                City = request.City,
                State = request.State,
                Pincode = request.Pincode,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                ContactName = request.ContactName,
                ContactPhone = request.ContactPhone,
                IsDefault = request.IsDefault,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.BCPickupLocations.Add(location);
            await _context.SaveChangesAsync(ct);

            _logger.LogInformation("Created pickup location {LocationId} for user {UserId}", location.Id, userId);
            return Result<PickupLocationDto>.Success(MapToDto(location));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating pickup location for user {UserId}", userId);
            return Result<PickupLocationDto>.Failure("Failed to create pickup location");
        }
    }

    public async Task<Result<PickupLocationDto>> UpdatePickupLocationAsync(Guid userId, UpdatePickupLocationRequest request, CancellationToken ct = default)
    {
        try
        {
            var bcProfile = await _context.BusinessConsumerProfiles
                .FirstOrDefaultAsync(p => p.UserId == userId, ct);

            if (bcProfile == null)
                return Result<PickupLocationDto>.Failure("Business profile not found");

            var location = await _context.BCPickupLocations
                .FirstOrDefaultAsync(l => l.Id == request.Id && l.BusinessConsumerProfileId == bcProfile.Id, ct);

            if (location == null)
                return Result<PickupLocationDto>.Failure("Pickup location not found");

            // If this is set as default, unset other defaults
            if (request.IsDefault && !location.IsDefault)
            {
                var existingDefaults = await _context.BCPickupLocations
                    .Where(l => l.BusinessConsumerProfileId == bcProfile.Id && l.IsDefault && l.Id != request.Id)
                    .ToListAsync(ct);

                foreach (var existing in existingDefaults)
                {
                    existing.IsDefault = false;
                    existing.UpdatedAt = DateTime.UtcNow;
                }
            }

            location.LocationName = request.LocationName;
            location.AddressLine1 = request.AddressLine1;
            location.AddressLine2 = request.AddressLine2;
            location.City = request.City;
            location.State = request.State;
            location.Pincode = request.Pincode;
            location.Latitude = request.Latitude;
            location.Longitude = request.Longitude;
            location.ContactName = request.ContactName;
            location.ContactPhone = request.ContactPhone;
            location.IsDefault = request.IsDefault;
            location.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(ct);

            _logger.LogInformation("Updated pickup location {LocationId} for user {UserId}", location.Id, userId);
            return Result<PickupLocationDto>.Success(MapToDto(location));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating pickup location {LocationId} for user {UserId}", request.Id, userId);
            return Result<PickupLocationDto>.Failure("Failed to update pickup location");
        }
    }

    public async Task<Result<bool>> DeletePickupLocationAsync(Guid locationId, Guid userId, CancellationToken ct = default)
    {
        try
        {
            var bcProfile = await _context.BusinessConsumerProfiles
                .FirstOrDefaultAsync(p => p.UserId == userId, ct);

            if (bcProfile == null)
                return Result<bool>.Failure("Business profile not found");

            var location = await _context.BCPickupLocations
                .FirstOrDefaultAsync(l => l.Id == locationId && l.BusinessConsumerProfileId == bcProfile.Id, ct);

            if (location == null)
                return Result<bool>.Failure("Pickup location not found");

            location.IsActive = false;
            location.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync(ct);

            _logger.LogInformation("Deleted pickup location {LocationId} for user {UserId}", locationId, userId);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting pickup location {LocationId} for user {UserId}", locationId, userId);
            return Result<bool>.Failure("Failed to delete pickup location");
        }
    }

    public async Task<Result<bool>> SetDefaultPickupLocationAsync(Guid locationId, Guid userId, CancellationToken ct = default)
    {
        try
        {
            var bcProfile = await _context.BusinessConsumerProfiles
                .FirstOrDefaultAsync(p => p.UserId == userId, ct);

            if (bcProfile == null)
                return Result<bool>.Failure("Business profile not found");

            var location = await _context.BCPickupLocations
                .FirstOrDefaultAsync(l => l.Id == locationId && l.BusinessConsumerProfileId == bcProfile.Id, ct);

            if (location == null)
                return Result<bool>.Failure("Pickup location not found");

            // Unset other defaults
            var existingDefaults = await _context.BCPickupLocations
                .Where(l => l.BusinessConsumerProfileId == bcProfile.Id && l.IsDefault)
                .ToListAsync(ct);

            foreach (var existing in existingDefaults)
            {
                existing.IsDefault = false;
                existing.UpdatedAt = DateTime.UtcNow;
            }

            location.IsDefault = true;
            location.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync(ct);

            _logger.LogInformation("Set default pickup location {LocationId} for user {UserId}", locationId, userId);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error setting default pickup location {LocationId} for user {UserId}", locationId, userId);
            return Result<bool>.Failure("Failed to set default pickup location");
        }
    }

    public async Task<Result<PickupLocationDto?>> GetDefaultPickupLocationAsync(Guid userId, CancellationToken ct = default)
    {
        try
        {
            var bcProfile = await _context.BusinessConsumerProfiles
                .FirstOrDefaultAsync(p => p.UserId == userId, ct);

            if (bcProfile == null)
                return Result<PickupLocationDto?>.Failure("Business profile not found");

            var location = await _context.BCPickupLocations
                .FirstOrDefaultAsync(l => l.BusinessConsumerProfileId == bcProfile.Id && l.IsDefault && l.IsActive, ct);

            return Result<PickupLocationDto?>.Success(location == null ? null : MapToDto(location));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting default pickup location for user {UserId}", userId);
            return Result<PickupLocationDto?>.Failure("Failed to retrieve default pickup location");
        }
    }

    private static PickupLocationDto MapToDto(BCPickupLocation location)
    {
        return new PickupLocationDto
        {
            Id = location.Id,
            LocationName = location.LocationName,
            AddressLine1 = location.AddressLine1,
            AddressLine2 = location.AddressLine2,
            City = location.City,
            State = location.State,
            Pincode = location.Pincode,
            Latitude = location.Latitude,
            Longitude = location.Longitude,
            ContactName = location.ContactName,
            ContactPhone = location.ContactPhone,
            IsDefault = location.IsDefault,
            IsActive = location.IsActive,
            CreatedAt = location.CreatedAt,
            UpdatedAt = location.UpdatedAt
        };
    }
}

public class BCBankAccountService : IBCBankAccountService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<BCBankAccountService> _logger;

    public BCBankAccountService(ApplicationDbContext context, ILogger<BCBankAccountService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<BCBankAccountDto?>> GetBankAccountAsync(Guid userId, CancellationToken ct = default)
    {
        try
        {
            var bcProfile = await _context.BusinessConsumerProfiles
                .FirstOrDefaultAsync(p => p.UserId == userId, ct);

            if (bcProfile == null)
                return Result<BCBankAccountDto?>.Failure("Business profile not found");

            if (string.IsNullOrEmpty(bcProfile.BankAccountEncrypted))
                return Result<BCBankAccountDto?>.Success(null);

            var bankAccount = JsonSerializer.Deserialize<BCBankAccountDto>(bcProfile.BankAccountEncrypted);
            return Result<BCBankAccountDto?>.Success(bankAccount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting bank account for user {UserId}", userId);
            return Result<BCBankAccountDto?>.Failure("Failed to retrieve bank account");
        }
    }

    public async Task<Result<BCBankAccountDto>> UpdateBankAccountAsync(Guid userId, UpdateBankAccountRequest request, CancellationToken ct = default)
    {
        try
        {
            var bcProfile = await _context.BusinessConsumerProfiles
                .FirstOrDefaultAsync(p => p.UserId == userId, ct);

            if (bcProfile == null)
                return Result<BCBankAccountDto>.Failure("Business profile not found");

            var bankAccount = new BCBankAccountDto
            {
                AccountNumber = request.AccountNumber,
                IFSCCode = request.IFSCCode,
                AccountHolderName = request.AccountHolderName,
                BankName = request.BankName,
                IsVerified = false // Will need verification
            };

            bcProfile.BankAccountEncrypted = JsonSerializer.Serialize(bankAccount);
            bcProfile.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync(ct);

            _logger.LogInformation("Updated bank account for user {UserId}", userId);
            return Result<BCBankAccountDto>.Success(bankAccount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating bank account for user {UserId}", userId);
            return Result<BCBankAccountDto>.Failure("Failed to update bank account");
        }
    }

    public async Task<Result<bool>> DeleteBankAccountAsync(Guid userId, CancellationToken ct = default)
    {
        try
        {
            var bcProfile = await _context.BusinessConsumerProfiles
                .FirstOrDefaultAsync(p => p.UserId == userId, ct);

            if (bcProfile == null)
                return Result<bool>.Failure("Business profile not found");

            bcProfile.BankAccountEncrypted = null;
            bcProfile.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync(ct);

            _logger.LogInformation("Deleted bank account for user {UserId}", userId);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting bank account for user {UserId}", userId);
            return Result<bool>.Failure("Failed to delete bank account");
        }
    }
}

public class BCSubscriptionService : IBCSubscriptionService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<BCSubscriptionService> _logger;

    public BCSubscriptionService(ApplicationDbContext context, ILogger<BCSubscriptionService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<BCSubscriptionStatusDto>> GetSubscriptionStatusAsync(Guid userId, CancellationToken ct = default)
    {
        try
        {
            var subscription = await _context.UserSubscriptions
                .Include(s => s.Plan)
                .Include(s => s.Invoices.OrderByDescending(i => i.CreatedAt).Take(5))
                .FirstOrDefaultAsync(s => s.UserId == userId && s.Status == "ACTIVE", ct);

            var availablePlans = await GetAvailablePlansAsync("BC", ct);

            var response = new BCSubscriptionStatusDto
            {
                SubscriptionId = subscription?.Id,
                PlanName = subscription?.Plan?.Name,
                PlanType = subscription?.Plan?.PlanType,
                Status = subscription?.Status ?? "NONE",
                StartDate = subscription?.StartDate,
                EndDate = subscription?.EndDate,
                NextBillingDate = subscription?.NextBillingDate,
                DeliveriesUsed = subscription?.DeliveriesUsed ?? 0,
                DeliveryQuota = subscription?.DeliveryQuota ?? 0,
                AmountPaid = subscription?.AmountPaid ?? 0,
                AutoRenew = subscription?.AutoRenew ?? false,
                AvailablePlans = availablePlans.IsSuccess ? availablePlans.Data! : new(),
                RecentInvoices = subscription?.Invoices.Select(i => new SubscriptionInvoiceDto
                {
                    Id = i.Id,
                    InvoiceNumber = i.InvoiceNumber,
                    BillingPeriod = i.BillingPeriod,
                    TotalAmount = i.TotalAmount,
                    Status = i.Status,
                    DueDate = i.DueDate,
                    PaidAt = i.PaidAt
                }).ToList() ?? new()
            };

            return Result<BCSubscriptionStatusDto>.Success(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting subscription status for user {UserId}", userId);
            return Result<BCSubscriptionStatusDto>.Failure("Failed to retrieve subscription status");
        }
    }

    public async Task<Result<BCSubscriptionStatusDto>> SubscribeToPlanAsync(Guid userId, Guid planId, CancellationToken ct = default)
    {
        try
        {
            var plan = await _context.SubscriptionPlans
                .FirstOrDefaultAsync(p => p.Id == planId && p.IsActive, ct);

            if (plan == null)
                return Result<BCSubscriptionStatusDto>.Failure("Plan not found");

            // Cancel existing subscription if any
            var existingSubscription = await _context.UserSubscriptions
                .FirstOrDefaultAsync(s => s.UserId == userId && s.Status == "ACTIVE", ct);

            if (existingSubscription != null)
            {
                existingSubscription.Status = "CANCELLED";
                existingSubscription.CancelledAt = DateTime.UtcNow;
                existingSubscription.CancellationReason = "Upgraded to new plan";
                existingSubscription.UpdatedAt = DateTime.UtcNow;
            }

            // Create new subscription
            var subscription = new UserSubscription
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                PlanId = planId,
                Status = "ACTIVE",
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddMonths(plan.BillingCycle == "YEARLY" ? 12 : plan.BillingCycle == "QUARTERLY" ? 3 : 1),
                NextBillingDate = DateTime.UtcNow.AddMonths(plan.BillingCycle == "YEARLY" ? 12 : plan.BillingCycle == "QUARTERLY" ? 3 : 1),
                AutoRenew = true,
                DeliveriesUsed = 0,
                DeliveryQuota = plan.DeliveryQuota,
                AmountPaid = plan.DiscountedPrice ?? plan.Price,
                PaymentMethod = "ONLINE",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.UserSubscriptions.Add(subscription);
            await _context.SaveChangesAsync(ct);

            _logger.LogInformation("User {UserId} subscribed to plan {PlanId}", userId, planId);
            return await GetSubscriptionStatusAsync(userId, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error subscribing user {UserId} to plan {PlanId}", userId, planId);
            return Result<BCSubscriptionStatusDto>.Failure("Failed to subscribe to plan");
        }
    }

    public async Task<Result<bool>> CancelSubscriptionAsync(Guid userId, string reason, CancellationToken ct = default)
    {
        try
        {
            var subscription = await _context.UserSubscriptions
                .FirstOrDefaultAsync(s => s.UserId == userId && s.Status == "ACTIVE", ct);

            if (subscription == null)
                return Result<bool>.Failure("No active subscription found");

            subscription.Status = "CANCELLED";
            subscription.CancelledAt = DateTime.UtcNow;
            subscription.CancellationReason = reason;
            subscription.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(ct);

            _logger.LogInformation("User {UserId} cancelled subscription", userId);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cancelling subscription for user {UserId}", userId);
            return Result<bool>.Failure("Failed to cancel subscription");
        }
    }

    public async Task<Result<bool>> SetAutoRenewAsync(Guid userId, bool autoRenew, CancellationToken ct = default)
    {
        try
        {
            var subscription = await _context.UserSubscriptions
                .FirstOrDefaultAsync(s => s.UserId == userId && s.Status == "ACTIVE", ct);

            if (subscription == null)
                return Result<bool>.Failure("No active subscription found");

            subscription.AutoRenew = autoRenew;
            subscription.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(ct);

            _logger.LogInformation("User {UserId} set auto-renew to {AutoRenew}", userId, autoRenew);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error setting auto-renew for user {UserId}", userId);
            return Result<bool>.Failure("Failed to update auto-renew setting");
        }
    }

    public async Task<Result<List<SubscriptionPlanDto>>> GetAvailablePlansAsync(string planType = "BC", CancellationToken ct = default)
    {
        try
        {
            var plans = await _context.SubscriptionPlans
                .Where(p => p.IsActive && p.PlanType == planType)
                .OrderBy(p => p.SortOrder)
                .ToListAsync(ct);

            var dtos = plans.Select(p => new SubscriptionPlanDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                BillingCycle = p.BillingCycle,
                Price = p.Price,
                DiscountedPrice = p.DiscountedPrice,
                DeliveryQuota = p.DeliveryQuota,
                PerDeliveryDiscount = p.PerDeliveryDiscount,
                PrioritySupport = p.PrioritySupport,
                AdvancedAnalytics = p.AdvancedAnalytics,
                Features = string.IsNullOrEmpty(p.Features) ? new() : JsonSerializer.Deserialize<List<string>>(p.Features) ?? new()
            }).ToList();

            return Result<List<SubscriptionPlanDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting available plans for type {PlanType}", planType);
            return Result<List<SubscriptionPlanDto>>.Failure("Failed to retrieve available plans");
        }
    }
}
