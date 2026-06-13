using MiniLibraryManagement.Models;
using MiniLibraryManagement.Repositories.Generic;

namespace MiniLibraryManagement.Repositories
{
    public interface IBorrowRepository : IRepository<BorrowRecord>
    {
        Task<BorrowRecord?> GetBorrowRecordWithDetailsAsync(int id);
        Task<IEnumerable<BorrowRecord>> GetBorrowRecordsWithDetailsAsync();
        Task<IEnumerable<BorrowRecord>> GetBorrowHistoryByUserIdAsync(int userId);
        Task<IEnumerable<BorrowRecord>> GetOverdueRecordsAsync();
    }
}
