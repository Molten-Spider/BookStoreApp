namespace BookStoreApp.Models
{
    public class Book
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public Author Author { get; set; } = new Author { Name = string.Empty }; // initialize required property
        public Publisher Publisher { get; set; } = new Publisher { Name = string.Empty }; // initialize required property
        public string? Edition { get; set; } // nullable
    }
}
