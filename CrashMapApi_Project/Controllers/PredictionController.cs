using CrashMapApi_Project.Services;
using CrashMapMvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrashMapApi_Project.Controllers
{
    public class PredictionController : Controller
    {
        private readonly PoissonPredictor _poissonPredictor;
        private readonly CrashDbContext _context;

        public PredictionController(
            PoissonPredictor poissonPredictor, 
            CrashDbContext context)
        {
            _poissonPredictor = poissonPredictor;
            _context = context;
        }

        // GET: Prediction/Index
        public IActionResult Index()
        {
            return View();
        }

        // GET: Prediction/Poisson
        public async Task<IActionResult> Poisson()
        {
            var globalLambda = await _poissonPredictor.CalculateGlobalLambdaAsync();
            ViewBag.GlobalLambda = globalLambda;
            return View();
        }

        // POST: Prediction/CalculatePoisson
        [HttpPost]
        public async Task<IActionResult> CalculatePoisson(double? lat, double? lon, double radius, int days, int? k, string? month, string? crashType)
        {
            double lambda;

            if (lat.HasValue && lon.HasValue)
            {
                lambda = await _poissonPredictor.CalculateLocationLambdaAsync(lat.Value, lon.Value, radius);
            }
            else if (!string.IsNullOrEmpty(month) || !string.IsNullOrEmpty(crashType))
            {
                lambda = await _poissonPredictor.CalculateConditionalLambdaAsync(month, crashType);
            }
            else
            {
                lambda = await _poissonPredictor.CalculateGlobalLambdaAsync();
            }

            if (k.HasValue)
            {
                var probability = _poissonPredictor.PoissonProbability(lambda, k.Value, days);
                var atLeastOne = _poissonPredictor.AtLeastOneProbability(lambda, days);

                return Json(new
                {
                    lambda = lambda,
                    days = days,
                    k = k.Value,
                    probability = probability,
                    atLeastOne = atLeastOne
                });
            }
            else
            {
                var distribution = _poissonPredictor.PredictDistribution(lambda, days);
                var atLeastOne = _poissonPredictor.AtLeastOneProbability(lambda, days);

                return Json(new
                {
                    lambda = lambda,
                    days = days,
                    distribution = distribution,
                    atLeastOne = atLeastOne
                });
            }
        }

        // GET: Prediction/PredictionMap
        public async Task<IActionResult> PredictionMap(string year = "all", string month = "all", string type = "all", int days = 10)
        {
            // Get all unique locations with their coordinates
            var locationsQuery = _context.Collisions
                .Where(c => c.Latitude != 0 && c.Longitude != 0)
                .AsQueryable();

            if (year != "all" && int.TryParse(year, out int yearVal))
                locationsQuery = locationsQuery.Where(c => c.Year == yearVal);

            if (month != "all")
                locationsQuery = locationsQuery.Where(c => c.Month == month);

            if (type != "all")
                locationsQuery = locationsQuery.Where(c => c.CrashType == type);

            // Group by location to get unique points
            var locations = await locationsQuery
                .GroupBy(c => new { c.Latitude, c.Longitude, c.Location })
                .Select(g => new
                {
                    latitude = g.Key.Latitude,
                    longitude = g.Key.Longitude,
                    location = g.Key.Location
                })
                .ToListAsync();

            // Calculate predictions for each location
            var predictions = new List<object>();
            
            foreach (var loc in locations.Take(500)) // Limit to 500 locations for performance
            {
                try
                {
                    // Calculate lambda for this location
                    var lambda = await _poissonPredictor.CalculateLocationLambdaAsync(
                        loc.latitude, 
                        loc.longitude, 
                        0.001
                    );

                    // Calculate probability of at least one crash in next N days
                    var probability = _poissonPredictor.AtLeastOneProbability(lambda, days);

                    // Get historical crash count for this location
                    var historicalCount = await _context.Collisions
                        .Where(c => 
                            Math.Abs(c.Latitude - loc.latitude) < 0.001 &&
                            Math.Abs(c.Longitude - loc.longitude) < 0.001)
                        .SumAsync(c => c.CrashCount);

                    predictions.Add(new
                    {
                        latitude = loc.latitude,
                        longitude = loc.longitude,
                        location = loc.location,
                        probability = probability,
                        lambda = lambda,
                        historicalCount = historicalCount,
                        predictedCrashes = lambda * days
                    });
                }
                catch
                {
                    // Skip locations with errors
                    continue;
                }
            }

            // Get max year from database to determine future years
            var maxYear = await _context.Collisions
                .Select(c => c.Year)
                .MaxAsync();

            // Generate future years (current year + 1 to maxYear + 5)
            var currentYear = DateTime.Now.Year;
            var futureYears = new List<int>();
            for (int y = currentYear; y <= maxYear + 5; y++)
            {
                futureYears.Add(y);
            }

            // Get available months from database for filtering historical data
            var availableMonths = await _context.Collisions
                .Select(c => c.Month)
                .Distinct()
                .OrderBy(m => m)
                .ToListAsync();

            ViewBag.SelectedYear = year;
            ViewBag.SelectedMonth = month;
            ViewBag.SelectedType = type;
            ViewBag.Days = days;
            ViewBag.FutureYears = futureYears;
            ViewBag.AvailableMonths = availableMonths;
            ViewBag.MaxHistoricalYear = maxYear;

            return View(predictions);
        }
    }
}

