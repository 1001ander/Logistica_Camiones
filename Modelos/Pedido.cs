namespace Logistica_Camiones.Modelos;

public class Pedido
{
    public int Id { get; set; }
    public double TiempoLlegada { get; set; }
    public int Cantidad { get; set; }
    public bool EsperoStock { get; set; }
}

