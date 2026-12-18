using System.Data.SqlClient;

namespace DataAccessLayer
{
    /// <summary>Содержит общее SQL-соединение и текущую транзакцию репозиториев Dapper.</summary>
    public class DapperSession
    {
        /// <summary>Открытое соединение, которое закрывает DapperUnitOfWork.</summary>
        public SqlConnection Connection { get; private set; }
        /// <summary>Общая транзакция записи или null вне Execute.</summary>
        public SqlTransaction Transaction { get; internal set; }

        /// <summary>Создаёт сессию на заданном соединении.</summary>
        /// <param name="connection">Соединение с базой текущей работы.</param>
        public DapperSession(SqlConnection connection)
        {
            Connection = connection;
        }
    }
}
