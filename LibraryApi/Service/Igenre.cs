using LibraryApi.Models.Domain;

namespace LibraryApi.Service
{
    public interface Igenre
    {
        Task<List<GenreModel>> GetAllGenreAsyc();
        Task<GenreModel?> GetGenreByIdAsyc(Guid genreId);
        Task<GenreModel?> CreateGenreAsyc(GenreModel payload);
        Task<GenreModel?> UpadateGenreAsyc(Guid genreId, GenreModel payload);
        Task<GenreModel?> DeleteGenreAsyc(Guid genreId);
    }
}
