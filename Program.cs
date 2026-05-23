AlumnoRepository repository = new AlumnoRepository();

int opcion;

do
{
    Console.Clear();
    Console.WriteLine("=================================");
    Console.WriteLine("   MANTENIMIENTO DE ALUMNOS");
    Console.WriteLine("=================================");
    Console.WriteLine("1. Crear alumno");
    Console.WriteLine("2. Listar alumnos");
    Console.WriteLine("3. Actualizar alumno");
    Console.WriteLine("4. Eliminar alumno");
    Console.WriteLine("5. Salir");
    Console.Write("Seleccione una opción: ");

    bool esNumero = int.TryParse(Console.ReadLine(), out opcion);

    if (!esNumero)
    {
        Console.WriteLine("Debe ingresar un número válido.");
        Pausar();
        continue;
    }

    switch (opcion)
    {
        case 1:
            CrearAlumno(repository);
            break;

        case 2:
            repository.ListarAlumnos();
            Pausar();
            break;

        case 3:
            ActualizarAlumno(repository);
            break;

        case 4:
            EliminarAlumno(repository);
            break;

        case 5:
            Console.WriteLine("Saliendo del sistema...");
            break;

        default:
            Console.WriteLine("Opción no válida.");
            Pausar();
            break;
    }

} while (opcion != 5);


static void CrearAlumno(AlumnoRepository repository)
{
    Console.Clear();
    Console.WriteLine("===== CREAR ALUMNO =====");

    Alumno alumno = new Alumno();

    Console.Write("Nombres: ");
    alumno.Nombres = Console.ReadLine() ?? "";

    Console.Write("Apellidos: ");
    alumno.Apellidos = Console.ReadLine() ?? "";

    Console.Write("Carnet: ");
    alumno.Carnet = Console.ReadLine() ?? "";

    Console.Write("Edad: ");
    alumno.Edad = LeerEntero();

    Console.Write("Correo: ");
    alumno.Correo = Console.ReadLine() ?? "";

    repository.CrearAlumno(alumno);

    Pausar();
}

static void ActualizarAlumno(AlumnoRepository repository)
{
    Console.Clear();
    Console.WriteLine("===== ACTUALIZAR ALUMNO =====");

    Alumno alumno = new Alumno();

    Console.Write("Ingrese el ID del alumno a actualizar: ");
    alumno.Id = LeerEntero();

    Console.Write("Nuevos nombres: ");
    alumno.Nombres = Console.ReadLine() ?? "";

    Console.Write("Nuevos apellidos: ");
    alumno.Apellidos = Console.ReadLine() ?? "";

    Console.Write("Nuevo carnet: ");
    alumno.Carnet = Console.ReadLine() ?? "";

    Console.Write("Nueva edad: ");
    alumno.Edad = LeerEntero();

    Console.Write("Nuevo correo: ");
    alumno.Correo = Console.ReadLine() ?? "";

    repository.ActualizarAlumno(alumno);

    Pausar();
}

static void EliminarAlumno(AlumnoRepository repository)
{
    Console.Clear();
    Console.WriteLine("===== ELIMINAR ALUMNO =====");

    Console.Write("Ingrese el ID del alumno a eliminar: ");
    int id = LeerEntero();

    repository.EliminarAlumno(id);

    Pausar();
}

static int LeerEntero()
{
    int numero;

    while (!int.TryParse(Console.ReadLine(), out numero))
    {
        Console.Write("Ingrese un número válido: ");
    }

    return numero;
}

static void Pausar()
{
    Console.WriteLine("\nPresione una tecla para continuar...");
    Console.ReadKey();
}