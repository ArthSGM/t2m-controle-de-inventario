using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using t2mbackend.src.application.dtos;
using t2mbackend.src.domain.entities;

namespace t2mbackend.src.domain.repositories.interfaces
{
    public interface IProductService
    {
        public Task<IEnumerable<Product>> GetProducts();
        public Task CreateProduct(CreateProductDto productDto);
    }
}