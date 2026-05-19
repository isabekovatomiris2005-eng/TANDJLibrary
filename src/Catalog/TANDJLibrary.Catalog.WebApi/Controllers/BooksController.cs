using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TANDJLibrary.Catalog.Application.DTOs;
using TANDJLibrary.Catalog.Application.Services;
using TANDJLibrary.Shared.Exceptions;

namespace TANDJLibrary.Catalog.WebApi.Controllers;

[ApiController]
[Route("api/books")]
[Produces("application/json")]
public class BooksController(CatalogService catalogService) : ControllerBase
{
    /// <summary>Gets all books with optional filters</summary>
    /// <param name="title">Filter by title</param>
    /// <param name="author">Filter by author</param>
    /// <param name="category">Filter by category id</param>
    /// <param name="priceMin">Minimum price</param>
    /// <param name="priceMax">Maximum price</param>
    /// <param name="ct">Cancellation token</param>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<BookDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<BookDto>>> GetAll(
        [FromQuery] string? title, [FromQuery] string? author, [FromQuery] Guid? category,
        [FromQuery] decimal? priceMin, [FromQuery] decimal? priceMax, CancellationToken ct)
    {
        var filter = new BookSearchFilter(title, author, category, priceMin, priceMax);
        var books = await catalogService.GetAllBooksAsync(filter, ct);
        return Ok(books);
    }

    /// <summary>Gets a book by id</summary>
    /// <param name="id">Book id</param>
    /// <param name="ct">Cancellation token</param>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(BookDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookDto>> GetById(Guid id, CancellationToken ct)
    {
        var book = await catalogService.GetBookByIdAsync(id, ct);
        return Ok(book);
    }

    /// <summary>Creates a new book (Admin only)</summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(BookDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<BookDto>> Create([FromBody] CreateBookRequest request, CancellationToken ct)
    {
        var book = await catalogService.CreateBookAsync(request, ct);
        return Ok(book);
    }

    /// <summary>Updates a book (Admin only)</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(BookDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<BookDto>> Update(Guid id, [FromBody] UpdateBookRequest request, CancellationToken ct)
    {
        var book = await catalogService.UpdateBookAsync(id, request, ct);
        return Ok(book);
    }

    /// <summary>Deletes a book (Admin only)</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await catalogService.DeleteBookAsync(id, ct);
        return NoContent();
    }
}
