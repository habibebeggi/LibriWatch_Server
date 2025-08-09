using Server.Core.Entities;
using Server.Core.Repositories;
using Server.Core.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Server.Service.Services
{
    public class UserBookService : IUserBookService
    {
        private readonly IGenericRepository<UserBook> _userBookRepository;

        public UserBookService(IGenericRepository<UserBook> userBookRepository)
        {
            _userBookRepository = userBookRepository;
        }

        public async Task<UserBook> AddAsync(UserBook entity)
        {
           await _userBookRepository.AddAsync(entity);
            return entity;
        }

        public async Task<IEnumerable<UserBook>> GetAllAsync()
        {
            return await _userBookRepository.GetAllAsync();
        }

        public async Task<UserBook> GetByIdAsync(int id)
        {
            return await _userBookRepository.GetByIdAsync(id);
        }

        public Task RemoveAsync(UserBook entity)
        {
            _userBookRepository.Remove(entity);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(UserBook entity)
        {
            _userBookRepository.Update(entity);
            return Task.CompletedTask;
        }

        public IQueryable<UserBook> Where(Expression<Func<UserBook, bool>> predicate)
        {
           return _userBookRepository.Where(predicate);
        }
    }
}
