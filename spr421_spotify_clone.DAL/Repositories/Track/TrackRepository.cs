using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata.Internal;
using spr421_spotify_clone.DAL.Entities;
namespace spr421_spotify_clone.DAL.Repositories.Artist
{
    public class TrackRepository : GenericRepository<TrackEntity>, ITrackRepository
    {
        private readonly AppDbContext _context;
        public TrackRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public void AddArtist(ArtistEntity name,string nametrac)
        {
            if (!_context.Artists.Any(e => e.Name.ToLower() == name.Name.ToLower()))
            {
                _context.Artists.Add(name);
            }
            var a =  _context.Tracks.Where(e=> e.Title.ToLower() == nametrac.ToLower()).ToList();
            a.ForEach(e => e.Artists.Add(name)); 
            _context.SaveChanges();
        }

        public List<TrackEntity> GetByArtist(string name)
        {
            var s = _context.Artists.Include(e => e.Tracks);
            return s.FirstOrDefault(e=> e.Name.ToLower() == name.ToLower())!.Tracks.ToList();
        }

        public List<TrackEntity> GetByGenre(string name)
        {
           return _context.Tracks.Where(e => e.Genre.Name.ToLower() == name.ToLower() ).ToList();
        }

        public List<TrackEntity> GetByTitle(string name)
        {
            return _context.Tracks.Where(e => e.Title.ToLower() == name.ToLower()).ToList();
        }
    }
}
