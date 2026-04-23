namespace JobBoard.API.Middleware;
using Microsoft.AspNetCore.Http;
public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;

    public ErrorHandlingMiddleware(RequestDelegate next)
    {
        _next = next;        
    }

     public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            // 1. pasa al siguiente middleware
            await _next(context);
        }
        catch (Exception ex)
        {
            // 2. llama a HandleExceptionAsync
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        // 3. status code = 500
        // 4. content type = "application/json"
        context.Response.ContentType = "application/json";
        // 5. escribe el JSON: { "statusCode": 500, "message": "Internal server error" }
        context.Response.StatusCode = 500;
        await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(new
        {
            statusCode = 500,
            message = "Internal server error"
        }));
    }
    
}