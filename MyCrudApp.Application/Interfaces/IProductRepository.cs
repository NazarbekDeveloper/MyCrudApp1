using MyCrudApp.Domain.Entities;

namespace MyCrudApp.Application.Interfaes
{
    public interface IProductRepository
    {
        void Add(Product product);
        List<Product> GetAll();
    }
}
