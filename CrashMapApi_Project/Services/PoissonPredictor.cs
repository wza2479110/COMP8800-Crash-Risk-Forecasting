using CrashMapMvc.Models;
using Microsoft.EntityFrameworkCore;

namespace CrashMapApi_Project.Services
{
    public class PoissonPredictor
    {
        private readonly CrashDbContext _context;

        public PoissonPredictor(CrashDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Calculate global lambda (mean crash rate per day)
        /// </summary>
        public async Task<double> CalculateGlobalLambdaAsync()
        {
            var totalCrashes = await _context.Collisions.SumAsync(c => c.CrashCount);
            
            // Calculate total days from min to max date
            var minYear = await _context.Collisions.MinAsync(c => c.Year);
            var maxYear = await _context.Collisions.MaxAsync(c => c.Year);
            var months = await _context.Collisions
                .Select(c => c.Month)
                .Distinct()
                .CountAsync();
            
            // Estimate total days (assuming average 30 days per month)
            var totalDays = (maxYear - minYear + 1) * 12 * 30;
            
            if (totalDays == 0) return 0;
            
            return (double)totalCrashes / totalDays;
        }

        /// <summary>
        /// Calculate location-specific lambda
        /// </summary>
        public async Task<double> CalculateLocationLambdaAsync(double latitude, double longitude, double radius = 0.001)
        {
            // Find crashes within radius at this specific location
            var locationCrashes = _context.Collisions
                .Where(c => 
                    Math.Abs(c.Latitude - latitude) < radius &&
                    Math.Abs(c.Longitude - longitude) < radius);

            var crashes = await locationCrashes.SumAsync(c => c.CrashCount);

            if (crashes == 0) return 0;

            // Calculate actual time period for this location (not global)
            var locationYears = await locationCrashes
                .Select(c => c.Year)
                .Distinct()
                .ToListAsync();

            if (locationYears.Count == 0) return 0;

            var minYear = locationYears.Min();
            var maxYear = locationYears.Max();
            
            // Count actual months with data for this location
            var locationMonths = await locationCrashes
                .Select(c => new { c.Year, c.Month })
                .Distinct()
                .CountAsync();

            // Use actual months count, or estimate based on years
            var totalDays = locationMonths > 0 
                ? locationMonths * 30  // Use actual months with data
                : (maxYear - minYear + 1) * 12 * 30; // Fallback to year estimate

            if (totalDays == 0) return 0;

            return (double)crashes / totalDays;
        }

        /// <summary>
        /// Calculate conditional lambda (by month and/or crash type)
        /// </summary>
        public async Task<double> CalculateConditionalLambdaAsync(string? month = null, string? crashType = null)
        {
            var query = _context.Collisions.AsQueryable();

            if (!string.IsNullOrEmpty(month))
                query = query.Where(c => c.Month == month);

            if (!string.IsNullOrEmpty(crashType))
                query = query.Where(c => c.CrashType == crashType);

            var totalCrashes = await query.SumAsync(c => c.CrashCount);
            
            var minYear = await _context.Collisions.MinAsync(c => c.Year);
            var maxYear = await _context.Collisions.MaxAsync(c => c.Year);
            var totalDays = (maxYear - minYear + 1) * 12 * 30;

            if (totalDays == 0) return 0;

            return (double)totalCrashes / totalDays;
        }

        /// <summary>
        /// Calculate Poisson probability: P(X = k)
        /// </summary>
        public double PoissonProbability(double lambda, int k, int days = 1)
        {
            double adjustedLambda = lambda * days;
            
            if (adjustedLambda < 0 || k < 0)
                return 0;

            double probability = Math.Pow(adjustedLambda, k) * Math.Exp(-adjustedLambda) / Factorial(k);
            return probability;
        }

        /// <summary>
        /// Calculate cumulative probability: P(X >= minK)
        /// </summary>
        public double CumulativeProbability(double lambda, int minK, int days = 1)
        {
            double adjustedLambda = lambda * days;
            double cumulative = 0;

            for (int k = minK; k <= minK + 20; k++) // Calculate up to minK+20
            {
                cumulative += PoissonProbability(lambda, k, days);
            }

            return Math.Min(cumulative, 1.0); // Cap at 1.0
        }

        /// <summary>
        /// Calculate probability of at least one crash: P(X >= 1)
        /// </summary>
        public double AtLeastOneProbability(double lambda, int days = 1)
        {
            double adjustedLambda = lambda * days;
            
            // Cap the probability at 0.99 (99%) to avoid 100% which is unrealistic
            // For very high lambda values, the probability approaches 1 but never reaches it
            double probability = 1 - Math.Exp(-adjustedLambda);
            
            // Ensure probability is between 0 and 0.99
            return Math.Min(Math.Max(probability, 0), 0.99);
        }

        /// <summary>
        /// Get probability distribution for next N days
        /// </summary>
        public Dictionary<int, double> PredictDistribution(double lambda, int days = 10, int maxK = 20)
        {
            var distribution = new Dictionary<int, double>();
            
            for (int k = 0; k <= maxK; k++)
            {
                distribution[k] = PoissonProbability(lambda, k, days);
            }

            return distribution;
        }

        /// <summary>
        /// Calculate factorial
        /// </summary>
        private long Factorial(int n)
        {
            if (n <= 1) return 1;
            
            long result = 1;
            for (int i = 2; i <= n; i++)
            {
                result *= i;
            }
            return result;
        }
    }
}

