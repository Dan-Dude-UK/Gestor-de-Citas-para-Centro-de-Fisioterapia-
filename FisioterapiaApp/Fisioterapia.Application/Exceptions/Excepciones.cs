namespace Fisioterapia.Application.Exceptions;

// El registro pedido no existe (HTTP 404)
public class NoEncontradoException(string mensaje) : Exception(mensaje);

// La operacion rompe una regla del centro (HTTP 409)
public class ReglaNegocioException(string mensaje) : Exception(mensaje);
