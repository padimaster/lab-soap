using VentasSOAP.DTOs;

namespace VentasSOAP.Repositories;

public interface IFacturaRepository
{
    FacturaCompletaDTO? ObtenerPorNumero(string numeroFactura);
    List<FacturaCompletaDTO> ObtenerTodas();
    void Agregar(FacturaCompletaDTO factura);
    void AgregarDetallePorNumero(string numeroFactura, DetalleDTO detalle);
    bool ExistePorNumero(string numeroFactura);
}

