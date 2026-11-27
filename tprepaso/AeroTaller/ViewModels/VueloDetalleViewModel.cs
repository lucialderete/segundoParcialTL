public class VueloDetalleViewModel(Vuelo vuelo, List<string> asientosOcupados, decimal kilosBodega = 0)
{
    public int Id { get; } = vuelo.Id;
    public string Numero { get; } = vuelo.Numero;
    public string Ruta { get; } = $"{vuelo.Origen.Ciudad} ({vuelo.Origen.Codigo}) → {vuelo.Destino.Ciudad} ({vuelo.Destino.Codigo})";
    public string Salida { get; } = vuelo.Salida.ToString("dd/MM/yyyy HH:mm");
    public string Duracion { get; } = $"{vuelo.DuracionMinutos / 60}h {vuelo.DuracionMinutos % 60:00}m";
    public string Precio { get; } = vuelo.Precio.ToString("C0");
    public int Filas { get; } = vuelo.Filas;
    public int Capacidad { get; } = vuelo.Capacidad;
    public int Libres { get; } = vuelo.Capacidad - asientosOcupados.Count;
    public bool YaSalio { get; } = vuelo.YaSalio;
    public bool PermiteReservar { get; } = !vuelo.YaSalio && asientosOcupados.Count < vuelo.Capacidad;
    public decimal KilosBodega { get; } = kilosBodega;

    public HashSet<string> Ocupados { get; } = [.. asientosOcupados];
    public string[] Letras { get; } = ["A", "B", "C", "D", "E", "F"];
}