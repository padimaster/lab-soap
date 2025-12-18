using System.Runtime.Serialization;

namespace VentasSOAP.DTOs;

[DataContract(Namespace = "http://tempuri.org/")]
public class DetalleDTO
{
    [DataMember]
    public string CodigoProducto { get; set; } = string.Empty;

    [DataMember]
    public string Descripcion { get; set; } = string.Empty;

    [DataMember]
    public decimal Cantidad { get; set; }

    [DataMember]
    public decimal PrecioUnitario { get; set; }

    [DataMember]
    public decimal Descuento { get; set; } // Descuento en valor absoluto

    [DataMember]
    public decimal Subtotal { get; set; } // Cantidad * PrecioUnitario - Descuento

    [DataMember]
    public decimal PorcentajeIva { get; set; } = 15.00m; // IVA estándar en Ecuador es 52%

    [DataMember]
    public decimal ValorIva { get; set; } // Subtotal * (PorcentajeIva / 100)

    [DataMember]
    public decimal Total { get; set; } // Subtotal + ValorIva
}

