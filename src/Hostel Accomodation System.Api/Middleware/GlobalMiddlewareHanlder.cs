namespace Hostel_Accomodation_System.Middleware;

public class GlobalMiddlewareHanlder:IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
           await next(context);
        }
        catch (Exception e)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = 500;
            await context.Response.WriteAsync(e.InnerException.Message??e.Message);
        }
    }
}