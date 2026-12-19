using System;
using System.Threading;

class Sumador
{
    private readonly int[] datos;
    private readonly int ini, fin; //ini entra, fin no, es el tramo
    public long Resultado { get; private set; }

    public Sumador(int[] datos, int ini, int fin)
    {
        this.datos = datos;
        this.ini = ini;
        this.fin = fin;
    }

    public void Run()
    {
        //cada objeto suma en su propio Resultado, así que no hace falta lock.
        for (int i = ini; i < fin; i++)
            Resultado += datos[i];
    }
}

class Ej3
{
    static void Main()
    {
        const int HILOS = 4;

        int[] datos = new int[1000];
        for (int i = 0; i < datos.Length; i++)
            datos[i] = i + 1;

        Sumador[] sumadores = new Sumador[HILOS];
        Thread[] hilos = new Thread[HILOS];
        int tramo = datos.Length / HILOS;

        for (int i = 0; i < HILOS; i++)
        {
            int ini = i * tramo;
            //el último llega hasta el final por si la división no es exacta
            int fin = (i == HILOS - 1) ? datos.Length : ini + tramo;

            sumadores[i] = new Sumador(datos, ini, fin);
            hilos[i] = new Thread(sumadores[i].Run);
            hilos[i].Start();
        }

        //el main espera a que acaben todos antes de leer los resultados
        foreach (Thread h in hilos)
            h.Join();

        long total = 0;
        foreach (Sumador s in sumadores)
            total += s.Resultado;

        Console.WriteLine($"Total: {total}");
    }
}