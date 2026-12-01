using System.Data;

namespace LexiDrill
{
    public static class StatsExtensions
    {
        public static double GetP50(this IEnumerable<double> values)
        {
            if (values == null)
                throw new ArgumentNullException(nameof(values));

            var sorted = values.OrderBy(v => v).ToList();
            int count = sorted.Count;

            if (count == 0)
                throw new InvalidOperationException("Cannot calculate P50 of an empty collection.");

            int mid = count / 2;

            // If even, average the two middle numbers; if odd, take the middle number
            return count % 2 == 0
                ? (sorted[mid - 1] + sorted[mid]) / 2.0
                : sorted[mid];
        }
    }
}
