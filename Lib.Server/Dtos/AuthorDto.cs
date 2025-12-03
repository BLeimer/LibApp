namespace Lib.Server.Dtos
{
    public class AuthorDtoRequest
    {
        public string Name { get; set; }
        public string Nationality { get; set; }
    }

    public class AuthorDtoResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Nationality { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime LastUpdatedAt { get; set; }
        public DateTime DeletedAt { get; set; }
    }
}
