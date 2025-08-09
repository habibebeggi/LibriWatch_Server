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
    public class BookService : IBookService
    {
        private readonly IGenericRepository<Book> _bookRepository;
        private readonly IUnitOfWork _unitOfWork;


        public BookService(IGenericRepository<Book> bookRepository, IUnitOfWork unitOfWork)
        {
            _bookRepository = bookRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<Book> AddAsync(Book entity)
        {
           await _bookRepository.AddAsync(entity);
           await _unitOfWork.CommitAsync();
            return entity;
        }

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            return await _bookRepository.GetAllAsync();
        }

        public async Task<Book> GetByIdAsync(int id)
        {
            return  await _bookRepository.GetByIdAsync(id);
        }

        public async Task RemoveAsync(Book entity)
        {
            _bookRepository.Remove(entity);
            await _unitOfWork.CommitAsync();
        }

        public async Task UpdateAsync(Book entity)
        {
            _bookRepository.Update(entity);
            await _unitOfWork.CommitAsync();
        }

        public IQueryable<Book> Where(Expression<Func<Book, bool>> predicate)
        {
            return _bookRepository.Where(predicate);    
        }
    }
}
