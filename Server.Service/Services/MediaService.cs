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
    public class MediaService: IMediaService
    {
        private readonly IMediaRepository _mediaRepository;
        private readonly IUnitOfWork _unitOfWork;

        public MediaService(IMediaRepository mediaRepository, IUnitOfWork unitOfWork)
        {
            _mediaRepository = mediaRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Media> AddAsync(Media entity)
        {
           await _mediaRepository.AddAsync(entity);
           await _unitOfWork.CommitAsync();
           return entity;
        }

        public async Task<IEnumerable<Media>> GetAllAsync()
        {
            return await _mediaRepository.GetAllAsync();
        }

        public async Task<Media> GetByIdAsync(int id)
        {
            return await _mediaRepository.GetByIdWithGenresAsync(id);
        }

        public async Task<List<Media>> GetMoviesAndSeriesByGenreAsync(int genreId)
        {
            return await _mediaRepository.GetMediaByGenreAsync(genreId);
        }

        public async Task RemoveAsync(Media entity)
        {
           _mediaRepository.Remove(entity);
            await _unitOfWork.CommitAsync();
        }

        public async Task UpdateAsync(Media entity)
        {
           _mediaRepository.Update(entity);
            await _unitOfWork.CommitAsync();
        }

        public IQueryable<Media> Where(Expression<Func<Media, bool>> predicate)
        {
            return _mediaRepository.Where(predicate);
        }
    }
}
