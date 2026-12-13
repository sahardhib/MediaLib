using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

builder.Services.AddOcelot(builder.Configuration);
builder.Services.AddCors(o => o.AddPolicy("Blazor", p =>
    p.WithOrigins("http://localhost:5100").AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();
app.UseCors("Blazor");        // doit précéder Ocelot (gère les requêtes preflight)
await app.UseOcelot();
app.Run();