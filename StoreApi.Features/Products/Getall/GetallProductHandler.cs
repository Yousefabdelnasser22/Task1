using StoreApi.Domain;
using StoreApi.Infrastructure;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreApi.Features.Products.Getall
{
    public class GetallProductHandler(ProductStore productStore)
    {
        public IReadOnlyCollection<GetallProductResponse> Handle()
        {
            return productStore.GetAllProduct()
                .Values
                .Select(product => new GetallProductResponse
                {
                    Id = product.Id,
                    Name = product.Name,
                    Price = product.Price
                })
                .ToList();
        }
    }
}

