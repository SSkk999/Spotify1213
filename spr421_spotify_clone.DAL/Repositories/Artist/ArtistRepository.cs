using Microsoft.EntityFrameworkCore;
using spr421_spotify_clone.DAL.Entities;
using spr421_spotify_clone.DAL.Repositories.Genre;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace spr421_spotify_clone.DAL.Repositories.Artist
{
    public class ArtistRepository : GenericRepository<ArtistEntity>, IArtistRepository
    {
        private readonly AppDbContext _context;
        public ArtistRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

      

        public List<ArtistEntity> GetByName(string name)
        {
            return _context.Artists.Where(a=>a.Name.ToLower() == name.ToLower()).ToList();
        }

        public List<ArtistEntity> GetTracks(string name)
        {
            var temp = _context.Tracks.Where(a => a.Title.ToLower() == name.ToLower());
            return temp.SelectMany(e => e.Artists).ToList();
        }

      
    }
}
