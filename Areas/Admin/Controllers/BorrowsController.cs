using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MiniLibraryManagement.Services;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MiniLibraryManagement.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class BorrowsController : Controller
    {
        private readonly IBorrowService _borrowService;
        private readonly IUserService _userService;
        private readonly IBookService _bookService;

        public BorrowsController(
            IBorrowService borrowService,
            IUserService userService,
            IBookService bookService)
        {
            _borrowService = borrowService;
            _userService = userService;
            _bookService = bookService;
        }

        public async Task<IActionResult> Index()
        {
            var records = await _borrowService.GetAllBorrowRecordsAsync();
            return View(records);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateDropdownsAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int userId, List<int> bookIds, int durationDays, string? notes)
        {
            if (userId <= 0)
            {
                ModelState.AddModelError(string.Empty, "Vui lòng chọn độc giả mượn.");
            }
            if (bookIds == null || !bookIds.Any())
            {
                ModelState.AddModelError(string.Empty, "Vui lòng chọn ít nhất một cuốn sách để mượn.");
            }
            if (durationDays <= 0)
            {
                ModelState.AddModelError(string.Empty, "Thời gian mượn phải lớn hơn 0 ngày.");
            }

            if (ModelState.IsValid)
            {
                var result = await _borrowService.BorrowBooksAsync(userId, bookIds!, durationDays, notes);
                if (result.Success)
                {
                    TempData["SuccessMessage"] = result.Message;
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, result.Message);
            }

            await PopulateDropdownsAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReturnBook(int id, string? returnNotes)
        {
            var result = await _borrowService.ReturnBookRecordAsync(id, returnNotes);
            if (result.Success)
            {
                TempData["SuccessMessage"] = result.Message;
            }
            else
            {
                TempData["ErrorMessage"] = result.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdownsAsync()
        {
            var users = await _userService.GetAllUsersAsync();
            var books = await _bookService.GetAllBooksAsync();

            var activeUsers = users.Where(u => !u.IsLocked).ToList();
            var availableBooks = books.Where(b => b.AvailableQuantity > 0).ToList();

            ViewBag.UserId = new SelectList(activeUsers, "Id", "FullName");
            ViewBag.AvailableBooks = availableBooks;
        }
    }
}
