namespace CrashMapApi_Project.Services.Forecasting
{
    /// <summary>
    /// Database-free rate calculator for the COMP 8800 prototype.
    /// Calendar denominators include zero-crash months. B1 is a rescaling of C when D is shared.
    /// </summary>
    public sealed class RateEngine
    {
        public const double DaysPerMonth = 30.0;

        public double CalendarDays(int yearMin, int yearMax)
        {
            if (yearMax < yearMin) return 0;
            return (yearMax - yearMin + 1) * 12 * DaysPerMonth;
        }

        public double MonthDays(int yearMin, int yearMax)
        {
            if (yearMax < yearMin) return 0;
            return (yearMax - yearMin + 1) * DaysPerMonth;
        }

        public double TotalCrashes(IEnumerable<SiteMonthYear> rows, string siteId, int yearMin, int yearMax)
        {
            return rows
                .Where(r => r.SiteId == siteId && r.Year >= yearMin && r.Year <= yearMax)
                .Sum(r => r.CrashCount);
        }

        public double AnnualAverageLambda(IEnumerable<SiteMonthYear> rows, string siteId, int yearMin, int yearMax)
        {
            var days = CalendarDays(yearMin, yearMax);
            if (days <= 0) return 0;
            return TotalCrashes(rows, siteId, yearMin, yearMax) / days;
        }

        public double SeasonalLambda(IEnumerable<SiteMonthYear> rows, string siteId, int month, int yearMin, int yearMax)
        {
            if (month < 1 || month > 12) return 0;
            var days = MonthDays(yearMin, yearMax);
            if (days <= 0) return 0;
            var crashes = rows
                .Where(r => r.SiteId == siteId && r.Month == month && r.Year >= yearMin && r.Year <= yearMax)
                .Sum(r => r.CrashCount);
            return crashes / days;
        }

        public double RecencyWeightedLambda(
            IEnumerable<SiteMonthYear> rows,
            string siteId,
            int yearMin,
            int yearMax,
            IReadOnlyList<double>? weights = null)
        {
            var years = Enumerable.Range(yearMin, yearMax - yearMin + 1).ToArray();
            if (years.Length == 0) return 0;

            var w = weights ?? years.Select((_, i) => (double)(i + 1)).ToArray();
            if (w.Count != years.Length)
                throw new ArgumentException("Weight count must match the number of training years.");

            double num = 0;
            double den = 0;
            var list = rows.ToList();
            for (int i = 0; i < years.Length; i++)
            {
                var c = list.Where(r => r.SiteId == siteId && r.Year == years[i]).Sum(r => r.CrashCount);
                var d = 12 * DaysPerMonth;
                num += w[i] * c;
                den += w[i] * d;
            }

            return den <= 0 ? 0 : num / den;
        }

        public double PersistenceExpectedCount(
            IEnumerable<SiteMonthYear> rows,
            string siteId,
            int month,
            int lastTrainYear)
        {
            return rows
                .Where(r => r.SiteId == siteId && r.Month == month && r.Year == lastTrainYear)
                .Sum(r => r.CrashCount);
        }

        public double ExpectedCountFromLambda(double lambdaPerDay, double days)
        {
            if (lambdaPerDay < 0 || days < 0) return 0;
            return lambdaPerDay * days;
        }

        public double AtLeastOneProbability(double lambdaPerDay, double days)
        {
            var mean = ExpectedCountFromLambda(lambdaPerDay, days);
            if (mean <= 0) return 0;
            return 1 - Math.Exp(-mean);
        }

        public double PoissonProbability(double lambdaPerDay, double days, int k)
        {
            if (k < 0) return 0;
            var mean = ExpectedCountFromLambda(lambdaPerDay, days);
            if (mean < 0) return 0;
            if (mean == 0) return k == 0 ? 1 : 0;

            double logFact = 0;
            for (int i = 2; i <= k; i++)
                logFact += Math.Log(i);

            return Math.Exp(k * Math.Log(mean) - mean - logFact);
        }

        public IReadOnlyList<string> RankDescending(IEnumerable<string> siteIds, Func<string, double> score)
        {
            return siteIds
                .Distinct()
                .OrderByDescending(score)
                .ThenBy(id => id, StringComparer.Ordinal)
                .ToList();
        }
    }
}
