using System;

class Calculadora
{
    public int Sumar(int a, int b) => a + b;

    public double Sumar(double a, double b) => a + b;

    public int Sumar(int a, int b, int c) => a + b + c;
}

class Program
{
    static void Main()
    {
        Calculadora calc = new Calculadora();
        Console.WriteLine(calc.Sumar(4, 6));
        Console.WriteLine(calc.Sumar(3.5, 4.7));
        Console.WriteLine(calc.Sumar(2, 3, 4));
    }
}
