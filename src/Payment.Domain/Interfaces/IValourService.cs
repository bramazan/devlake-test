namespace Payment.Domain.Interfaces;

/// <summary>
/// Service for calculating settlement dates based on valour rules.
/// Valour rules determine when funds become available after a transaction,
/// typically expressed as T+N (transaction date plus N business days).
/// </summary>
public interface IValourService
{
    /// <summary>
    /// Calculates the settlement date based on valour rules.
    /// </summary>
    /// <param name="transactionDate">Date of the transaction</param>
    /// <param name="merchantId">Optional merchant ID for custom rules</param>
    /// <param name="cardType">Optional card type for type-specific rules</param>
    /// <returns>Settlement date after applying valour rules</returns>
    DateOnly CalculateSettlementDate(
        DateOnly transactionDate,
        Guid? merchantId = null,
        string? cardType = null);

    /// <summary>
    /// Checks if a date is a business day (not weekend or holiday).
    /// </summary>
    /// <param name="date">Date to check</param>
    /// <returns>True if business day, false otherwise</returns>
    bool IsBusinessDay(DateOnly date);

    /// <summary>
    /// Gets the next business day from a given date.
    /// </summary>
    /// <param name="date">Starting date</param>
    /// <returns>Next business day</returns>
    DateOnly GetNextBusinessDay(DateOnly date);
}
