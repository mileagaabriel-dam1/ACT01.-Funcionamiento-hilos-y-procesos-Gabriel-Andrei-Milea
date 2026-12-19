
class CuentaBancaria
{
    private int saldo;
    private object cerrojo = new object();

    public CuentaBancaria(int inicial)
    {
        saldo = inicial;
    }

    public void Ingreso(int cantidad)
    {
        lock (cerrojo)
        {
            saldo += cantidad;
        }
    }

    public bool Reintegro(int cantidad)
    {
        lock (cerrojo)
        {
            if (saldo < cantidad)
            {
                return false;
            }

            saldo -= cantidad;
            return true;
        }
    }

    public int Saldo
    {
        get
        {
            lock (cerrojo)
            {
                return saldo;
            }
        }
    }
}
