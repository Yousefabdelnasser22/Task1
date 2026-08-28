using StoreApi.Domain;
using StoreApi.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreApi.Features.Products.Create.CreateProduct
{
    public class CreateProductHandler(ProductStore productStore)
    {
        public CreateProductResponse Handle(CreateProductRequest request) 
        {
            Product product = new Product();
            product.Id = request.Id;    
            product.Name = request.Name;
            product.Price = request.Price;
            productStore.Add(product);

            return new CreateProductResponse()
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
            };
        }




    }
}
