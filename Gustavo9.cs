using System;

class Producto
{
    private string nombre;
    private double precio;

    public string Nombre
    {
        get { return nombre; }
        set { nombre = value; }
    }

    public double Precio
    {
        get { return precio; }
        set
        {
            if (value >= 0)
                precio = value;
            else
                Console.WriteLine("El precio no puede ser negativo.");
        }
    }

    public void MostrarInfo()
    {
        Console.WriteLine($"Producto: {Nombre}, Precio: {Precio}");
    }
}

class Program
{
    static void Main()
    {
        Producto p = new Producto();
        p.Nombre = "Monitor";
        p.Precio = 1500;
        p.MostrarInfo();
    }
}
