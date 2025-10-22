using ProjectApp.Models;
using ProjectApp.Repositories;

namespace ProjectApp.Services
{
    public class ProductService
    {
        private readonly ProductRepository _repo;
        public ProductService(ProductRepository repo)
        {
            _repo = repo;
        }

        public IEnumerable<Product> GetAll() => _repo.GetAll();
        public void Add(Product p) => _repo.Add(p);
    }
}
