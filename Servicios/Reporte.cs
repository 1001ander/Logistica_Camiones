using System.Text;
using Logistica_Camiones.Modelos;

namespace Logistica_Camiones.Servicios;

public class Reporte
{
    public void Ejecutar()
    {
        Console.OutputEncoding = Encoding.UTF8;
        var escenarios = Configuracion.ObtenerEscenarios();
        var simulador = new Simulador();

        ImprimirDatosEntrada(escenarios);

        var resumenes = new List<(string Nombre, List<ResultadoReplica> Replicas)>();

        foreach (var esc in escenarios)
        {
            var lista = new List<ResultadoReplica>();
            for (int r = 1; r <= esc.Replicas; r++)
            {
                bool traza = esc.Traza && esc.Nombre == "Base" && r == 1;
                if (traza)
                {
                    Console.WriteLine();
                    Console.WriteLine("=== TRAZA DE LOS PRIMEROS 50 EVENTOS (Base, Réplica 1) ===");
                }
                lista.Add(simulador.EjecutarReplica(esc, esc.SemillaBase + r, traza));
            }
            resumenes.Add((esc.Nombre, lista));
        }

        foreach (var (nombre, lista) in resumenes)
        {
            ImprimirTablaEscenario(nombre, lista);
        }

        ImprimirComparativa(resumenes);
    }

    private static void ImprimirDatosEntrada(List<Configuracion> escenarios)
    {
        var baseCfg = escenarios[0];
        Console.WriteLine("=== DATOS DE ENTRADA ===");
        Console.WriteLine($"Camiones: {baseCfg.Camiones} | Réplicas: {baseCfg.Replicas} | Duración: {baseCfg.Dias} días ({baseCfg.TiempoTotal} min)");
        Console.WriteLine($"Llegadas: Poisson media {baseCfg.MediaLlegada} min | Lote: Uniforme [{baseCfg.TamanoMin}, {baseCfg.TamanoMax}]");
        Console.WriteLine($"Carga: Triangular ({baseCfg.CargaMin}, {baseCfg.CargaModa}, {baseCfg.CargaMax}) min");
        Console.WriteLine($"Inventario inicial: {baseCfg.InventarioInicial} | Reorden (s, S): ({baseCfg.PuntoReorden}, {baseCfg.NivelMaximo})");
        Console.WriteLine($"Entrega proveedor: Normal({baseCfg.EntregaMedia}, {baseCfg.EntregaDesv}) min | Viaje: Normal({baseCfg.ViajeMedia}, {baseCfg.ViajeDesv}) min (mín {baseCfg.ViajeMin})");
        Console.WriteLine($"Reparación: Exponencial media {baseCfg.ReparacionMedia} min | Semillas: {baseCfg.SemillaBase} + r");
        Console.WriteLine();
        Console.WriteLine("=== ESCENARIOS ===");
        foreach (var e in escenarios)
        {
            Console.WriteLine($"- {e.Nombre}: Muelles={e.Muelles}, Mecánicos={e.Mecanicos}, Avería={e.ProbAveria:P0}, Revisión={e.Revision} min");
        }
    }

    private static void ImprimirTablaEscenario(string nombre, List<ResultadoReplica> lista)
    {
        Console.WriteLine();
        Console.WriteLine($"=== RESULTADOS: {nombre} (25 réplicas) ===");
        Console.WriteLine($"{"Métrica",-32} | {"Media",10} | {"Desv. Est.",10}");
        Console.WriteLine(new string('-', 58));
        ImprimirFila("Ciclo promedio (min)", lista.Select(x => x.CicloPromedio));
        ImprimirFila("Utilización muelles (%)", lista.Select(x => x.UsoMuelles));
        ImprimirFila("Utilización mecánicos (%)", lista.Select(x => x.UsoMecanicos));
        ImprimirFila("Pedidos con stockout (%)", lista.Select(x => x.PorcentajeStockout));
        ImprimirFila("Nivel de servicio (%)", lista.Select(x => x.NivelServicio));
        ImprimirFila("Camiones operativos prom.", lista.Select(x => x.CamionesOperativos));
        ImprimirFila("Camiones en taller prom.", lista.Select(x => x.CamionesEnTaller));
    }

    private static void ImprimirFila(string etiqueta, IEnumerable<double> valores)
    {
        var (media, desv) = CalcularEstadisticas(valores);
        Console.WriteLine($"{etiqueta,-32} | {media,10:F2} | {desv,10:F2}");
    }

    private static (double Media, double Desv) CalcularEstadisticas(IEnumerable<double> valores)
    {
        var arr = valores.ToArray();
        double media = arr.Average();
        double sumaCuadrados = arr.Sum(v => (v - media) * (v - media));
        double desv = arr.Length > 1 ? Math.Sqrt(sumaCuadrados / (arr.Length - 1)) : 0.0;
        return (media, desv);
    }

    private static void ImprimirComparativa(List<(string Nombre, List<ResultadoReplica> Replicas)> resumenes)
    {
        Console.WriteLine();
        Console.WriteLine("=== COMPARATIVA DE MEDIAS ===");
        Console.WriteLine($"{"Métrica",-28} | {"Base",10} | {"Escenario 1",12} | {"Escenario 2",12}");
        Console.WriteLine(new string('-', 70));

        ImprimirFilaComp("Ciclo promedio (min)", resumenes, x => x.CicloPromedio);
        ImprimirFilaComp("Utilización muelles (%)", resumenes, x => x.UsoMuelles);
        ImprimirFilaComp("Utilización mecánicos (%)", resumenes, x => x.UsoMecanicos);
        ImprimirFilaComp("Pedidos con stockout (%)", resumenes, x => x.PorcentajeStockout);
        ImprimirFilaComp("Nivel de servicio (%)", resumenes, x => x.NivelServicio);
        ImprimirFilaComp("Camiones operativos prom.", resumenes, x => x.CamionesOperativos);
        ImprimirFilaComp("Camiones en taller prom.", resumenes, x => x.CamionesEnTaller);

        double cicloBase = resumenes[0].Replicas.Average(x => x.CicloPromedio);
        double ciclo1 = resumenes[1].Replicas.Average(x => x.CicloPromedio);
        double ciclo2 = resumenes[2].Replicas.Average(x => x.CicloPromedio);

        string mejor = ciclo1 <= ciclo2 ? "Escenario 1" : "Escenario 2";
        double menorCiclo = Math.Min(ciclo1, ciclo2);
        double mejora = cicloBase - menorCiclo;

        Console.WriteLine();
        Console.WriteLine($"Conclusión: {mejor} tiene el menor tiempo promedio de ciclo ({menorCiclo:F2} min) y mejora al Base en {mejora:F2} min.");
    }

    private static void ImprimirFilaComp(string etiqueta, List<(string Nombre, List<ResultadoReplica> Replicas)> resumenes, Func<ResultadoReplica, double> selector)
    {
        double m0 = resumenes[0].Replicas.Average(selector);
        double m1 = resumenes[1].Replicas.Average(selector);
        double m2 = resumenes[2].Replicas.Average(selector);
        Console.WriteLine($"{etiqueta,-28} | {m0,10:F2} | {m1,12:F2} | {m2,12:F2}");
    }
}

