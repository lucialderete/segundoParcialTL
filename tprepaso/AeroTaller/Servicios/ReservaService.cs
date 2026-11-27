using Microsoft.Data.Sqlite;

public class ReservaService(
    IReservaRepository reservas,
    IVueloRepository vuelos,
    IPasajeroRepository pasajeros,
    ILogger<ReservaService> logger) : IReservaService
{
    private const int ErrorDeRestriccion = 19;

    public Reserva Reservar(int vueloId, int pasajeroId, string asiento)
    {
        asiento = asiento.Trim().ToUpperInvariant();

        Vuelo vuelo = vuelos.Obtener(vueloId)
            ?? throw new ReglaDeNegocioException("VueloId", "Ese vuelo no existe.");
        Pasajero pasajero = pasajeros.Obtener(pasajeroId)
            ?? throw new ReglaDeNegocioException("PasajeroId", "Ese pasajero no existe.");

        if (vuelo.YaSalio)
            throw new ReglaDeNegocioException("VueloId", $"El vuelo {vuelo.Numero} ya salió.");

        if (!vuelo.TieneAsiento(asiento))
            throw new ReglaDeNegocioException("Asiento",
                $"El asiento {asiento} no existe en este avión (filas 1 a {vuelo.Filas}, letras A a F).");

        if (reservas.ContarConfirmadas(vueloId) >= vuelo.Capacidad)
            throw new ReglaDeNegocioException("VueloId", $"El vuelo {vuelo.Numero} está completo.");

        if (reservas.AsientosOcupados(vueloId).Contains(asiento))
            throw new ReglaDeNegocioException("Asiento", $"El asiento {asiento} ya está ocupado.");

        if (reservas.PasajeroTieneReserva(vueloId, pasajeroId))
            throw new ReglaDeNegocioException("PasajeroId", $"{pasajero.Nombre} ya tiene una reserva en este vuelo.");

        var reserva = new Reserva
        {
            Vuelo = vuelo,
            Pasajero = pasajero,
            Asiento = asiento,
            Fecha = DateTime.Now,
            Estado = EstadoReserva.Confirmada
        };

        try
        {
            reserva.Id = reservas.Insertar(reserva);
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == ErrorDeRestriccion)
        {
            logger.LogWarning("Choque de reservas: el asiento {Asiento} del vuelo {Numero} se ocupó recién", asiento, vuelo.Numero);
            throw new ReglaDeNegocioException("Asiento", $"El asiento {asiento} acaba de reservarse en otra operación. Debe elegirse otro asiento.", ex);
        }

        logger.LogInformation("Reserva {ReservaId} confirmada: vuelo {Numero}, asiento {Asiento}, pasajero {PasajeroId}",
            reserva.Id, vuelo.Numero, asiento, pasajero.Id);

        return reserva;
    }

    public void Cancelar(int reservaId)
    {
        Reserva reserva = reservas.Obtener(reservaId)
            ?? throw new ReglaDeNegocioException("", "Esa reserva no existe.");

        if (reserva.Estado == EstadoReserva.Cancelada)
            throw new ReglaDeNegocioException("", "La reserva ya estaba cancelada.");
        if (reserva.Vuelo.YaSalio)
            throw new ReglaDeNegocioException("", $"El vuelo {reserva.Vuelo.Numero} ya salió: no se puede cancelar.");

        reservas.CambiarEstado(reservaId, EstadoReserva.Cancelada);
        logger.LogInformation("Reserva {ReservaId} cancelada (vuelo {Numero}, asiento {Asiento})",
            reservaId, reserva.Vuelo.Numero, reserva.Asiento);
    }
}