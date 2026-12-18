using LibraryApi.Data;
using LibraryApi.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Service
{
    public class GenreService : Igenre
    {
        private readonly LibraryDbContext _genre;

        public GenreService(LibraryDbContext genre)
        {
            _genre = genre;
        }

        public async Task<List<GenreModel>> GetAllGenreAsyc()
        {
            return await _genre.Generes.ToListAsync();
        }

        public async Task<GenreModel?> GetGenreByIdAsyc(Guid genreId)
        {
            return await _genre.Generes.FirstOrDefaultAsync(genre => genre.Id == genreId);
        }

        public async Task<GenreModel?> CreateGenreAsyc(GenreModel payload)
        {
            if (string.IsNullOrWhiteSpace(payload.Name)) return null;

            payload.Name = payload.Name.ToUpper();
            await _genre.Generes.AddAsync(payload);
            await _genre.SaveChangesAsync();

            return payload;
        }

        public async Task<GenreModel?> DeleteGenreAsyc(Guid genreId)
        {
            var genre = await _genre.Generes.FirstOrDefaultAsync(item => item.Id == genreId);
            if (genre is null) return null;

            _genre.Generes.Remove(genre);
            await _genre.SaveChangesAsync();

            return genre;
        }

        public async Task<GenreModel?> UpadateGenreAsyc(Guid genreId, GenreModel payload)
        {
            var genre = await _genre.Generes.FirstOrDefaultAsync(item => item.Id == genreId);
            if (genre is null) return null;

            if (!string.IsNullOrWhiteSpace(payload.Name))
            {
                genre.Name = payload.Name;
            }

            await _genre.SaveChangesAsync();
            return genre;
        }
    }
}
