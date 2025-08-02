using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using OrderSystem;
using OrderSystem.Context;

var builder = WebApplication.CreateBuilder(args);

Env.Load();

builder.Services.AddTransient<Startup>();

new Startup().ConfigureServices(builder.Services, builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

using (var scope = app.Services.CreateScope())
{
    var databaseContext = scope.ServiceProvider.GetRequiredService<AppDatabaseContext>();
    await databaseContext.Database.MigrateAsync();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseCookiePolicy();

app.UseAuthorization();
app.UseAuthentication();

app.MapControllers();

app.Run();