int capacidad = 5;
string[] agendaNombres = new string[capacidad];

for (int i = 0; i < agendaNombres.Length; i++)
{
    agendaNombres[i] = "";
}

string opcion;

do
{
    Console.WriteLine("\n--- AGENDA DE CONTACTOS ---");
    Console.WriteLine("1. Agregar contacto");
    Console.WriteLine("2. Mostrar contactos");
    Console.WriteLine("3. Buscar contacto por nombre");
    Console.WriteLine("4. Eliminar contacto");
    Console.WriteLine("5. Salir");
    Console.Write("Seleccione una opción: ");
    opcion = Console.ReadLine();
    Console.WriteLine();

    switch (opcion)
    {
        case "1":
            AgregarContacto(agendaNombres);
            break;
        case "2":
            MostrarContactos(agendaNombres);
            break;
        case "3":
            BuscarContacto(agendaNombres);
            break;
        case "4":
            EliminarContacto(agendaNombres);
            break;
        case "5":
            Console.WriteLine("Cerrando agenda...");
            break;
        default:
            Console.WriteLine("Opción inválida.");
            break;
    }

} while (opcion != "5");




void AgregarContacto(string[] agenda)
{

    int lugarLibre = -1;
    for (int i = 0; i < agenda.Length; i++)
    {
        if (agenda[i] == "")
        {
            lugarLibre = i;
            break;
        }
    }

    if (lugarLibre != -1)
    {
        Console.Write("Ingrese el nombre del nuevo contacto: ");
        agenda[lugarLibre] = Console.ReadLine();
        Console.WriteLine("¡Contacto guardado con éxito!");
    }
    else
    {
        Console.WriteLine("Error: La agenda está llena.");
    }
}

void MostrarContactos(string[] agenda)
{
    Console.WriteLine("--- LISTA DE CONTACTOS ---");
    bool hayContactos = false;

    for (int i = 0; i < agenda.Length; i++)
    {
        if (agenda[i] != "")
        {
            Console.WriteLine($"- Posición {i + 1}: {agenda[i]}");
            hayContactos = true;
        }
    }

    if (!hayContactos)
    {
        Console.WriteLine("La agenda está vacía.");
    }
}

void BuscarContacto(string[] agenda)
{
    Console.Write("Ingrese el nombre a buscar: ");
    string nombreBuscado = Console.ReadLine();
    bool encontrado = false;

    for (int i = 0; i < agenda.Length; i++)
    {
        if (agenda[i].Equals(nombreBuscado, StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine($"¡Encontrado! {nombreBuscado} está en la posición {i + 1}.");
            encontrado = true;
            break;
        }
    }

    if (!encontrado)
    {
        Console.WriteLine($"El contacto '{nombreBuscado}' no existe en la agenda.");
    }
}

void EliminarContacto(string[] agenda)
{
    Console.Write("Ingrese el nombre del contacto a eliminar: ");
    string nombreAEliminar = Console.ReadLine();
    bool eliminado = false;

    for (int i = 0; i < agenda.Length; i++)
    {
        if (agenda[i].Equals(nombreAEliminar, StringComparison.OrdinalIgnoreCase))
        {
            agenda[i] = "";
            Console.WriteLine($"¡El contacto '{nombreAEliminar}' fue eliminado!");
            eliminado = true;
            break;
        }
    }

    if (!eliminado)
    {
        Console.WriteLine("No se encontró ningún contacto con ese nombre.");
    }
}