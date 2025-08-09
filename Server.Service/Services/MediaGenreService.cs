using Server.Core.Entities;
using Server.Core.Repositories;
using Server.Core.Services;
using System.Linq.Expressions;

public class MediaGenreService : IMediaGenreService
{
    private readonly IMediaGenreRepository _mediaGenreRepository;

    public MediaGenreService(IMediaGenreRepository mediaGenreRepository)
    {
        _mediaGenreRepository = mediaGenreRepository;
    }

    public async Task<MediaGenre> AddAsync(MediaGenre entity)
    {
        await _mediaGenreRepository.AddAsync(entity);
        return entity;
    }

    public async Task<IEnumerable<MediaGenre>> GetAllAsync()
    {
        return await _mediaGenreRepository.GetAllAsync();
    }

    public async Task<MediaGenre> GetByIdsAsync(int mediaId, int genreId)
    {
        return await _mediaGenreRepository.GetByIdsAsync(mediaId, genreId);
    }

    public async Task RemoveAsync(MediaGenre entity)
    {
        _mediaGenreRepository.Remove(entity);
        await Task.CompletedTask;
    }

    public async Task UpdateAsync(MediaGenre entity)
    {
        _mediaGenreRepository.Update(entity);
        await Task.CompletedTask;
    }

    public IQueryable<MediaGenre> Where(Expression<Func<MediaGenre, bool>> predicate)
    {
        return _mediaGenreRepository.Where(predicate);
    }
}
