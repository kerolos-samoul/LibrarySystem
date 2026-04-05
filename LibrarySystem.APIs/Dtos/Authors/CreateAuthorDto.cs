namespace LibrarySystem.APIs.Dtos.Authors;

public class CreateAuthorDto
{
    public string Name { get; set; } = string.Empty;

    public DateOnly BirthDate { get; set; }
}
