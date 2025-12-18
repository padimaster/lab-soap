using VentasSOAP.DTOs;
using VentasSOAP.Repositories;

namespace VentasSOAP.Services;

public class FacturaService : IFactura
{
    private readonly IFacturaRepository _repository;

    public FacturaService(IFacturaRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public string RegistrarFactura(FacturaDTO factura, DetalleDTO detalle)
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

        // Validaciones específicas para facturación ecuatoriana
        if (string.IsNullOrWhiteSpace(factura.RucEmisor))
        {
            return "Error: El RUC del emisor es obligatorio.";
        }

        if (string.IsNullOrWhiteSpace(factura.NumeroFactura))
        {
            return "Error: El número de factura es obligatorio.";
        }

        if (string.IsNullOrWhiteSpace(factura.RucCliente))
        {
            return "Error: El RUC del cliente es obligatorio.";
        }

        try
        {
            // Verificar si existe la factura por número de factura
            if (_repository.ExistePorNumero(factura.NumeroFactura))
            {
                // Si existe, agregar el detalle a la factura existente
                _repository.AgregarDetallePorNumero(factura.NumeroFactura, detalle);
                
                // Recalcular totales
                var facturaExistente = _repository.ObtenerPorNumero(factura.NumeroFactura);
                if (facturaExistente != null)
                {
                    facturaExistente.CalcularTotales();
                }
                
                return $"Detalle agregado a la factura {factura.NumeroFactura} exitosamente.";
            }
            else
            {
                // Si no existe, crear nueva FacturaCompleta
                var nuevaFactura = new FacturaCompletaDTO
                {
                    Factura = factura,
                    Detalles = new List<DetalleDTO> { detalle }
                };
                
                // Calcular totales automáticamente
                nuevaFactura.CalcularTotales();
                
                _repository.Agregar(nuevaFactura);
                return $"Factura {factura.NumeroFactura} registrada exitosamente con el detalle. Total: ${factura.Total:F2}";
            }
        }
        catch (Exception ex)
        {
            return $"Error al registrar factura: {ex.Message}";
        }
    }

    public List<FacturaCompletaDTO> ConsultarFacturas()
    {
        return _repository.ObtenerTodas();
    }
}

