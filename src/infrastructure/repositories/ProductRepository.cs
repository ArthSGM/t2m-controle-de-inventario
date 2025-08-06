using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using t2mbackend.src.application.dtos;
using t2mbackend.src.domain.entities;
using t2mbackend.src.domain.repositories.interfaces;

namespace t2mbackend.src.infrastructure.repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;
        public ProductRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IEnumerable<Product>> GetProducts()
        {
            using var connection = _connectionFactory.CreateConnection();
            var sql = "SELECT * FROM products";
            return await connection.QueryAsync<Product>(sql);
        }
        
        public async Task CreateProduct(CreateProductDto productDto)
        {
            using var connection = _connectionFactory.CreateConnection();
            var sql = @"INSERT INTO products (name, description, price, stockquantity)
                    VALUES (@Name, @Description, @Price, @StockQuantity);";

           await connection.ExecuteAsync(sql, productDto);
        }
    }
}