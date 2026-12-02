using Scalar.AspNetCore;

namespace AppApi.Configurations.Middleware;

public static class ApiMiddleware
{
    public static WebApplication UseApiMiddleware(this WebApplication app)
    {
        app.UseExceptionHandler("/error");
        app.UseHttpsRedirection();
        app.UseRouting();
        app.UseCors("LmsUi");
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseRateLimiter();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        app.MapControllers();

        return app;
    }
}
