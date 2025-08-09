using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Server.Core.Entities;

namespace Server.Core.Repositories
{
    public interface IMediaGenreRepository:IGenericRepository<MediaGenre>
    {
        Task<MediaGenre> GetByIdsAsync(int mediaId, int genreId);
        
    }
}
