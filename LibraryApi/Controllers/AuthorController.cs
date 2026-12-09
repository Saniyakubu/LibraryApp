using LibraryApi.Data;
using LibraryApi.Models.Domain;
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

        public AuthorController(LibraryDbContext library)
        {
            _library = library;
        }

        [HttpGet]
        [Route("All")]
        public async Task<ActionResult<List<AuthorModel>>> GetAllAuthors()
        {
            var Authors = await _library.Authors.ToListAsync();

            return Ok(Authors);
        }


        [HttpGet]
        [Route("{AuthorId:guid}")]
        public async Task<ActionResult<AuthorModel>> GetAuthorById(Guid AuthorId)
        {
            var author = await _library.Authors.FindAsync(AuthorId);
            if (author == null) return NotFound();

            return Ok(author);
        }


        [HttpPost]
        public async Task<ActionResult<AuthorModel>> CreateAuthor([FromBody] AuthorModel Payload) {

            var newAuthor = new AuthorModel
            {
                Name = Payload.Name,
                Country = Payload.Country,
            };


           await _library.AddAsync(newAuthor);
            await _library.SaveChangesAsync();

            var newAuthorRes = new AuthorModel
            {
                Id = newAuthor.Id,
                Name = newAuthor.Name,
                Country = newAuthor.Country,
            };

            return CreatedAtAction(nameof(GetAuthorById), new { authorId = newAuthorRes.Id }, newAuthorRes);
        
        }

        [HttpPut]
        [Route("{AuthorId:guid}")]
        public async Task<ActionResult<AuthorModel>> UpdateAuthor([FromRoute] Guid AuthorId, [FromBody] AuthorModel Payload)
        {
            var author = await _library.Authors.FindAsync(AuthorId);
            if (author == null) return NotFound();

            author.Name = string.IsNullOrWhiteSpace(Payload.Name) ? author.Name : Payload.Name;
            author.Country = string.IsNullOrWhiteSpace(Payload.Country) ? author.Country : Payload.Country;


            await _library.SaveChangesAsync();

            return Ok(author);
        }


        [HttpDelete]
        [Route("{AuthorId:guid}")]
        public async Task<ActionResult<AuthorModel>> DeleteAuthor([FromRoute] Guid AuthorId)
        {
            var author = await _library.Authors.FindAsync(AuthorId);
            if (author == null) return NotFound();

            _library.Remove(author);
            await _library.SaveChangesAsync();

            return Ok(new { status = 200, action = "delete author", author });

        }
    }
}
