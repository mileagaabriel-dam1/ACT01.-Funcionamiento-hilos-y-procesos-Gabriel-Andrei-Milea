class Contador
{
    public int Valor; //tiene que ser un campo, no una propiedad

    public void Incrementar()
    {
        //Lee, suma y escribe en una sola operación indivisible
        Interlocked.Increment(ref Valor);
    }
}