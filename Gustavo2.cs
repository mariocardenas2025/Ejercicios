using System;

class Circulo
{
    public double Radio;

    public double CalcularArea()
    {
        return Math.PI * Radio * Radio;
    }

    public double CalcularPerimetro()
    {
        return 2 * Math.PI * Radio;
    }
}

class Program
{
    static void Main()
    {
        Circulo c = new Circulo();
        c.Radio = 6;
        Console.WriteLine($"Área: {c.CalcularArea()}");
        Console.WriteLine($"Perímetro: {c.CalcularPerimetro()}");
    }
}
