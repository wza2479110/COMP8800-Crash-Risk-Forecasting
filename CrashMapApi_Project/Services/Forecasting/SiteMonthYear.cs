namespace CrashMapApi_Project.Services.Forecasting
{
    /// <summary>
    /// One aggregated cell: crashes at a site in a calendar month of a year.
    /// Missing cells are treated as zero when a calendar window is supplied.
    /// </summary>
    public sealed record SiteMonthYear(
        string SiteId,
        int Year,
        int Month,
        double CrashCount);
}
