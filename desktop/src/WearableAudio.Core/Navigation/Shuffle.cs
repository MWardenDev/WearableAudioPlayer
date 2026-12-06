namespace WearableAudio.Core.Navigation;

internal static class Shuffle
{
    public static void Apply<T>(IList<T> items, Random random)
    {
        for (var i = items.Count - 1; i > 0; i--)
        {
            var j = random.Next(i + 1);

            (items[i], items[j]) = (items[j], items[i]);
        }
    }
}
