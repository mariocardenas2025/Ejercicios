using System;

class Persona
{
    public string Nombre;
    public int Edad;
    public string Ciudad;

    public void Saludar()
    {
        Console.WriteLine($"Hola, mi nombre es {Nombre} y tengo {Edad} años.");
    }
}

// Ejemplo de uso
class Program
{
    static void Main()
    {
        Persona p1 = new Persona();
        p1.Nombre = "Gustavo";
        p1.Edad = 16;
        p1.Ciudad = "Barcelona";
        p1.Saludar();
    }
}
