
using System;
using System.Threading;

class Cuenta
{
    private int saldo;
    private object bloqueo = new object();

    public Cuenta(int inicial)
    {
        saldo = inicial;
    }

    public int Saldo
    {
        get
        {
            lock (bloqueo)
            {
                return saldo;
            }
        }
    }

    public void Ingresar(int cantidad)
    {
        lock (bloqueo)
        {
            saldo += cantidad;

            Console.WriteLine("Ingreso de " + cantidad +
                              " euros. Saldo: " + saldo);

            Monitor.PulseAll(bloqueo);
        }
    }

    public void Retirar(int cantidad)
    {
        lock (bloqueo)
        {
            while (saldo < cantidad)
            {
                Console.WriteLine("No hay saldo suficiente. Esperando...");
                Monitor.Wait(bloqueo);
            }

            saldo -= cantidad;

            Console.WriteLine("Retirada de " + cantidad +
                              " euros. Saldo: " + saldo);
        }
    }
}

class Ej6
{
    static void Main()
    {
        Cuenta c = new Cuenta(0);

        Thread ret = new Thread(() =>
        {
            c.Retirar(50);
        });

        Thread ing = new Thread(() =>
        {
            for (int i = 0; i < 5; i++)
            {
                Thread.Sleep(100);
                c.Ingresar(10);
            }
        });

        ret.Start();
        ing.Start();

        ret.Join();
        ing.Join();

        Console.WriteLine("Saldo final: " + c.Saldo);
    }
}
