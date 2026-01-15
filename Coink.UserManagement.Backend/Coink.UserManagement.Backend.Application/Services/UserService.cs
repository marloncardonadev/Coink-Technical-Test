using Coink.UserManagement.Backend.Application.DTOs.Requests;
using Coink.UserManagement.Backend.Application.Interfaces;
using Coink.UserManagement.Backend.Domain.Entities;

namespace Coink.UserManagement.Backend.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _repository;

    public UserService(IUserRepository repository)
    {
        _repository = repository;
    }

    public async Task CreateUserAsync(CreateUserRequest request)
    {
        var user = new User(
            request.Name,
            request.Phone,
            request.Address,
            request.CountryId,
            request.DepartmentId,
            request.MunicipalityId
        );

        await _repository.CreateAsync(user);
    }
}
