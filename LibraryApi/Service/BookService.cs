using LibraryApi.Data;
using LibraryApi.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Service
{
    public class BookService : IBook
    {
        private readonly LibraryDbContext _library;

        public BookService(LibraryDbContext library)
        {
            _library = library;
        }

        public async Task<List<BookModel>> GetAllBooksAsyc()
        {
            return await _library.Books
                .Include(book => book.Genres)
                .Include(book => book.Author)
                .ToListAsync();
        }

        public async Task<BookModel?> GetBookByIdAsyc(Guid bookId)
        {
            return await _library.Books
                .Include(book => book.Genres)
                .Include(book => book.Author)
                .FirstOrDefaultAsync(book => book.Id == bookId);
        }

        public async Task<BookModel?> CreateBookAsyc(BookModel payload)
        {
            if (string.IsNullOrWhiteSpace(payload.Title) ||
                string.IsNullOrWhiteSpace(payload.Year))
            {
                return null;
            }

            var genreIds = (payload.Genres ?? new List<GenreModel>())
                .Select(genre => genre.Id)
                .Distinct()
                .ToArray();

            payload.Genres = await _library.Generes
                .Where(genre => genreIds.Contains(genre.Id))
                .ToListAsync();

            await _library.Books.AddAsync(payload);
            await _library.SaveChangesAsync();

            return payload;
        }

        public async Task<BookModel?> DeleteBookAsyc(Guid bookId)
        {
            var book = await _library.Books
                .Include(item => item.Genres)
                .FirstOrDefaultAsync(item => item.Id == bookId);

            if (book == null) return null;

            _library.Books.Remove(book);
            await _library.SaveChangesAsync();

            return book;
        }
    }
}
