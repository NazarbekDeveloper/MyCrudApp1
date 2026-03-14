using MyCrudApp.Domain.Entities;
using MyCrudApp.Infrastructure.Data;
using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyCrudApp.Application.Interfaes;

namespace MyCrudApp.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        public void Add(Product product)
        {
            using var connection = DbConnectionFactory.GetConnection();

            string sql =
                "INSERT INTO Products (Nomi, Narxi) VALUES (@Nomi, @Narxi)";

            connection.Execute(sql, product);
        }

        public List<Product> GetAll()
        {
            using var connection = DbConnectionFactory.GetConnection();

            string sql = "SELECT * FROM Products";

            return connection.Query<Product>(sql).ToList();
        }

    }
}
