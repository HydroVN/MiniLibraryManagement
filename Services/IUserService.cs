using MiniLibraryManagement.Models;

namespace MiniLibraryManagement.Services
{
    public interface IUserService
    {
        Task<IEnumerable<ApplicationUser>> GetAllUsersAsync();
        Task<ApplicationUser?> GetUserByIdAsync(int id);
        Task<bool> LockUserAccountAsync(int id);
        Task<bool> UnlockUserAccountAsync(int id);
        Task<Dictionary<string, int>> GetDashboardStatsAsync();
        Task<IEnumerable<object>> GetRecentActivitiesAsync(int count);
        Task<Dictionary<string, int>> GetBooksPerCategoryStatsAsync();
        Task<Dictionary<string, int>> GetBorrowStatusStatsAsync();
    }
}
