using System.Runtime.Serialization;

namespace VentasSOAP.DTOs;

[DataContract(Namespace = "http://tempuri.org/")]
public class DetalleDTO
{
    [DataMember(Order = 1)]
    public string CodigoProducto { get; set; } = string.Empty;

    [DataMember(Order = 2)]
    public string Descripcion { get; set; } = string.Empty;

    [DataMember(Order = 3)]
    public decimal Cantidad { get; set; }

    [DataMember(Order = 4)]
    public decimal PrecioUnitario { get; set; }

    [DataMember(Order = 5)]
    public decimal Descuento { get; set; } // Descuento en valor absoluto

    [DataMember(Order = 6)]
    public decimal Subtotal { get; set; } // Cantidad * PrecioUnitario - Descuento

    [DataMember(Order = 7)]
    public decimal PorcentajeIva { get; set; } = 15.00m; // IVA estándar en Ecuador es 15%

    [DataMember(Order = 8)]
    public decimal ValorIva { get; set; } // Subtotal * (PorcentajeIva / 100)

    [DataMember(Order = 9)]
    public decimal Total { get; set; } // Subtotal + ValorIva
}

