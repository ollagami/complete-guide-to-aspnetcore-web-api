using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using my_books.Controllers;
using my_books.Data;
using my_books.Data.Models;
using my_books.Data.Services;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace my_books_tests
{
    public class BooksControllerTests
    {
        private static DbContextOptions<AppDbContext> dbContextOptions = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "BooksControllerDbTest")
            .Options;

        AppDbContext context;
        BooksService booksService;
        BooksController booksController;

        [OneTimeSetUp]
        public void Setup()
        {
            context = new AppDbContext(dbContextOptions);
            context.Database.EnsureCreated();

            SeedDatabase();

            booksService = new BooksService(context);
            booksController = new BooksController(booksService);
        }

        [Test, Order(1)]
        public void HTTPGET_GetAllBooks_WithSortBySearchPageNr_ReturnOk_Test()
        {
            IActionResult actionResult = booksController.GetAllBooks("title_desc", "Book", 1);
            Assert.That(actionResult, Is.TypeOf<OkObjectResult>());
            var actionResultData = (actionResult as OkObjectResult).Value as List<Book>;
            Assert.That(actionResultData.First().Title, Is.EqualTo("Book 6"));
            Assert.That(actionResultData.Count, Is.EqualTo(5));

            IActionResult actionResultSecondPage = booksController.GetAllBooks("title_desc", "Book", 2);
            Assert.That(actionResultSecondPage, Is.TypeOf<OkObjectResult>());
            var actionResultDataSecondPage = (actionResultSecondPage as OkObjectResult).Value as List<Book>;
            Assert.That(actionResultDataSecondPage.First().Title, Is.EqualTo("Book 1"));
            Assert.That(actionResultDataSecondPage.Count, Is.EqualTo(1));
        }

        [OneTimeTearDown]
        public void CleanUp()
        {
            context.Database.EnsureDeleted();
        }

        private void SeedDatabase()
        {
            var books = new List<Book>()
            {
                new Book() { Id = 1, Title = "Book 1", Genre = "Fantasy", IsRead = true, Rate = 3, DateAdded = DateTime.Now, PublisherId = 1 },
                new Book() { Id = 2, Title = "Book 2", Genre = "History", IsRead = true, Rate = 5, DateAdded = DateTime.Now, PublisherId = 1 },
                new Book() { Id = 3, Title = "Book 3", Genre = "Fantasy", IsRead = true, Rate = 1, DateAdded = DateTime.Now, PublisherId = 1 },
                new Book() { Id = 4, Title = "Book 4", Genre = "Biography", IsRead = true, Rate = 4, DateAdded = DateTime.Now, PublisherId = 1 },
                new Book() { Id = 5, Title = "Book 5", Genre = "History", IsRead = true, Rate = 2, DateAdded = DateTime.Now, PublisherId = 1 },
                new Book() { Id = 6, Title = "Book 6", Genre = "Biography", IsRead = true, Rate = 2, DateAdded = DateTime.Now, PublisherId = 1 }
            };
            context.Publishers.Add(new Publisher() { Id = 1, Name = "Publisher 1" });
            context.Books.AddRange(books);

            context.SaveChanges();
        }
    }
}
