
using System;
using System.Threading;

// EJERCICIO 8 - CAZA DE ERRORES

class Program
{
    static void Main()
    {
        Console.WriteLine("=== EJERCICIO 8: CAZA DE ERRORES ===\n");

        Console.WriteLine("--- Apartado A ---");
        ErrorA.Ejecutar();

        Console.WriteLine("\n--- Apartado B ---");
        ErrorB.Ejecutar();

        Console.WriteLine("\n--- Apartado C ---");
        ErrorC.Ejecutar();

        Console.WriteLine("\n--- Apartado D ---");
        ErrorD.Ejecutar();

        Console.WriteLine("\n--- Apartado E ---");
        ErrorE.Ejecutar();

        Console.WriteLine("\nTodos los apartados han terminado.");
    }
}

// APARTADO A: Start() en lugar de Run()
class ErrorA
{
    public static void Ejecutar()
    {
        Thread uno = new Thread(() =>
        {
            Console.WriteLine("Hilo 1: Jamaica");
        });

        Thread dos = new Thread(() =>
        {
            Console.WriteLine("Hilo 2: Fiji");
        });

        uno.Start();
        dos.Start();

        uno.Join();
        dos.Join();

        Console.WriteLine("Los dos hilos han terminado.");
    }
}

// APARTADO B: Esperar al hilo antes de consultar el resultado
class Sumador
{
    private int[] datos;
    private int inicio;
    private int fin;

    public long Resultado;

    public Sumador(int[] datos, int inicio, int fin)
    {
        this.datos = datos;
        this.inicio = inicio;
        this.fin = fin;
    }

    public void Ejecutar()
    {
        for (int i = inicio; i < fin; i++)
        {
            Resultado += datos[i];
        }
    }
}

class ErrorB
{
    public static void Ejecutar()
    {
        int[] numeros = new int[5000000];

        for (int i = 0; i < numeros.Length; i++)
        {
            numeros[i] = 1;
        }

        Sumador s = new Sumador(numeros, 0, numeros.Length);

        Thread t = new Thread(s.Ejecutar);

        t.Start();
        t.Join();

        Console.WriteLine("Resultado de la suma: " + s.Resultado);
    }
}

// APARTADO C: Utilizar while en lugar de if
class Cuenta
{
    private int saldo = 0;
    private object cerrojo = new object();

    // Constructor corregido
    public Cuenta(int inicial)
    {
        saldo = inicial;
    }

    public void Retirar(int cantidad)
    {
        lock (cerrojo)
        {
            while (saldo < cantidad)
            {
                Monitor.Wait(cerrojo);
            }

            saldo -= cantidad;
            Console.WriteLine("Retirada: " + cantidad);
        }
    }

    public void Ingresar(int cantidad)
    {
        lock (cerrojo)
        {
            saldo += cantidad;
            Console.WriteLine("Ingreso: " + cantidad);

            Monitor.PulseAll(cerrojo);
        }
    }
}

class ErrorC
{
    public static void Ejecutar()
    {
        Cuenta cuenta = new Cuenta(0);

        Thread retirar = new Thread(() =>
        {
            cuenta.Retirar(50);
        });

        retirar.Start();

        Thread.Sleep(200);

        cuenta.Ingresar(50);

        retirar.Join();

        Console.WriteLine("Operación terminada.");
    }
}

// APARTADO D: PulseAll dentro de lock
class Estado
{
    private object cerrojo = new object();
    private bool listo = false;

    public void Esperar()
    {
        lock (cerrojo)
        {
            while (!listo)
            {
                Monitor.Wait(cerrojo);
            }

            Console.WriteLine("El hilo ha sido avisado.");
        }
    }

    public void Avisar()
    {
        lock (cerrojo)
        {
            listo = true;
            Monitor.PulseAll(cerrojo);
        }
    }
}

class ErrorD
{
    public static void Ejecutar()
    {
        Estado estado = new Estado();

        Thread hilo = new Thread(estado.Esperar);

        hilo.Start();

        Thread.Sleep(200);

        estado.Avisar();

        hilo.Join();

        Console.WriteLine("Aviso enviado correctamente.");
    }
}

// APARTADO E: Utilizar un objeto de bloqueo compartido
class Contador
{
    private int valor = 0;
    private readonly object cerrojo = new object();

    public void Incrementar()
    {
        lock (cerrojo)
        {
            valor++;
        }
    }

    public int Valor
    {
        get
        {
            lock (cerrojo)
            {
                return valor;
            }
        }
    }
}

class ErrorE
{
    public static void Ejecutar()
    {
        Contador contador = new Contador();

        Thread uno = new Thread(() =>
        {
            for (int i = 0; i < 100000; i++)
            {
                contador.Incrementar();
            }
        });

        Thread dos = new Thread(() =>
        {
            for (int i = 0; i < 100000; i++)
            {
                contador.Incrementar();
            }
        });

        uno.Start();
        dos.Start();

        uno.Join();
        dos.Join();

        Console.WriteLine("Valor final del contador: " + contador.Valor);
    }
}
