using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Server.Core.Entities;
using Server.Core.Repositories;
using Server.Repository.Context;

namespace Server.Repository.Repositories
{
    public class MediaGenreRepository : GenericRepository<MediaGenre>, IMediaGenreRepository
    {
        private readonly AppDbContext _context;
        public MediaGenreRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<MediaGenre> GetByIdsAsync(int mediaId, int genreId)
        {
            return await _context.MediaGenres
                 .FirstOrDefaultAsync(mg => mg.MediaId == mediaId && mg.GenreId == genreId);
        }


        public async Task<List<Media>> GetMediaByGenreAsync(int genreId)
        {
            return await _context.MediaGenres
                .Where(mg=>mg.GenreId == genreId)
                .Select(mg=>mg.Media)
                .ToListAsync();
        }
    }
}
