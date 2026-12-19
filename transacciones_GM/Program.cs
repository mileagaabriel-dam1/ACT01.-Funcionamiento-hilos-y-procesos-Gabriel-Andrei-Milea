
using System;
using System.Threading;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== EJERCICIO 9: TRANSACCIONES BANCARIAS ===\n");

        Banco banco = new Banco();

        BufferTransacciones buffer = new BufferTransacciones();

        int numeroTrabajadores = 3;

        Lector lector = new Lector(buffer, numeroTrabajadores);

        Thread hiloLector = new Thread(lector.Ejecutar);

        Thread[] trabajadores = new Thread[numeroTrabajadores];

        for (int i = 0; i < numeroTrabajadores; i++)
        {
            Trabajador trabajador = new Trabajador(buffer, banco);

            trabajadores[i] = new Thread(trabajador.Ejecutar);
        }

        //Iniciar trabajadores
        foreach (Thread t in trabajadores)
        {
            t.Start();
        }

        //Iniciar lector
        hiloLector.Start();

        //Esperar al lector
        hiloLector.Join();

        //Esperar a los trabajadores
        foreach (Thread t in trabajadores)
        {
            t.Join();
        }

        //Mostrar saldos
        Console.WriteLine("=== SALDOS FINALES ===");

        int total = 0;

        for (int i = 0; i < 5; i++)
        {
            int saldo = banco.ObtenerSaldo(i);

            Console.WriteLine("Cuenta " + (i + 1) + ": " + saldo + " euros");

            total += saldo;
        }

        Console.WriteLine("\n=== RESULTADOS ===");

        Console.WriteLine("Transferencias aplicadas: " + banco.Aplicadas);
        Console.WriteLine("Transferencias rechazadas: " + banco.Rechazadas);

        Console.WriteLine("Total de transferencias: " +
            (banco.Aplicadas + banco.Rechazadas));

        Console.WriteLine("Saldo total: " + total + " euros");

        Console.WriteLine("\n=== COMPROBACIONES ===");

        Console.WriteLine("¿Saldo total igual a 5000? " + (total == 5000));

        Console.WriteLine("¿Se han procesado 200 transferencias? " +
            (banco.Aplicadas + banco.Rechazadas == 200));
    }
}
