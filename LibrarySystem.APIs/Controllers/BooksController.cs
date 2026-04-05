using LibrarySystem.APIs.Data;
using LibrarySystem.APIs.Dtos.Books;
using LibrarySystem.APIs.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.APIs.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController(LibraryDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookDto>>> GetAllAsync()
    {
        var books = await dbContext.Books
            .Select(book => new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                ISBN = book.ISBN,
                AuthorId = book.AuthorId
            })
            .ToListAsync();

        return Ok(books);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookDto>> GetByIdAsync(int id)
    {
        var book = await dbContext.Books
            .Where(item => item.Id == id)
            .Select(item => new BookDto
            {
                Id = item.Id,
                Title = item.Title,
                ISBN = item.ISBN,
                AuthorId = item.AuthorId
            })
            .FirstOrDefaultAsync();

        return book is null ? NotFound() : Ok(book);
    }

    [HttpPost]
    public async Task<ActionResult<BookDto>> CreateAsync(CreateBookDto request)
    {
        var authorExists = await dbContext.Authors.AnyAsync(author => author.Id == request.AuthorId);
        if (!authorExists)
        {
            return BadRequest($"Author with id {request.AuthorId} was not found.");
        }

        var book = new Book
        {
            Title = request.Title,
            ISBN = request.ISBN,
            AuthorId = request.AuthorId
        };

        await dbContext.Books.AddAsync(book);
        await dbContext.SaveChangesAsync();

        var response = new BookDto
        {
            Id = book.Id,
            Title = book.Title,
            ISBN = book.ISBN,
            AuthorId = book.AuthorId
        };

        return CreatedAtAction(nameof(GetByIdAsync), new { id = book.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(int id, UpdateBookDto request)
    {
        var book = await dbContext.Books.FindAsync(id);
        if (book is null)
        {
            return NotFound();
        }

        var authorExists = await dbContext.Authors.AnyAsync(author => author.Id == request.AuthorId);
        if (!authorExists)
        {
            return BadRequest($"Author with id {request.AuthorId} was not found.");
        }

        book.Title = request.Title;
        book.ISBN = request.ISBN;
        book.AuthorId = request.AuthorId;

        await dbContext.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var book = await dbContext.Books.FindAsync(id);
        if (book is null)
        {
            return NotFound();
        }

        dbContext.Books.Remove(book);
        await dbContext.SaveChangesAsync();

        return NoContent();
    }
}
