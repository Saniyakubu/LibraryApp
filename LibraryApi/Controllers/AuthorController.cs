using LibraryApi.Data;
using LibraryApi.Models.Domain;
using LibraryApi.Models.DTOs.Author;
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
        public async Task<ActionResult<List<AuthorResDTO>>> GetAllAuthors()
        {
            var Authors = await _library.Authors.Select(a => new AuthorResDTO
            {
                Id = a.Id,
                Name = a.Name,
                Country = a.Country
            }).ToListAsync();

           

            return Ok(Authors);
        }


        [HttpGet]
        [Route("{AuthorId:guid}")]
        public async Task<ActionResult<AuthorResDTO>> GetAuthorById(Guid AuthorId)
        {
            var author = await _library.Authors.FindAsync(AuthorId);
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
        public async Task<ActionResult<AuthorResDTO>> CreateAuthor([FromBody] AuthorReqDTO Payload) {

            var newAuthorModelPaload = new AuthorModel
            {
                Name = Payload.Name,
                Country = Payload.Country,
            };


           await _library.AddAsync(newAuthorModelPaload);
            await _library.SaveChangesAsync();

            var AuthorDTORes = new AuthorResDTO
            {
                Id = newAuthorModelPaload.Id,
                Name = newAuthorModelPaload.Name,
                Country = newAuthorModelPaload.Country,
            };

            return CreatedAtAction(nameof(GetAuthorById), new { authorId = AuthorDTORes.Id }, AuthorDTORes);
        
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
            var author = await _library.Authors.FindAsync(AuthorId);
            if (author == null) return NotFound();

            _library.Remove(author);
            await _library.SaveChangesAsync();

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
