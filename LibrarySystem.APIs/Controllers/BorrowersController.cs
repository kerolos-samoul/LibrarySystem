using LibrarySystem.APIs.Data;
using LibrarySystem.APIs.Dtos.Borrowers;
using LibrarySystem.APIs.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.APIs.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BorrowersController(LibraryDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BorrowerDto>>> GetAllAsync()
    {
        var borrowers = await dbContext.Borrowers
            .Select(borrower => new BorrowerDto
            {
                Id = borrower.Id,
                Name = borrower.Name,
                MembershipDate = borrower.MembershipDate
            })
            .ToListAsync();

        return Ok(borrowers);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BorrowerDto>> GetByIdAsync(int id)
    {
        var borrower = await dbContext.Borrowers
            .Where(item => item.Id == id)
            .Select(item => new BorrowerDto
            {
                Id = item.Id,
                Name = item.Name,
                MembershipDate = item.MembershipDate
            })
            .FirstOrDefaultAsync();

        return borrower is null ? NotFound() : Ok(borrower);
    }

    [HttpPost]
    public async Task<ActionResult<BorrowerDto>> CreateAsync(CreateBorrowerDto request)
    {
        var borrower = new Borrower
        {
            Name = request.Name,
            MembershipDate = request.MembershipDate
        };

        await dbContext.Borrowers.AddAsync(borrower);
        await dbContext.SaveChangesAsync();

        var response = new BorrowerDto
        {
            Id = borrower.Id,
            Name = borrower.Name,
            MembershipDate = borrower.MembershipDate
        };

        return CreatedAtAction(nameof(GetByIdAsync), new { id = borrower.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(int id, UpdateBorrowerDto request)
    {
        var borrower = await dbContext.Borrowers.FindAsync(id);
        if (borrower is null)
        {
            return NotFound();
        }

        borrower.Name = request.Name;
        borrower.MembershipDate = request.MembershipDate;

        await dbContext.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var borrower = await dbContext.Borrowers.FindAsync(id);
        if (borrower is null)
        {
            return NotFound();
        }

        dbContext.Borrowers.Remove(borrower);
        await dbContext.SaveChangesAsync();

        return NoContent();
    }
}
