using MyCrudApp.Application.Interfaces;
using MyCrudApp.Application.Interfaes;
using MyCrudApp.Application.Services;
using MyCrudApp.Infrastructure.Repositories;
using MyCrudApp.UI.Menu;

namespace MyCrudApp.UI
{
    public class Program
    {
        static void Main(string[] args)
        {
            IProductRepository repository = new ProductRepository();
            IProductService service = new ProductService(repository);

            MainMenu menu = new MainMenu(service);
            menu.Start();
        }
    }
}
