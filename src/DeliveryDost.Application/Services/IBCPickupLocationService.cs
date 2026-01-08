using System;
using System.Threading;
using System.Threading.Tasks;
using DeliveryDost.Application.Common;
using DeliveryDost.Application.DTOs.Business;

namespace DeliveryDost.Application.Services;

/// <summary>
/// Service for managing BC pickup locations
/// </summary>
public interface IBCPickupLocationService
{
    /// <summary>
    /// Get all pickup locations for a business consumer
    /// </summary>
    Task<Result<GetPickupLocationsResponse>> GetPickupLocationsAsync(Guid userId, CancellationToken ct = default);

    /// <summary>
    /// Get a single pickup location by ID
    /// </summary>
    Task<Result<PickupLocationDto>> GetPickupLocationByIdAsync(Guid locationId, Guid userId, CancellationToken ct = default);

    /// <summary>
    /// Create a new pickup location
    /// </summary>
    Task<Result<PickupLocationDto>> CreatePickupLocationAsync(Guid userId, CreatePickupLocationRequest request, CancellationToken ct = default);

    /// <summary>
    /// Update an existing pickup location
    /// </summary>
    Task<Result<PickupLocationDto>> UpdatePickupLocationAsync(Guid userId, UpdatePickupLocationRequest request, CancellationToken ct = default);

    /// <summary>
    /// Delete a pickup location (soft delete)
    /// </summary>
    Task<Result<bool>> DeletePickupLocationAsync(Guid locationId, Guid userId, CancellationToken ct = default);

    /// <summary>
    /// Set a pickup location as default
    /// </summary>
    Task<Result<bool>> SetDefaultPickupLocationAsync(Guid locationId, Guid userId, CancellationToken ct = default);

    /// <summary>
    /// Get default pickup location for a user
    /// </summary>
    Task<Result<PickupLocationDto?>> GetDefaultPickupLocationAsync(Guid userId, CancellationToken ct = default);
}

/// <summary>
/// Service for managing BC bank accounts
/// </summary>
public interface IBCBankAccountService
{
    /// <summary>
    /// Get bank account for a business consumer
    /// </summary>
    Task<Result<BCBankAccountDto?>> GetBankAccountAsync(Guid userId, CancellationToken ct = default);

    /// <summary>
    /// Update bank account for a business consumer
    /// </summary>
    Task<Result<BCBankAccountDto>> UpdateBankAccountAsync(Guid userId, UpdateBankAccountRequest request, CancellationToken ct = default);

    /// <summary>
    /// Delete bank account for a business consumer
    /// </summary>
    Task<Result<bool>> DeleteBankAccountAsync(Guid userId, CancellationToken ct = default);
}

/// <summary>
/// Service for managing BC subscriptions
/// </summary>
public interface IBCSubscriptionService
{
    /// <summary>
    /// Get subscription status for a business consumer
    /// </summary>
    Task<Result<BCSubscriptionStatusDto>> GetSubscriptionStatusAsync(Guid userId, CancellationToken ct = default);

    /// <summary>
    /// Subscribe to a plan
    /// </summary>
    Task<Result<BCSubscriptionStatusDto>> SubscribeToPlanAsync(Guid userId, Guid planId, CancellationToken ct = default);

    /// <summary>
    /// Cancel subscription
    /// </summary>
    Task<Result<bool>> CancelSubscriptionAsync(Guid userId, string reason, CancellationToken ct = default);

    /// <summary>
    /// Toggle auto-renew
    /// </summary>
    Task<Result<bool>> SetAutoRenewAsync(Guid userId, bool autoRenew, CancellationToken ct = default);

    /// <summary>
    /// Get available subscription plans
    /// </summary>
    Task<Result<List<SubscriptionPlanDto>>> GetAvailablePlansAsync(string planType = "BC", CancellationToken ct = default);
}
