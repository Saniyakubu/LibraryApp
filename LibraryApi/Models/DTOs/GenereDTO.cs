using LibraryApi.Models.Domain;

namespace LibraryApi.Models.DTOs
{
    public class GenereDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; }

        public List<BookModel> Books { get; set; }
    }
}
