using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using t2mbackend.src.application.dtos;
using t2mbackend.src.domain.repositories.interfaces;

namespace t2mbackend.src.api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{

    private readonly IProductService _productService;
    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet()]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _productService.GetProducts()); 

    }
    [HttpPost()]
    public async Task<IActionResult> Post([FromBody] CreateProductDto productDto)
    {
        await _productService.CreateProduct(productDto);
        return Ok();

    }
}

