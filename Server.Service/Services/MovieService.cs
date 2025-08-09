using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Server.Core.Entities;
using Server.Core.Repositories;
using Server.Core.Services;
using Server.Core.UnitOfWorks;

namespace Server.Service.Services
{
    public class MovieService : IMovieService
    {
        private readonly IGenericRepository<Movie> _movieRepository;
        private readonly IUnitOfWork _unitOfWork;

        public MovieService(IGenericRepository<Movie> movierepository, IUnitOfWork unitOfWork)
        {
            _movieRepository = movierepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Movie> AddAsync(Movie entity)
        {
           await _movieRepository.AddAsync(entity);
            await _unitOfWork.CommitAsync();
            return entity;
        }

        public async Task<IEnumerable<Movie>> GetAllAsync()
        {
            return await _movieRepository.GetAllAsync();
        }

        public async Task<Movie> GetByIdAsync(int id)
        {
            return await _movieRepository.GetByIdAsync(id);
        }

        public async Task RemoveAsync(Movie entity)
        {
            _movieRepository.Remove(entity);
            await _unitOfWork.CommitAsync();
        }

        public async Task UpdateAsync(Movie entity)
        {
            _movieRepository.Update(entity);
            await _unitOfWork.CommitAsync();

        }

        public IQueryable<Movie> Where(Expression<Func<Movie, bool>> predicate)
        {
            return _movieRepository.Where(predicate);
        }
    }
}
