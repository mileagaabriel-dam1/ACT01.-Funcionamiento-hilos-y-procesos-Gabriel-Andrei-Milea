
using System;
using System.Threading;

class Lector
{
    private BufferTransacciones buffer;
    private int trabajadores;

    public Lector(BufferTransacciones buffer, int trabajadores)
    {
        this.buffer = buffer;
        this.trabajadores = trabajadores;
    }

    public void Ejecutar()
    {
        Random random = new Random();

        for (int i = 0; i < 200; i++)
        {
            int origen = random.Next(0, 5);
            int destino;

            do
            {
                destino = random.Next(0, 5);
            }
            while (destino == origen);

            int cantidad = random.Next(1, 601);

            Transaccion t = new Transaccion(
                origen,
                destino,
                cantidad
            );

            buffer.Insertar(t);
        }

        // Avisar a todos los trabajadores de que han terminado las transferencias
        for (int i = 0; i < trabajadores; i++)
        {
            buffer.Insertar(null);
        }
    }
}
