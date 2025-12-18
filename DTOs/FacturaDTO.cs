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

    [DataMember(Order = 4)]
    public string CiudadEmisor { get; set; } = string.Empty; // Ciudad del emisor

    [DataMember(Order = 5)]
    public string ProvinciaEmisor { get; set; } = string.Empty; // Provincia del emisor

    [DataMember(Order = 6)]
    public string TelefonoEmisor { get; set; } = string.Empty; // Teléfono del emisor

    [DataMember(Order = 7)]
    public string EmailEmisor { get; set; } = string.Empty; // Email del emisor

    [DataMember(Order = 8)]
    public string? ContribuyenteEspecial { get; set; } // Número de contribuyente especial (opcional)

    [DataMember(Order = 9)]
    public bool ObligadoLlevarContabilidad { get; set; } = true; // Obligado a llevar contabilidad

    // Información del Cliente
    [DataMember(Order = 10)]
    public string TipoIdentificacionCliente { get; set; } = "RUC"; // RUC, Cédula, Pasaporte

    [DataMember(Order = 11)]
    public string RucCliente { get; set; } = string.Empty; // RUC, Cédula o Pasaporte

    [DataMember(Order = 12)]
    public string NombreCliente { get; set; } = string.Empty;

    [DataMember(Order = 13)]
    public string DireccionCliente { get; set; } = string.Empty;

    [DataMember(Order = 14)]
    public string CiudadCliente { get; set; } = string.Empty; // Ciudad del cliente

    [DataMember(Order = 15)]
    public string ProvinciaCliente { get; set; } = string.Empty; // Provincia del cliente

    [DataMember(Order = 16)]
    public string TelefonoCliente { get; set; } = string.Empty; // Teléfono del cliente

    [DataMember(Order = 17)]
    public string EmailCliente { get; set; } = string.Empty; // Email del cliente

    // Información de la Factura
    [DataMember(Order = 18, Name = "NumeroFactura")]
    public string NumeroFactura { get; set; } = string.Empty; // Formato: 001-001-000000001

    [DataMember(Order = 19)]
    public string CodigoEstablecimiento { get; set; } = "001"; // Código del establecimiento

    [DataMember(Order = 20)]
    public string PuntoEmision { get; set; } = "001"; // Punto de emisión

    [DataMember(Order = 21)]
    public string Secuencial { get; set; } = string.Empty; // Número secuencial

    [DataMember(Order = 22)]
    public DateTime FechaEmision { get; set; }

    [DataMember(Order = 23)]
    public string FormaPago { get; set; } = string.Empty; // Efectivo, Transferencia, Tarjeta, etc.

    [DataMember(Order = 24)]
    public string Moneda { get; set; } = "USD"; // Moneda (USD por defecto en Ecuador)

    // Información de Autorización SRI (para facturación electrónica)
    [DataMember(Order = 25)]
    public string? NumeroAutorizacion { get; set; } // Número de autorización (49 dígitos) - opcional

    [DataMember(Order = 26)]
    public string? ClaveAcceso { get; set; } // Clave de acceso - opcional

    [DataMember(Order = 27)]
    public DateTime? FechaAutorizacion { get; set; } // Fecha y hora de autorización - opcional

    [DataMember(Order = 28)]
    public string Ambiente { get; set; } = "PRUEBAS"; // PRUEBAS o PRODUCCION

    [DataMember(Order = 29)]
    public string TipoEmision { get; set; } = "NORMAL"; // NORMAL o CONTINGENCIA

    // Totales
    [DataMember(Order = 30)]
    public decimal Subtotal { get; set; }

    [DataMember(Order = 31)]
    public decimal Iva { get; set; } // IVA 12% o 15% en Ecuador

    [DataMember(Order = 32)]
    public decimal Total { get; set; }
}

