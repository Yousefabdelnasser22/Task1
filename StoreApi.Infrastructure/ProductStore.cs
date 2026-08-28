using StoreApi.Domain;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreApi.Infrastructure
{
    public class ProductStore
    {
        private readonly ConcurrentDictionary<int, Product> _products = new();

        public void Add(Product product)
        {
            _products[product.Id] = product;
        }

        public Product GetProduct(int id) 
        {
            return _products.TryGetValue(id, out var product) ? product : null;
        }

        public ConcurrentDictionary< int ,Product> GetAllProduct()
        {
            return _products;
        }
    }
}
