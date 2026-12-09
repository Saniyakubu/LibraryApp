using LibraryApi.Models.Domain;
using System.ComponentModel.DataAnnotations;

namespace LibraryApi.Models.DTOs.Book
{
    public class BookDTO
    {
        [Required]
        public string Title { get; set; }
        [Required]
        public string Year { get; set; }
        [Required]
        public string AuthorName { get; set; }
        [Required]
        public Guid AuthorId { get; set; }
        public Guid[] GenereId { get; set; }
        public AuthorModel Author { get; set; }
        public List<GenreModel> Generes { get; set; }
    }
}
