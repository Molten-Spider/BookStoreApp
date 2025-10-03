using Microsoft.AspNetCore.Mvc;
using BookStoreApp.Models;
using System;

namespace BookStoreApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index(string search)
        {
            // 10 fully initialized books
            var books = new List<Book>
            {
                new Book{ Id=1, Title="The Alchemist", Author=new Author{ Name="Paulo Coelho" }, Publisher=new Publisher{ Name="HarperOne" }, Edition="25th Anniversary" },
                new Book{ Id=2, Title="1984", Author=new Author{ Name="George Orwell" }, Publisher=new Publisher{ Name="Secker & Warburg" } },
                new Book{ Id=3, Title="To Kill a Mockingbird", Author=new Author{ Name="Harper Lee" }, Publisher=new Publisher{ Name="J.B. Lippincott & Co." } },
                new Book{ Id=4, Title="The Great Gatsby", Author=new Author{ Name="F. Scott Fitzgerald" }, Publisher=new Publisher{ Name="Charles Scribner's Sons" } },
                new Book{ Id=5, Title="Harry Potter and the Sorcerer's Stone", Author=new Author{ Name="J.K. Rowling" }, Publisher=new Publisher{ Name="Bloomsbury" }, Edition="Illustrated" },
                new Book{ Id=6, Title="Pride and Prejudice", Author=new Author{ Name="Jane Austen" }, Publisher=new Publisher{ Name="T. Egerton" } },
                new Book{ Id=7, Title="The Hobbit", Author=new Author{ Name="J.R.R. Tolkien" }, Publisher=new Publisher{ Name="George Allen & Unwin" } },
                new Book{ Id=8, Title="The Catcher in the Rye", Author=new Author{ Name="J.D. Salinger" }, Publisher=new Publisher{ Name="Little, Brown and Company" } },
                new Book{ Id=9, Title="The Da Vinci Code", Author=new Author{ Name="Dan Brown" }, Publisher=new Publisher{ Name="Doubleday" } },
                new Book{ Id=10, Title="The Lord of the Rings", Author=new Author{ Name="J.R.R. Tolkien" }, Publisher=new Publisher{ Name="George Allen & Unwin" } }
            };

            // Filter books using Query String
            var filtered = string.IsNullOrEmpty(search) ? books : books
                .Where(b => b.Title.Contains(search, StringComparison.OrdinalIgnoreCase))
                .ToList();

            // Session for cart ID
            HttpContext.Session.SetString("CartID", "98765");

            // Cookie for preferred genre
            if (!Request.Cookies.ContainsKey("PreferredGenre"))
                Response.Cookies.Append("PreferredGenre", "Fantasy");

            return View(filtered);
        }

        public IActionResult Welcome()
        {
            var hour = DateTime.Now.Hour;
            string img = "";
            string greeting = "";

            if (hour >= 5 && hour < 12)
            {
                greeting = "Good Morning";
                img = "/images/morning.jpg";
            }
            else if (hour >= 12 && hour < 18)
            {
                greeting = "Good Afternoon";
                img = "/images/afternoon.jpg";
            }
            else
            {
                greeting = "Good Evening";
                img = "/images/evening.jpg";
            }

            ViewBag.GreetingText = greeting;
            ViewBag.GreetingImage = img;

            return View();
        }
    }
}
