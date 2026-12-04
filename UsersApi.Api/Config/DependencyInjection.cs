using FluentValidation;
using Microsoft.EntityFrameworkCore;
using UsersApi.Api.Filters;
using UsersApi.Api.Handlers.Address;
using UsersApi.Api.Handlers.Currencies;
using UsersApi.Api.Handlers.User;
using UsersApi.Api.Handlers.Users;
using UsersApi.Api.Mappers;
using UsersApi.Application.Addresses.Commands;
using UsersApi.Application.Addresses.Queries;
using UsersApi.Application.Currencies.Commands;
using UsersApi.Application.Ports;
using UsersApi.Application.Services;
using UsersApi.Application.UseCases.Addresses;
using UsersApi.Application.UseCases.Addresses.Impl;
using UsersApi.Application.UseCases.Currencies;
using UsersApi.Application.UseCases.Currencies.Impl;
using UsersApi.Application.UseCases.Impl;
using UsersApi.Application.UseCases.Users;
using UsersApi.Application.UseCases.Users.Impl;
using UsersApi.Application.Users.Commands;
using UsersApi.Application.Users.Queries;
using UsersApi.Infrastructure.Adapters.Out;
using UsersApi.Infrastructure.Persistence;
using UsersApi.Infrastructure.Repository;
using UsersApi.Infrastructure.Repository.Impl;

namespace UsersApi.Api.Config;

public static class DependencyInjection
{

    public static IServiceCollection AddApiKeyAuthentication(this IServiceCollection services)
    {
        services.AddScoped<ApikeyFilter>();
        return services;
    }
    
    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("DefaultConnection");

        services.AddDbContextFactory<AppDbContext>(options =>
            options.UseSqlite(connectionString));

        return services;
    }

    public static IServiceCollection AddUsersModule(
        this IServiceCollection services)
    {

        services.AddScoped<IUserRepository, UserRepositoryImpl>();

        services.AddScoped<IUserPersistencePort, UserPersistenceAdapter>();
        services.AddScoped<IUserListPort, UserListAdapter>();
        services.AddScoped<IPasswordHasherPort, PasswordHasherAdapter>();
        services.AddScoped<IGetUserByIdPort, GetUserByIdAdapter>();
        services.AddScoped<IUpdateUserPort, UpdateUserAdapter>();
        services.AddScoped<IDeleteUserPort, DeleteUserAdapter>();

        services.AddScoped<ICreateUserUseCase, CreateUserUseCaseImpl>();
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

    public static IServiceCollection AddAddressesModule(
        this IServiceCollection services)
    {
        
        services.AddScoped<CreateUserAddressHandler>();
        services.AddScoped<GetUserAddressHandler>();
        services.AddScoped<UpdateAddressHandler>();
        services.AddScoped<DeleteAddressHandler>();

        services.AddScoped<ICreateUserAddressUseCase, CreateUserAddressUseCaseImpl>();
        services.AddScoped<IGetUserAddressUseCase, GetUserAddressUseCaseImpl>();
        services.AddScoped<IUpdateUserAddressUseCase, UpdateUserAddressUseCaseImpl>();
        services.AddScoped<IDeleteAddressUseCase, DeleteAddressUseCaseImpl>();

        services.AddScoped<ICreateUserAddressPort, CreateUserAddressAdapter>();
        services.AddScoped<IGetUserAddressPort, GetUserAddressAdapter>();
        services.AddScoped<IUpdateAddressPort, UpdateUserAddressAdapter>();
        services.AddScoped<IDeleteAddressPort, DeleteAddressAdapter>();
        
        services.AddScoped<IAddressRepository, AddressRepositoryImpl>();
        
        services.AddScoped<IValidator<CreateUserAddressCommand>, CreateUserAddressCommandValidation>();
        services.AddScoped<IValidator<UpdateAddressCommand>, UpdateAddressCommandValidation>();
        
        services.AddScoped<AddressMapper>();

        return services;
    }

    public static IServiceCollection AddCurrenciesModule(
        this IServiceCollection services)
    {
        services.AddScoped<ICurrencyRepository, CurrencyRepositoryImpl>();

        services.AddScoped<IGetCurrenciesPort, GetCurrenciesAdapter>();
        services.AddScoped<ICreateCurrencyPort, CreateCurrencyAdapter>();
        services.AddScoped<ICurrencyExistsPort, CurrencyExistsAdapter>();
        
        services.AddScoped<IGetCurrenciesUseCase, GetCurrenciesUseCaseImpl>();
        services.AddScoped<ICreateCurrencyUseCase, CreateCurrencyUseCaseImpl>();
        services.AddScoped<IConvertCurrencyUseCase, ConvertCurrencyUseCaseImpl>();
        
        services.AddScoped<GetCurrenciesHandler>();
        services.AddScoped<CreateCurrencyHandler>();
        services.AddScoped<ConvertCurrencyHandler>();
        
        services.AddScoped<CurrencyMapper>();
        
        services.AddScoped<IValidator<CreateCurrencyCommand>, CreateCurrencyCommandValidation>();
        services.AddScoped<IValidator<ConvertCurrencyCommand>, ConvertCurrencyCommandValidation>();

        return services;
    }
}