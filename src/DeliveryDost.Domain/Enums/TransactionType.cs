namespace DeliveryDost.Domain.Enums;

/// <summary>
/// Represents the type of wallet transaction
/// </summary>
public enum TransactionType
{
    /// <summary>Money added to wallet</summary>
    CREDIT,

    /// <summary>Money deducted from wallet</summary>
    DEBIT,

    /// <summary>Delivery payment</summary>
    DELIVERY_PAYMENT,

    /// <summary>Delivery earning</summary>
    DELIVERY_EARNING,

    /// <summary>Commission earned</summary>
    COMMISSION,

    /// <summary>Refund credited</summary>
    REFUND,

    /// <summary>Withdrawal to bank</summary>
    WITHDRAWAL,

    /// <summary>Bonus credited</summary>
    BONUS,

    /// <summary>Referral reward</summary>
    REFERRAL_REWARD
}
