using System;
using System.Collections.Generic;

namespace MiniLibraryManagement.Models
{
    public class BookCatalogViewModel
    {
        public IEnumerable<Book> Books { get; set; } = new List<Book>();
        
        // Search & Filters
        public string? Query { get; set; }
        public int? SelectedCategoryId { get; set; }
        public int? SelectedAuthorId { get; set; }
        public int? SelectedPublisherId { get; set; }
        public string? SortBy { get; set; }

        // Filter Lists
        public IEnumerable<Category> Categories { get; set; } = new List<Category>();
        public IEnumerable<Author> Authors { get; set; } = new List<Author>();
        public IEnumerable<Publisher> Publishers { get; set; } = new List<Publisher>();

        // Pagination
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 6;
        public int TotalItems { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalItems / PageSize);
    }
}
