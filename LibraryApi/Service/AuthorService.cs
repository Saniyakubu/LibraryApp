using LibraryApi.Data;
using LibraryApi.Models.Domain;
using LibraryApi.Models.DTOs.Author;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Service
{
    public class AuthorService : IAuthor

    {
        private readonly LibraryDbContext _library;

        public AuthorService(LibraryDbContext library)
        {
            _library = library;
        }

        public async Task<List<AuthorResDTO>> GetAllAuthorsAsyc()
        {
            var AthorsList = await _library.Authors.Select(a => new AuthorResDTO
            {
                Id = a.Id,
                Name = a.Name,
                Country = a.Country
            }).ToListAsync();

            return AthorsList;
        }

        public async Task<AuthorResDTO?> GetAuthorByIdAsyc(Guid AuthorId)
        {
            var author = await _library.Authors.FindAsync(AuthorId);
            if (author == null) return null;

            var AuthoDtoRes = new AuthorResDTO
            {
                Id = author.Id,
                Name = author.Name,
                Country = author.Country,
            };

            return AuthoDtoRes;
        }

        public async Task<AuthorResDTO?> CreateAuthorAsyc(AuthorReqDTO payload)
        {
            if (string.IsNullOrWhiteSpace(payload.Name) || string.IsNullOrWhiteSpace(payload.Country)) return null;

            var newAuthor = new AuthorModel
            {
                Name = payload.Name,
                Country = payload.Country,
            };

            await _library.AddAsync(newAuthor);
            await _library.SaveChangesAsync();

            var AuthorDTORes = new AuthorResDTO
            {
                Id = newAuthor.Id,
                Name = newAuthor.Name,
                Country = newAuthor.Country,
            };

            return AuthorDTORes;
        }

        public async Task<AuthorResDTO?> UpdateAuthorAsync([FromRoute] Guid AuthorId, [FromBody] AuthorReqDTO Payload)
        {
            var author = await _library.Authors.FindAsync(AuthorId);
            if (author == null) return null;


            author.Name = string.IsNullOrWhiteSpace(Payload.Name) ? author.Name : Payload.Name;
            author.Country = string.IsNullOrWhiteSpace(Payload.Country) ? author.Country : Payload.Country;

            await _library.SaveChangesAsync();

            var AuthoDtoRes = new AuthorResDTO
            {
                Id = author.Id,
                Name = author.Name,
                Country = author.Country,
            };

            return AuthoDtoRes;
        }


        public async Task<AuthorResDTO?> DeleteAuthorAsyc([FromRoute] Guid AuthorId)
        {
            var author = await _library.Authors.FindAsync(AuthorId);
            if (author == null) return null;

            _library.Remove(author);
            await _library.SaveChangesAsync();

            var AuthorDTORes = new AuthorResDTO
            {
                Id = author.Id,
                Name = author.Name,
                Country = author.Country,
            };


            return AuthorDTORes;
        }

    
    }
}
