using Logistica_Camiones.Modelos;

namespace Logistica_Camiones.Servicios;

public class Simulador
{
    public ResultadoReplica EjecutarReplica(Configuracion cfg, int semilla, bool imprimirTraza)
    {
        var gen = new Generador(semilla);
        var fel = new PriorityQueue<Evento, double>();
        var listos = new Queue<Pedido>();
        var backorder = new Queue<Pedido>();
        var disponibles = new Queue<Camion>();
        var colaTaller = new Queue<Camion>();

        for (int i = 1; i <= cfg.Camiones; i++)
        {
            disponibles.Enqueue(new Camion { Id = i, Estado = EstadoCamion.Disponible });
        }

        int inventario = cfg.InventarioInicial;
        bool ordenEnTransito = false;
        int muellesOcupados = 0;
        int mecanicosOcupados = 0;
        int enTaller = 0;

        double reloj = 0.0;
        double acumMuelles = 0.0;
        double acumMecanicos = 0.0;
        double acumTaller = 0.0;

        int pedidosLlegados = 0;
        int pedidosStockout = 0;
        int pedidosCargados = 0;
        double sumaCiclos = 0.0;
        int eventosTraza = 0;

        double primeraLlegada = gen.TiempoLlegada(cfg.MediaLlegada);
        fel.Enqueue(new Evento { Tiempo = primeraLlegada, Tipo = TipoEvento.LlegadaPedido }, primeraLlegada);

        void RevisarReorden()
        {
            if (inventario <= cfg.PuntoReorden && !ordenEnTransito)
            {
                int pedir = cfg.NivelMaximo - inventario;
                ordenEnTransito = true;
                double tEntrega = reloj + gen.TiempoEntrega(cfg.EntregaMedia, cfg.EntregaDesv);
                fel.Enqueue(new Evento { Tiempo = tEntrega, Tipo = TipoEvento.LlegadaOrden, Cantidad = pedir }, tEntrega);
            }
        }

        void IntentarCargar()
        {
            while (muellesOcupados < cfg.Muelles && disponibles.Count > 0 && listos.Count > 0)
            {
                var cam = disponibles.Dequeue();
                var ped = listos.Dequeue();
                muellesOcupados++;
                cam.Estado = EstadoCamion.Cargando;
                cam.PedidoActual = ped;
                double tFin = reloj + gen.TiempoCarga(cfg.CargaMin, cfg.CargaModa, cfg.CargaMax);
                fel.Enqueue(new Evento { Tiempo = tFin, Tipo = TipoEvento.FinCarga, Camion = cam }, tFin);
            }
        }

        while (fel.TryPeek(out _, out double siguienteTiempo) && siguienteTiempo <= cfg.TiempoTotal)
        {
            var ev = fel.Dequeue();
            double dt = ev.Tiempo - reloj;
            acumMuelles += dt * muellesOcupados;
            acumMecanicos += dt * mecanicosOcupados;
            acumTaller += dt * enTaller;
            reloj = ev.Tiempo;

            switch (ev.Tipo)
            {
                case TipoEvento.LlegadaPedido:
                    double tSig = reloj + gen.TiempoLlegada(cfg.MediaLlegada);
                    fel.Enqueue(new Evento { Tiempo = tSig, Tipo = TipoEvento.LlegadaPedido }, tSig);

                    pedidosLlegados++;
                    int cant = gen.TamanoLote(cfg.TamanoMin, cfg.TamanoMax);
                    var pedido = new Pedido { Id = pedidosLlegados, TiempoLlegada = reloj, Cantidad = cant };

                    if (backorder.Count == 0 && inventario >= cant)
                    {
                        inventario -= cant;
                        listos.Enqueue(pedido);
                    }
                    else
                    {
                        pedido.EsperoStock = true;
                        pedidosStockout++;
                        backorder.Enqueue(pedido);
                    }

                    RevisarReorden();
                    IntentarCargar();
                    break;

                case TipoEvento.LlegadaOrden:
                    inventario += ev.Cantidad;
                    ordenEnTransito = false;

                    while (backorder.Count > 0 && inventario >= backorder.Peek().Cantidad)
                    {
                        var p = backorder.Dequeue();
                        inventario -= p.Cantidad;
                        listos.Enqueue(p);
                    }

                    RevisarReorden();
                    IntentarCargar();
                    break;

                case TipoEvento.FinCarga:
                    var camCarga = ev.Camion!;
                    var pedCarga = camCarga.PedidoActual!;
                    sumaCiclos += reloj - pedCarga.TiempoLlegada;
                    pedidosCargados++;
                    camCarga.PedidoActual = null;
                    muellesOcupados--;
                    camCarga.Estado = EstadoCamion.EnRuta;
                    double tViaje = reloj + gen.TiempoViaje(cfg.ViajeMedia, cfg.ViajeDesv, cfg.ViajeMin);
                    fel.Enqueue(new Evento { Tiempo = tViaje, Tipo = TipoEvento.FinViaje, Camion = camCarga }, tViaje);
                    IntentarCargar();
                    break;

                case TipoEvento.FinViaje:
                    var camViaje = ev.Camion!;
                    double trabajo = cfg.Revision;
                    if (gen.HayAveria(cfg.ProbAveria))
                    {
                        trabajo += gen.TiempoReparacion(cfg.ReparacionMedia);
                    }

                    if (trabajo == 0.0)
                    {
                        camViaje.Estado = EstadoCamion.Disponible;
                        disponibles.Enqueue(camViaje);
                        IntentarCargar();
                    }
                    else
                    {
                        camViaje.Estado = EstadoCamion.EnTaller;
                        camViaje.TiempoTaller = trabajo;
                        enTaller++;
                        if (mecanicosOcupados < cfg.Mecanicos)
                        {
                            mecanicosOcupados++;
                            double tTaller = reloj + trabajo;
                            fel.Enqueue(new Evento { Tiempo = tTaller, Tipo = TipoEvento.FinTaller, Camion = camViaje }, tTaller);
                        }
                        else
                        {
                            colaTaller.Enqueue(camViaje);
                        }
                    }
                    break;

                case TipoEvento.FinTaller:
                    var camTaller = ev.Camion!;
                    mecanicosOcupados--;
                    enTaller--;
                    camTaller.Estado = EstadoCamion.Disponible;
                    disponibles.Enqueue(camTaller);

                    if (colaTaller.Count > 0)
                    {
                        var sigCam = colaTaller.Dequeue();
                        mecanicosOcupados++;
                        double tSigTaller = reloj + sigCam.TiempoTaller;
                        fel.Enqueue(new Evento { Tiempo = tSigTaller, Tipo = TipoEvento.FinTaller, Camion = sigCam }, tSigTaller);
                    }

                    IntentarCargar();
                    break;
            }

            if (imprimirTraza && eventosTraza < 50)
            {
                eventosTraza++;
                string infoCam = ev.Camion != null ? $"Camion {ev.Camion.Id} -> {ev.Camion.Estado}" : "-";
                Console.WriteLine($"{eventosTraza,2} | {reloj,8:F2} | {ev.Tipo,-14} | {infoCam,-22} | Inv:{inventario,3} | Muelles:{muellesOcupados}/{cfg.Muelles} | Mec:{mecanicosOcupados}/{cfg.Mecanicos} | BO:{backorder.Count,3} | Listos:{listos.Count,3}");
            }
        }

        double dtFinal = cfg.TiempoTotal - reloj;
        acumMuelles += dtFinal * muellesOcupados;
        acumMecanicos += dtFinal * mecanicosOcupados;
        acumTaller += dtFinal * enTaller;

        double pctStockout = pedidosLlegados > 0 ? (double)pedidosStockout / pedidosLlegados * 100.0 : 0.0;
        double promTaller = acumTaller / cfg.TiempoTotal;

        return new ResultadoReplica
        {
            CicloPromedio = pedidosCargados > 0 ? sumaCiclos / pedidosCargados : 0.0,
            UsoMuelles = acumMuelles / (cfg.Muelles * cfg.TiempoTotal) * 100.0,
            UsoMecanicos = acumMecanicos / (cfg.Mecanicos * cfg.TiempoTotal) * 100.0,
            PorcentajeStockout = pctStockout,
            NivelServicio = 100.0 - pctStockout,
            CamionesOperativos = cfg.Camiones - promTaller,
            CamionesEnTaller = promTaller
        };
    }
}

