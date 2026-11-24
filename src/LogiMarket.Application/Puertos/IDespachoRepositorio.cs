// PATRÓN: Repository — puerto de despachos (consulta de seguimiento por guía).
using LogiMarket.Domain.Entities;

namespace LogiMarket.Application.Puertos;

public interface IDespachoRepositorio
{
    Task AgregarAsync(Despacho despacho);
    Task<Despacho?> ObtenerPorGuiaAsync(string guia);
    Task<Despacho?> ObtenerPorPedidoAsync(Guid pedidoId);
}
