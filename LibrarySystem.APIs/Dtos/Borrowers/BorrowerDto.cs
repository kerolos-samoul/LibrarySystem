namespace LibrarySystem.APIs.Dtos.Borrowers;

public class BorrowerDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public DateOnly MembershipDate { get; set; }
}
