using Coink.UserManagement.Backend.Domain.Entities;

namespace Coink.UserManagement.Backend.Application.Interfaces;

public interface IUserRepository
{
    Task CreateAsync(User user);
}
