using BookStoreApp.Models;

namespace BookStoreApp.Extensions
{
    public static class BookExtensions
    {
        public static string FormatInfo(this Book book)
        {
            return $"{book.Title} by {book.Author.Name} ({book.Publisher.Name})" +
                   (string.IsNullOrEmpty(book.Edition) ? "" : $" - {book.Edition} Edition");
        }
    }
}
