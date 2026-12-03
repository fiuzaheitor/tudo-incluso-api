using TudoInclusoApi.Data;
using TudoInclusoApi.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddDatabase(builder.Configuration)
    .AddJwtAuthentication(builder.Configuration)
    .AddFrontendCors(builder.Configuration)
    .AddApplicationServices()
    .AddApiControllers();

var app = builder.Build();

DbSeeder.Initialize(app.Services);

app.UseExceptionHandler();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
