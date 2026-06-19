int cantidadProductos = 3;

string[] nombresProductos = new string[cantidadProductos];
double[] preciosProductos = new double[cantidadProductos];

RegistrarVentas(nombresProductos, preciosProductos);

double total = CalcularTotal(preciosProductos);
Console.WriteLine($"\nTotal bruto de ventas: ${total}");

double montoMinimoDescuento = 10000.0;
double porcentajeDescuento = 10.0;
double totalFinal = AplicarDescuento(total, montoMinimoDescuento, porcentajeDescuento);

MostrarProductoMasCaro(nombresProductos, preciosProductos);

void RegistrarVentas(string[] nombres, double[] precios)
{
    Console.WriteLine("--- REGISTRO DE VENTAS ---");
    for (int i = 0; i < nombres.Length; i++)
    {
        Console.Write($"Ingrese el nombre del producto {i + 1}: ");
        nombres[i] = Console.ReadLine();

        Console.Write($"Ingrese el precio de {nombres[i]}: $");
        precios[i] = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine();
    }
}

double CalcularTotal(double[] precios)
{
    double suma = 0;
    for (int i = 0; i < precios.Length; i++)
    {
        suma += precios[i];
    }
    return suma;
}

double AplicarDescuento(double totalActual, double limite, double porcentaje)
{
    if (totalActual > limite)
    {
        double descuento = totalActual * (porcentaje / 100);
        double totalConDescuento = totalActual - descuento;
        Console.WriteLine($"¡Se aplicó un descuento del {porcentaje}% por superar los ${limite}!");
        Console.WriteLine($"Total con descuento: ${totalConDescuento}");
        return totalConDescuento;
    }
    else
    {
        Console.WriteLine("No se aplicó descuento (no superó el monto mínimo).");
        return totalActual;
    }
}

void MostrarProductoMasCaro(string[] nombres, double[] precios)
{
    double precioMaximo = precios[0];
    int indiceMasCaro = 0;

    for (int i = 1; i < precios.Length; i++)
    {
        if (precios[i] > precioMaximo)
        {
            precioMaximo = precios[i];
            indiceMasCaro = i; 
        }
    }

    Console.WriteLine($"\nEl producto más caro es: {nombres[indiceMasCaro]} con un precio de ${precios[indiceMasCaro]}");
}