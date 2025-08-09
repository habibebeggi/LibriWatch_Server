using Microsoft.EntityFrameworkCore;
using Server.Core.Entities;
using Server.Core.Repositories;
using Server.Repository.Context;


namespace Server.Repository.Repositories
{
    public class MediaRepository : GenericRepository<Media>, IMediaRepository
    {
        public MediaRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Media> GetByIdWithGenresAsync(int id)
        {
            return await _context.Medias
                .Include(m => m.MediaGenres)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<List<Media>> GetMediaByGenreAsync(int genreId)
        {
            return await _context.Medias
                .Include(m => m.MediaGenres)
                .Where(m => m.MediaGenres.Any(mg => mg.GenreId == genreId))
                .ToListAsync();
        }
    }
}
