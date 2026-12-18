using LibraryApi.Models.Domain;
using LibraryApi.Models.DTOs.Author;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApi.Service
{
    public interface IAuthor
    {
        Task<List<AuthorModel>> GetAllAuthorsAsyc(string? filter, string? sortBy, bool isAscending);

        Task<AuthorModel?> GetAuthorByIdAsyc([FromRoute] Guid AuthorId);

        Task<AuthorModel?> CreateAuthorAsyc(AuthorModel payload);

        Task<AuthorModel?> UpdateAuthorAsync([FromRoute] Guid AuthorId, [FromBody] AuthorModel Payload);

        Task<AuthorModel?> DeleteAuthorAsyc([FromRoute] Guid AuthorId);


    }
}
