using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Server.Core.Entities;

namespace Server.Core.Repositories
{
    public interface IMediaRepository:IGenericRepository<Media>
    {
        Task<List<Media>> GetMediaByGenreAsync(int genreId);
        Task<Media> GetByIdWithGenresAsync(int id);
    }
}
