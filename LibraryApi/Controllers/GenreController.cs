using LibraryApi.Data;
using LibraryApi.Models.Domain;
using LibraryApi.Models.DTOs;
using LibraryApi.Models.DTOs.Genere;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GenreController : ControllerBase
    {
        private readonly LibraryDbContext _genere;

        public GenreController(LibraryDbContext Genere)
        {
            _genere = Genere;
        }

        [HttpGet]
        [Route("all")]
        public async Task<ActionResult<List<GenreReqDTO>>> GetAllGenere()
        {
            var genere = await _genere.Generes.ToListAsync();

            return Ok(genere);
        }

        [HttpGet]
        [Route("{GenereId:guid}")]
        public async Task<ActionResult<GenreReqDTO>> GetGenereById([FromRoute] Guid GenereId)
        {
            var genere = await _genere.Generes.FindAsync(GenereId);
            if (genere is null) return NotFound();

            return Ok(genere);
        }


        [HttpPost]
        public async Task<ActionResult<GenreReqDTO>> CreateGenere(GenreReqDTO payload)
        {
            var genereModelPayload = new GenreModel
            {
                Name = payload.Name,

            };

            await _genere.Generes.AddAsync(genereModelPayload);
            await _genere.SaveChangesAsync();

            var generDtoPayload = new GenreResDTO
            {
                Id = genereModelPayload.Id,
                Name = genereModelPayload.Name,
            };



            return CreatedAtAction(nameof(GetGenereById), new { GenereId = generDtoPayload.Id }, generDtoPayload);
        }

        [HttpPut]
        [Route("{GenereId:guid}")]
        public async Task<ActionResult<GenreReqDTO>> UpadateGenere([FromRoute] Guid GenereId, [FromBody] GenreReqDTO payload)
        {


            var genere = await _genere.Generes.FirstOrDefaultAsync(g => g.Id == GenereId);
            if (genere is null) return NotFound();

            genere.Name = string.IsNullOrWhiteSpace(genere.Name) ? genere.Name : genere.Name;

            await _genere.SaveChangesAsync();

            var GenerDto = new GenreResDTO { Id = genere.Id, Name = genere.Name };


            return Ok(GenerDto);
        }

        [HttpDelete]
        [Route("{GenereId:guid}")]
        public async Task<ActionResult<GenreReqDTO>> DeleteGenere([FromRoute] Guid GenereId)
        {
            var genere = await _genere.Generes.FirstOrDefaultAsync(g => g.Id == GenereId);
            if (genere is null) return NotFound();

            _genere.Generes.Remove(genere);
           await _genere.SaveChangesAsync();


            return Ok(new { action = "delete", genere });
        }
    }
}
