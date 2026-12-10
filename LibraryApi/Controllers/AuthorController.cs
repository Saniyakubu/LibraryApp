using LibraryApi.Data;
using LibraryApi.Models.Domain;
using LibraryApi.Models.DTOs.Author;
using LibraryApi.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorController : ControllerBase

    {
        private readonly LibraryDbContext _library;
        private readonly IAuthor _author;


        public AuthorController(LibraryDbContext library, IAuthor Author)
        {
            _library = library;
            _author = Author;

        }

        [HttpGet]
        [Route("All")]
        public async Task<ActionResult<List<AuthorResDTO>>> Get()
        {
          var Authors = await _author.GetAllAuthorsAsyc();

          return Ok(Authors);
        }


        [HttpGet]
        [Route("{AuthorId:guid}")]
        public async Task<ActionResult<AuthorResDTO>> GetById(Guid AuthorId)
        {
            var Author = await _author.GetAuthorByIdAsyc(AuthorId);
            if (Author == null) return NotFound();

            return Ok(Author);
        }


        [HttpPost]
        public async Task<ActionResult<AuthorResDTO>> Create([FromBody] AuthorReqDTO Payload) {
            var NewAuthor = await _author.CreateAuthorAsyc(Payload);
            if (NewAuthor == null) return BadRequest(new {error = "All Fields Are Required"});

            return CreatedAtAction(nameof(GetById), new { authorId = NewAuthor.Id }, NewAuthor);
        
        }

        [HttpPut]
        [Route("{AuthorId:guid}")]
        public async Task<ActionResult<AuthorModel>> UpdateAuthor([FromRoute] Guid AuthorId, [FromBody] AuthorReqDTO Payload)
        {
            var author = await _author.UpdateAuthorAsync(AuthorId, Payload);
            if (author == null) return NotFound();

            return Ok(author);
        }


        [HttpDelete]
        [Route("{AuthorId:guid}")]
        public async Task<ActionResult<AuthorModel>> DeleteAuthor([FromRoute] Guid AuthorId)
        {
            var author = await _author.DeleteAuthorAsyc(AuthorId);
            if (author == null) return NotFound();

            return Ok(new { status = 200, action = "delete author", author });
        }
    }
}
