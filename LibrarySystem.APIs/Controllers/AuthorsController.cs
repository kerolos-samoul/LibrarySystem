using LibrarySystem.APIs.Data;
using LibrarySystem.APIs.Dtos.Authors;
using LibrarySystem.APIs.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.APIs.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthorsController(LibraryDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AuthorDto>>> GetAllAsync()
    {
        var authors = await dbContext.Authors
            .Select(author => new AuthorDto
            {
                Id = author.Id,
                Name = author.Name,
                BirthDate = author.BirthDate
            })
            .ToListAsync();

        return Ok(authors);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AuthorDto>> GetByIdAsync(int id)
    {
        var author = await dbContext.Authors
            .Where(item => item.Id == id)
            .Select(item => new AuthorDto
            {
                Id = item.Id,
                Name = item.Name,
                BirthDate = item.BirthDate
            })
            .FirstOrDefaultAsync();

        return author is null ? NotFound() : Ok(author);
    }

    [HttpPost]
    public async Task<ActionResult<AuthorDto>> CreateAsync(CreateAuthorDto request)
    {
        var author = new Author
        {
            Name = request.Name,
            BirthDate = request.BirthDate
        };

        await dbContext.Authors.AddAsync(author);
        await dbContext.SaveChangesAsync();

        var response = new AuthorDto
        {
            Id = author.Id,
            Name = author.Name,
            BirthDate = author.BirthDate
        };

        return CreatedAtAction(nameof(GetByIdAsync), new { id = author.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(int id, UpdateAuthorDto request)
    {
        var author = await dbContext.Authors.FindAsync(id);
        if (author is null)
        {
            return NotFound();
        }

        author.Name = request.Name;
        author.BirthDate = request.BirthDate;

        await dbContext.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var author = await dbContext.Authors.FindAsync(id);
        if (author is null)
        {
            return NotFound();
        }

        dbContext.Authors.Remove(author);
        await dbContext.SaveChangesAsync();

        return NoContent();
    }
}
