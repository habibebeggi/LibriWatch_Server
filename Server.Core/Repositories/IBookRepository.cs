using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Server.Core.Entities;

namespace Server.Core.Repositories
{
    public interface IBookRepository: IGenericRepository<Book>
    {
        Task<Book> GetBookWithDetailAsync(int id);
        IQueryable<Book> GetBooksByGenre(int genreId);
    }
}
