using Microsoft.EntityFrameworkCore;
using MiniLibraryManagement.Data;
using MiniLibraryManagement.Models;
using MiniLibraryManagement.Repositories.Generic;

namespace MiniLibraryManagement.Repositories
{
    public class BookRepository : Repository<Book>, IBookRepository
    {
        public BookRepository(LibraryDbContext context) : base(context)
        {
        }

        public async Task<Book?> GetBookWithDetailsAsync(int id)
        {
            return await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .Include(b => b.Publisher)
                .FirstOrDefaultAsync(b => b.BookId == id);
        }

        public async Task<IEnumerable<Book>> GetBooksWithDetailsAsync()
        {
            return await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .Include(b => b.Publisher)
                .ToListAsync();
        }

        public async Task<IEnumerable<Book>> GetFeaturedBooksAsync(int count)
        {
            return await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .Include(b => b.Publisher)
                .OrderByDescending(b => b.CreatedDate)
                .Take(count)
                .ToListAsync();
        }

        public async Task<IEnumerable<Book>> GetPopularBooksAsync(int count)
        {
            return await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .Include(b => b.Publisher)
                .OrderByDescending(b => b.BorrowDetails.Count)
                .Take(count)
                .ToListAsync();
        }

        public async Task<IEnumerable<Book>> SearchBooksAsync(string? query, int? categoryId, int? authorId, int? publisherId, string? sortBy)
        {
            var dbQuery = _context.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .Include(b => b.Publisher)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(query))
            {
                var lowerQuery = query.ToLower();
                dbQuery = dbQuery.Where(b => b.Title.ToLower().Contains(lowerQuery) 
                                          || b.ISBN.ToLower().Contains(lowerQuery)
                                          || (b.Author != null && b.Author.FullName.ToLower().Contains(lowerQuery)));
            }

            if (categoryId.HasValue)
            {
                dbQuery = dbQuery.Where(b => b.CategoryId == categoryId.Value);
            }

            if (authorId.HasValue)
            {
                dbQuery = dbQuery.Where(b => b.AuthorId == authorId.Value);
            }

            if (publisherId.HasValue)
            {
                dbQuery = dbQuery.Where(b => b.PublisherId == publisherId.Value);
            }

            dbQuery = sortBy switch
            {
                "Newest" => dbQuery.OrderByDescending(b => b.CreatedDate),
                "Oldest" => dbQuery.OrderBy(b => b.CreatedDate),
                "Popular" => dbQuery.OrderByDescending(b => b.BorrowDetails.Count),
                "A-Z" => dbQuery.OrderBy(b => b.Title),
                _ => dbQuery.OrderByDescending(b => b.CreatedDate)
            };

            return await dbQuery.ToListAsync();
        }
    }
}
