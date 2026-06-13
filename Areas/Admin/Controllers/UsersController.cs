using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniLibraryManagement.Services;
using System.Threading.Tasks;

namespace MiniLibraryManagement.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly IUserService _userService;
        private readonly IBorrowService _borrowService;

        public UsersController(IUserService userService, IBorrowService borrowService)
        {
            _userService = userService;
            _borrowService = borrowService;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userService.GetAllUsersAsync();
            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Lock(int id)
        {
            bool success = await _userService.LockUserAccountAsync(id);
            if (success)
            {
                TempData["SuccessMessage"] = "Khóa tài khoản thành công!";
            }
            else
            {
                TempData["ErrorMessage"] = "Không thể khóa tài khoản người dùng này.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unlock(int id)
        {
            bool success = await _userService.UnlockUserAccountAsync(id);
            if (success)
            {
                TempData["SuccessMessage"] = "Mở khóa tài khoản người dùng thành công!";
            }
            else
            {
                TempData["ErrorMessage"] = "Không thể mở khóa tài khoản này.";
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> History(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var history = await _borrowService.GetBorrowHistoryByUserIdAsync(id);
            ViewBag.UserFullName = user.FullName;
            ViewBag.Username = user.UserName;
            
            return View(history);
        }
    }
}
