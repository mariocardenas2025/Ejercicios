using System;

class CuentaBancaria
{
    public string Titular;
    private double saldo;

    public CuentaBancaria(string titular, double saldoInicial)
    {
        Titular = titular;
        saldo = saldoInicial;
    }

    public void Depositar(double cantidad)
    {
        if (cantidad > 0)
            saldo += cantidad;
    }

    public void Retirar(double cantidad)
    {
        if (cantidad > 0 && cantidad <= saldo)
            saldo -= cantidad;
        else
            Console.WriteLine("Fondos insuficientes o cantidad inválida.");
    }

    public void MostrarSaldo()
    {
        Console.WriteLine($"Titular: {Titular}, Saldo: {saldo}");
    }
}

class Program
{
    static void Main()
    {
        CuentaBancaria cuenta = new CuentaBancaria("Gustavo", 2000);
        cuenta.Depositar(700);
        cuenta.Retirar(100);
        cuenta.MostrarSaldo();
    }
}
