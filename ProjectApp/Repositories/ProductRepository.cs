using ProjectApp.Data;
using ProjectApp.Models;

namespace ProjectApp.Repositories
{
    public class ProductRepository
    {
        private readonly AppDbContext _db;
        public ProductRepository(AppDbContext db)
        {
            _db = db;
        }

        public List<Product> GetAll() => _db.Products.ToList();

        public void Add(Product p)
        {
            _db.Products.Add(p);
            _db.SaveChanges();
        }
    }
}
