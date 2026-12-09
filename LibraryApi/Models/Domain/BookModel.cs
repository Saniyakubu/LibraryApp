using System.ComponentModel.DataAnnotations;

namespace LibraryApi.Models.Domain
{

//    [
//      {
//        "id": 1,
//        "title": "Things Fall Apart",
//        "year": 1958,
//        "authorName": "Chinua Achebe",
//        "genres": ["Fiction", "Historical"]
//    },
//      {
//        "id": 2,
//        "title": "Half of a Yellow Sun",
//        "year": 2006,
//        "authorName": "Chimamanda Ngozi Adichie",
//        "genres": ["Fiction", "Historical"]
//      },
//]

    public class BookModel
    {
        public Guid Id { get; set; }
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
        public List<GenereModel> Generes { get; set; }


    }
}
