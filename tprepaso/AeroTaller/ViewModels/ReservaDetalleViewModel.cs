public class ReservaDetalleViewModel(Reserva reserva, List<Equipaje> piezas)
{
    public int Id { get; } = reserva.Id;
    public int VueloId { get; } = reserva.Vuelo.Id;
    public string Vuelo { get; } = $"{reserva.Vuelo.Numero} · {reserva.Vuelo.Origen.Codigo} → {reserva.Vuelo.Destino.Codigo}";
    public string Salida { get; } = reserva.Vuelo.Salida.ToString("dd/MM/yyyy HH:mm");
    public int PasajeroId { get; } = reserva.Pasajero.Id;
    public string Pasajero { get; } = $"{reserva.Pasajero.Nombre} ({reserva.Pasajero.Dni})";
    public string Asiento { get; } = reserva.Asiento;
    public string Estado { get; } = reserva.Estado.ToString();
    public bool AdmiteEquipaje { get; } = reserva.Estado == EstadoReserva.Confirmada && !reserva.Vuelo.YaSalio;
    public List<Equipaje> Piezas { get; } = piezas;
    public decimal TotalKilos { get; } = piezas.Sum(p => p.PesoKg);
}