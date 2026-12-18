using LibraryApi.Models.Domain;
using LibraryApi.Models.DTOs.Genere;
using LibraryApi.Service;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GenreController : ControllerBase
    {
        private readonly Igenre _genre;

        public GenreController(Igenre genre)
        {
            _genre = genre;
        }

        [HttpGet("all")]
        public async Task<ActionResult<List<GenreResDTO>>> GetAll()
        {
            var genres = await _genre.GetAllGenreAsyc();
            return Ok(genres.Select(ToDto).ToList());
        }

        [HttpGet("{genreId:guid}")]
        public async Task<ActionResult<GenreResDTO>> GetById(Guid genreId)
        {
            var genre = await _genre.GetGenreByIdAsyc(genreId);
            if (genre is null) return NotFound();

            return Ok(ToDto(genre));
        }

        [HttpPost]
        public async Task<ActionResult<GenreResDTO>> Create([FromBody] GenreReqDTO payload)
        {
            var genreModel = new GenreModel { Name = payload.Name };
            var newGenre = await _genre.CreateGenreAsyc(genreModel);

            if (newGenre is null)
            {
                return BadRequest(new { errorMsg = "All Fields Are Required" });
            }

            var response = ToDto(newGenre);
            return CreatedAtAction(nameof(GetById), new { genreId = response.Id }, response);
        }

        [HttpPut("{genreId:guid}")]
        public async Task<ActionResult<GenreResDTO>> Update(Guid genreId, [FromBody] GenreReqDTO payload)
        {
            var genre = await _genre.UpadateGenreAsyc(genreId, new GenreModel { Name = payload.Name });
            if (genre is null) return NotFound();

            return Ok(ToDto(genre));
        }

        [HttpDelete("{genreId:guid}")]
        public async Task<ActionResult<GenreResDTO>> Delete(Guid genreId)
        {
            var genre = await _genre.DeleteGenreAsyc(genreId);
            if (genre is null) return NotFound();

            return Ok(ToDto(genre));
        }

        private static GenreResDTO ToDto(GenreModel genre)
        {
            return new GenreResDTO
            {
                Id = genre.Id,
                Name = genre.Name
            };
        }
    }
}
