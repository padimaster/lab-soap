using System.Runtime.Serialization;

namespace VentasSOAP.Models;

[DataContract(Namespace = "http://tempuri.org/")]
public class Detalle
{
    [DataMember]
    public string Producto { get; set; } = string.Empty;

    [DataMember]
    public int Cantidad { get; set; }

    [DataMember]
    public decimal PrecioUnitario { get; set; }
}

