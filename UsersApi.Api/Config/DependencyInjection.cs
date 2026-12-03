using FluentValidation;
using Microsoft.EntityFrameworkCore;
using UsersApi.Api.Filters;
using UsersApi.Api.Handlers;
using UsersApi.Api.Mappers;
using UsersApi.Application.Ports;
using UsersApi.Application.Services;
using UsersApi.Application.UseCases;
using UsersApi.Application.UseCases.Impl;
using UsersApi.Application.UseCasesImpl;
using UsersApi.Application.Users.Commands;
using UsersApi.Application.Users.Queries;
using UsersApi.Domain.UseCases;
using UsersApi.Infrastructure.Adapters.Out;
using UsersApi.Infrastructure.Persistence;
using UsersApi.Infrastructure.Repository;
using UsersApi.Infrastructure.Repository.Impl;

namespace UsersApi.Api.Config;

public static class DependencyInjection
{
    public static IServiceCollection AddUsersModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        
        services.AddDbContextFactory<AppDbContext>(options =>
            options.UseSqlite(connectionString));
        
        services.AddScoped<ApikeyFilter>();

        services.AddScoped<IUserRepository, UserRepositoryImpl>();
        services.AddScoped<IUserPersistencePort, UserPersistenceAdapter>();
        services.AddScoped<IUserListPort, UserListAdapter>();
        services.AddScoped<IPasswordHasherPort, PasswordHasherAdapter>();
        services.AddScoped<IGetUserByIdPort, GetUserByIdAdapter>();
        services.AddScoped<IUpdateUserPort, UpdateUserAdapter>();
        services.AddScoped<IDeleteUserPort, DeleteUserAdapter>();

        services.AddScoped<ICreateUserUseCase, CreateCreateUserUseCaseImpl>();
        services.AddScoped<IListUserUseCase, ListUserUseCaseImpl>();
        services.AddScoped<IGetUserByIdUseCase, GetUserByIdUseCaseImpl>();
        services.AddScoped<IUpdateUserUseCase, UpdateUserUseCaseImpl>();
        services.AddScoped<IDeleteUserUseCase, DeleteUserUseCaseImpl>();
        services.AddScoped<ICreateUserBulkUseCase, CreateUserBulkUseCaseImpl>();
        services.AddScoped<UserCreator>();

        services.AddScoped<CreateUserHandler>();
        services.AddScoped<GetUsersHandler>();
        services.AddScoped<GetUserByIdHandler>();
        services.AddScoped<UpdateUserHandler>();
        services.AddScoped<DeleteUserHandler>();
        services.AddScoped<CreateUserBulkHandler>();
        services.AddScoped<UserMapper>();
        services.AddScoped<IValidator<CreateUserCommand>, CreateUserCommandValidator>();
        services.AddScoped<IValidator<GetUserByIdQuery>, GetUserByIdQueryValidator>();
        services.AddScoped<IValidator<UpdateUserCommand>, UpdateUserCommandValidator>();

        return services;
    }
}