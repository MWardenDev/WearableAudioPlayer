namespace WearableAudio.Core.Navigation;

public sealed class TrackNavigator
{
    private readonly IReadOnlyList<string> _trackIds;
    private int _currentIndex = 0;

    public TrackNavigator(IEnumerable<string> trackIds)
    {
        ArgumentNullException.ThrowIfNull(trackIds);

        _trackIds = trackIds.ToList();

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
    }

    public string? SelectedTrackId =>
        _trackIds.Count > 0 ? _trackIds[_currentIndex] : null;

    public NavigationResult Next()
    {
        if (_trackIds.Count == 0) return NavigationResult.NoTracks;

        if (_trackIds.Count == 1) return NavigationResult.Unchanged;

        _currentIndex = (_currentIndex + 1) % _trackIds.Count;

        return NavigationResult.Changed;
    }

    public NavigationResult Previous()
    {
        if (_trackIds.Count == 0) return NavigationResult.NoTracks;

        if (_trackIds.Count == 1) return NavigationResult.Unchanged;

        _currentIndex = (_currentIndex - 1 + _trackIds.Count) % _trackIds.Count;

        return NavigationResult.Changed;
    }
}
