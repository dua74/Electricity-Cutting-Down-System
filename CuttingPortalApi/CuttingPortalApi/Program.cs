

namespace CuttingPortalApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

           
            builder.Services.AddScoped<System.Data.IDbConnection>(sp =>
                new Microsoft.Data.SqlClient.SqlConnection(
                    builder.Configuration.GetConnectionString("DefaultConnection")
                )
            );


            builder.Services.AddScoped<CuttingPortalApi.Repositories.IIncidentRepository, CuttingPortalApi.Repositories.IncidentRepository>();
            builder.Services.AddScoped<CuttingPortalApi.Services.IIncidentService, CuttingPortalApi.Services.IncidentService>();

            builder.Services.AddScoped<CuttingPortalApi.Repositories.IAuthRepository, CuttingPortalApi.Repositories.AuthRepository>();
            builder.Services.AddScoped<CuttingPortalApi.Services.IAuthService, CuttingPortalApi.Services.AuthService>();

            builder.Services.AddScoped<CuttingPortalApi.Repositories.INetworkRepository, CuttingPortalApi.Repositories.NetworkRepository>();
            builder.Services.AddScoped<CuttingPortalApi.Services.INetworkService, CuttingPortalApi.Services.NetworkService>();

            var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

           
            builder.Services.AddCors(options =>
            {
                options.AddPolicy(name: MyAllowSpecificOrigins,
                    policy =>
                    {
                        
                      
                        policy.WithOrigins("https://localhost:7193")
                              .AllowAnyHeader()
                              .AllowAnyMethod();
                    });
            });
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseCors(MyAllowSpecificOrigins);

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
