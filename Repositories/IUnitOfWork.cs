using MiniLibraryManagement.Models;
using MiniLibraryManagement.Repositories.Generic;

namespace MiniLibraryManagement.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IBookRepository Books { get; }
        IRepository<Category> Categories { get; }
        IRepository<Author> Authors { get; }
        IRepository<Publisher> Publishers { get; }
        IBorrowRepository Borrows { get; }
        IRepository<BorrowDetail> BorrowDetails { get; }
        Task<int> CompleteAsync();
    }
}
