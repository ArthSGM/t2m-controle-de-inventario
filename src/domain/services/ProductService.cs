using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using t2mbackend.src.application.dtos;
using t2mbackend.src.domain.entities;
using t2mbackend.src.domain.repositories.interfaces;

namespace t2mbackend.src.domain.services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public Task<IEnumerable<Product>> GetProducts()
        {
            return _productRepository.GetProducts();
        }

        public Task CreateProduct(CreateProductDto productDto)
        {
            return _productRepository.CreateProduct(productDto);
        }
    }
}