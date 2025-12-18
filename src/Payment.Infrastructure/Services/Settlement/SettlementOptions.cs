namespace Payment.Infrastructure.Services.Settlement;

/// <summary>
/// Configuration options for settlement calculation.
/// </summary>
public class SettlementOptions
{
    /// <summary>
    /// Configuration section name in appsettings.json
    /// </summary>
    public const string SectionName = "Settlement";

    /// <summary>
    /// Whether the settlement worker is enabled.
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Default valour days (T+N). Default is T+1.
    /// </summary>
    public int DefaultValourDays { get; set; } = 1;

    /// <summary>
    /// Whether to exclude weekends from valour calculation.
    /// </summary>
    public bool ExcludeWeekends { get; set; } = true;

    /// <summary>
    /// Whether to exclude holidays from valour calculation.
    /// </summary>
    public bool ExcludeHolidays { get; set; } = true;

    /// <summary>
    /// Hour of day (UTC) to run the scheduled settlement job.
    /// Default is 4 AM UTC.
    /// </summary>
    public int ScheduledHourUtc { get; set; } = 4;

    /// <summary>
    /// Number of days to look back for settlement calculation.
    /// Default is 1 (yesterday only).
    /// </summary>
    public int DefaultLookbackDays { get; set; } = 1;

    /// <summary>
    /// List of holiday dates (format: MM-DD) to exclude from valour calculation.
    /// These are recurring annual holidays.
    /// </summary>
    public List<string> AnnualHolidays { get; set; } = new()
    {
        "01-01", // New Year's Day
        "04-23", // National Sovereignty Day
        "05-01", // Labour Day
        "05-19", // Youth Day
        "07-15", // Democracy Day
        "08-30", // Victory Day
        "10-29"  // Republic Day
    };

    /// <summary>
    /// List of specific holiday dates (format: YYYY-MM-DD) for the current year.
    /// These are one-time holidays like religious holidays.
    /// </summary>
    public List<string> SpecificHolidays { get; set; } = new();
}
