using Coink.UserManagement.Backend.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Npgsql;
using System.Data;

namespace Coink.UserManagement.Backend.Infrastructure.Data;

public class DbConnectionFactory : IDbConnectionFactory
{
    private readonly IConfiguration _configuration;

    public DbConnectionFactory(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public IDbConnection Create() => new NpgsqlConnection(_configuration.GetConnectionString("DefaultConnection"));
}
