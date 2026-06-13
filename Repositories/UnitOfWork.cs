using MiniLibraryManagement.Data;
using MiniLibraryManagement.Models;
using MiniLibraryManagement.Repositories.Generic;

namespace MiniLibraryManagement.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly LibraryDbContext _context;

        public UnitOfWork(LibraryDbContext context)
        {
            _context = context;
            Books = new BookRepository(_context);
            Categories = new Repository<Category>(_context);
            Authors = new Repository<Author>(_context);
            Publishers = new Repository<Publisher>(_context);
            Borrows = new BorrowRepository(_context);
            BorrowDetails = new Repository<BorrowDetail>(_context);
        }

        public IBookRepository Books { get; private set; }
        public IRepository<Category> Categories { get; private set; }
        public IRepository<Author> Authors { get; private set; }
        public IRepository<Publisher> Publishers { get; private set; }
        public IBorrowRepository Borrows { get; private set; }
        public IRepository<BorrowDetail> BorrowDetails { get; private set; }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
