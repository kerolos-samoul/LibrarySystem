namespace LibrarySystem.APIs.Dtos.Loans;

public class UpdateLoanDto
{
    public DateTime LoanDate { get; set; }

    public DateTime? ReturnDate { get; set; }
}
