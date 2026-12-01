using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WtLab4Music.Mvc.Models;
using WtLab4Music.Mvc.Services;

namespace WtLab4Music.Mvc.Controllers;

public class TracksController : Controller
{
    private readonly ITrackService _service;

    private static readonly string[] TrackTypes =
    {
        "Обычный трек", "Студийная запись", "Концертная запись", "Ремикс"
    };

    private static readonly (string Value, string Text)[] Covers =
    {
        ("/images/covers/default.svg", "Нейтральная"),
        ("/images/covers/city-lights.svg", "City Lights"),
        ("/images/covers/blue-waves.svg", "Blue Waves"),
        ("/images/covers/night-drive.svg", "Night Drive"),
        ("/images/covers/first-light.svg", "First Light"),
        ("/images/covers/golden-hour.svg", "Golden Hour"),
        ("/images/covers/northern-sky.svg", "Northern Sky")
    };

    public TracksController(ITrackService service)
    {
        _service = service;
    }

    public IActionResult Index(string? search, string? genre)
    {
        IReadOnlyList<Track> all = _service.GetAll();
        IEnumerable<Track> filtered = all;

        if (!string.IsNullOrWhiteSpace(search))
        {
            string term = search.Trim();
            filtered = filtered.Where(t =>
                t.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                t.ArtistName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                t.AlbumTitle.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(genre))
            filtered = filtered.Where(t => string.Equals(t.Genre, genre, StringComparison.OrdinalIgnoreCase));

        TrackCatalogViewModel model = new()
        {
            Tracks = filtered.OrderBy(t => t.Title).ToList(),
            Genres = all.Select(t => t.Genre).Distinct().OrderBy(g => g).ToList(),
            SearchTerm = search ?? string.Empty,
            SelectedGenre = genre ?? string.Empty,
            TotalCount = all.Count,
            AvailableCount = all.Count(t => t.IsAvailable)
        };

        return View(model);
    }

    public IActionResult Details(int id)
    {
        Track? track = _service.GetById(id);
        return track is null ? NotFound() : View(track);
    }

    [HttpGet]
    public IActionResult Create()
    {
        PrepareForm();
        return View(new TrackInputModel { ReleaseYear = DateTime.Now.Year });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(TrackInputModel input)
    {
        if (!ModelState.IsValid)
        {
            PrepareForm();
            return View(input);
        }

        Track track = _service.Create(input);
        TempData["SuccessMessage"] = $"Трек «{track.Title}» добавлен в медиатеку.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        Track? track = _service.GetById(id);
        if (track is null)
            return NotFound();

        PrepareForm();
        ViewBag.TrackId = id;
        return View(TrackInputModel.FromTrack(track));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, TrackInputModel input)
    {
        if (!ModelState.IsValid)
        {
            PrepareForm();
            ViewBag.TrackId = id;
            return View(input);
        }

        if (!_service.Update(id, input))
            return NotFound();

        TempData["SuccessMessage"] = "Изменения сохранены.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        Track? track = _service.GetById(id);
        return track is null ? NotFound() : View(track);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        if (!_service.Delete(id))
            return NotFound();

        TempData["SuccessMessage"] = "Трек удалён из медиатеки.";
        return RedirectToAction(nameof(Index));
    }

    private void PrepareForm()
    {
        ViewBag.TrackTypes = new SelectList(TrackTypes);
        ViewBag.CoverOptions = Covers.Select(c => new SelectListItem(c.Text, c.Value)).ToList();
    }
}
