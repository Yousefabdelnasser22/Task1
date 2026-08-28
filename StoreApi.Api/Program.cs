using StoreApi.Features.Products.Create.CreateProduct;
using StoreApi.Features.Products.Getall;
using StoreApi.Infrastructure;
namespace StoreApi.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddSingleton<ProductStore>();
            builder.Services.AddScoped<CreateProductHandler>();
            builder.Services.AddScoped<GetallProductHandler>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapEndpoint();
            app.MapGetAllProductsEndpoint();

            app.MapControllers();

            app.Run();
        }
    }
}
