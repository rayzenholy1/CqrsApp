using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CqrsApp.Data;
using CqrsApp.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
        sql => sql.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null)));

builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(o =>
    {
        o.InvalidModelStateResponseFactory = ctx =>
        {
            var traceId = System.Diagnostics.Activity.Current?.Id
                       ?? ctx.HttpContext.TraceIdentifier;
            var problem = new ValidationProblemDetails(ctx.ModelState)
            {
                Type     = "https://httpstatuses.com/400",
                Title    = "Validation Failed",
                Status   = 400,
                Instance = ctx.HttpContext.Request.Path
            };
            problem.Extensions["traceId"] = traceId;
            return new BadRequestObjectResult(problem)
                { ContentTypes = { "application/problem+json" } };
        };
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title   = "CqrsApp API",
        Version = "v1",
        Description = "ASP.NET Core + CQRS + MediatR"
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.UseGlobalExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(o =>
    {
        o.SwaggerEndpoint("/swagger/v1/swagger.json", "CqrsApp API v1");
        o.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();

public partial class Program { }
