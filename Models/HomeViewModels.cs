using System.Collections.Generic;

namespace MiniLibraryManagement.Models
{
    public class HomeIndexViewModel
    {
        public IEnumerable<Book> FeaturedBooks { get; set; } = new List<Book>();
        public IEnumerable<Book> PopularBooks { get; set; } = new List<Book>();
        public Dictionary<string, int> Statistics { get; set; } = new Dictionary<string, int>();
    }
}
