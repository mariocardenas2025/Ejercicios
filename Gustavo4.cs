using System;

class Empleado
{
    public string Nombre;
    public double Salario;

    public Empleado(string nombre, double salario)
    {
        Nombre = nombre;
        Salario = salario;
    }
}

class Gerente : Empleado
{
    public double Bono;

    public Gerente(string nombre, double salario, double bono)
        : base(nombre, salario)
    {
        Bono = bono;
    }

    public double CalcularSalarioTotal()
    {
        return Salario + Bono;
    }
}

class Program
{
    static void Main()
    {
        Gerente g = new Gerente("Pepa", 1000, 700);
        Console.WriteLine($"El salario total de {g.Nombre} es: {g.CalcularSalarioTotal()}");
    }
}
