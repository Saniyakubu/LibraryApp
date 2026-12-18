using LibraryApi.Models.Domain;

namespace LibraryApi.Service
{
    public interface IBook
    {
        Task<List<BookModel>> GetAllBooksAsyc();
        Task<BookModel?> GetBookByIdAsyc(Guid bookId);
        Task<BookModel?> CreateBookAsyc(BookModel payload);
        Task<BookModel?> DeleteBookAsyc(Guid bookId);
    }
}
