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
    public class UserWatchService : IUserWatchService
    {
        private readonly IGenericRepository<UserWatch> _userWatchRepository;
        public UserWatchService(IGenericRepository<UserWatch> userWatchRepository)
        {
            _userWatchRepository = userWatchRepository;
        }
        public async Task<UserWatch> AddAsync(UserWatch entity)
        {
           await _userWatchRepository.AddAsync(entity);
            return entity;
        }

        public async Task<IEnumerable<UserWatch>> GetAllAsync()
        {
            return await _userWatchRepository.GetAllAsync();
        }

        public async Task<UserWatch> GetByIdAsync(int id)
        {
            return await _userWatchRepository.GetByIdAsync(id);
        }

        public Task RemoveAsync(UserWatch entity)
        {
            _userWatchRepository.Remove(entity);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(UserWatch entity)
        {
            _userWatchRepository.Update(entity);
            return Task.CompletedTask;
        }

        public IQueryable<UserWatch> Where(Expression<Func<UserWatch, bool>> predicate)
        {
            return _userWatchRepository.Where(predicate);
        }
    }
}
