
class Trabajador
{
    private BufferTransacciones buffer;
    private Banco banco;

    public Trabajador(BufferTransacciones buffer, Banco banco)
    {
        this.buffer = buffer;
        this.banco = banco;
    }

    public void Ejecutar()
    {
        while (true)
        {
            Transaccion? t = buffer.Extraer();

            if (t == null)
            {
                break;
            }

            banco.Transferir(t);
        }
    }
}
