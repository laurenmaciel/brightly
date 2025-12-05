using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ProductServiceApi.Models;

namespace ProductServiceApi.Repositories
{
    public interface IProductRepository
    {
        Task <List<Product>> GetAll();
        Task <Product> GetById(Guid id);
        Task <Product> Add(Product product);
        Task <Product> Update(Product product);
        Task Delete(Guid id);
    }
}