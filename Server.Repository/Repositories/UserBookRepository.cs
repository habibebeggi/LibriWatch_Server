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
    public class UserBookRepository : GenericRepository<UserBook>, IUserBookRepository
    {
        public UserBookRepository(AppDbContext context) : base(context)
        {
        }
    }
}
