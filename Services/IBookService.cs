using MiniLibraryManagement.Models;

namespace MiniLibraryManagement.Services
{
    public interface IBookService
    {
        Task<IEnumerable<Book>> GetAllBooksAsync();
        Task<Book?> GetBookByIdAsync(int id);
        Task<IEnumerable<Book>> GetFeaturedBooksAsync(int count);
        Task<IEnumerable<Book>> GetPopularBooksAsync(int count);
        Task<IEnumerable<Book>> SearchBooksAsync(string? query, int? categoryId, int? authorId, int? publisherId, string? sortBy);
        Task CreateBookAsync(Book book);
        Task UpdateBookAsync(Book book);
        Task DeleteBookAsync(int id);
    }
}
