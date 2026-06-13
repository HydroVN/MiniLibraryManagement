using Microsoft.AspNetCore.Mvc;
using MiniLibraryManagement.Models;
using MiniLibraryManagement.Services;

namespace MiniLibraryManagement.Controllers
{
    public class CatalogController : Controller
    {
        private readonly IBookService _bookService;
        private readonly ICategoryService _categoryService;
        private readonly IAuthorService _authorService;
        private readonly IPublisherService _publisherService;

        public CatalogController(
            IBookService bookService,
            ICategoryService categoryService,
            IAuthorService authorService,
            IPublisherService publisherService)
        {
            _bookService = bookService;
            _categoryService = categoryService;
            _authorService = authorService;
            _publisherService = publisherService;
        }

        public async Task<IActionResult> Index(
            string? query,
            int? categoryId,
            int? authorId,
            int? publisherId,
            string? sortBy = "Newest",
            int page = 1)
        {
            var searchResults = await _bookService.SearchBooksAsync(query, categoryId, authorId, publisherId, sortBy);
            
            int pageSize = 6;
            int totalItems = searchResults.Count();
            
            var pagedBooks = searchResults
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var viewModel = new BookCatalogViewModel
            {
                Books = pagedBooks,
                Query = query,
                SelectedCategoryId = categoryId,
                SelectedAuthorId = authorId,
                SelectedPublisherId = publisherId,
                SortBy = sortBy,
                Categories = await _categoryService.GetAllCategoriesAsync(),
                Authors = await _authorService.GetAllAuthorsAsync(),
                Publishers = await _publisherService.GetAllPublishersAsync(),
                PageNumber = page,
                PageSize = pageSize,
                TotalItems = totalItems
            };

            return View(viewModel);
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
    }
}
