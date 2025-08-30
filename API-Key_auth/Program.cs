
using API_Key_auth.ApikeyMiddleware;
using Microsoft.OpenApi.Models;
using System.Reflection.Metadata;




namespace API_Key_auth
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


            builder.Services.AddSwaggerGen(c =>
            {
                c.AddSecurityDefinition("ApiKey",new OpenApiSecurityScheme
                {
                    Description="Enter API Key",
                    Name="API",
                    In=ParameterLocation.Header,
                    Type=SecuritySchemeType.ApiKey
                });
                c.AddSecurityRequirement(new OpenApiSecurityRequirement{
        {
            new OpenApiSecurityScheme{
                Reference = new OpenApiReference{
                    Type = ReferenceType.SecurityScheme,
                    Id = "ApiKey"
                }
            },
            new string[]{}
        }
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

            app.UseAuthorization();
            app.UseAuthentication();

            app.UseMiddleware<Apikeymiddleware>();


            app.MapControllers();

            app.Run();
        }
    }
}
