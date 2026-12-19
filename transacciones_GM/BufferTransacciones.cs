
using System.Collections.Generic;
using System.Threading;

class BufferTransacciones
{
    private Queue<Transaccion?> cola = new Queue<Transaccion?>();
    private object cerrojo = new object();
    private const int CAPACIDAD = 10;

    public void Insertar(Transaccion? t)
    {
        lock (cerrojo)
        {
            while (cola.Count == CAPACIDAD)
            {
                Monitor.Wait(cerrojo);
            }

            cola.Enqueue(t);
            Monitor.PulseAll(cerrojo);
        }
    }

    public Transaccion? Extraer()
    {
        lock (cerrojo)
        {
            while (cola.Count == 0)
            {
                Monitor.Wait(cerrojo);
            }

            Transaccion? t = cola.Dequeue();
            Monitor.PulseAll(cerrojo);

            return t;
        }
    }
}
