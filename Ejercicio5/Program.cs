int capacidadBiblioteca = 10;
string[] biblioteca = new string[capacidadBiblioteca];

for (int i = 0; i < biblioteca.Length; i++)
{
    biblioteca[i] = "";
}

string opcion;

do
{
    Console.WriteLine("\n--- SISTEMA DE BIBLIOTECA ---");
    Console.WriteLine("1. Registrar libro");
    Console.WriteLine("2. Buscar libro por título");
    Console.WriteLine("3. Mostrar catálogo");
    Console.WriteLine("4. Contar cantidad total de libros");
    Console.WriteLine("5. Salir");
    Console.Write("Seleccione una opción: ");
    opcion = Console.ReadLine();
    Console.WriteLine();

    switch (opcion)
    {
        case "1":
            RegistrarLibro(biblioteca);
            break;
        case "2":
            BuscarLibro(biblioteca);
            break;
        case "3":
            MostrarCatálogo(biblioteca);
            break;
        case "4":
            int totalLibros = ContarLibros(biblioteca);
            Console.WriteLine($"Cantidad total de libros en la biblioteca: {totalLibros}");
            break;
        case "5":
            Console.WriteLine("Saliendo del sistema de biblioteca...");
            break;
        default:
            Console.WriteLine("Opción no válida.");
            break;
    }

} while (opcion != "5");
void RegistrarLibro(string[] libros)
{
    int espacioLibre = -1;

    for (int i = 0; i < libros.Length; i++)
    {
        if (libros[i] == "")
        {
            espacioLibre = i;
            break;
        }
    }

    if (espacioLibre != -1)
    {
        Console.Write("Ingrese el título del libro a registrar: ");
        libros[espacioLibre] = Console.ReadLine();
        Console.WriteLine("¡Libro registrado con éxito!");
    }
    else
    {
        Console.WriteLine("La biblioteca está llena. No se pueden agregar más libros.");
    }
}

void BuscarLibro(string[] libros)
{
    Console.Write("Ingrese el título del libro que busca: ");
    string libroBuscado = Console.ReadLine();
    bool encontrado = false;

    for (int i = 0; i < libros.Length; i++)
    {
        if (libros[i].Equals(libroBuscado, StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine($"¡Libro encontrado! '{libros[i]}' está disponible en el estante {i + 1}.");
            encontrado = true;
            break;
        }
    }

    if (!encontrado)
    {
        Console.WriteLine($"El libro '{libroBuscado}' no se encuentra en la biblioteca.");
    }
}

void MostrarCatálogo(string[] libros)
{
    Console.WriteLine("--- CATÁLOGO DE LIBROS ---");
    bool bibliotecaTieneContenido = false;

    for (int i = 0; i < libros.Length; i++)
    {
        if (libros[i] != "")
        {
            Console.WriteLine($"- Estante {i + 1}: {libros[i]}");
            bibliotecaTieneContenido = true;
        }
    }

    if (!bibliotecaTieneContenido)
    {
        Console.WriteLine("La biblioteca no tiene libros registrados todavía.");
    }
}

int ContarLibros(string[] libros)
{
    int contador = 0;

    for (int i = 0; i < libros.Length; i++)
    {
        if (libros[i] != "")
        {
            contador++;
        }
    }

    return contador;
}