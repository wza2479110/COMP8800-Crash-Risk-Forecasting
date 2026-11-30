namespace CrashMapApi_Project.Services.Forecasting
{
    public sealed record HoldoutScore(double Mae, double Rmse, int N);

    /// <summary>
    /// Compares predicted vs actual site counts. Does not treat rank(B1) vs rank(C) as skill.
    /// </summary>
    public sealed class HoldoutEvaluator
    {
        public HoldoutScore Score(IReadOnlyList<double> predicted, IReadOnlyList<double> actual)
        {
            if (predicted.Count != actual.Count)
                throw new ArgumentException("Predicted and actual series must be the same length.");
            if (predicted.Count == 0)
                return new HoldoutScore(0, 0, 0);

            double abs = 0;
            double sq = 0;
            for (int i = 0; i < predicted.Count; i++)
            {
                var err = predicted[i] - actual[i];
                abs += Math.Abs(err);
                sq += err * err;
            }

            var n = predicted.Count;
            return new HoldoutScore(abs / n, Math.Sqrt(sq / n), n);
        }

        public HoldoutScore ScoreSiteCounts(
            IReadOnlyDictionary<string, double> predictedBySite,
            IReadOnlyDictionary<string, double> actualBySite)
        {
            var sites = predictedBySite.Keys.Union(actualBySite.Keys).OrderBy(s => s).ToList();
            var predicted = sites.Select(s => predictedBySite.TryGetValue(s, out var v) ? v : 0).ToList();
            var actual = sites.Select(s => actualBySite.TryGetValue(s, out var v) ? v : 0).ToList();
            return Score(predicted, actual);
        }
    }
}
