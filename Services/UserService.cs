using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MiniLibraryManagement.Data;
using MiniLibraryManagement.Models;

namespace MiniLibraryManagement.Services
{
    public class ActivityItem
    {
        public string Type { get; set; } = string.Empty; // Borrow, Return, Register
        public DateTime Time { get; set; }
        public string User { get; set; } = string.Empty;
        public string Detail { get; set; } = string.Empty;
    }

    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly LibraryDbContext _context;

        public UserService(UserManager<ApplicationUser> userManager, LibraryDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IEnumerable<ApplicationUser>> GetAllUsersAsync()
        {
            return await _userManager.Users.OrderBy(u => u.UserName).ToListAsync();
        }

        public async Task<ApplicationUser?> GetUserByIdAsync(int id)
        {
            return await _userManager.FindByIdAsync(id.ToString());
        }

        public async Task<bool> LockUserAccountAsync(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user != null)
            {
                user.IsLocked = true;
                // Set lockout end time to far future (100 years from now)
                await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(100));
                var result = await _userManager.UpdateAsync(user);
                return result.Succeeded;
            }
            return false;
        }

        public async Task<bool> UnlockUserAccountAsync(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user != null)
            {
                user.IsLocked = false;
                await _userManager.SetLockoutEndDateAsync(user, null);
                var result = await _userManager.UpdateAsync(user);
                return result.Succeeded;
            }
            return false;
        }

        public async Task<Dictionary<string, int>> GetDashboardStatsAsync()
        {
            // Sync overdue statuses first
            var overdueRecords = await _context.BorrowRecords
                .Where(br => br.ActualReturnDate == null && br.DueDate < DateTime.Now && br.Status == "Borrowed")
                .ToListAsync();

            if (overdueRecords.Any())
            {
                foreach (var record in overdueRecords)
                {
                    record.Status = "Overdue";
                }
                await _context.SaveChangesAsync();
            }

            var stats = new Dictionary<string, int>
            {
                { "TotalBooks", await _context.Books.CountAsync() },
                { "TotalCategories", await _context.Categories.CountAsync() },
                { "TotalUsers", await _userManager.Users.CountAsync() },
                { "TotalBorrows", await _context.BorrowRecords.CountAsync() },
                { "ActiveBorrows", await _context.BorrowRecords.CountAsync(br => br.ActualReturnDate == null) },
                { "OverdueBorrows", await _context.BorrowRecords.CountAsync(br => br.ActualReturnDate == null && br.DueDate < DateTime.Now) }
            };
            return stats;
        }

        public async Task<IEnumerable<object>> GetRecentActivitiesAsync(int count)
        {
            var activities = new List<ActivityItem>();

            // Recent borrows
            var borrows = await _context.BorrowRecords
                .Include(br => br.User)
                .Include(br => br.BorrowDetails)
                    .ThenInclude(bd => bd.Book)
                .OrderByDescending(br => br.BorrowDate)
                .Take(count)
                .Select(br => new ActivityItem
                {
                    Type = "Borrow",
                    Time = br.BorrowDate,
                    User = br.User != null ? br.User.FullName : "System",
                    Detail = $"Borrowed '{string.Join(", ", br.BorrowDetails.Select(bd => bd.Book != null ? bd.Book.Title : "Book"))}'"
                })
                .ToListAsync();

            activities.AddRange(borrows);

            // Recent returns
            var returns = await _context.BorrowRecords
                .Include(br => br.User)
                .Include(br => br.BorrowDetails)
                    .ThenInclude(bd => bd.Book)
                .Where(br => br.ActualReturnDate != null)
                .OrderByDescending(br => br.ActualReturnDate)
                .Take(count)
                .Select(br => new ActivityItem
                {
                    Type = "Return",
                    Time = br.ActualReturnDate!.Value,
                    User = br.User != null ? br.User.FullName : "System",
                    Detail = $"Returned '{string.Join(", ", br.BorrowDetails.Select(bd => bd.Book != null ? bd.Book.Title : "Book"))}'"
                })
                .ToListAsync();

            activities.AddRange(returns);

            // Combine and sort
            var sortedActivities = activities
                .OrderByDescending(a => a.Time)
                .Take(count)
                .Cast<object>()
                .ToList();

            return sortedActivities;
        }

        public async Task<Dictionary<string, int>> GetBooksPerCategoryStatsAsync()
        {
            return await _context.Books
                .Include(b => b.Category)
                .GroupBy(b => b.Category != null ? b.Category.Name : "Uncategorized")
                .ToDictionaryAsync(g => g.Key, g => g.Count());
        }

        public async Task<Dictionary<string, int>> GetBorrowStatusStatsAsync()
        {
            // Dynamic status updates
            var activeRecords = await _context.BorrowRecords
                .Where(br => br.ActualReturnDate == null && br.DueDate < DateTime.Now && br.Status == "Borrowed")
                .ToListAsync();

            if (activeRecords.Any())
            {
                foreach (var r in activeRecords)
                {
                    r.Status = "Overdue";
                }
                await _context.SaveChangesAsync();
            }

            var groupQuery = await _context.BorrowRecords
                .GroupBy(br => br.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync();

            return groupQuery.ToDictionary(x => x.Status, x => x.Count);
        }
    }
}
