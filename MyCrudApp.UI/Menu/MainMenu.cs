using MyCrudApp.Application.Interfaces;
using MyCrudApp.Domain.Entities;

namespace MyCrudApp.UI.Menu
{
    public class MainMenu
    {
        private readonly IProductService service;

        public MainMenu(IProductService service)
        {
            this.service = service;
        }

        public void Start()
        {
            while (true)
            {
                Console.WriteLine("\n===== PRODUCT MENU =====");
                Console.WriteLine("1 - Product qo'shish");
                Console.WriteLine("2 - Productlarni ko'rish");
                Console.WriteLine("0 - Chiqish");

                Console.Write("Tanlov: ");
                string? tanlov = Console.ReadLine();

                if (tanlov == "1")
                {
                    AddProduct();
                }
                else if (tanlov == "2")
                {
                    ShowProducts();
                }
                else if (tanlov == "0")
                {
                    break;
                }
            }
        }

        private void AddProduct()
        {
            Console.Write("Product nomi: ");
            string? name = Console.ReadLine();

            Console.Write("Narxi: ");
            decimal? price = decimal.Parse(Console.ReadLine() ?? "0");

            Console.Write("Ombordagi soni: ");
            short? stock = short.Parse(Console.ReadLine() ?? "0");

            Product product = new Product
            {
                ProductName = name ?? "",
                UnitPrice = price,
                UnitsInStock = stock,
                Discontinued = false
            };

            service.AddProduct(product);

            Console.WriteLine("Product qo'shildi!");
        }

        private void ShowProducts()
        {
            var products = service.GetProducts();

            Console.WriteLine("\n===== PRODUCTLAR =====");

            foreach (var product in products)
            {
                Console.WriteLine(
                    $"{product.ProductID} | {product.ProductName} | {product.UnitPrice} | {product.UnitsInStock}");
            }
        }
    }
}
