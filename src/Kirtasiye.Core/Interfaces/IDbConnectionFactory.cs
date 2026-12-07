using System.Data;

namespace Kirtasiye.Core.Interfaces;

public interface IDbConnectionFactory
{
    IDbConnection CreateOpenConnection();
}
