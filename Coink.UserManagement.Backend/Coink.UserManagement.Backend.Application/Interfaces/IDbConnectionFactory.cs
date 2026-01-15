using System.Data;

namespace Coink.UserManagement.Backend.Application.Interfaces;

public interface IDbConnectionFactory
{
    IDbConnection Create();
}
