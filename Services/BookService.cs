using MiniLibraryManagement.Models;
using MiniLibraryManagement.Repositories;

namespace MiniLibraryManagement.Services
{
    public class BookService : IBookService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BookService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Book>> GetAllBooksAsync()
        {
            return await _unitOfWork.Books.GetBooksWithDetailsAsync();
        }

        public async Task<Book?> GetBookByIdAsync(int id)
        {
            return await _unitOfWork.Books.GetBookWithDetailsAsync(id);
        }

        public async Task<IEnumerable<Book>> GetFeaturedBooksAsync(int count)
        {
            return await _unitOfWork.Books.GetFeaturedBooksAsync(count);
        }

        public async Task<IEnumerable<Book>> GetPopularBooksAsync(int count)
        {
            return await _unitOfWork.Books.GetPopularBooksAsync(count);
        }

        public async Task<IEnumerable<Book>> SearchBooksAsync(string? query, int? categoryId, int? authorId, int? publisherId, string? sortBy)
        {
            return await _unitOfWork.Books.SearchBooksAsync(query, categoryId, authorId, publisherId, sortBy);
        }

        public async Task CreateBookAsync(Book book)
        {
            book.AvailableQuantity = book.Quantity;
            await _unitOfWork.Books.AddAsync(book);
            await _unitOfWork.CompleteAsync();
        }

        public async Task UpdateBookAsync(Book book)
        {
            var existingBook = await _unitOfWork.Books.GetByIdAsync(book.BookId);
            if (existingBook != null)
            {
                int quantityDiff = book.Quantity - existingBook.Quantity;
                existingBook.Title = book.Title;
                existingBook.ISBN = book.ISBN;
                existingBook.AuthorId = book.AuthorId;
                existingBook.CategoryId = book.CategoryId;
                existingBook.PublisherId = book.PublisherId;
                existingBook.PublicationYear = book.PublicationYear;
                existingBook.Quantity = book.Quantity;
                existingBook.AvailableQuantity = Math.Max(0, existingBook.AvailableQuantity + quantityDiff);
                existingBook.Description = book.Description;
                if (!string.IsNullOrEmpty(book.CoverImage))
                {
                    existingBook.CoverImage = book.CoverImage;
                }

                _unitOfWork.Books.Update(existingBook);
                await _unitOfWork.CompleteAsync();
            }
        }

        public async Task DeleteBookAsync(int id)
        {
            var book = await _unitOfWork.Books.GetByIdAsync(id);
            if (book != null)
            {
                _unitOfWork.Books.Delete(book);
                await _unitOfWork.CompleteAsync();
            }
        }
    }
}
