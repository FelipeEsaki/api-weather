namespace Weather.Api.Dtos
{
    public class FavoriteResponseDto
    {
        public FavoriteResponseDto(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class FavoriteCreateRequestDto
    {
        public required string Name { get; set; }
    }
}
