
// B. Encapsulado de la Cadena de Conexión (Tipo Propio):
// Defina un tipo/record para encapsular la cadena de conexión de forma explícita y permitir su
// inyección directa: public record ConexionDb(string Cadena);

namespace SistemaPresupuestos.Datos;

// Encapsula la cadena de conexión para inyectarla como Singleton en los repositorios
public record ConexionDb(string Cadena);