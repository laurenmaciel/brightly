using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ProductServiceApi.DTOs;
using ProductServiceApi.Services;

namespace ProductServiceApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly ProductService _service;

        public ProductController(ProductService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var listproducts = await _service.GetAll();
            return Ok(listproducts);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var productbyid = await _service.GetById(id);

            if (productbyid == null)
            {
                return NotFound();
            }
            return Ok(productbyid);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProductCreateDTO dto)
        {
            var createdProduct = await _service.Create(dto);
            return CreatedAtAction(
                nameof(GetById),
                new{ id = createdProduct.Id},
                createdProduct
            );
        }

        [HttpPut ("{id}")]
        public async Task<IActionResult> Update(Guid id, ProductCreateDTO dto)
        {
            try
            {
                var updateProduct = await _service.Update(id, dto);
                return Ok(updateProduct);
            }
            catch
            {
                return NotFound();
            }
        }

        [HttpDelete ("{id}")]

        public async Task<IActionResult> Delete (Guid id)
        {
            try
            {
                await _service.Delete(id);
                return NoContent();
            }
            catch
            {
                return NotFound();
            }
        }
    }
}