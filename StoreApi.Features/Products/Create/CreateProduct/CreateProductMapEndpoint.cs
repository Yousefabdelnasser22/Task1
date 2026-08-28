using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace StoreApi.Features.Products.Create.CreateProduct
{
    public static class CreateProductMapEndpoint
    {
        public static void MapEndpoint( this IEndpointRouteBuilder app)
        {
            app.MapPost("/api/products", IResult (
                CreateProductRequest request,
                CreateProductHandler handler) =>
            {
               
                var response = handler.Handle(request);

                return Results.Created(
                    $"/api/products/{response.Id}",
                    response);
            });
        }
        }
}
