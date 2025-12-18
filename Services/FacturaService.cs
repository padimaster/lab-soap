using VentasSOAP.Models;

namespace VentasSOAP.Services;

public class FacturaService : IFactura
{
    private readonly List<FacturaCompleta> _facturas;

    public FacturaService()
    {
        _facturas = new List<FacturaCompleta>();
    }

    public string RegistrarFactura(Factura factura, Detalle detalle)
    {
        // Validar datos de entrada
        if (factura == null)
        {
            return "Error: La factura no puede ser nula.";
        }

        if (detalle == null)
        {
            return "Error: El detalle no puede ser nulo.";
        }

        // Buscar si existe la factura por ID
        var facturaExistente = _facturas.FirstOrDefault(f => f.Factura.Id == factura.Id);

        if (facturaExistente != null)
        {
            // Si existe, agregar el detalle a la factura existente
            facturaExistente.Detalles.Add(detalle);
            return $"Detalle agregado a la factura #{factura.Id} exitosamente.";
        }
        else
        {
            // Si no existe, crear nueva FacturaCompleta
            var nuevaFactura = new FacturaCompleta
            {
                Factura = factura,
                Detalles = new List<Detalle> { detalle }
            };
            _facturas.Add(nuevaFactura);
            return $"Factura #{factura.Id} registrada exitosamente con el detalle.";
        }
    }

    public List<FacturaCompleta> ConsultarFacturas()
    {
        return _facturas;
    }
}

