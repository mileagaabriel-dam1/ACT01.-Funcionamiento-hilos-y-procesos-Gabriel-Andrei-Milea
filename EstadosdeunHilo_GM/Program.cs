using System;
using System.Threading;

class Ej4
{
    static void Main()
    {
        Thread t = new Thread(() => Thread.Sleep(500));


        Console.WriteLine(t.ThreadState);
        t.Start();
        Console.WriteLine(t.ThreadState);

       
        Thread.Sleep(100);
        Console.WriteLine(t.ThreadState); 

        t.Join();
        Console.WriteLine(t.ThreadState); 
        Console.WriteLine(t.IsAlive);     
    }
}