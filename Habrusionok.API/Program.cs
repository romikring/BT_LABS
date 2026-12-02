using Microsoft.EntityFrameworkCore;
using Habrusionok.API.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseWhen(ctx => !ctx.Request.Path.StartsWithSegments("/Images"),
    branch => branch.UseHttpsRedirection());
app.UseStaticFiles();
app.UseAuthorization();
app.MapControllers();

await DbInitializer.SeedData(app);

app.Run();
