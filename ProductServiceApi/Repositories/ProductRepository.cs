using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MongoDB.Driver;
using ProductServiceApi.Models;

namespace ProductServiceApi.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly IMongoCollection<Product> _collection;

        public ProductRepository(IMongoCollection<Product> collection)
        {
            _collection = collection;
        }

        public async Task<List<Product>> GetAll()
        {
           return await _collection.Find(_=> true).ToListAsync();
        }

        public async Task<Product> GetById(Guid id)
        {
            return await _collection.Find(p => p.Id == id).FirstOrDefaultAsync();
        }

        public async Task<Product> Add(Product product)
        {
            if (product.Id == Guid.Empty)
            {
                product.Id = Guid.NewGuid();
            }
            await _collection.InsertOneAsync(product);
            return product;
        }

        public async Task<Product> Update(Product product)
        {
           var filter = Builders<Product>.Filter.Eq(p => p.Id, product.Id);
           var resultado =  await _collection.ReplaceOneAsync(filter, product);
           if(resultado.MatchedCount == 0)
           return null;
           return product;
        }

        public async Task Delete(Guid id)
        {
            var filterdelete = Builders<Product>.Filter.Eq(p => p.Id, id);
            await _collection.DeleteOneAsync(filterdelete);
            return;
        }
    }
}