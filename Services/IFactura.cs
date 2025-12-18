using System.ServiceModel;
using VentasSOAP.Models;

namespace VentasSOAP.Services;

[ServiceContract(Namespace = "http://tempuri.org/")]
public interface IFactura
{
    [OperationContract]
    string RegistrarFactura(Factura factura, Detalle detalle);

    [OperationContract]
    List<FacturaCompleta> ConsultarFacturas();
}

