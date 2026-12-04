using System.Collections.Concurrent;
using FluentValidation;
using UsersApi.Application.Services;
using UsersApi.Application.UseCases.Users;
using UsersApi.Application.Users.Commands;
using UsersApi.Domain.Entities;

namespace UsersApi.Application.UseCases.Impl;

public class CreateUserBulkUseCaseImpl : ICreateUserBulkUseCase
{
    private readonly UserCreator _userCreator;
    private readonly IValidator<CreateUserCommand> _validator;
    
    public CreateUserBulkUseCaseImpl(UserCreator userCreator, IValidator<CreateUserCommand> validator)
    {
        _userCreator = userCreator;
        _validator = validator;
    }

    
    public async Task<BulkCreateUsersResult> CreateUsersBulk(
        CreateUserBulkCommand command)
    {
        var result = new BulkCreateUsersResult
        {
            Total = command.Users.Count
        };

        var validUsers = await ValidateUsersAsync(command.Users, result);

        var failures = await CreateUsersAsync(validUsers);

        UpdateResult(result, validUsers.Count, failures);

        return result;
    }
    
    private async Task<List<CreateUserCommand>> ValidateUsersAsync(
        List<CreateUserCommand> users,
        BulkCreateUsersResult result)
    {
        var validUsers = new List<CreateUserCommand>();

        foreach (var user in users)
        {
            var validationResult = await _validator.ValidateAsync(user);

            if (validationResult.IsValid)
            {
                validUsers.Add(user);
            }
            else
            {
                result.Failures.Add(new BulkCreateUserFailure
                {
                    Email = user.Email,
                    Reason = validationResult.Errors.FirstOrDefault()?.ErrorMessage
                             ?? "Error de validación."
                });
            }
        }

        return validUsers;
    }
    
    private async Task<ConcurrentBag<BulkCreateUserFailure>> CreateUsersAsync(
        List<CreateUserCommand> users)
    {
        var failures = new ConcurrentBag<BulkCreateUserFailure>();

        var tasks = users.Select(user => CreateUserAsync(user, failures));

        await Task.WhenAll(tasks);

        return failures;
    }
    
    private async Task CreateUserAsync(
        CreateUserCommand user,
        ConcurrentBag<BulkCreateUserFailure> failures)
    {
        try
        {
            await _userCreator.CreateAsync(user);
        }
        catch (Exception e)
        {
            failures.Add(new BulkCreateUserFailure
            {
                Email = user.Email,
                Reason = e.InnerException?.Message ?? e.Message
            });
        }
    }
    
    private void UpdateResult(
        BulkCreateUsersResult result,
        int validUsersCount,
        ConcurrentBag<BulkCreateUserFailure> failures)
    {
        result.Successful = validUsersCount - failures.Count;
        result.Failures.AddRange(failures);
        result.Failed = result.Failures.Count;
    }
    
}