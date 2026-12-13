using MediaLib.Common;
using MediaLib.LoanService.Data;
using MediaLib.LoanService.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<LoanDbContext>(o => o.UseSqlite(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<BearerForwardHandler>();
builder.Services.AddHttpClient<ICatalogClient, CatalogClient>(c => c.BaseAddress = new Uri(builder.Configuration["Services:Catalog"]!))
                .AddHttpMessageHandler<BearerForwardHandler>();
builder.Services.AddScoped<IEmpruntService, EmpruntService>();
builder.Services.AddControllers();
builder.Services.AddMediaLibAuth(builder.Configuration);
builder.Services.AddMediaLibSwagger("MediaLib – Emprunts");

var app = builder.Build();
using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<LoanDbContext>().Database.Migrate();

app.UseMediaLibErrorHandling();
app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();