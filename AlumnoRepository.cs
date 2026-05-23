using MySqlConnector;


public class AlumnoRepository
{
    private readonly Database database;

    public AlumnoRepository()
    {
        database = new Database();
    }

    public void CrearAlumno(Alumno alumno)
    {
        using var connection = database.GetConnection();
        connection.Open();

        string query = @"
            INSERT INTO alumnos (nombres, apellidos, carnet, edad, correo)
            VALUES (@nombres, @apellidos, @carnet, @edad, @correo);
        ";

        using var command = new MySqlCommand(query, connection);

        command.Parameters.AddWithValue("@nombres", alumno.Nombres);
        command.Parameters.AddWithValue("@apellidos", alumno.Apellidos);
        command.Parameters.AddWithValue("@carnet", alumno.Carnet);
        command.Parameters.AddWithValue("@edad", alumno.Edad);
        command.Parameters.AddWithValue("@correo", alumno.Correo);

        command.ExecuteNonQuery();

        Console.WriteLine("Alumno creado correctamente.");
    }

    public void ListarAlumnos()
    {
        using var connection = database.GetConnection();
        connection.Open();

        string query = "SELECT id, nombres, apellidos, carnet, edad, correo FROM alumnos;";

        using var command = new MySqlCommand(query, connection);
        using var reader = command.ExecuteReader();

        Console.WriteLine("\n===== LISTA DE ALUMNOS =====");

        if (!reader.HasRows)
        {
            Console.WriteLine("No hay alumnos registrados.");
            return;
        }

        while (reader.Read())
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"ID: {reader.GetInt32("id")}");
            Console.WriteLine($"Nombres: {reader.GetString("nombres")}");
            Console.WriteLine($"Apellidos: {reader.GetString("apellidos")}");
            Console.WriteLine($"Carnet: {reader.GetString("carnet")}");
            Console.WriteLine($"Edad: {reader.GetInt32("edad")}");
            Console.WriteLine($"Correo: {reader.GetString("correo")}");
        }
    }

    public void ActualizarAlumno(Alumno alumno)
    {
        using var connection = database.GetConnection();
        connection.Open();

        string query = @"
            UPDATE alumnos
            SET nombres = @nombres,
                apellidos = @apellidos,
                carnet = @carnet,
                edad = @edad,
                correo = @correo
            WHERE id = @id;
        ";

        using var command = new MySqlCommand(query, connection);

        command.Parameters.AddWithValue("@id", alumno.Id);
        command.Parameters.AddWithValue("@nombres", alumno.Nombres);
        command.Parameters.AddWithValue("@apellidos", alumno.Apellidos);
        command.Parameters.AddWithValue("@carnet", alumno.Carnet);
        command.Parameters.AddWithValue("@edad", alumno.Edad);
        command.Parameters.AddWithValue("@correo", alumno.Correo);

        int filasAfectadas = command.ExecuteNonQuery();

        if (filasAfectadas > 0)
            Console.WriteLine("Alumno actualizado correctamente.");
        else
            Console.WriteLine("No se encontró un alumno con ese ID.");
    }

    public void EliminarAlumno(int id)
    {
        using var connection = database.GetConnection();
        connection.Open();

        string query = "DELETE FROM alumnos WHERE id = @id;";

        using var command = new MySqlCommand(query, connection);
        command.Parameters.AddWithValue("@id", id);

        int filasAfectadas = command.ExecuteNonQuery();

        if (filasAfectadas > 0)
            Console.WriteLine("Alumno eliminado correctamente.");
        else
            Console.WriteLine("No se encontró un alumno con ese ID.");
    }
}