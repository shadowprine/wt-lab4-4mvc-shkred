using WtLab4Music.Mvc.Models;

namespace WtLab4Music.Mvc.Services;

public interface ITrackService
{
    IReadOnlyList<Track> GetAll();
    Track? GetById(int id);
    Track Create(TrackInputModel input);
    bool Update(int id, TrackInputModel input);
    bool Delete(int id);
}
