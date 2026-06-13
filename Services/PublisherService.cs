using MiniLibraryManagement.Models;
using MiniLibraryManagement.Repositories;

namespace MiniLibraryManagement.Services
{
    public class PublisherService : IPublisherService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PublisherService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Publisher>> GetAllPublishersAsync()
        {
            return await _unitOfWork.Publishers.GetAllAsync();
        }

        public async Task<Publisher?> GetPublisherByIdAsync(int id)
        {
            return await _unitOfWork.Publishers.GetByIdAsync(id);
        }

        public async Task CreatePublisherAsync(Publisher publisher)
        {
            await _unitOfWork.Publishers.AddAsync(publisher);
            await _unitOfWork.CompleteAsync();
        }

        public async Task UpdatePublisherAsync(Publisher publisher)
        {
            _unitOfWork.Publishers.Update(publisher);
            await _unitOfWork.CompleteAsync();
        }

        public async Task DeletePublisherAsync(int id)
        {
            var publisher = await _unitOfWork.Publishers.GetByIdAsync(id);
            if (publisher != null)
            {
                _unitOfWork.Publishers.Delete(publisher);
                await _unitOfWork.CompleteAsync();
            }
        }
    }
}
