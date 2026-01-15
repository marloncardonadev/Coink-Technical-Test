using Coink.UserManagement.Backend.Application.Interfaces;
using Coink.UserManagement.Backend.Domain.Entities;
using Dapper;
using System.Data;

namespace Coink.UserManagement.Backend.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public UserRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task CreateAsync(User user)
    {
        using IDbConnection connection = _connectionFactory.Create();

        await connection.ExecuteAsync(
            "sp_create_user",
            new
            {
                p_name = user.Name,
                p_phone = user.Phone,
                p_address = user.Address,
                p_country_id = user.CountryId,
                p_department_id = user.DepartmentId,
                p_municipality_id = user.MunicipalityId
            },
            commandType: CommandType.StoredProcedure
        );
    }
}
