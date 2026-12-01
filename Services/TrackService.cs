using WtLab4Music.Mvc.Models;

namespace WtLab4Music.Mvc.Services;

// Singleton-сервис хранит тестовые записи в памяти в течение работы приложения.
public class TrackService : ITrackService
{
    private readonly List<Track> _tracks = new()
    {
        new Track
        {
            Id = 1, Title = "City Lights", ArtistName = "Neon Horizon",
            AlbumTitle = "City Lights", Genre = "Electronic", DurationSeconds = 214,
            IsAvailable = true, TrackType = "Обычный трек", ReleaseYear = 2024,
            CoverImage = "/images/covers/city-lights.svg"
        },
        new Track
        {
            Id = 2, Title = "Blue Waves", ArtistName = "Luna Vale",
            AlbumTitle = "Blue Waves", Genre = "Pop", DurationSeconds = 203,
            IsAvailable = true, TrackType = "Студийная запись", ReleaseYear = 2023,
            CoverImage = "/images/covers/blue-waves.svg"
        },
        new Track
        {
            Id = 3, Title = "Night Drive Live", ArtistName = "Neon Horizon",
            AlbumTitle = "City Lights", Genre = "Electronic", DurationSeconds = 312,
            IsAvailable = true, TrackType = "Концертная запись", ReleaseYear = 2025,
            CoverImage = "/images/covers/night-drive.svg"
        },
        new Track
        {
            Id = 4, Title = "Blue Waves Remix", ArtistName = "Luna Vale",
            AlbumTitle = "Blue Waves", Genre = "Pop", DurationSeconds = 226,
            IsAvailable = true, TrackType = "Ремикс", ReleaseYear = 2025,
            CoverImage = "/images/covers/blue-waves-remix.svg"
        },
        new Track
        {
            Id = 5, Title = "First Light", ArtistName = "The Echoes",
            AlbumTitle = "First Light", Genre = "Rock", DurationSeconds = 185,
            IsAvailable = true, TrackType = "Обычный трек", ReleaseYear = 2022,
            CoverImage = "/images/covers/first-light.svg"
        },
        new Track
        {
            Id = 6, Title = "Golden Hour", ArtistName = "Luna Vale",
            AlbumTitle = "Blue Waves", Genre = "Pop", DurationSeconds = 198,
            IsAvailable = true, TrackType = "Студийная запись", ReleaseYear = 2024,
            CoverImage = "/images/covers/golden-hour.svg"
        },
        new Track
        {
            Id = 7, Title = "Northern Sky", ArtistName = "The Echoes",
            AlbumTitle = "First Light", Genre = "Rock", DurationSeconds = 275,
            IsAvailable = false, TrackType = "Концертная запись", ReleaseYear = 2021,
            CoverImage = "/images/covers/northern-sky.svg"
        }
    };

    private readonly object _sync = new();

    public IReadOnlyList<Track> GetAll()
    {
        lock (_sync)
        {
            return _tracks.OrderBy(t => t.Id).ToList();
        }
    }

    public Track? GetById(int id)
    {
        lock (_sync)
        {
            return _tracks.FirstOrDefault(t => t.Id == id);
        }
    }

    public Track Create(TrackInputModel input)
    {
        lock (_sync)
        {
            int nextId = _tracks.Count == 0 ? 1 : _tracks.Max(t => t.Id) + 1;
            Track track = Map(input, nextId);
            _tracks.Add(track);
            return track;
        }
    }

    public bool Update(int id, TrackInputModel input)
    {
        lock (_sync)
        {
            Track? track = _tracks.FirstOrDefault(t => t.Id == id);
            if (track is null)
                return false;

            Track updated = Map(input, id);
            track.Title = updated.Title;
            track.ArtistName = updated.ArtistName;
            track.AlbumTitle = updated.AlbumTitle;
            track.Genre = updated.Genre;
            track.DurationSeconds = updated.DurationSeconds;
            track.ReleaseYear = updated.ReleaseYear;
            track.TrackType = updated.TrackType;
            track.CoverImage = updated.CoverImage;
            track.IsAvailable = updated.IsAvailable;
            return true;
        }
    }

    public bool Delete(int id)
    {
        lock (_sync)
        {
            Track? track = _tracks.FirstOrDefault(t => t.Id == id);
            return track is not null && _tracks.Remove(track);
        }
    }

    private static Track Map(TrackInputModel input, int id) => new()
    {
        Id = id,
        Title = input.Title.Trim(),
        ArtistName = input.ArtistName.Trim(),
        AlbumTitle = input.AlbumTitle.Trim(),
        Genre = input.Genre.Trim(),
        DurationSeconds = input.DurationSeconds,
        ReleaseYear = input.ReleaseYear,
        TrackType = input.TrackType,
        CoverImage = input.CoverImage,
        IsAvailable = input.IsAvailable
    };
}
