using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MiniLibraryManagement.Models;
using MiniLibraryManagement.Services;

namespace MiniLibraryManagement.Controllers
{
    public class HomeController : Controller
    {
        private readonly IBookService _bookService;
        private readonly IUserService _userService;

        public HomeController(IBookService bookService, IUserService userService)
        {
            _bookService = bookService;
            _userService = userService;
        }

        public async Task<IActionResult> Index()
        {
            var model = new HomeIndexViewModel
            {
                FeaturedBooks = await _bookService.GetFeaturedBooksAsync(4),
                PopularBooks = await _bookService.GetPopularBooksAsync(4),
                Statistics = await _userService.GetDashboardStatsAsync()
            };
            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
