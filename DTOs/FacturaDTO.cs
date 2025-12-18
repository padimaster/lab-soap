using System.Runtime.Serialization;

namespace VentasSOAP.DTOs;

[DataContract(Namespace = "http://tempuri.org/")]
public class FacturaDTO
{
    [DataMember]
    public int Id { get; set; }

    [DataMember]
    public string Numero { get; set; } = string.Empty;

    [DataMember]
    public string Cliente { get; set; } = string.Empty;

    [DataMember]
    public DateTime Fecha { get; set; }
}

