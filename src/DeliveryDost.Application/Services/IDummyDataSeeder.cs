namespace DeliveryDost.Application.Services;

/// <summary>
/// Service for seeding dummy/test data for development and demo purposes
/// </summary>
public interface IDummyDataSeeder
{
    /// <summary>
    /// Seed dummy complaints data
    /// </summary>
    Task<(bool Success, string Message, int Count)> SeedComplaintsAsync(int count = 10, CancellationToken cancellationToken = default);

    /// <summary>
    /// Seed dummy delivery partners data
    /// </summary>
    Task<(bool Success, string Message, int Count)> SeedDeliveryPartnersAsync(int count = 15, Guid? dpcmId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Seed dummy deliveries data
    /// </summary>
    Task<(bool Success, string Message, int Count)> SeedDeliveriesAsync(int count = 8, CancellationToken cancellationToken = default);

    /// <summary>
    /// Check if dummy data already exists
    /// </summary>
    Task<bool> HasDummyDataAsync(string dataType, CancellationToken cancellationToken = default);

    /// <summary>
    /// Clear all dummy data (for testing purposes)
    /// </summary>
    Task<(bool Success, string Message)> ClearDummyDataAsync(string dataType, CancellationToken cancellationToken = default);
}
