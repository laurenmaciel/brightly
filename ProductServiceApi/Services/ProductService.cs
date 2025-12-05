using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using ProductServiceApi.DTOs;
using ProductServiceApi.Models;
using ProductServiceApi.Repositories;

namespace ProductServiceApi.Services
{
    public class ProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }
        public async Task<List<Product>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<Product> GetById(Guid id)
        {
            var product = await _repository.GetById(id);
            if (product == null)
            {
                return null;
            }
            return product;
        }

        public async Task<Product> Create(ProductCreateDTO dto)
        {
            if(string.IsNullOrWhiteSpace(dto.Name))
            {
                throw new Exception("O nome do produto não pode ser vazio");
            }

            if(dto.Price <= 0)
            {
                throw new Exception("O preço do produto deve ser maior que 0");
            }

            if(dto.Stock < 0)
            {
                throw new Exception("A quantidade de produtos deve ser maior que 0");
            }

            var newproduct = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                Stock = dto.Stock
            };

            var createdProduct = await _repository.Add(newproduct);
            return createdProduct;
        }

        public async Task<Product> Update(Guid id, ProductCreateDTO dto)
        {
             if(string.IsNullOrWhiteSpace(dto.Name))
            {
                throw new Exception("O nome do produto não pode ser vazio");
            }

            if(dto.Price <= 0)
            {
                throw new Exception("O preço do produto deve ser maior que 0");
            }

            if(dto.Stock < 0)
            {
                throw new Exception("A quantidade de produtos deve ser maior que 0");
            }

            var searchproduct = await _repository.GetById(id);

            if(searchproduct == null)
            {
                throw new Exception("Produto não encontrado");
            }

                searchproduct.Name = dto.Name;
                searchproduct.Price = dto.Price;
                searchproduct.Stock = dto.Stock;

            var updateProduct = await _repository.Update(searchproduct);
            return updateProduct;
        }

        public async Task Delete (Guid id)
        {
            var searchproduct = await _repository.GetById(id);

            if(searchproduct == null)
            {
                throw new Exception("Produto não encontrado");
            }
            await _repository.Delete(id);
        }
    }
}