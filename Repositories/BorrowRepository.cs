using Microsoft.EntityFrameworkCore;
using MiniLibraryManagement.Data;
using MiniLibraryManagement.Models;
using MiniLibraryManagement.Repositories.Generic;

namespace MiniLibraryManagement.Repositories
{
    public class BorrowRepository : Repository<BorrowRecord>, IBorrowRepository
    {
        public BorrowRepository(LibraryDbContext context) : base(context)
        {
        }

        public async Task<BorrowRecord?> GetBorrowRecordWithDetailsAsync(int id)
        {
            return await _context.BorrowRecords
                .Include(br => br.User)
                .Include(br => br.BorrowDetails)
                    .ThenInclude(bd => bd.Book)
                .FirstOrDefaultAsync(br => br.BorrowRecordId == id);
        }

        public async Task<IEnumerable<BorrowRecord>> GetBorrowRecordsWithDetailsAsync()
        {
            return await _context.BorrowRecords
                .Include(br => br.User)
                .Include(br => br.BorrowDetails)
                    .ThenInclude(bd => bd.Book)
                .OrderByDescending(br => br.BorrowDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<BorrowRecord>> GetBorrowHistoryByUserIdAsync(int userId)
        {
            return await _context.BorrowRecords
                .Include(br => br.BorrowDetails)
                    .ThenInclude(bd => bd.Book)
                .Where(br => br.UserId == userId)
                .OrderByDescending(br => br.BorrowDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<BorrowRecord>> GetOverdueRecordsAsync()
        {
            return await _context.BorrowRecords
                .Include(br => br.User)
                .Include(br => br.BorrowDetails)
                    .ThenInclude(bd => bd.Book)
                .Where(br => br.ActualReturnDate == null && br.DueDate < DateTime.Now)
                .OrderBy(br => br.DueDate)
                .ToListAsync();
        }
    }
}
