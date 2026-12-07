namespace Logistica_Camiones.Modelos;

public class Configuracion
{
    public string Nombre { get; set; } = "Base";
    public int Camiones { get; set; } = 6;
    public int Muelles { get; set; } = 2;
    public int Mecanicos { get; set; } = 1;
    public int Replicas { get; set; } = 25;
    public int Dias { get; set; } = 30;
    public int MinutosPorDia { get; set; } = 960;
    public double TiempoTotal => Dias * MinutosPorDia;
    public int SemillaBase { get; set; } = 1000;
    public double MediaLlegada { get; set; } = 25.0;
    public int TamanoMin { get; set; } = 10;
    public int TamanoMax { get; set; } = 25;
    public double CargaMin { get; set; } = 20.0;
    public double CargaModa { get; set; } = 30.0;
    public double CargaMax { get; set; } = 50.0;
    public int InventarioInicial { get; set; } = 200;
    public int PuntoReorden { get; set; } = 60;
    public int NivelMaximo { get; set; } = 200;
    public double EntregaMedia { get; set; } = 180.0;
    public double EntregaDesv { get; set; } = 25.0;
    public double ViajeMedia { get; set; } = 90.0;
    public double ViajeDesv { get; set; } = 15.0;
    public double ViajeMin { get; set; } = 45.0;
    public double ProbAveria { get; set; } = 0.15;
    public double ReparacionMedia { get; set; } = 60.0;
    public double Revision { get; set; } = 0.0;
    public bool Traza { get; set; } = true;

    public static List<Configuracion> ObtenerEscenarios()
    {
        return new List<Configuracion>
        {
            new Configuracion
            {
                Nombre = "Base",
                Muelles = 2,
                Mecanicos = 1,
                ProbAveria = 0.15,
                Revision = 0.0
            },
            new Configuracion
            {
                Nombre = "Escenario 1 (infraestructura)",
                Muelles = 3,
                Mecanicos = 1,
                ProbAveria = 0.15,
                Revision = 0.0
            },
            new Configuracion
            {
                Nombre = "Escenario 2 (mantenimiento preventivo)",
                Muelles = 2,
                Mecanicos = 2,
                ProbAveria = 0.05,
                Revision = 10.0
            }
        };
    }
}

