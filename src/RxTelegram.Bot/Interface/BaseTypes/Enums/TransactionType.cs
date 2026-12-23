namespace RxTelegram.Bot.Interface.BaseTypes.Enums;

/// <summary>
/// Type of a transaction with a user.
/// </summary>
public enum TransactionType
{
    InvoicePayment,

    PaidMediaPayment,

    GiftPurchase,

    PremiumPurchase,

    BusinessAccountTransfer
}
