
class Banco
{
    private CuentaBancaria[] cuentas;
    private object cerrojo = new object();

    private int aplicadas = 0;
    private int rechazadas = 0;

    public Banco()
    {
        cuentas = new CuentaBancaria[5];

        for (int i = 0; i < cuentas.Length; i++)
        {
            cuentas[i] = new CuentaBancaria(1000);
        }
    }

    public void Transferir(Transaccion t)
    {
        lock (cerrojo)
        {
            CuentaBancaria origen = cuentas[t.Origen];
            CuentaBancaria destino = cuentas[t.Destino];

            if (origen.Reintegro(t.Cantidad))
            {
                destino.Ingreso(t.Cantidad);
                aplicadas++;
            }
            else
            {
                rechazadas++;
            }
        }
    }

    public int ObtenerSaldo(int cuenta)
    {
        return cuentas[cuenta].Saldo;
    }

    public int Aplicadas
    {
        get { return aplicadas; }
    }

    public int Rechazadas
    {
        get { return rechazadas; }
    }
}
