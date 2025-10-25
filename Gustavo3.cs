using System;

class Estudiante
{
    public string Nombre;
    public double Nota1, Nota2, Nota3;

    public double CalcularPromedio()
    {
        return (Nota1 + Nota2 + Nota3) / 3;
    }

    public void MostrarDatos()
    {
        Console.WriteLine($"Nombre: {Nombre}");
        Console.WriteLine($"Promedio: {CalcularPromedio():0.00}");
    }
}

class Program
{
    static void Main()
    {
        Estudiante e = new Estudiante();
        e.Nombre = "Maria";
        e.Nota1 = 7;
        e.Nota2 = 8;
        e.Nota3 = 10;
        e.MostrarDatos();
    }
}
