using System.Data;

namespace Bookea.Infrastructure.Data;

public abstract class BaseRepository
{
    protected readonly IDbConnectionFactory _factory;

    protected BaseRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    protected IDbConnection OpenConnection() => _factory.CreateConnection();
}
