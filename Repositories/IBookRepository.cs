using MiniLibraryManagement.Models;
using MiniLibraryManagement.Repositories.Generic;

namespace MiniLibraryManagement.Repositories
{
    public interface IBookRepository : IRepository<Book>
    {
        Task<Book?> GetBookWithDetailsAsync(int id);
        Task<IEnumerable<Book>> GetBooksWithDetailsAsync();
        Task<IEnumerable<Book>> GetFeaturedBooksAsync(int count);
        Task<IEnumerable<Book>> GetPopularBooksAsync(int count);
        Task<IEnumerable<Book>> SearchBooksAsync(string? query, int? categoryId, int? authorId, int? publisherId, string? sortBy);
    }
}
