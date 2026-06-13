using MiniLibraryManagement.Models;

namespace MiniLibraryManagement.Services
{
    public interface IBorrowService
    {
        Task<BorrowRecord?> GetBorrowRecordByIdAsync(int id);
        Task<IEnumerable<BorrowRecord>> GetAllBorrowRecordsAsync();
        Task<IEnumerable<BorrowRecord>> GetBorrowHistoryByUserIdAsync(int userId);
        Task<IEnumerable<BorrowRecord>> GetOverdueRecordsAsync();
        Task<(bool Success, string Message)> BorrowBooksAsync(int userId, List<int> bookIds, int durationDays, string? notes);
        Task<(bool Success, string Message)> ReturnBookRecordAsync(int borrowRecordId, string? notes);
        int CalculateLateDays(BorrowRecord record);
    }
}
