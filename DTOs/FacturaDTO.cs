using System.Runtime.Serialization;

namespace VentasSOAP.DTOs;

[DataContract(Namespace = "http://tempuri.org/")]
public class FacturaDTO
{
    // Información del Emisor (Empresa que emite la factura)
    [DataMember(Order = 1)]
    public string RucEmisor { get; set; } = string.Empty;

    [DataMember(Order = 2)]
    public string RazonSocialEmisor { get; set; } = string.Empty;

    [DataMember(Order = 3)]
    public string DireccionEmisor { get; set; } = string.Empty;

    // Información del Cliente
    [DataMember(Order = 4)]
    public string RucCliente { get; set; } = string.Empty;

    [DataMember(Order = 5)]
    public string NombreCliente { get; set; } = string.Empty;

    [DataMember(Order = 6)]
    public string DireccionCliente { get; set; } = string.Empty;

    // Información de la Factura
    [DataMember(Order = 7, Name = "NumeroFactura")]
    public string NumeroFactura { get; set; } = string.Empty; // Formato: 001-001-000000001

    [DataMember(Order = 8)]
    public DateTime FechaEmision { get; set; }

    [DataMember(Order = 9)]
    public string FormaPago { get; set; } = string.Empty; // Efectivo, Transferencia, Tarjeta, etc.

    // Totales
    [DataMember(Order = 10)]
    public decimal Subtotal { get; set; }

    [DataMember(Order = 11)]
    public decimal Iva { get; set; } // IVA 12% en Ecuador

    [DataMember(Order = 12)]
    public decimal Total { get; set; }
}

