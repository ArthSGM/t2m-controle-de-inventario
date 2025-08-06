using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace t2mbackend.src.domain.entities
{
    public class Product
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public double StockQuantity { get; set; } = 0;
        
    }
}