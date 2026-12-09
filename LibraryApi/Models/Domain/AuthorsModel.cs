namespace LibraryApi.Models.Domain
{


        //[
        //    { "id": 1, "name": "Chinua Achebe", "country": "Nigeria" },
        //    { "id": 2, "name": "Chimamanda Ngozi Adichie", "country": "Nigeria" }
        //]

    public class AuthorsModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Country { get; set; }
    }
}
