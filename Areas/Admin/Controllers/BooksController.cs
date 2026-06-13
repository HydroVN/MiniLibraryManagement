using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MiniLibraryManagement.Models;
using MiniLibraryManagement.Services;
using System;
using System.IO;
using System.Threading.Tasks;

namespace MiniLibraryManagement.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class BooksController : Controller
    {
        private readonly IBookService _bookService;
        private readonly ICategoryService _categoryService;
        private readonly IAuthorService _authorService;
        private readonly IPublisherService _publisherService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public BooksController(
            IBookService bookService,
            ICategoryService categoryService,
            IAuthorService authorService,
            IPublisherService publisherService,
            IWebHostEnvironment webHostEnvironment)
        {
            _bookService = bookService;
            _categoryService = categoryService;
            _authorService = authorService;
            _publisherService = publisherService;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<IActionResult> Index()
        {
            var books = await _bookService.GetAllBooksAsync();
            return View(books);
        }

        public async Task<IActionResult> Details(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            return View(book);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateDropdownsAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book book, IFormFile? coverImageFile)
        {
            if (ModelState.IsValid)
            {
                if (coverImageFile != null && coverImageFile.Length > 0)
                {
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(coverImageFile.FileName);
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                    
                    Directory.CreateDirectory(uploadsFolder);
                    
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await coverImageFile.CopyToAsync(fileStream);
                    }
                    book.CoverImage = "/images/" + uniqueFileName;
                }
                
                await _bookService.CreateBookAsync(book);
                TempData["SuccessMessage"] = "Thêm sách mới vào thư viện thành công!";
                return RedirectToAction(nameof(Index));
            }

            await PopulateDropdownsAsync();
            return View(book);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            await PopulateDropdownsAsync(book);
            return View(book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Book book, IFormFile? coverImageFile)
        {
            if (ModelState.IsValid)
            {
                if (coverImageFile != null && coverImageFile.Length > 0)
                {
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(coverImageFile.FileName);
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                    
                    Directory.CreateDirectory(uploadsFolder);
                    
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await coverImageFile.CopyToAsync(fileStream);
                    }
                    book.CoverImage = "/images/" + uniqueFileName;
                }

                await _bookService.UpdateBookAsync(book);
                TempData["SuccessMessage"] = "Cập nhật thông tin sách thành công!";
                return RedirectToAction(nameof(Index));
            }

            await PopulateDropdownsAsync(book);
            return View(book);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            return View(book);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _bookService.DeleteBookAsync(id);
            TempData["SuccessMessage"] = "Xóa thông tin sách thành công!";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdownsAsync(Book? book = null)
        {
            var authors = await _authorService.GetAllAuthorsAsync();
            var categories = await _categoryService.GetAllCategoriesAsync();
            var publishers = await _publisherService.GetAllPublishersAsync();

            ViewBag.AuthorId = new SelectList(authors, "AuthorId", "FullName", book?.AuthorId);
            ViewBag.CategoryId = new SelectList(categories, "CategoryId", "Name", book?.CategoryId);
            ViewBag.PublisherId = new SelectList(publishers, "PublisherId", "Name", book?.PublisherId);
        }
    }
}
