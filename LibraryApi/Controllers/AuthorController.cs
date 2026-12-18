//using LibraryApi.CustomActionFilter;
//using LibraryApi.Models.Domain;
//using LibraryApi.Models.DTOs.Author;
//using LibraryApi.Service;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorController : ControllerBase

    {
        private readonly IAuthor _author;

        public AuthorController(IAuthor Author)
        {
            _author = Author;

        }

        [HttpGet]
        [Route("All")]
        public async Task<ActionResult<List<AuthorResDTO>>> Get([FromQuery(Name = "Name")] string? filter, [FromQuery(Name = "SortBy")] string? sortBy, [FromQuery(Name = "Ascending")] bool isAscending = true)
        {
          var Authors = await _author.GetAllAuthorsAsyc(filter, sortBy, isAscending);

          var allAuthors =  Authors.Select(a => new AuthorResDTO
            {
                Id = a.Id,
                Name = a.Name,
                Country = a.Country
            });

          return Ok(allAuthors);
        }


        [HttpGet]
        [Route("{AuthorId:guid}")]
        public async Task<ActionResult<AuthorModel>> GetById(Guid AuthorId)
        {
            var author = await _author.GetAuthorByIdAsyc(AuthorId);
            if (author == null) return NotFound();

            var AuthoDtoRes = new AuthorResDTO
            {
                Id = author.Id,
                Name = author.Name,
                Country = author.Country,
            };

            return Ok(AuthoDtoRes);
        }

        [HttpPost]
        [CheckModel]
        public async Task<ActionResult<AuthorResDTO>> Create([FromBody] AuthorReqDTO payload) {

            var newAuthorPayload = new AuthorModel
            {
                Name = payload.Name,
                Country = payload.Country,
            };

            var NewAuthor = await _author.CreateAuthorAsyc(newAuthorPayload);
            if (NewAuthor == null) return BadRequest(new {error = "All Fields Are Required"});

            var AuthorDTORes = new AuthorResDTO
            {
                Id = NewAuthor.Id,
                Name = NewAuthor.Name,
                Country = NewAuthor.Country,
            };

            return CreatedAtAction(nameof(GetById), new { authorId = AuthorDTORes.Id }, AuthorDTORes);
        
        }

        [HttpPut]
        [Route("{AuthorId:guid}")]
        public async Task<ActionResult<AuthorModel>> UpdateAuthor([FromRoute] Guid AuthorId, [FromBody] AuthorReqDTO Payload)
        {
            var updateAuthor = new AuthorModel
            {
                Name = Payload.Name,
                Country = Payload.Country,
            };
            var author = await _author.UpdateAuthorAsync(AuthorId, updateAuthor);
            if (author == null) return NotFound();

            var AuthorDTORes = new AuthorResDTO
            {
                Id = author.Id,
                Name = author.Name,
                Country = author.Country,
            };

            return Ok(AuthorDTORes);
        }

        [HttpDelete]
        [Route("{AuthorId:guid}")]
        public async Task<ActionResult<AuthorModel>> DeleteAuthor([FromRoute] Guid AuthorId)
        {
            var author = await _author.DeleteAuthorAsyc(AuthorId);
            if (author == null) return NotFound();

            var AuthorDTORes = new AuthorResDTO
            {
                Id = author.Id,
                Name = author.Name,
                Country = author.Country,
            };


            return Ok(new { status = 200, action = "delete author", AuthorDTORes });
        }
    }
}
