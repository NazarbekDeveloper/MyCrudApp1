using MyCrudApp.Application.Interfaces;
using MyCrudApp.Application.Interfaes;
using MyCrudApp.Domain.Entities;

namespace MyCrudApp.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository repository;

        public ProductService(IProductRepository repository)
        {
            this.repository = repository;
        }

        public void AddProduct(Product product)
        {
            repository.Add(product);
        }

        public List<Product> GetProducts()
        {
            return repository.GetAll();
        }
    }
}
