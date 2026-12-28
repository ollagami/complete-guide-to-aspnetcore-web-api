using my_books.Data.Models;
using my_books.Data.Paging;
using my_books.Data.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace my_books.Data.Services
{
    public class BooksService
    {
        private AppDbContext _context;
        public BooksService(AppDbContext context)
        {
            _context = context;
        }


        public void AddBookWithAuthors(BookVM book)
        {
            var _book = new Book()
            {
                Title = book.Title,
                Description = book.Description,
                IsRead = book.IsRead,
                DateRead = book.IsRead ? book.DateRead.Value : null,
                Rate = book.IsRead ? book.Rate.Value : null,
                Genre = book.Genre,
                CoverUrl = book.CoverUrl,
                DateAdded = DateTime.Now,
                PublisherId = book.PublisherId
            };
            _context.Books.Add(_book);
            _context.SaveChanges();

            foreach (var id in book.AuthorIds)
            {
                var _book_author = new Book_Author()
                {
                    BookId = _book.Id,
                    AuthorId = id
                };
                _context.Books_Authors.Add(_book_author);
                _context.SaveChanges();
            }
        }
    
        public List<Book> GetAllBooks(string sortBy, string searchString, int? pageNumber)
        {
            IQueryable<Book> allBooks = _context.Books;

            // Filtering
            if (!string.IsNullOrEmpty(searchString))
            {
                var search = searchString.ToLower();
                allBooks = allBooks.Where(n => n.Title.ToLower().Contains(search) || n.Genre.ToLower().Contains(search));
            }

            // Sorting
            switch (sortBy)
            {
                case "title_desc":
                    allBooks = allBooks.OrderByDescending(n => n.Title).ThenBy(n => n.Id);
                    break;
                case "rate":
                    allBooks = allBooks.OrderBy(n => n.Rate).ThenBy(n => n.Id);
                    break;
                case "rate_desc":
                    allBooks = allBooks.OrderByDescending(n => n.Rate).ThenBy(n => n.Id);
                    break;
                default:
                    allBooks = allBooks.OrderBy(n => n.Title).ThenBy(n => n.Id);
                    break;
            }

            // Paging
            int pageSize = 5;
            int pageIndex = pageNumber.HasValue && pageNumber.Value > 0 ? pageNumber.Value : 1;

            return PaginatedList<Book>.Create(allBooks, pageIndex, pageSize);
        }

        public BookWithAuthorsVM GetBookById(int bookId) 
        {
            var _bookWithAuthors = _context.Books.Where(n => n.Id == bookId).Select(book => new BookWithAuthorsVM()
            {
                Title = book.Title,
                Description = book.Description,
                IsRead = book.IsRead,
                DateRead = book.IsRead ? book.DateRead.Value : null,
                Rate = book.IsRead ? book.Rate.Value : null,
                Genre = book.Genre,
                CoverUrl = book.CoverUrl,
                PublisherName = book.Publisher.Name,
                AuthorNames = book.Book_Authors.Select(n => n.Author.FullName).ToList()
            }).FirstOrDefault();

            return _bookWithAuthors;
        }

        public Book UpdateBookById(int bookId, BookVM book)
        {
            var _book = _context.Books.FirstOrDefault(n => n.Id == bookId);
            if(_book != null)
            {
                _book.Title = book.Title;
                _book.Description = book.Description;
                _book.IsRead = book.IsRead;
                _book.DateRead = book.IsRead ? book.DateRead.Value : null;
                _book.Rate = book.IsRead ? book.Rate.Value : null;
                _book.Genre = book.Genre;
                _book.CoverUrl = book.CoverUrl;

                _context.SaveChanges();
            }

            return _book;
        }

        public void DeleteBookById(int bookId)
        {
            var _book = _context.Books.FirstOrDefault(n => n.Id == bookId);
            if(_book != null)
            {
                _context.Books.Remove(_book);
                _context.SaveChanges();
            }
        }
    }
}
