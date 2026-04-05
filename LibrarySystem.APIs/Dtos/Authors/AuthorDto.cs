namespace LibrarySystem.APIs.Dtos.Authors;

public class AuthorDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public DateOnly BirthDate { get; set; }
}
