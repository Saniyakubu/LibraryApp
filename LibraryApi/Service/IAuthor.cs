using LibraryApi.Models.Domain;
using LibraryApi.Models.DTOs.Author;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApi.Service
{
    public interface IAuthor
    {
        Task<List<AuthorResDTO>> GetAllAuthorsAsyc();

        Task<AuthorResDTO?> GetAuthorByIdAsyc([FromRoute] Guid AuthorId);

        Task<AuthorResDTO?> CreateAuthorAsyc(AuthorReqDTO payload);

        Task<AuthorResDTO?> UpdateAuthorAsync([FromRoute] Guid AuthorId, [FromBody] AuthorReqDTO Payload);

        Task<AuthorResDTO?> DeleteAuthorAsyc([FromRoute] Guid AuthorId);


    }
}
