double[] notas = new double[5];


IngresarNotas(notas);

double promedio = CalcularPromedio(notas);
Console.WriteLine($"\nPromedio general del curso: {promedio:F2}");

MostrarNotaMaximaYMinima(notas);

int aprobados = ContarAprobados(notas, 6.0);
Console.WriteLine($"Cantidad de alumnos aprobados: {aprobados}");

void IngresarNotas(double[] notasAlumnos)
{
    Console.WriteLine("--- INGRESO DE NOTAS ---");
    for (int i = 0; i < notasAlumnos.Length; i++)
    {
        Console.Write($"Ingrese la nota del alumno {i + 1}: ");
        notasAlumnos[i] = Convert.ToDouble(Console.ReadLine());
    }
}

double CalcularPromedio(double[] notasAlumnos)
{
    double suma = 0;
    for (int i = 0; i < notasAlumnos.Length; i++)
    {
        suma += notasAlumnos[i];
    }
    return suma / notasAlumnos.Length;
}

void MostrarNotaMaximaYMinima(double[] notasAlumnos)
{
    double max = notasAlumnos[0];
    double min = notasAlumnos[0];

    for (int i = 1; i < notasAlumnos.Length; i++)
    {
        if (notasAlumnos[i] > max)
        {
            max = notasAlumnos[i];
        }
        if (notasAlumnos[i] < min)
        {
            min = notasAlumnos[i];
        }
    }

    Console.WriteLine($"Nota más alta: {max}");
    Console.WriteLine($"Nota más baja: {min}");
}

int ContarAprobados(double[] notasAlumnos, double notaMinimaAprobacion)
{
    int contador = 0;
    for (int i = 0; i < notasAlumnos.Length; i++)
    {
        if (notasAlumnos[i] >= notaMinimaAprobacion)
        {
            contador++;
        }
    }
    return contador;
}