using System;
using System.Threading;

class Saludo
{
    private readonly string nombre;

    public Saludo(string nombre)
    {
        this.nombre = nombre;
    }

    public void Run()
    {
        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"{nombre}: {i}");
            Thread.Sleep(100);
        }
    }
}

class Ej1
{
    static void Main()
    {
        Saludo a = new Saludo("Ana");
        Saludo b = new Saludo("Beto");

        //Se le pasa el método SIN paréntesis: el hilo lo ejecutará él.
        Thread hiloA = new Thread(a.Run);
        Thread hiloB = new Thread(b.Run);

        //Start() crea un camino de ejecución nuevo; Main sigue sin esperar.
        hiloA.Start();
        hiloB.Start();

        //Join() detiene a Main hasta que ese hilo termine.
        hiloA.Join();
        hiloB.Join();

        Console.WriteLine("Fin de Main");
    }
}