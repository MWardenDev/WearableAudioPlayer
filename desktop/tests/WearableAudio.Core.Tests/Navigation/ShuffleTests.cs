using WearableAudio.Core.Navigation;

namespace WearableAudio.Core.Tests.Navigation;

public class ShuffleTests
{
    [Fact]
    public void Apply_WithSingleItem_LeavesItemUnchanged()
    {
        // Arrange
        var items = new List<string> { "track-001" };

        // Act
        Shuffle.Apply(items, new Random(42));

        // Assert
        Assert.Single(items);
        Assert.Equal("track-001", items[0]);
    }

    [Fact]
    public void Apply_WithPredictableRandom_ProducesExpectedOrder()
    {
        // Arrange
        var items = new List<string>
            {
                "A", "B", "C", "D"
            };

        var random = new PredictableRandom(1, 2, 0);

        // Act
        Shuffle.Apply(items, random);

        // Assert
        Assert.Equal(
            new[] { "D", "A", "C", "B" },
            items);

        Assert.Equal(
            new[] { 4, 3, 2 },
            random.RequestedMaximums);
    }

    private sealed class PredictableRandom : Random
    {
        private readonly Queue<int> _values;
        public List<int> RequestedMaximums { get; } = [];

        public PredictableRandom(params int[] values)
        {
            _values = new Queue<int>(values);
        }

        public override int Next(int maxValue)
        {
            RequestedMaximums.Add(maxValue);
            return _values.Dequeue();
        }
    }
}
