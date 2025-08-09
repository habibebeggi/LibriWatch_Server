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
    public class UserService : IUserService
    {
        private readonly IGenericRepository<User> _userRepository;
        public UserService(IGenericRepository<User> userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<User> AddAsync(User entity)
        {
           await _userRepository.AddAsync(entity);
            return entity;
        }

        public string GeneratePasswordHash(string firstName, string password)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
           return await _userRepository.GetAllAsync();
        }

        public async Task<User> GetByIdAsync(int id)
        {
            return await _userRepository.GetByIdAsync(id);
        }

        public Task RemoveAsync(User entity)
        {
            _userRepository.Remove(entity);
            return Task.CompletedTask;
        }

        public  Task UpdateAsync(User entity)
        {
             _userRepository.Update(entity);
            return Task.CompletedTask;
        }

        public IQueryable<User> Where(Expression<Func<User, bool>> predicate)
        {
            return _userRepository.Where(predicate);
        }
    }
}
