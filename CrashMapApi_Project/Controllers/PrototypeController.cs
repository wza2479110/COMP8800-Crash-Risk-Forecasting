using CrashMapApi_Project.Services.Forecasting;
using Microsoft.AspNetCore.Mvc;

namespace CrashMapApi_Project.Controllers
{
    /// <summary>
    /// Prototype endpoint: runs the planted fixtures so the evaluation design can be inspected
    /// without waiting for the full map UI.
    /// </summary>
    public class PrototypeController : Controller
    {
        private readonly RateEngine _rates;
        private readonly HoldoutEvaluator _eval;
        private readonly LocationNormalizer _names;

        public PrototypeController(RateEngine rates, HoldoutEvaluator eval, LocationNormalizer names)
        {
            _rates = rates;
            _eval = eval;
            _names = names;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(BuildReport());
        }

        [HttpGet]
        public IActionResult Evaluate()
        {
            return Json(BuildReport());
        }

        private object BuildReport()
        {
            var train = PrototypeFixtures.TrainingRows();
            var holdout = PrototypeFixtures.HoldoutRows();
            var y0 = PrototypeFixtures.YearMin;
            var y1 = PrototypeFixtures.YearMax;

            var seasonalSites = new[] { PrototypeFixtures.SummerSite, PrototypeFixtures.WinterSite };
            var recencySites = new[] { PrototypeFixtures.RisingSite, PrototypeFixtures.DecliningSite };

            var b1Season = _rates.RankDescending(seasonalSites, s => _rates.AnnualAverageLambda(train, s, y0, y1));
            var m1Nov = _rates.RankDescending(seasonalSites, s => _rates.SeasonalLambda(train, s, 11, y0, y1));
            var b1Recency = _rates.RankDescending(recencySites, s => _rates.AnnualAverageLambda(train, s, y0, y1));
            var m2 = _rates.RankDescending(recencySites, s => _rates.RecencyWeightedLambda(train, s, y0, y1));

            var holdoutNov = holdout.Where(r => r.Month == 11).ToList();
            var actualNov = seasonalSites.ToDictionary(
                s => s,
                s => holdoutNov.Where(r => r.SiteId == s).Sum(r => r.CrashCount));

            var predM1 = seasonalSites.ToDictionary(
                s => s,
                s => _rates.ExpectedCountFromLambda(_rates.SeasonalLambda(train, s, 11, y0, y1), RateEngine.DaysPerMonth));
            var predB1 = seasonalSites.ToDictionary(
                s => s,
                s => _rates.ExpectedCountFromLambda(_rates.AnnualAverageLambda(train, s, y0, y1), RateEngine.DaysPerMonth));
            var predB2 = seasonalSites.ToDictionary(
                s => s,
                s => _rates.PersistenceExpectedCount(train, s, 11, y1));

            var scoreM1 = _eval.ScoreSiteCounts(predM1, actualNov);
            var scoreB1 = _eval.ScoreSiteCounts(predB1, actualNov);
            var scoreB2 = _eval.ScoreSiteCounts(predB2, actualNov);

            var sameName = _names.NormalizeName("E KENT AVE N & KINROSS ST")
                           == _names.NormalizeName("KINROSS ST & E KENT AVE N");

            return new
            {
                note = "Prototype fixtures only. rank(B1)==rank(C) when D is shared; M1/M2 can differ.",
                withdrawnComparison = "rank(C/D) vs rank(C) is not reported as skill.",
                locationNormalizerMergesSwappedStreets = sameName,
                seasonal = new
                {
                    b1Order = b1Season,
                    m1NovemberOrder = m1Nov,
                    ranksDiffer = !b1Season.SequenceEqual(m1Nov)
                },
                recency = new
                {
                    b1Order = b1Recency,
                    m2Order = m2,
                    ranksDiffer = !b1Recency.SequenceEqual(m2)
                },
                holdoutNovemberMaeRmse = new
                {
                    M1_seasonal = scoreM1,
                    B1_annualAverage = scoreB1,
                    B2_persistence = scoreB2
                }
            };
        }
    }
}
