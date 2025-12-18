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

        try
        {
            // Verificar si existe la factura por ID
            if (_repository.Existe(factura.Id))
            {
                // Si existe, agregar el detalle a la factura existente
                _repository.AgregarDetalle(factura.Id, detalle);
                return $"Detalle agregado a la factura #{factura.Id} exitosamente.";
            }
            else
            {
                // Si no existe, crear nueva FacturaCompleta
                var nuevaFactura = new FacturaCompletaDTO
                {
                    Factura = factura,
                    Detalles = new List<DetalleDTO> { detalle }
                };
                _repository.Agregar(nuevaFactura);
                return $"Factura #{factura.Id} registrada exitosamente con el detalle.";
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

