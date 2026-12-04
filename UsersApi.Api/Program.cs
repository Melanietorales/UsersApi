using Microsoft.EntityFrameworkCore;
using UsersApi.Api.Endpoints;
using UsersApi.Api.Exceptions;
using UsersApi.Api.Config;
using UsersApi.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddOpenApiConfiguration();
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddUsersModule();
builder.Services.AddAddressesModule();
builder.Services.AddApiKeyAuthentication();
builder.Services.AddCurrenciesModule();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "UsersApi v1");
    });
}

app.UseHttpsRedirection();
app.UseExceptionHandler();
app.MapUserEndpoints();
app.MapAddressEndpoints();
app.MapCurrencyEndpoints();
app.Run();
