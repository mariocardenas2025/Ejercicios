using System;

class Vehiculo
{
    public string Marca;
    public string Modelo;
}

class Auto : Vehiculo
{
    public void Acelerar()
    {
        Console.WriteLine($"El auto {Marca} está acelerando.");
    }
}

class Program
{
    static void Main()
    {
        Auto a = new Auto();
        a.Marca = "Chevrolet";
        a.Modelo = "Camaro";
        a.Acelerar();
    }
}
