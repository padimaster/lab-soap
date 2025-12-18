using System.ServiceModel;
using VentasSOAP.DTOs;

namespace VentasSOAP.Services;

[ServiceContract(Namespace = "http://tempuri.org/")]
public interface IFactura
{
    [OperationContract]
    AutorizacionResponseDTO RegistrarFactura(FacturaDTO factura, DetalleDTO detalle);

    [OperationContract]
    List<AutorizacionResponseDTO> ConsultarFacturas();
}

