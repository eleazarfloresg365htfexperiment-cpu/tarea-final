using MySqlConnector;

public class Database
{
    private readonly string connectionString;

    public Database()
    {
        connectionString = "Server=localhost;Database=mantenimiento_alumnos;User ID=root;Password=;";
    }

    public MySqlConnection GetConnection()
    {
        return new MySqlConnection(connectionString);
    }
}