using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Server.Core.Entities;
using Server.Core.Repositories;
using Server.Repository.Context;

namespace Server.Repository.Repositories
{
    public class BookRepository : GenericRepository<Book>, IBookRepository
    {
        public BookRepository(AppDbContext context): base(context) 
        {
            
        }
        public IQueryable<Book> GetBooksByGenre(int genreId)
        {
            throw new NotImplementedException();
        }

        public Task<Book> GetBookWithDetailAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
