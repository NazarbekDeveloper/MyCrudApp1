using MyCrudApp.Domain.Entities;

namespace MyCrudApp.Application.Interfaces
{
    public interface IProductService
    {
        void AddProduct(Product product);
        List<Product> GetProducts();
    }
}
