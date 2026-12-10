using LibraryApi.Data;
using LibraryApi.Models.Domain;
using LibraryApi.Models.DTOs.Book;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace LibraryApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly LibraryDbContext _liberary;

        public BooksController(LibraryDbContext liberary)
        {
            _liberary = liberary;
        }

        [HttpGet]
        [Route("all")]
        public async Task<ActionResult<List<BookDTO>>> GetAllBooks()
        {
            var Books = await _liberary.Books.Select(b => new BookDTO
            {
                Id = b.Id,
                Title = b.Title,
                Year = b.Year,
                AuthorId = b.AuthorId,
                GenreId = b.GenreId,

            }).ToListAsync();

            return Ok(Books);
        }

        [HttpGet]
        [Route("{BookId:guid}")]
        public async Task<ActionResult<BookDTO>> GetBookById([FromRoute] Guid BookId)
        {
            var book = await _liberary.Generes.FindAsync(BookId);
            if (book is null) return NotFound();

            return Ok(book);
        }

        [HttpPost]
        public async Task<ActionResult<BookReqDTO>> CreateBook([FromBody] BookReqDTO payload)

        {

            //if (payload.AuthorId) return BadRequest(new { message = "Author does not exist" });

            var BookModelPayload = new BookModel
            {
                Title = payload.Title,
                Year = payload.Year,
                AuthorId = payload.AuthorId,
                GenreId = payload.GenreId,
            };

            await _liberary.Books.AddAsync(BookModelPayload);
            await _liberary.SaveChangesAsync();

            var BookDtoRes = new BookDTO
            {
                Id = BookModelPayload.Id,
                Title = BookModelPayload.Title,
                Year = payload.Year,
                AuthorId = payload.AuthorId,
                GenreId = payload.GenreId,
            };

            return CreatedAtAction(nameof(GetBookById), new { BookId = BookDtoRes.Id }, BookDtoRes);
        }


        [HttpDelete]
        [Route("{bookId:guid}")]
        public async Task<ActionResult<BookReqDTO>> DeleteBook([FromRoute] Guid bookId)
        {
            var book = await _liberary.Books.FindAsync(bookId);
            if (book is null) return NotFound();

            _liberary.Remove(book);
            await _liberary.SaveChangesAsync();

            return Ok(book);

        }
    }
}
