using CrashMapApi_Project.Services.Forecasting;

namespace CrashMapApi_Project.Tests
{
    public class RateEngineTests
    {
        private readonly RateEngine _engine = new();
        private readonly List<SiteMonthYear> _train = PrototypeFixtures.TrainingRows();
        private const int Y0 = PrototypeFixtures.YearMin;
        private const int Y1 = PrototypeFixtures.YearMax;

        [Fact]
        public void U1_B1_uses_full_calendar_denominator_including_zero_crash_months()
        {
            var rows = new List<SiteMonthYear>
            {
                new("A", 2021, 1, 12)
                // other months are missing = zero, but D is still 3 years
            };

            var lambda = _engine.AnnualAverageLambda(rows, "A", 2021, 2023);
            var expectedDays = 3 * 12 * RateEngine.DaysPerMonth;
            Assert.Equal(12d / expectedDays, lambda, 9);
            Assert.NotEqual(12d / RateEngine.DaysPerMonth, lambda);
        }

        [Fact]
        public void U2_B1_rank_equals_rank_of_C_when_D_is_shared_but_M1_November_differs()
        {
            var seasonal = new[] { PrototypeFixtures.SummerSite, PrototypeFixtures.WinterSite };

            var totals = seasonal.ToDictionary(s => s, s => _engine.TotalCrashes(_train, s, Y0, Y1));
            Assert.Equal(totals[PrototypeFixtures.SummerSite], totals[PrototypeFixtures.WinterSite]);

            var byC = _engine.RankDescending(seasonal, s => totals[s]);
            var byB1 = _engine.RankDescending(seasonal, s => _engine.AnnualAverageLambda(_train, s, Y0, Y1));
            Assert.Equal(byC, byB1);

            var byM1Nov = _engine.RankDescending(seasonal, s => _engine.SeasonalLambda(_train, s, 11, Y0, Y1));
            Assert.Equal(PrototypeFixtures.WinterSite, byM1Nov[0]);
            Assert.Equal(PrototypeFixtures.SummerSite, byM1Nov[1]);
            Assert.NotEqual(byB1, byM1Nov);
        }

        [Fact]
        public void U3_M2_weights_reorder_rising_vs_declining_sites_relative_to_B1()
        {
            var recency = new[] { PrototypeFixtures.RisingSite, PrototypeFixtures.DecliningSite };

            var totals = recency.ToDictionary(s => s, s => _engine.TotalCrashes(_train, s, Y0, Y1));
            Assert.Equal(totals[PrototypeFixtures.RisingSite], totals[PrototypeFixtures.DecliningSite]);

            var byB1 = _engine.RankDescending(recency, s => _engine.AnnualAverageLambda(_train, s, Y0, Y1));
            var byM2 = _engine.RankDescending(recency, s => _engine.RecencyWeightedLambda(_train, s, Y0, Y1));

            Assert.Equal(PrototypeFixtures.RisingSite, byM2[0]);
            Assert.Equal(PrototypeFixtures.DecliningSite, byM2[1]);
            Assert.NotEqual(byB1, byM2);
        }

        [Fact]
        public void U4_poisson_probabilities_are_sane()
        {
            Assert.Equal(0, _engine.AtLeastOneProbability(0, 30), 9);
            var p = _engine.AtLeastOneProbability(0.5 / 30.0, 30);
            Assert.Equal(1 - Math.Exp(-0.5), p, 9);

            double sum = 0;
            for (int k = 0; k <= 20; k++)
                sum += _engine.PoissonProbability(2.0 / 30.0, 30, k);
            Assert.InRange(sum, 0.99, 1.01);
        }

        [Fact]
        public void B2_uses_last_training_year_same_month_only()
        {
            var expected = _engine.PersistenceExpectedCount(_train, PrototypeFixtures.RisingSite, 6, 2023);
            Assert.Equal(10, expected);
        }
    }
}
