namespace CrashMapApi_Project.Services.Forecasting
{
    /// <summary>
    /// Tiny planted histories used to prove the evaluation design is not tautological.
    /// </summary>
    public static class PrototypeFixtures
    {
        public const int YearMin = 2021;
        public const int YearMax = 2023;
        public const int HoldoutYear = 2024;

        public const string SummerSite = "SUMMER-SITE";
        public const string WinterSite = "WINTER-SITE";
        public const string RisingSite = "RISING-SITE";
        public const string DecliningSite = "DECLINING-SITE";

        /// <summary>
        /// Same three-year window for every site. Summer-heavy vs winter-heavy totals are equal (36).
        /// Rising vs declining totals are equal (18).
        /// </summary>
        public static List<SiteMonthYear> TrainingRows()
        {
            var rows = new List<SiteMonthYear>();

            // Summer site: 10 crashes each June, 2 each November → 36 total
            // Winter site: 2 each June, 10 each November → 36 total
            foreach (var year in new[] { 2021, 2022, 2023 })
            {
                rows.Add(new SiteMonthYear(SummerSite, year, 6, 10));
                rows.Add(new SiteMonthYear(SummerSite, year, 11, 2));
                rows.Add(new SiteMonthYear(WinterSite, year, 6, 2));
                rows.Add(new SiteMonthYear(WinterSite, year, 11, 10));
            }

            // Rising: 2, 6, 10. Declining: 10, 6, 2. Same total 18.
            rows.Add(new SiteMonthYear(RisingSite, 2021, 6, 2));
            rows.Add(new SiteMonthYear(RisingSite, 2022, 6, 6));
            rows.Add(new SiteMonthYear(RisingSite, 2023, 6, 10));
            rows.Add(new SiteMonthYear(DecliningSite, 2021, 6, 10));
            rows.Add(new SiteMonthYear(DecliningSite, 2022, 6, 6));
            rows.Add(new SiteMonthYear(DecliningSite, 2023, 6, 2));

            return rows;
        }

        /// <summary>Hold-out 2024 follows the seasonal and recency patterns.</summary>
        public static List<SiteMonthYear> HoldoutRows()
        {
            return
            [
                new SiteMonthYear(SummerSite, 2024, 6, 10),
                new SiteMonthYear(SummerSite, 2024, 11, 2),
                new SiteMonthYear(WinterSite, 2024, 6, 2),
                new SiteMonthYear(WinterSite, 2024, 11, 10),
                new SiteMonthYear(RisingSite, 2024, 6, 12),
                new SiteMonthYear(DecliningSite, 2024, 6, 1)
            ];
        }
    }
}
