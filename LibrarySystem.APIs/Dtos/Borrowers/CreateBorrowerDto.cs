namespace LibrarySystem.APIs.Dtos.Borrowers;

public class CreateBorrowerDto
{
    public string Name { get; set; } = string.Empty;

    public DateOnly MembershipDate { get; set; }
}
