namespace LibraryApi.Models.Domain
{
//    [
//  { "id": 1, "name": "Fiction" },
//  { "id": 2, "name": "Historical" },
//  { "id": 3, "name": "Drama" }
//]
    public class GenereModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }

        public List<BookModel> Books { get; set; }
    }
}
