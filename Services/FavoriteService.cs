using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Weather.Api.Data;
using Weather.Api.Data.Entities;
using Weather.Api.Dtos;
using Weather.Api.Interfaces;

namespace Weather.Api.Services
{
    public class FavoriteCityService : IFavoriteCityService
    {
        private readonly AppDbContext _db;

        public FavoriteCityService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<FavoriteResponseDto> AddAsync(Guid userId, string name)
        {
            var trimmed = name.Trim();
            if (string.IsNullOrWhiteSpace(trimmed))
                throw new ArgumentException("Nome da cidade é obrigatório");

            var normalized = trimmed.ToLowerInvariant();

            var exists = await _db.FavoriteCities
                .AnyAsync(x => x.UserId == userId && x.NormalizedName == normalized);

            if (exists)
            {
                throw new InvalidOperationException("Essa cidade já está nos favoritos");
            }

            var entity = new FavoriteCity
            {
                Name = trimmed,
                NormalizedName = normalized,
                UserId = userId
            };

            _db.FavoriteCities.Add(entity);
            await _db.SaveChangesAsync();

            return new FavoriteResponseDto(entity.Id, entity.Name);
        }

        private FavoriteResponseDto Conflict(char v)
        {
            throw new NotImplementedException();
        }

        public async Task<List<FavoriteResponseDto>> ListAsync(Guid userId)
        {
            return await _db.FavoriteCities
                .Where(x => x.UserId == userId)
                .OrderBy(x => x.Name)
                .Select(x => new FavoriteResponseDto(x.Id, x.Name))
                .ToListAsync();
        }

        public async Task DeleteAsync(Guid userId ,int id)
        {
            var fav = await _db.FavoriteCities
                .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);

            if (fav is null) return;

            _db.FavoriteCities.Remove(fav);
            await _db.SaveChangesAsync();
        }
    }
}
