using UsersApi.Api.Endpoints;
using UsersApi.Api.Exceptions;
using UsersApi.Api.Config;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddOpenApiConfiguration();
builder.Services.AddUsersModule(builder.Configuration);
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();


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
app.Run();
