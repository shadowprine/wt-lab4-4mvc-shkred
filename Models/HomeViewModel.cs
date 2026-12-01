namespace WtLab4Music.Mvc.Models;

public class HomeViewModel
{
    public int TotalTracks { get; set; }
    public int TotalArtists { get; set; }
    public int TotalGenres { get; set; }
    public IReadOnlyList<Track> FeaturedTracks { get; set; } = Array.Empty<Track>();
}
