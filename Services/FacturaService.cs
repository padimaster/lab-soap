using VentasSOAP.DTOs;
using VentasSOAP.Repositories;

namespace VentasSOAP.Services;

public class FacturaService : IFactura
{
    private readonly IFacturaRepository _repository;
    private readonly ILogger<FacturaService>? _logger;

    public FacturaService(IFacturaRepository repository, ILogger<FacturaService>? logger = null)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _logger = logger;
    }

    public string RegistrarFactura(FacturaDTO factura, DetalleDTO detalle)
    {
        _logger?.LogInformation("RegistrarFactura llamado");
        _logger?.LogInformation("Factura recibida - RucEmisor: '{RucEmisor}', NumeroFactura: '{NumeroFactura}', RucCliente: '{RucCliente}'", 
            factura?.RucEmisor ?? "null", 
            factura?.NumeroFactura ?? "null", 
            factura?.RucCliente ?? "null");
        _logger?.LogInformation("Detalle recibido - CodigoProducto: '{CodigoProducto}', Cantidad: {Cantidad}, PrecioUnitario: {PrecioUnitario}", 
            detalle?.CodigoProducto ?? "null",
            detalle?.Cantidad ?? 0,
            detalle?.PrecioUnitario ?? 0);
        
        try
        {
            // Validar datos de entrada
            if (factura == null)
            {
                throw new ArgumentNullException(nameof(factura), "La factura no puede ser nula.");
            }

            if (detalle == null)
            {
                throw new ArgumentNullException(nameof(detalle), "El detalle no puede ser nulo.");
            }

            // Validaciones específicas para facturación ecuatoriana
            if (string.IsNullOrWhiteSpace(factura.RucEmisor))
            {
                throw new ArgumentException("El RUC del emisor es obligatorio.", nameof(factura));
            }

            if (string.IsNullOrWhiteSpace(factura.RazonSocialEmisor))
            {
                throw new ArgumentException("La razón social del emisor es obligatoria.", nameof(factura));
            }

            if (string.IsNullOrWhiteSpace(factura.DireccionEmisor))
            {
                throw new ArgumentException("La dirección del emisor es obligatoria.", nameof(factura));
            }

            if (string.IsNullOrWhiteSpace(factura.TelefonoEmisor))
            {
                throw new ArgumentException("El teléfono del emisor es obligatorio.", nameof(factura));
            }

            if (string.IsNullOrWhiteSpace(factura.EmailEmisor))
            {
                throw new ArgumentException("El email del emisor es obligatorio.", nameof(factura));
            }

            if (string.IsNullOrWhiteSpace(factura.NumeroFactura))
            {
                _logger?.LogWarning("NumeroFactura está vacío o null. Valor recibido: '{NumeroFactura}'", factura.NumeroFactura ?? "null");
                throw new ArgumentException("El número de factura es obligatorio.", nameof(factura));
            }

            if (string.IsNullOrWhiteSpace(factura.RucCliente))
            {
                throw new ArgumentException("El RUC/Identificación del cliente es obligatorio.", nameof(factura));
            }

            if (string.IsNullOrWhiteSpace(factura.NombreCliente))
            {
                throw new ArgumentException("El nombre del cliente es obligatorio.", nameof(factura));
            }

            if (string.IsNullOrWhiteSpace(factura.DireccionCliente))
            {
                throw new ArgumentException("La dirección del cliente es obligatoria.", nameof(factura));
            }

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
                
                return $"Detalle agregado a la factura {factura.NumeroFactura} exitosamente. Total actualizado: ${facturaExistente?.Factura.Total:F2}";
            }
            else
            {
                // Si no existe, crear nueva FacturaCompleta
                var nuevaFactura = new FacturaCompletaDTO
                {
                    Factura = factura,
                    Detalles = new List<DetalleDTO> { detalle }
                };
                
                _logger?.LogInformation("Antes de calcular - Cantidad: {Cantidad}, PrecioUnitario: {PrecioUnitario}, Descuento: {Descuento}, PorcentajeIva: {PorcentajeIva}",
                    detalle.Cantidad, detalle.PrecioUnitario, detalle.Descuento, detalle.PorcentajeIva);
                
                // Calcular totales automáticamente
                nuevaFactura.CalcularTotales();
                
                _logger?.LogInformation("Después de calcular - Subtotal: {Subtotal}, IVA: {Iva}, Total: {Total}",
                    nuevaFactura.Factura.Subtotal, nuevaFactura.Factura.Iva, nuevaFactura.Factura.Total);
                
                _repository.Agregar(nuevaFactura);
                return $"Factura {factura.NumeroFactura} registrada exitosamente con el detalle. Subtotal: ${nuevaFactura.Factura.Subtotal:F2}, IVA: ${nuevaFactura.Factura.Iva:F2}, Total: ${nuevaFactura.Factura.Total:F2}";
            }
        }
        catch (ArgumentException)
        {
            // Re-lanzar ArgumentException para que se propague como SOAP Fault
            throw;
        }
        catch (InvalidOperationException)
        {
            // Re-lanzar InvalidOperationException para que se propague como SOAP Fault
            throw;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error al registrar factura: {Message}", ex.Message);
            // Para otros errores, lanzar una excepción más descriptiva
            throw new InvalidOperationException($"Error al registrar factura: {ex.Message}. Detalles: {ex.InnerException?.Message ?? "N/A"}. StackTrace: {ex.StackTrace}", ex);
        }
    }

    public List<FacturaCompletaDTO> ConsultarFacturas()
    {
        return _repository.ObtenerTodas();
    }
}

