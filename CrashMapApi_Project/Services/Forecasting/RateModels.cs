namespace CrashMapApi_Project.Services.Forecasting
{
    public enum RateModel
    {
        /// <summary>Baseline: λ = C / D over the full training window. When D is shared, rank equals rank(C).</summary>
        AnnualAverageB1 = 0,

        /// <summary>Baseline: expected count for month m is last training year's count in month m.</summary>
        PersistenceB2 = 1,

        /// <summary>Proposed: λ_m = C_m / D_m using only that month's history.</summary>
        SeasonalM1 = 2,

        /// <summary>Proposed: later training years get larger weights (default 1, 2, 3, ...).</summary>
        RecencyM2 = 3
    }
}
