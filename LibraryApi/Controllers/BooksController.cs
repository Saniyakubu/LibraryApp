using LibraryApi.CustomActionFilter;
using LibraryApi.Models.Domain;
using LibraryApi.Models.DTOs.Author;
using LibraryApi.Models.DTOs.Book;
using LibraryApi.Models.DTOs.Genere;
using LibraryApi.Service;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBook _library;

        public BooksController(IBook library)
        {
            _library = library;
        }

        [HttpGet("all")]
        public async Task<ActionResult<List<BookDTO>>> GetAllBooks()
        {
            var books = await _library.GetAllBooksAsyc();
            return Ok(books.Select(ToDto).ToList());
        }

        [HttpGet("{bookId:guid}")]
        public async Task<ActionResult<BookDTO>> GetBookById(Guid bookId)
        {
            var book = await _library.GetBookByIdAsyc(bookId);
            if (book is null) return NotFound();

            return Ok(ToDto(book));
        }

        [HttpPost]
        [CheckModel]
        public async Task<ActionResult<BookDTO>> CreateBook([FromBody] BookReqDTO payload)
        {


            var bookModel = new BookModel
            {
                Title = payload.Title,
                Year = payload.Year,
                AuthorId = payload.AuthorId,
                Genres = payload.GenreId
                    .Distinct()
                    .Select(id => new GenreModel { Id = id })
                    .ToList()
            };

            var newBook = await _library.CreateBookAsyc(bookModel);
            if (newBook is null)
            {
                return BadRequest(new { errorMsg = "All Fields Are Required" });
            }

            return CreatedAtAction(nameof(GetBookById), new { bookId = newBook.Id }, ToDto(newBook));
           

        }

        [HttpDelete("{bookId:guid}")]
        public async Task<ActionResult<BookDTO>> DeleteBook(Guid bookId)
        {
            var book = await _library.DeleteBookAsyc(bookId);
            if (book is null) return NotFound();

            return Ok(ToDto(book));
        }

        private static BookDTO ToDto(BookModel book)
        {
            return new BookDTO
            {
                Id = book.Id,
                Title = book.Title,
                Year = book.Year,
                Author = book.Author is null
                    ? null
                    : new AuthorResDTO
                    {
                        Id = book.Author.Id,
                        Name = book.Author.Name,
                        Country = book.Author.Country
                    },
                Genres = book.Genres.Select(genre => new GenreResDTO
                {
                    Id = genre.Id,
                    Name = genre.Name
                }).ToList()
            };
        }
    }
}
