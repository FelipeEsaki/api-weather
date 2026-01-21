namespace Weather.Api.Dtos
{
    public record RegisterRequestDto(string Email, string Password);
    public record LoginRequestDto(string Email, string Password);
    public record AuthResponseDto(string AccessToken, List<FavoriteResponseDto> Favorites);
}
