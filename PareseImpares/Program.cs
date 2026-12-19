using System;
using System.Threading;

class PareseImpares
{
    const int LIMITE = 10; // para la pregunta 2: prueba con 1000
    const int PAUSA = 100; // para la pregunta 2: prueba con 0 (o quita el Sleep)

    // Un único método para los dos hilos: solo cambia el número por el que empiezan.
    static void Escribir(int inicio)
    {
        for (int n = inicio; n <= LIMITE; n += 2)
        {
            Console.WriteLine($"{Thread.CurrentThread.Name}: {n}");
            Thread.Sleep(PAUSA);
        }
    }

    static void Main()
    {
        Thread pares = new Thread(() => Escribir(0));
        pares.Name = "pares";
        Thread impares = new Thread(() => Escribir(1));
        impares.Name = "impares";

        pares.Start();
        impares.Start();

        // Main espera a los dos antes de escribir "Fin"
        pares.Join();
        impares.Join();
        Console.WriteLine("Fin");
    }
}