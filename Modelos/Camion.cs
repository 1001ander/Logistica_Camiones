namespace Logistica_Camiones.Modelos;

public enum EstadoCamion
{
    Disponible,
    Cargando,
    EnRuta,
    EnTaller
}

public class Camion
{
    public int Id { get; set; }
    public EstadoCamion Estado { get; set; } = EstadoCamion.Disponible;
    public Pedido? PedidoActual { get; set; }
    public double TiempoTaller { get; set; }
}
