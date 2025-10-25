using System;

class Rectangulo
{
    public double Base;
    public double Altura;

    public double CalcularArea()
    {
        return Base * Altura;
    }

    public double CalcularPerimetro()
    {
        return 2 * (Base + Altura);
    }

    public void MostrarDatos()
    {
        Console.WriteLine($"Área: {CalcularArea()}");
        Console.WriteLine($"Perímetro: {CalcularPerimetro()}");
    }
}

class Program
{
    static void Main()
    {
        Rectangulo r = new Rectangulo();
        r.Base = 2;
        r.Altura = 5;
        r.MostrarDatos();
    }
}
