using spr421_spotify_clone.DAL.Entities;

namespace spr421_spotify_clone.DAL.Repositories.Artist
{
    public interface IArtistRepository:IGenericRepository<ArtistEntity>
    {
        List<ArtistEntity> GetTracks(string name );
        List<ArtistEntity> GetByName(string name);
    }
}
