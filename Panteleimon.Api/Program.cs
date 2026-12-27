using Panteleimon.Api.Http;
using Panteleimon.Application.Areas;
using Panteleimon.Application.Docks;
using Panteleimon.Application.Owners;
using Panteleimon.Application.Persistence.Postgres;
using Panteleimon.Application.Pharmacies;


var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .ConfigureApiBehaviorOptions(o =>
        o.InvalidModelStateResponseFactory = ctx =>
            ApiProblemFactory.FromModelState(ctx.ModelState));

builder.Services.AddPostgresPersistence(
    builder.Configuration.GetConnectionString("DefaultConnection")!);

builder.Services.AddScoped<OwnerService>();
builder.Services.AddScoped<OperationalAreaService>();
builder.Services.AddScoped<PharmacyService>();
builder.Services.AddScoped<DockService>();

var app = builder.Build();

app.MapControllers();

app.Run();

// for WebApplicationFactory<Program> in tests:

namespace Panteleimon.Api
{
    public partial class Program { }
}