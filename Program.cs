
using MediatorPattern.MyMediator;
using MediatorPattern.Services;
namespace MediatorPattern
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthorization();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.InjectMediator();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseAuthorization();

            app.MapPost("Add", async (AddCommand request, ISender sender) =>
            {
                var result = await sender.Send(request);
                return Results.Ok(result);
            });

            app.MapGet("Search", async (int id, ISender sender) =>
            {
                var result = await sender.Send(new QueryCommand(id));
                return Results.Ok(result);
            });

            app.Run();
        }
    }
}
