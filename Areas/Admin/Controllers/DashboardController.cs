using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniLibraryManagement.Services;

namespace MiniLibraryManagement.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly IUserService _userService;

        public DashboardController(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Stats = await _userService.GetDashboardStatsAsync();
            ViewBag.RecentActivities = await _userService.GetRecentActivitiesAsync(5);
            ViewBag.BooksPerCategory = await _userService.GetBooksPerCategoryStatsAsync();
            ViewBag.BorrowStatus = await _userService.GetBorrowStatusStatsAsync();
            
            return View();
        }
    }
}
