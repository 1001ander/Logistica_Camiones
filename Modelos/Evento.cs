namespace Logistica_Camiones.Modelos;

public enum TipoEvento
{
    LlegadaPedido,
    FinCarga,
    FinViaje,
    FinTaller,
    LlegadaOrden
}

public class Evento
{
    public double Tiempo { get; set; }
    public TipoEvento Tipo { get; set; }
    public Camion? Camion { get; set; }
    public int Cantidad { get; set; }
}

