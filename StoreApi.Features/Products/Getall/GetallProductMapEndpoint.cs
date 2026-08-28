using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using StoreApi.Features.Products.Create.CreateProduct;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreApi.Features.Products.Getall
{
    public static class GetallProductMapEndpoint
    {

        public static void MapGetAllProductsEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapGet("/api/products", (GetallProductHandler handler) =>
            {
                var response = handler.Handle();

                return Results.Ok(response);
            });
        }
    }
}

