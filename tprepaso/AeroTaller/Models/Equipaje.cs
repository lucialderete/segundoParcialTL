public enum TipoEquipaje
{
    Mano,
    Bodega
}

public class Equipaje
{
    public const decimal PesoMaximoMano = 10m;
    public const decimal PesoMaximoBodega = 23m;
    public const int MaximoPiezasMano = 1;
    public const int MaximoPiezasBodega = 2;

    public int Id { get; set; }
    public int ReservaId { get; set; }
    public TipoEquipaje Tipo { get; set; }
    public decimal PesoKg { get; set; }
}