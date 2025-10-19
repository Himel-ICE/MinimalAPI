using Microsoft.EntityFrameworkCore;
using MinimalAPI.Contracts;
using MinimalAPI.Data;
using MinimalAPI.Interface;
using MinimalAPI.Models;

namespace MinimalAPI.Services
{
    public class BookServices : IBookService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<BookServices> _logger;

        public BookServices(AppDbContext context, ILogger<BookServices> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<BookResponse> AddBookAsync(CreateBookRequest bookRequest)
        {
            try
            {
                var book = new BookModel
                {
                    Id = Guid.NewGuid(),
                    Title = bookRequest.Title,
                    Author = bookRequest.Author,
                    Description = bookRequest.Description,
                    Category = bookRequest.Category,
                    Language = bookRequest.Language,
                    TotalPages = bookRequest.TotalPages
                };
                _context.Books.Add(book);
                await _context.SaveChangesAsync();
                _logger.LogInformation($"Book with id: {book.Id} added to the database");
                return new BookResponse
                {
                    Id = book.Id,
                    Title = book.Title,
                    Author = book.Author,
                    Description = book.Description,
                    Category = book.Category,
                    Language = book.Language,
                    TotalPages = book.TotalPages
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return null; 
            }
        }

        public Task<bool> DeleteBookAsync(Guid bookId)
        {
            var book = _context.Books.Find(bookId);
            if (book == null)
            {
                return Task.FromResult(false);
            }
            try
            {
                _context.Books.Remove(book);
                _context.SaveChanges();
                return Task.FromResult(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return Task.FromResult(false);
            }
        }

        public async Task<List<BookResponse>> GetAllBookAsync()
        {
            try
            {
                var books = await _context.Books.ToListAsync();

                return books.Select(book => new BookResponse
                {
                    Id = book.Id,
                    Title = book.Title,
                    Author = book.Author,
                    Description = book.Description,
                    Category = book.Category,
                    Language = book.Language,
                    TotalPages = book.TotalPages
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return null;
            }
        }

        public async Task<BookResponse> GetBookByIdAsync(Guid bookId)
        {
            try
            {
                var book = _context.Books.Find(bookId);
                if (book == null)
                {
                    return null;
                }
                return new BookResponse
                {
                    Id = book.Id,
                    Title = book.Title,
                    Author = book.Author,
                    Description = book.Description,
                    Category = book.Category,
                    Language = book.Language,
                    TotalPages = book.TotalPages
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return null;
            }
        }
        public Task<BookResponse> UpdateBookAsync(Guid bookId, UpdateBookRequest updateRequest)
        {
            try
            {
                var existingBook = _context.Books.Find(bookId);
                if (existingBook == null)
                {
                    return Task.FromResult<BookResponse>(null);
                }
                existingBook.Title = updateRequest.Title;
                existingBook.Author = updateRequest.Author;
                existingBook.Description = updateRequest.Description;
                existingBook.Category = updateRequest.Category;
                existingBook.Language = updateRequest.Language;
                existingBook.TotalPages = updateRequest.TotalPages;

                _context.Books.Update(existingBook);
                _context.SaveChanges();
                return Task.FromResult(new BookResponse
                {
                    Id = existingBook.Id,
                    Title = existingBook.Title,
                    Author = existingBook.Author,
                    Description = existingBook.Description,
                    Category = existingBook.Category,
                    Language = existingBook.Language,
                    TotalPages = existingBook.TotalPages
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return Task.FromResult<BookResponse>(null);
            }
        }
    }
}
