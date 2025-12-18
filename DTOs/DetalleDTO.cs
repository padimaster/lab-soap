using System.Runtime.Serialization;

namespace VentasSOAP.DTOs;

[DataContract(Namespace = "http://tempuri.org/")]
public class DetalleDTO
{
    [DataMember]
    public string Producto { get; set; } = string.Empty;

    [DataMember]
    public int Cantidad { get; set; }

    [DataMember]
    public decimal PrecioUnitario { get; set; }
}

