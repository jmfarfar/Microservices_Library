
using Servicios.api.Libreriaa.Core;
using Servicios.api.Libreriaa.Core.ContextMongoDB;
using Servicios.api.Libreriaa.Repository;

namespace Servicios.api.Libreriaa
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            IConfiguration Configuration = builder.Configuration;

            builder.Services.Configure<MongoSettings>(
                options =>
                {
                    options.ConnectionString = Configuration.GetSection("MongoDb:ConnectionString").Value;
                    options.DatabaseName = Configuration.GetSection("MongoDb:DatabaseName").Value;
                });

            builder.Services.AddSingleton<MongoSettings>();

            builder.Services.AddTransient<IAutorContext, AutorContext>();
            builder.Services.AddTransient<IAutorRepository, AutorRepository>();
            builder.Services.AddScoped(typeof(IMongoRepository<>), typeof(MongoRepository<>));

            builder.Services.AddCors(opt =>
            {
                opt.AddPolicy("CorsRule", rule =>
                {
                    rule.AllowAnyHeader().AllowAnyMethod().WithOrigins("*");
                });
            });
            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseAuthorization();

            app.UseCors("CorsRule");


            app.MapControllers();

            app.Run();
        }
    }
}
