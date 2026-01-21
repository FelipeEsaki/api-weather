using Weather.Api.Data.Entities;

namespace Weather.Api.Services
{
    public interface IJwtTokenService
    {
        string CreateToken(User user);
    }
}
