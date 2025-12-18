using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Payment.Domain.Interfaces;

namespace Payment.Infrastructure.Services.Settlement;

/// <summary>
/// Service for calculating settlement dates based on valour rules.
/// Applies T+N business day calculations, excluding weekends and holidays.
/// </summary>
public class ValourService : IValourService
{
    private readonly SettlementOptions _options;
    private readonly ILogger<ValourService> _logger;
    private readonly HashSet<DateOnly> _specificHolidays;
    private readonly HashSet<string> _annualHolidays;

    public ValourService(
        IOptions<SettlementOptions> options,
        ILogger<ValourService> logger)
    {
        _options = options.Value;
        _logger = logger;

        // Parse annual holidays (MM-DD format)
        _annualHolidays = _options.AnnualHolidays.ToHashSet(StringComparer.OrdinalIgnoreCase);

        // Parse specific holidays (YYYY-MM-DD format)
        _specificHolidays = new HashSet<DateOnly>();
        foreach (var holiday in _options.SpecificHolidays)
        {
            if (DateOnly.TryParse(holiday, out var date))
            {
                _specificHolidays.Add(date);
            }
            else
            {
                _logger.LogWarning("Invalid holiday date format: {Holiday}", holiday);
            }
        }
    }

    /// <inheritdoc/>
    public DateOnly CalculateSettlementDate(
        DateOnly transactionDate,
        Guid? merchantId = null,
        string? cardType = null)
    {
        // Get valour days - could be merchant/card specific in the future
        var valourDays = _options.DefaultValourDays;

        // Start from the transaction date
        var currentDate = transactionDate;
        var businessDaysAdded = 0;

        while (businessDaysAdded < valourDays)
        {
            currentDate = currentDate.AddDays(1);

            if (IsBusinessDay(currentDate))
            {
                businessDaysAdded++;
            }
        }

        _logger.LogDebug(
            "Calculated settlement date for {TransactionDate}: {SettlementDate} (T+{ValourDays})",
            transactionDate, currentDate, valourDays);

        return currentDate;
    }

    /// <inheritdoc/>
    public bool IsBusinessDay(DateOnly date)
    {
        // Check weekend
        if (_options.ExcludeWeekends &&
            (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday))
        {
            return false;
        }

        // Check specific holidays
        if (_options.ExcludeHolidays && _specificHolidays.Contains(date))
        {
            return false;
        }

        // Check annual holidays
        if (_options.ExcludeHolidays)
        {
            var dateKey = $"{date.Month:D2}-{date.Day:D2}";
            if (_annualHolidays.Contains(dateKey))
            {
                return false;
            }
        }

        return true;
    }

    /// <inheritdoc/>
    public DateOnly GetNextBusinessDay(DateOnly date)
    {
        var nextDay = date.AddDays(1);
        while (!IsBusinessDay(nextDay))
        {
            nextDay = nextDay.AddDays(1);
        }
        return nextDay;
    }
}
