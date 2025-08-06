using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace t2mbackend.src.application.dtos
{
    public class CreateProductDto
    {

        [Required]
        [MaxLength(100)]
        [MinLength(3)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(300)]
        [MinLength(20)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public decimal Price { get; set; }
        public double StockQuantity { get; set; } = 0;
    }
}