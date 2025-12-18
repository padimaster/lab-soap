using System.Runtime.Serialization;

namespace VentasSOAP.DTOs;

[DataContract(Namespace = "http://tempuri.org/")]
public class FacturaDTO
{
    // Información del Emisor (Empresa que emite la factura)
    [DataMember]
    public string RucEmisor { get; set; } = string.Empty;

    [DataMember]
    public string RazonSocialEmisor { get; set; } = string.Empty;

    [DataMember]
    public string DireccionEmisor { get; set; } = string.Empty;

    // Información del Cliente
    [DataMember]
    public string RucCliente { get; set; } = string.Empty;

    [DataMember]
    public string NombreCliente { get; set; } = string.Empty;

    [DataMember]
    public string DireccionCliente { get; set; } = string.Empty;

    // Información de la Factura
    [DataMember]
    public string NumeroFactura { get; set; } = string.Empty; // Formato: 001-001-000000001

    [DataMember]
    public DateTime FechaEmision { get; set; }

    [DataMember]
    public string FormaPago { get; set; } = string.Empty; // Efectivo, Transferencia, Tarjeta, etc.

    // Totales
    [DataMember]
    public decimal Subtotal { get; set; }

    [DataMember]
    public decimal Iva { get; set; } // IVA 12% en Ecuador

    [DataMember]
    public decimal Total { get; set; }
}

