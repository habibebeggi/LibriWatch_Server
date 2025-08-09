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

namespace Server.Service.Services
{
    public class SeriesService : ISeriesService
    {
        private readonly IGenericRepository<Series> _seriesRepository;
        private readonly IUnitOfWork _unitOfWork;
        public SeriesService(IGenericRepository<Series> seriesRepository, IUnitOfWork unitOfWork)
        {
            _seriesRepository = seriesRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<Series> AddAsync(Series entity)
        {
           await _seriesRepository.AddAsync(entity);
            await _unitOfWork.CommitAsync();
            return entity;
        }

        public async Task<IEnumerable<Series>> GetAllAsync()
        {
            return await _seriesRepository.GetAllAsync();
        }

        public async Task<Series> GetByIdAsync(int id)
        {
            return await _seriesRepository.GetByIdAsync(id);
        }

        public async Task RemoveAsync(Series entity)
        {
            _seriesRepository.Remove(entity);
            await _unitOfWork.CommitAsync();
        }

        public async Task UpdateAsync(Series entity)
        {
           _seriesRepository.Update(entity);
            await _unitOfWork.CommitAsync();
        }

        public IQueryable<Series> Where(Expression<Func<Series, bool>> predicate)
        {
            return _seriesRepository.Where(predicate);
        }
    }
}
