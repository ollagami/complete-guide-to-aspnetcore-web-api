using Microsoft.EntityFrameworkCore;
using my_books.Data;
using my_books.Data.Models;
using my_books.Data.Services;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace my_books_tests
{
    public class BooksServiceTest
    {
        private static DbContextOptions<AppDbContext> dbContextOptions = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "BooksServiceDbTest")
            .Options;

        AppDbContext context;
        BooksService booksService;

        [OneTimeSetUp]
        public void Setup()
        {
            context = new AppDbContext(dbContextOptions);
            context.Database.EnsureCreated();

            SeedDatabase();

            booksService = new BooksService(context);
        }

        [Test, Order(1)]
        public void GetAllBooks_WithNoSortBy_WithNoSearchString_WithNoPageNumber_Test()
        {
            var result = booksService.GetAllBooks("", "", null);

            Assert.That(result.Count, Is.EqualTo(5));
            Assert.That(result.FirstOrDefault().Title, Is.EqualTo("Book 1"));
        }

        [Test, Order(2)]
        public void GetAllBooks_WithNoSortBy_WithNoSearchString_WithPageNumber_Test()
        {
            var result = booksService.GetAllBooks("", "", 2);

            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result.FirstOrDefault().Title, Is.EqualTo("Book 6"));
        }

        [Test, Order(3)]
        public void GetAllBooks_WithNoSortBy_WithSearchStringInTitle_WithNoPageNumber_Test()
        {
            var result = booksService.GetAllBooks("", "BOOK 3", null);

            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result.FirstOrDefault().Title, Is.EqualTo("Book 3"));
        }

        [Test, Order(4)]
        public void GetAllBooks_WithNoSortBy_WithSearchStringInGenre_WithNoPageNumber_Test()
        {
            var result = booksService.GetAllBooks("", "history", null);

            Assert.That(result.Count, Is.EqualTo(2));
            Assert.That(result.FirstOrDefault().Title, Is.EqualTo("Book 2"));
        }

        [Test, Order(5)]
        public void GetAllBooks_WithSortByTitleDesc_WithNoSearchString_WithNoPageNumber_Test()
        {
            var result = booksService.GetAllBooks("title_desc", "", null);

            Assert.That(result.Count, Is.EqualTo(5));
            Assert.That(result.FirstOrDefault().Title, Is.EqualTo("Book 6"));
        }

        [Test, Order(6)]
        public void GetAllBooks_WithSortByRate_WithNoSearchString_WithNoPageNumber_Test()
        {
            var result = booksService.GetAllBooks("rate", "", null);

            Assert.That(result.Count, Is.EqualTo(5));
            Assert.That(result.FirstOrDefault().Title, Is.EqualTo("Book 3"));
        }

        [Test, Order(7)]
        public void GetAllBooks_WithSortByRateDesc_WithNoSearchString_WithNoPageNumber_Test()
        {
            var result = booksService.GetAllBooks("rate_desc", "", null);

            Assert.That(result.Count, Is.EqualTo(5));
            Assert.That(result.FirstOrDefault().Title, Is.EqualTo("Book 2"));
        }

        [Test, Order(8)]
        public void GetAllBooks_WithSortBy_WithSearchString_WithPageNumber_Test()
        {
            var result = booksService.GetAllBooks("rate_desc", "fantasy", 1);

            Assert.That(result.Count, Is.EqualTo(2));
            Assert.That(result.FirstOrDefault().Title, Is.EqualTo("Book 1"));
        }

        [Test, Order(9)]
        public void GetAllBooks_WithPageNumberZero_ReturnsFirstPage_Test()
        {
            var result = booksService.GetAllBooks("", "", 0);

            Assert.That(result.Count, Is.EqualTo(5));
            Assert.That(result.FirstOrDefault().Title, Is.EqualTo("Book 1"));
        }

        [Test, Order(10)]
        public void GetAllBooks_WithSearchStringNotFound_ReturnsEmptyList_Test()
        {
            var result = booksService.GetAllBooks("", "nothing", null);

            Assert.That(result.Count, Is.EqualTo(0));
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
