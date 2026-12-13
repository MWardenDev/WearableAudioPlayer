namespace WearableAudio.Core.Media.Import;

public sealed class M3uPlaylistParser
{
    public IReadOnlyList<string> Parse(string content)
    {
        ArgumentNullException.ThrowIfNull(content);

        if (content.StartsWith('\uFEFF'))
        {
            content = content[1..];
        }

        var tracks = new List<string>();

        using var reader = new StringReader(content);

        string? line;

        while ((line = reader.ReadLine()) is not null)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            if (line.TrimStart().StartsWith('#'))
            {
                continue;
            }

            tracks.Add(line);
        }

        return tracks.AsReadOnly();
    }
}
