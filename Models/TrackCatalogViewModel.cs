namespace WtLab4Music.Mvc.Models;

public class TrackCatalogViewModel
{
    public IReadOnlyList<Track> Tracks { get; set; } = Array.Empty<Track>();
    public IReadOnlyList<string> Genres { get; set; } = Array.Empty<string>();
    public string SearchTerm { get; set; } = string.Empty;
    public string SelectedGenre { get; set; } = string.Empty;
    public int TotalCount { get; set; }
    public int AvailableCount { get; set; }
}
