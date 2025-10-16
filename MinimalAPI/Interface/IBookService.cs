using MinimalAPI.Contracts;

namespace MinimalAPI.Interface
{
    public interface IBookService
    {
        Task<BookResponse> AddBookAsync(CreateBookRequest bookRequest);
        Task<BookResponse> GetBookByIdAsync(Guid bookId);
        Task<List<BookResponse>> GetAllBookAsync();
        Task<BookResponse> UpdateBookAsync(Guid bookId, UpdateBookRequest updateRequest);
        Task<bool> DeleteBookAsync(Guid bookId);

    }
}
