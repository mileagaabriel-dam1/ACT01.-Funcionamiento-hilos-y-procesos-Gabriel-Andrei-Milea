class Contador
{
    public int Valor;
    private readonly object cerrojo = new object();

    public void Incrementar()
    {
        //Solo un hilo a la vez puede estar dentro del lock.
        lock (cerrojo)
        {
            Valor++;
        }
    }
}