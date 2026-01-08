namespace DeliveryDost.Domain.Enums;

/// <summary>
/// Represents the status of a delivery throughout its lifecycle
/// </summary>
public enum DeliveryStatus
{
    /// <summary>Delivery has been created</summary>
    CREATED,

    /// <summary>Delivery is pending assignment</summary>
    PENDING,

    /// <summary>System is matching with available DPs</summary>
    MATCHING,

    /// <summary>DP has been assigned</summary>
    ASSIGNED,

    /// <summary>DP has accepted the delivery</summary>
    ACCEPTED,

    /// <summary>DP has reached pickup location</summary>
    REACHED_PICKUP,

    /// <summary>Package has been picked up</summary>
    PICKED_UP,

    /// <summary>Delivery is in transit</summary>
    IN_TRANSIT,

    /// <summary>DP has reached drop location</summary>
    REACHED_DROP,

    /// <summary>Delivery has been completed</summary>
    DELIVERED,

    /// <summary>Delivery has been cancelled</summary>
    CANCELLED
}
