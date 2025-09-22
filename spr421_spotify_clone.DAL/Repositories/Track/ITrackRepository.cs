using spr421_spotify_clone.DAL.Entities;
using System.Security.Cryptography;



namespace spr421_spotify_clone.DAL.Repositories.Artist
{
    public interface ITrackRepository : IGenericRepository<TrackEntity>
    {
        List<TrackEntity> GetByTitle(string name);
        List<TrackEntity> GetByArtist(string name);
        List<TrackEntity> GetByGenre(string name);

        void AddArtist(ArtistEntity name, string nametrac);
    }
}
