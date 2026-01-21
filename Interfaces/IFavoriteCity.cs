using Weather.Api.Dtos;

namespace Weather.Api.Interfaces
{
    public interface IFavoriteCityService
    {
        Task<FavoriteResponseDto> AddAsync(Guid userId, string name);
        Task DeleteAsync(Guid userId, int id);
        Task<List<FavoriteResponseDto>> ListAsync(Guid userId);
    }
}
