using MinimalAPI.Contracts;
using MinimalAPI.Interface;
using System.Threading.Tasks;

namespace MinimalAPI.Endpoints
{
    public static class BookEndPoints
    {
        public static async Task<IEndpointRouteBuilder> MapBookEndPoint (this IEndpointRouteBuilder app)
        {
            // Post book
            app.MapPost("/books", async (CreateBookRequest createBookRequest, IBookService bookService) =>
            {
                var result = await bookService.AddBookAsync(createBookRequest);
                return result;
            });
            // get all book
            app.MapGet("/books", async (IBookService bookService) =>
            {
                var result = await bookService.GetAllBookAsync();
                return Results.Ok(result);
            });


            return app;
        }
    }
}
