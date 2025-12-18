using System.Runtime.Serialization;

namespace VentasSOAP.DTOs;

[DataContract(Namespace = "http://tempuri.org/")]
public class AutorizacionResponseDTO
{
    [DataMember(Order = 1)]
    public string Estado { get; set; } = "AUTORIZADO";

    [DataMember(Order = 2)]
    public string? NumeroAutorizacion { get; set; }

    [DataMember(Order = 3)]
    public DateTime? FechaAutorizacion { get; set; }

    [DataMember(Order = 4)]
    public string Ambiente { get; set; } = "PRODUCCIÓN";

    [DataMember(Order = 5)]
    public string Comprobante { get; set; } = string.Empty; // XML de la factura en CDATA

    [DataMember(Order = 6)]
    public List<string> Mensajes { get; set; } = new List<string>();
}

