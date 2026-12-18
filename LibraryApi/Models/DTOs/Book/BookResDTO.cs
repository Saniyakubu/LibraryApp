using LibraryApi.Models.Domain;
using LibraryApi.Models.DTOs.Author;
using LibraryApi.Models.DTOs.Genere;
using System.ComponentModel.DataAnnotations;

namespace LibraryApi.Models.DTOs.Book
{
    public class BookDTO
    {
        public Guid Id { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string Year { get; set; }
        [Required]
        //public Guid AuthorId { get; set; }
        //public Guid[] GenreId { get; set; }

        public AuthorResDTO? Author { get; set; }
        public List<GenreResDTO> Genres { get; set; } = new();

    }
}
