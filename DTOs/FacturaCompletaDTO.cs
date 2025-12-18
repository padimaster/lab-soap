using System.Runtime.Serialization;

namespace VentasSOAP.DTOs;

[DataContract(Namespace = "http://tempuri.org/")]
public class FacturaCompletaDTO
{
    [DataMember]
    public FacturaDTO Factura { get; set; } = new FacturaDTO();

    [DataMember]
    public List<DetalleDTO> Detalles { get; set; } = new List<DetalleDTO>();
}

