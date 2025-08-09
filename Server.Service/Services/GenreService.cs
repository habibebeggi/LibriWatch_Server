using Server.Core.Entities;
using Server.Core.Repositories;
using Server.Core.Services;
using Server.Core.UnitOfWorks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace Server.Service.Services
{
    public class GenreService : IGenreService
    {
        private readonly IGenreRepository _genreRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMediaGenreRepository _mediaGenreRepository;
        public GenreService(IGenreRepository repository, IUnitOfWork unitOfWork, IMediaGenreRepository mediaGenreRepository)
        {
            _genreRepository = repository;
            _mediaGenreRepository = mediaGenreRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Genre> AddAsync(Genre entity)
        {
            await _genreRepository.AddAsync(entity);
            await _unitOfWork.CommitAsync();
            return entity;
        }

        public Task<IEnumerable<Genre>> GetAllAsync()
        {
            return _genreRepository.GetAllAsync();
        }

        public async Task<Genre> GetByIdAsync(int id)
        {
            return await _genreRepository.GetByIdAsync(id);
        }

        public async Task RemoveAsync(Genre entity)
        {
            var relatedMediaGenres = await _mediaGenreRepository
                .Where(x => x.GenreId == entity.Id)
                .ToListAsync();

            if (relatedMediaGenres.Any())
            {
                _mediaGenreRepository.RemoveRange(relatedMediaGenres);
            }

            _genreRepository.Remove(entity);

            await _unitOfWork.CommitAsync();
        }

        public async Task UpdateAsync(Genre entity)
        {
             _genreRepository.Update(entity);
            await _unitOfWork.CommitAsync();    
        }

        public IQueryable<Genre> Where(Expression<Func<Genre, bool>> predicate)
        {
           return _genreRepository.Where(predicate);
        }
    }
}
