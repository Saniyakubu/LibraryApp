using LibraryApi.Data;
using LibraryApi.Models.Domain;
using LibraryApi.Models.DTOs.Author;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace LibraryApi.Service
{
    public class AuthorService : IAuthor

    {
        private readonly LibraryDbContext _library;

        public AuthorService(LibraryDbContext library)
        {
            _library = library;
        }

        public async Task<List<AuthorModel>> GetAllAuthorsAsyc(string? filter, string? sortBy, bool isAscending = true)
        {
            var AthorsList =  _library.Authors.AsQueryable();
                
            if(string.IsNullOrWhiteSpace(filter) == false)
                {
                    AthorsList = AthorsList.Where(a => a.Name.Contains(filter.Trim().ToLower()));
                }

            if (string.IsNullOrWhiteSpace(sortBy) == false)
            {
             if(sortBy.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    AthorsList = isAscending ? AthorsList.OrderBy(a => a.Name) : AthorsList.OrderByDescending(a => a.Name);

                } else if(sortBy.Equals("Country", StringComparison.OrdinalIgnoreCase))
                {
                    //AthorsList = AthorsList.OrderBy(a => a.Country == sortBy);
                    AthorsList = isAscending ? AthorsList.OrderBy(a => a.Country) : AthorsList.OrderByDescending(a => a.Country);
                }
            }

            //var skipPage = 
            if (isAscending)
            {
                AthorsList = isAscending ? AthorsList.OrderBy(a => a.Name) : AthorsList.OrderByDescending(a => a.Name);

            }

            return await AthorsList.Skip(1).Take(20).ToListAsync();
        }

        public async Task<AuthorModel?> GetAuthorByIdAsyc(Guid AuthorId)
        {
            var author = await _library.Authors.FindAsync(AuthorId);
            if (author == null) return null;



            return author;
        }

        public async Task<AuthorModel?> CreateAuthorAsyc(AuthorModel payload)
        {
            if (string.IsNullOrWhiteSpace(payload.Name) || string.IsNullOrWhiteSpace(payload.Country)) return null;

            await _library.AddAsync(payload);
            await _library.SaveChangesAsync();

            return payload;
        }

        public async Task<AuthorModel?> UpdateAuthorAsync([FromRoute] Guid AuthorId, [FromBody] AuthorModel Payload)
        {
            var author = await _library.Authors.FindAsync(AuthorId);
            if (author == null) return null;

            author.Name = string.IsNullOrWhiteSpace(Payload.Name) ? author.Name : Payload.Name;
            author.Country = string.IsNullOrWhiteSpace(Payload.Country) ? author.Country : Payload.Country;

            await _library.SaveChangesAsync();

            return author;
        }

        public async Task<AuthorModel?> DeleteAuthorAsyc([FromRoute] Guid AuthorId)
        {
            var author = await _library.Authors.FindAsync(AuthorId);
            if (author == null) return null;

            _library.Remove(author);
            await _library.SaveChangesAsync();

            return author;
        }
    }
}
