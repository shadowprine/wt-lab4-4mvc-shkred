namespace WtLab4Music.Mvc.Models;

// Модель расширяет сущность Track, созданную в лабораторной работе WT-3.
public class Track
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ArtistName { get; set; } = string.Empty;
    public string AlbumTitle { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public int DurationSeconds { get; set; }
    public bool IsAvailable { get; set; } = true;
    public string TrackType { get; set; } = "Обычный трек";

    // Дополнительные поля используются для каталога и карточек альбомов.
    public int ReleaseYear { get; set; }
    public string CoverImage { get; set; } = "/images/covers/default.svg";

    public string DurationText => $"{DurationSeconds / 60}:{DurationSeconds % 60:00}";
    public string AvailabilityText => IsAvailable ? "Доступен" : "Скрыт";
}
