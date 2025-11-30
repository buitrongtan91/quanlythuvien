using quanlythuvien.DAO;
using quanlythuvien.Entities;

namespace quanlythuvien.BUS
{
    public class PublisherBUS
    {
        private readonly PublisherDAO _publisherDAO;
        public PublisherBUS(PublisherDAO publisherDAO)
        {
            _publisherDAO = publisherDAO;
        }

        public async Task<List<Publisher>> ListAllPublishersAsync()
        {
            return await _publisherDAO.GetAllAsync();
        }
    }
}