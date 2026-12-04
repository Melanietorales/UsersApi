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

    public async Task<BulkCreateUsersResult> CreateUsersBulk(CreateUserBulkCommand command)
    {
        var validUsers = new List<CreateUserCommand>();
        var result = new BulkCreateUsersResult
        {
            Total = command.Users.Count
        };

        foreach (var user in command.Users)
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

        var failures = new ConcurrentBag<BulkCreateUserFailure>();

        var tasks = validUsers.Select(async user =>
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
                    Reason = e.Message
                });
            }
        });

        await Task.WhenAll(tasks);

        result.Successful = validUsers.Count - failures.Count;
        result.Failures.AddRange(failures);
        result.Failed = result.Failures.Count;

        return result;
    }
    
}