using MediaLib.CatalogService.Data;
using MediaLib.CatalogService.Services;
using MediaLib.Common;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<CatalogDbContext>(o => o.UseSqlite(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<ILivreService, LivreService>();
builder.Services.AddControllers();
builder.Services.AddMediaLibAuth(builder.Configuration);
builder.Services.AddMediaLibSwagger("MediaLib – Catalogue");

var app = builder.Build();
using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<CatalogDbContext>().Database.Migrate();

app.UseMediaLibErrorHandling();
app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();