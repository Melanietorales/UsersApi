using FluentValidation;
using UsersApi.Api.Endpoints;
using Microsoft.EntityFrameworkCore;
using UsersApi.Api.Exceptions;
using UsersApi.Api.Handlers;
using UsersApi.Api.Mappers;
using UsersApi.Application.Ports;
using UsersApi.Application.UseCasesImpl;
using UsersApi.Application.Users.Commands;
using UsersApi.Domain.UseCases;
using UsersApi.Infrastructure.Adapters.Out;
using UsersApi.Infrastructure.Persistence;
using UsersApi.Infrastructure.Repository;
using UsersApi.Infrastructure.Repository.Impl;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddScoped<IUserRepository, UserRepositoryImpl>();
builder.Services.AddScoped<IUserPersistencePort, UserPersistenceAdapter>();
builder.Services.AddScoped<ICreateUserUseCase, CreateCreateUserUseCaseImpl>();
builder.Services.AddScoped<IPasswordHasherPort, PasswordHasherAdapter>();
builder.Services.AddScoped<CreateUserHandler>();
builder.Services.AddScoped<UserMapper>();
builder.Services.AddScoped<IValidator<CreateUserCommand>, CreateUserCommandValidator>();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddScoped<IUserListPort, UserListAdapter>();
builder.Services.AddScoped<IListUserUseCase, ListUserUseCaseImpl>();
builder.Services.AddScoped<GetUsersHandler>();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseExceptionHandler();
app.MapUserEndpoints();
app.Run();
