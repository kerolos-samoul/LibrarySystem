namespace LibrarySystem.APIs.Dtos.Authors;

public class UpdateAuthorDto
{
    public string Name { get; set; } = string.Empty;

    public DateOnly BirthDate { get; set; }
}
