using Server.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Server.Core.Services
{
    public interface IMediaGenreService
    {
        Task<IEnumerable<MediaGenre>> GetAllAsync();
        Task<MediaGenre> GetByIdsAsync(int mediaId, int genreId);
        Task<MediaGenre> AddAsync(MediaGenre entity);
        Task UpdateAsync(MediaGenre entity);
        Task RemoveAsync(MediaGenre entity);
        IQueryable<MediaGenre> Where(Expression<Func<MediaGenre,bool>> predicate);
    }
}
