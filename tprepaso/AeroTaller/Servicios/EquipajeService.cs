public class EquipajeService(
    IEquipajeRepository equipajes,
    IReservaRepository reservas,
    ILogger<EquipajeService> logger) : IEquipajeService
{
    public int Despachar(int reservaId, TipoEquipaje tipo, decimal pesoKg)
    {
        Reserva reserva = reservas.Obtener(reservaId)
            ?? throw new ReglaDeNegocioException("", "Esa reserva no existe.");

        if (reserva.Estado != EstadoReserva.Confirmada)
            throw new ReglaDeNegocioException("", "Solo se puede agregar equipaje a una reserva confirmada.");

        if (reserva.Vuelo.YaSalio)
            throw new ReglaDeNegocioException("", $"El vuelo {reserva.Vuelo.Numero} ya salió: no se puede despachar equipaje.");

        if (pesoKg <= 0)
            throw new ReglaDeNegocioException("PesoKg", "El peso debe ser mayor que cero.");

        decimal pesoMaximo = tipo == TipoEquipaje.Mano
            ? Equipaje.PesoMaximoMano
            : Equipaje.PesoMaximoBodega;

        if (pesoKg > pesoMaximo)
            throw new ReglaDeNegocioException("PesoKg",
                $"El peso máximo para equipaje de {tipo} es de {pesoMaximo} kg.");

        List<Equipaje> actuales = equipajes.ListarPorReserva(reservaId);
        int cantidadTipo = actuales.Count(e => e.Tipo == tipo);
        int maximoPiezas = tipo == TipoEquipaje.Mano
            ? Equipaje.MaximoPiezasMano
            : Equipaje.MaximoPiezasBodega;

        if (cantidadTipo >= maximoPiezas)
            throw new ReglaDeNegocioException("Tipo",
                $"La reserva ya alcanzó el máximo de {maximoPiezas} pieza(s) de {tipo}.");

        var pieza = new Equipaje
        {
            ReservaId = reservaId,
            Tipo = tipo,
            PesoKg = pesoKg
        };

        int id = equipajes.Insertar(pieza);
        logger.LogInformation("Equipaje {EquipajeId} ({Tipo}, {PesoKg} kg) despachado en reserva {ReservaId} (vuelo {Numero})",
            id, tipo, pesoKg, reservaId, reserva.Vuelo.Numero);

        return id;
    }
}