using Microsoft.AspNetCore.Mvc;
using WtLab4Music.Mvc.Models;
using WtLab4Music.Mvc.Services;

namespace WtLab4Music.Mvc.Controllers;

public class HomeController : Controller
{
    private readonly ITrackService _tracks;

    public HomeController(ITrackService tracks)
    {
        _tracks = tracks;
    }

    public IActionResult Index()
    {
        IReadOnlyList<Track> tracks = _tracks.GetAll();
        HomeViewModel model = new()
        {
            TotalTracks = tracks.Count,
            TotalArtists = tracks.Select(t => t.ArtistName).Distinct().Count(),
            TotalGenres = tracks.Select(t => t.Genre).Distinct().Count(),
            FeaturedTracks = tracks.Take(3).ToList()
        };
        return View(model);
    }

    public IActionResult Error() => View();

    public IActionResult ErrorStatus(int code)
    {
        Response.StatusCode = code;
        return View(code);
    }
}
