using System.Runtime.Serialization;

namespace VentasSOAP.Models;

[DataContract(Namespace = "http://tempuri.org/")]
public class Factura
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

