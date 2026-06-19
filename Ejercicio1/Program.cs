
double saldo = 0;
bool salir = false;

while (!salir)
{
    Console.WriteLine("\n--- CAJERO AUTOMÁTICO ---");
    Console.WriteLine("1. Consultar saldo");
    Console.WriteLine("2. Depositar dinero");
    Console.WriteLine("3. Extraer dinero");
    Console.WriteLine("4. Salir");
    Console.Write("Seleccione una opción: ");

    string opcion = Console.ReadLine();

    switch (opcion)
    {
        case "1":
            ConsultarSaldo(saldo);
            break;
        case "2":
            Depositar(ref saldo);
            break;
        case "3":
            Extraer(ref saldo);
            break;
        case "4":
            Console.WriteLine("Gracias por usar el cajero. ¡Hasta luego!");
            salir = true;
            break;
        default:
            Console.WriteLine("Opción no válida. Intente de nuevo.");
            break;
    }
}
    

    static void ConsultarSaldo(double saldoActual)
{
    Console.WriteLine($"Su saldo actual es: ${saldoActual}");
}

static void Depositar(ref double saldoActual)
{
    Console.Write("Ingrese el monto a depositar: $");
    double monto = Convert.ToDouble(Console.ReadLine());

    if (monto > 0)
    {
        saldoActual += monto; // Modifica el saldo original gracias al 'ref'
        Console.WriteLine($"Depósito exitoso. Nuevo saldo: ${saldoActual}");
    }
    else
    {
        Console.WriteLine("El monto debe ser mayor a cero.");
    }
}

static void Extraer(ref double saldoActual)
{
    Console.Write("Ingrese el monto a extraer: $");
    double monto = Convert.ToDouble(Console.ReadLine());

    if (monto > 0)
    {
        if (monto <= saldoActual)
        {
            saldoActual -= monto;
            Console.WriteLine($"Extracción exitosa. Retire su dinero. Nuevo saldo: ${saldoActual}");
        }
        else
        {
            Console.WriteLine("Error: Saldo insuficiente.");
        }
    }
    else
    {
        Console.WriteLine("El monto debe ser mayor a cero.");
    }
}