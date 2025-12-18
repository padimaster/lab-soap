using VentasSOAP.DTOs;

namespace VentasSOAP.Repositories;

public interface IFacturaRepository
{
    FacturaCompletaDTO? ObtenerPorId(int id);
    List<FacturaCompletaDTO> ObtenerTodas();
    void Agregar(FacturaCompletaDTO factura);
    void AgregarDetalle(int facturaId, DetalleDTO detalle);
    bool Existe(int id);
}

