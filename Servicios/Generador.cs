namespace Logistica_Camiones.Servicios;

public class Generador
{
    private readonly Random _llegadas;
    private readonly Random _tamano;
    private readonly Random _carga;
    private readonly Random _entrega;
    private readonly Random _viaje;
    private readonly Random _averia;
    private readonly Random _reparacion;

    public Generador(int semilla)
    {
        _llegadas = new Random(semilla + 1);
        _tamano = new Random(semilla + 2);
        _carga = new Random(semilla + 3);
        _entrega = new Random(semilla + 4);
        _viaje = new Random(semilla + 5);
        _averia = new Random(semilla + 6);
        _reparacion = new Random(semilla + 7);
    }

    private static double Exponencial(Random rnd, double media)
    {
        return -media * Math.Log(1.0 - rnd.NextDouble());
    }

    private static double Normal(Random rnd, double media, double desv)
    {
        double u1 = 1.0 - rnd.NextDouble();
        double u2 = rnd.NextDouble();
        return media + desv * Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2);
    }

    public double TiempoLlegada(double media)
    {
        return Exponencial(_llegadas, media);
    }

    public int TamanoLote(int min, int max)
    {
        return _tamano.Next(min, max + 1);
    }

    public double TiempoCarga(double a, double c, double b)
    {
        double u = _carga.NextDouble();
        double fc = (c - a) / (b - a);
        if (u < fc)
        {
            return a + Math.Sqrt(u * (b - a) * (c - a));
        }
        return b - Math.Sqrt((1.0 - u) * (b - a) * (b - c));
    }

    public double TiempoEntrega(double media, double desv)
    {
        double v = Normal(_entrega, media, desv);
        return v < 1.0 ? 1.0 : v;
    }

    public double TiempoViaje(double media, double desv, double min)
    {
        double v = Normal(_viaje, media, desv);
        return v < min ? min : v;
    }

    public bool HayAveria(double prob)
    {
        return _averia.NextDouble() < prob;
    }

    public double TiempoReparacion(double media)
    {
        return Exponencial(_reparacion, media);
    }
}

