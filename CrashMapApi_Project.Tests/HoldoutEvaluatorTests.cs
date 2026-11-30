using CrashMapApi_Project.Services.Forecasting;

namespace CrashMapApi_Project.Tests
{
    public class HoldoutEvaluatorTests
    {
        [Fact]
        public void E1_mae_and_rmse_are_computed_for_all_four_models_on_november_holdout()
        {
            var engine = new RateEngine();
            var eval = new HoldoutEvaluator();
            var train = PrototypeFixtures.TrainingRows();
            var holdout = PrototypeFixtures.HoldoutRows();
            var sites = new[] { PrototypeFixtures.SummerSite, PrototypeFixtures.WinterSite };

            var actual = sites.ToDictionary(
                s => s,
                s => holdout.Where(r => r.SiteId == s && r.Month == 11 && r.Year == 2024)
                    .Sum(r => r.CrashCount));

            var predM1 = sites.ToDictionary(
                s => s,
                s => engine.ExpectedCountFromLambda(engine.SeasonalLambda(train, s, 11, 2021, 2023), RateEngine.DaysPerMonth));
            var predM2 = sites.ToDictionary(
                s => s,
                s => engine.ExpectedCountFromLambda(engine.RecencyWeightedLambda(train, s, 2021, 2023), RateEngine.DaysPerMonth));
            var predB1 = sites.ToDictionary(
                s => s,
                s => engine.ExpectedCountFromLambda(engine.AnnualAverageLambda(train, s, 2021, 2023), RateEngine.DaysPerMonth));
            var predB2 = sites.ToDictionary(
                s => s,
                s => engine.PersistenceExpectedCount(train, s, 11, 2023));

            var m1 = eval.ScoreSiteCounts(predM1, actual);
            var m2 = eval.ScoreSiteCounts(predM2, actual);
            var b1 = eval.ScoreSiteCounts(predB1, actual);
            var b2 = eval.ScoreSiteCounts(predB2, actual);

            Assert.Equal(2, m1.N);
            Assert.True(m1.Mae < b1.Mae, "Seasonal November rates should beat the annual-average on this fixture.");
            Assert.Equal(0, b2.Mae, 9);
            Assert.True(m2.Mae >= 0);
        }
    }
}
