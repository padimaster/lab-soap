using System.Runtime.Serialization;

namespace VentasSOAP.DTOs;

[DataContract(Namespace = "http://tempuri.org/")]
public class FacturaCompletaDTO
{
    [DataMember]
    public FacturaDTO Factura { get; set; } = new FacturaDTO();

    [DataMember]
    public List<DetalleDTO> Detalles { get; set; } = new List<DetalleDTO>();

    // Método helper para calcular totales (no se serializa en SOAP)
    public void CalcularTotales()
    {
        decimal subtotal = 0;
        decimal iva = 0;

        foreach (var detalle in Detalles)
        {
            // Calcular subtotal del detalle
            detalle.Subtotal = (detalle.Cantidad * detalle.PrecioUnitario) - detalle.Descuento;
            
            // Calcular IVA del detalle
            detalle.ValorIva = detalle.Subtotal * (detalle.PorcentajeIva / 100);
            
            // Calcular total del detalle
            detalle.Total = detalle.Subtotal + detalle.ValorIva;

            // Acumular para la factura
            subtotal += detalle.Subtotal;
            iva += detalle.ValorIva;
        }

        Factura.Subtotal = subtotal;
        Factura.Iva = iva;
        Factura.Total = subtotal + iva;
    }
}

