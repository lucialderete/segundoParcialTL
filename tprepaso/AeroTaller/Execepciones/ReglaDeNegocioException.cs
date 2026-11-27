public class ReglaDeNegocioException(string campo, string mensaje, Exception? causa = null)
    : Exception(mensaje, causa)
{
    public string Campo { get; } = campo;
}