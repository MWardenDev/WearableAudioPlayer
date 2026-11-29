namespace WearableAudio.Core.Navigation;

public sealed class TrackNavigator
{
    // Properites
    private readonly IReadOnlyList<string> _trackIds;
    private int _currentIndex = 0;

    private readonly HashSet<string> _playedTrackIds =
        new(StringComparer.Ordinal);

    private readonly List<string> _navigationOrder;

    private readonly ShuffleMode _shuffleMode;
    private readonly Random _random;

    // Expressiom-bodied members
    public string? SelectedTrackId =>
        _navigationOrder.Count > 0
            ? _navigationOrder[_currentIndex]
            : null;

    public bool IsAtEndOfPlaylist =>
        _navigationOrder.Count > 0 &&
        _currentIndex == _navigationOrder.Count - 1;

    public int PlayedTrackCount => _playedTrackIds.Count;

    public bool IsCycleComplete =>
        _trackIds.Count > 0 &&
        _playedTrackIds.Count == _trackIds.Count;

    public bool IsReshuffleEligible =>
        _shuffleMode == ShuffleMode.EveryCycle &&
        _trackIds.Count > 0 &&
        (long)_playedTrackIds.Count * 2 > _trackIds.Count;

    public TrackNavigator(
        IEnumerable<string> trackIds,
        ShuffleMode shuffleMode = ShuffleMode.Off,
        Random? random = null)
    {
        ArgumentNullException.ThrowIfNull(trackIds);
        if (shuffleMode is not (
            ShuffleMode.Off or
            ShuffleMode.Once or
            ShuffleMode.EveryCycle))
        {
            throw new ArgumentOutOfRangeException(
                nameof(shuffleMode),
                shuffleMode,
                "Unsupported shuffle mode.");
        }

        _trackIds = trackIds.ToList();

        _shuffleMode = shuffleMode;

        _random = random ?? Random.Shared;

        if (_trackIds.Any(string.IsNullOrWhiteSpace))
        {
            throw new ArgumentException(
                "Track IDs cannot be null, empty, or whitespace.",
                nameof(trackIds));
        }

        if (_trackIds.Count != _trackIds.Distinct(StringComparer.Ordinal).Count())
        {
            throw new ArgumentException(
                "Track IDs must be unique within a playlist.",
                nameof(trackIds));
        }

        _navigationOrder = _trackIds.ToList();

        if (_shuffleMode != ShuffleMode.Off)
        {
            Shuffle.Apply(_navigationOrder, _random);
        }
    }

    public NavigationResult Next()
    {
        if (_navigationOrder.Count == 0) return NavigationResult.NoTracks;

        if (_navigationOrder.Count == 1) return NavigationResult.Unchanged;

        _currentIndex = (_currentIndex + 1) % _navigationOrder.Count;

        return NavigationResult.Changed;
    }

    public NavigationResult AdvanceAfterPlayback()
    {
        return Next();
    }

    public NavigationResult Previous()
    {
        if (_navigationOrder.Count == 0) return NavigationResult.NoTracks;

        if (_navigationOrder.Count == 1) return NavigationResult.Unchanged;

        _currentIndex = (_currentIndex - 1 + _navigationOrder.Count) % _navigationOrder.Count;

        return NavigationResult.Changed;
    }

    public void MarkCurrentTrackPlayed()
    {
        if (SelectedTrackId is { } trackId)
        {
            _playedTrackIds.Add(trackId);
        }
    }

    public bool HasPlayed(string trackId)
    {
        return _playedTrackIds.Contains(trackId);
    }
}
