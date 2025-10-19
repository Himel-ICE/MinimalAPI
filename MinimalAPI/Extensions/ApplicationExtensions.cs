using FluentValidation;
using MinimalAPI.Contracts;
using MinimalAPI.Interface;
using MinimalAPI.Services;
using System.Reflection;

namespace MinimalAPI.Extensions
{
    public static class ApplicationExtensions
    {
        public static void AddApplicationServices(this IHostApplicationBuilder builder1)
        {
            builder1.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            builder1.Services.AddScoped<IBookService, BookServices>();

            // Adding global exception handler  
            builder1.Services.AddExceptionHandler<GlobalExceptionHandler>();

            builder1.Services.AddProblemDetails();
        }
    }
}
