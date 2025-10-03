using Microsoft.AspNetCore.Mvc;
using BookStoreApp.Models;

namespace BookStoreApp.Controllers
{
    public class BooksController : Controller
    {
        public async Task<IActionResult> LatestBooks()
        {
            await Task.Delay(500); // Simulate async API
            var books = new List<Book>
            {
                new Book{ Id=1, Title="New Book 1", Author=new Author{ Name="Author A" }, Publisher=new Publisher{ Name="Publisher X" } },
                new Book{ Id=2, Title="New Book 2", Author=new Author{ Name="Author B" }, Publisher=new Publisher{ Name="Publisher Y" } }
            };
            return View(books);
        }
    }
}
