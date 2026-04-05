using LibrarySystem.APIs.Data;
using LibrarySystem.APIs.Dtos.Loans;
using LibrarySystem.APIs.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.APIs.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoansController(LibraryDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<LoanDto>>> GetAllAsync()
    {
        var loans = await dbContext.Loans
            .Select(loan => new LoanDto
            {
                BookId = loan.BookId,
                BorrowerId = loan.BorrowerId,
                LoanDate = loan.LoanDate,
                ReturnDate = loan.ReturnDate
            })
            .ToListAsync();

        return Ok(loans);
    }

    [HttpGet("{bookId:int}/{borrowerId:int}")]
    public async Task<ActionResult<LoanDto>> GetByIdAsync(int bookId, int borrowerId)
    {
        var loan = await dbContext.Loans
            .Where(item => item.BookId == bookId && item.BorrowerId == borrowerId)
            .Select(item => new LoanDto
            {
                BookId = item.BookId,
                BorrowerId = item.BorrowerId,
                LoanDate = item.LoanDate,
                ReturnDate = item.ReturnDate
            })
            .FirstOrDefaultAsync();

        return loan is null ? NotFound() : Ok(loan);
    }

    [HttpPost]
    public async Task<ActionResult<LoanDto>> CreateAsync(CreateLoanDto request)
    {
        var bookExists = await dbContext.Books.AnyAsync(book => book.Id == request.BookId);
        if (!bookExists)
        {
            return BadRequest($"Book with id {request.BookId} was not found.");
        }

        var borrowerExists = await dbContext.Borrowers.AnyAsync(borrower => borrower.Id == request.BorrowerId);
        if (!borrowerExists)
        {
            return BadRequest($"Borrower with id {request.BorrowerId} was not found.");
        }

        var loanExists = await dbContext.Loans.AnyAsync(loan => loan.BookId == request.BookId && loan.BorrowerId == request.BorrowerId);
        if (loanExists)
        {
            return Conflict("A loan for this borrower and book already exists.");
        }

        var loan = new Loan
        {
            BookId = request.BookId,
            BorrowerId = request.BorrowerId,
            LoanDate = request.LoanDate,
            ReturnDate = request.ReturnDate
        };

        await dbContext.Loans.AddAsync(loan);
        await dbContext.SaveChangesAsync();

        var response = new LoanDto
        {
            BookId = loan.BookId,
            BorrowerId = loan.BorrowerId,
            LoanDate = loan.LoanDate,
            ReturnDate = loan.ReturnDate
        };

        return CreatedAtAction(nameof(GetByIdAsync), new { bookId = loan.BookId, borrowerId = loan.BorrowerId }, response);
    }

    [HttpPut("{bookId:int}/{borrowerId:int}")]
    public async Task<IActionResult> UpdateAsync(int bookId, int borrowerId, UpdateLoanDto request)
    {
        var loan = await dbContext.Loans.FindAsync(bookId, borrowerId);
        if (loan is null)
        {
            return NotFound();
        }

        loan.LoanDate = request.LoanDate;
        loan.ReturnDate = request.ReturnDate;

        await dbContext.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{bookId:int}/{borrowerId:int}")]
    public async Task<IActionResult> DeleteAsync(int bookId, int borrowerId)
    {
        var loan = await dbContext.Loans.FindAsync(bookId, borrowerId);
        if (loan is null)
        {
            return NotFound();
        }

        dbContext.Loans.Remove(loan);
        await dbContext.SaveChangesAsync();

        return NoContent();
    }
}
