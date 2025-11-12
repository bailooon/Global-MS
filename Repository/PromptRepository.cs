using Global_MS.Repository;
using MySqlConnector;

namespace Global_MS.Repository
{
    public class PromptRepository : IPromptRepository
    {
        private readonly MySqlConnection _connection;
        public PromptRepository(string connectionString)
        {
            _connection = new MySqlConnection(connectionString);
        }
    }
}