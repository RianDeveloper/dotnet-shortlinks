using Microsoft.EntityFrameworkCore;
using ShortLinks.Application;
using ShortLinks.Api;
using ShortLinks.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddShortLinkApplication();
builder.Services.Configure<ShortLinkAppOptions>(builder.Configuration.GetSection(ShortLinkAppOptions.SectionName));
builder.Services.AddShortLinksInfrastructure(builder.Configuration);
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    await using (var scope = app.Services.CreateAsyncScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<ShortLinksDbContext>();
        await db.Database.MigrateAsync().ConfigureAwait(false);
    }
}

app.MapShortLinkEndpoints();
await app.RunAsync();

public partial class Program
{
}
