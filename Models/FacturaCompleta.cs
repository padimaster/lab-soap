using System.Runtime.Serialization;

namespace VentasSOAP.Models;

[DataContract(Namespace = "http://tempuri.org/")]
public class FacturaCompleta
{
    [DataMember]
    public Factura Factura { get; set; } = new Factura();

    [DataMember]
    public List<Detalle> Detalles { get; set; } = new List<Detalle>();
}

