using LibraryApi.Models.Domain;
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
        public Guid AuthorId { get; set; }
        public Guid[] GenreId { get; set; }
    }
}
