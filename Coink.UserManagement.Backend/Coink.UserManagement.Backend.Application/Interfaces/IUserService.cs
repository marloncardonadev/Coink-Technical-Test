using Coink.UserManagement.Backend.Application.DTOs.Requests;

namespace Coink.UserManagement.Backend.Application.Interfaces;

public interface IUserService
{
    Task CreateUserAsync(CreateUserRequest request);
}
