namespace LexiDrill
{
    public class WeightedPicker
    {
        public static T PickRandom<T>(IList<(T Item, double Weight)> items)
        {
            if (items == null || items.Count == 0)
                throw new ArgumentException("List cannot be empty.");            

            double totalWeight = items.Sum(x => x.Weight);
            double randomPoint = Random.Shared.NextDouble() * totalWeight;

            foreach (var entry in items)
            {
                if (randomPoint < entry.Weight)
                    return entry.Item;

                randomPoint -= entry.Weight;
            }

            return items[^1].Item;
        }
    }
}
