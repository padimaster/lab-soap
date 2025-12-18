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

    public AutorizacionResponseDTO RegistrarFactura(FacturaDTO factura, DetalleDTO detalle)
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

            // Teléfono y email son recomendados pero no estrictamente obligatorios para pruebas
            // En producción deberían ser obligatorios según SRI
            if (string.IsNullOrWhiteSpace(factura.TelefonoEmisor))
            {
                _logger?.LogWarning("TelefonoEmisor está vacío. Se recomienda proporcionarlo para cumplimiento SRI.");
                // No lanzamos excepción, solo advertimos
            }

            if (string.IsNullOrWhiteSpace(factura.EmailEmisor))
            {
                _logger?.LogWarning("EmailEmisor está vacío. Se recomienda proporcionarlo para cumplimiento SRI.");
                // No lanzamos excepción, solo advertimos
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

            // Validar que los campos opcionales tengan valores por defecto si están vacíos
            if (string.IsNullOrWhiteSpace(factura.Moneda))
            {
                factura.Moneda = "USD"; // Valor por defecto
            }

            if (string.IsNullOrWhiteSpace(factura.Ambiente))
            {
                factura.Ambiente = "PRUEBAS"; // Valor por defecto
            }

            if (string.IsNullOrWhiteSpace(factura.TipoEmision))
            {
                factura.TipoEmision = "NORMAL"; // Valor por defecto
            }

            if (string.IsNullOrWhiteSpace(factura.CodigoEstablecimiento))
            {
                factura.CodigoEstablecimiento = "001"; // Valor por defecto
            }

            if (string.IsNullOrWhiteSpace(factura.PuntoEmision))
            {
                factura.PuntoEmision = "001"; // Valor por defecto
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
                
                // Generar respuesta de autorización
                return GenerarAutorizacionResponse(facturaExistente!);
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
                
                // Generar respuesta de autorización
                return GenerarAutorizacionResponse(nuevaFactura);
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

    public List<AutorizacionResponseDTO> ConsultarFacturas()
    {
        _logger?.LogDebug("ConsultarFacturas llamado.");
        var facturas = _repository.ObtenerTodas();
        _logger?.LogInformation("Total de facturas encontradas: {Count}", facturas.Count);
        
        var resultado = facturas.Select(f => GenerarAutorizacionResponse(f)).ToList();
        _logger?.LogInformation("Total de autorizaciones generadas: {Count}", resultado.Count);
        
        return resultado;
    }

    private AutorizacionResponseDTO GenerarAutorizacionResponse(FacturaCompletaDTO facturaCompleta)
    {
        // Generar número de autorización simulado (49 dígitos)
        var numeroAutorizacion = GenerarNumeroAutorizacion(facturaCompleta.Factura);
        
        // Generar XML de la factura
        var comprobanteXml = GenerarComprobanteXml(facturaCompleta);
        
        return new AutorizacionResponseDTO
        {
            Estado = "AUTORIZADO",
            NumeroAutorizacion = numeroAutorizacion,
            FechaAutorizacion = DateTime.Now,
            Ambiente = facturaCompleta.Factura.Ambiente == "PRUEBAS" ? "PRUEBAS" : "PRODUCCIÓN",
            Comprobante = comprobanteXml,
            Mensajes = new List<string>()
        };
    }

    private string GenerarNumeroAutorizacion(FacturaDTO factura)
    {
        if (factura == null)
            throw new ArgumentNullException(nameof(factura));

        // Generar número de autorización simulado de 49 dígitos
        // Formato: YYMMDD + RUC (13 dígitos) + TipoDoc (2) + Estab (3) + PtoEmi (3) + Secuencial (9) + CodigoNumerico (8) + TipoEmision (1) + CheckDigit (9)
        var fecha = factura.FechaEmision;
        var fechaStr = fecha.ToString("yyMMdd");
        var ruc = (factura.RucEmisor ?? "").PadLeft(13, '0');
        if (ruc.Length > 13) ruc = ruc.Substring(ruc.Length - 13);
        var tipoDoc = "01"; // 01 = Factura
        var estab = (factura.CodigoEstablecimiento ?? "001").PadLeft(3, '0');
        if (estab.Length > 3) estab = estab.Substring(estab.Length - 3);
        var ptoEmi = (factura.PuntoEmision ?? "001").PadLeft(3, '0');
        if (ptoEmi.Length > 3) ptoEmi = ptoEmi.Substring(ptoEmi.Length - 3);
        var secuencial = (factura.Secuencial ?? "000000001").PadLeft(9, '0');
        if (secuencial.Length > 9) secuencial = secuencial.Substring(secuencial.Length - 9);
        var codigoNumerico = new Random().Next(10000000, 99999999).ToString();
        var tipoEmision = (factura.TipoEmision ?? "NORMAL") == "NORMAL" ? "1" : "2";
        var checkDigit = new Random().Next(100000000, 999999999).ToString();
        
        return $"{fechaStr}{ruc}{tipoDoc}{estab}{ptoEmi}{secuencial}{codigoNumerico}{tipoEmision}{checkDigit}";
    }

    private string GenerarComprobanteXml(FacturaCompletaDTO facturaCompleta)
    {
        var factura = facturaCompleta.Factura;
        var detalles = facturaCompleta.Detalles;
        var sb = new System.Text.StringBuilder();
        
        var ambiente = factura.Ambiente == "PRUEBAS" ? "1" : "2";
        var tipoEmision = factura.TipoEmision == "NORMAL" ? "1" : "2";
        var obligadoCont = factura.ObligadoLlevarContabilidad ? "SI" : "NO";
        var tipoIdComprador = factura.TipoIdentificacionCliente == "RUC" ? "04" : "05";
        var codigoPorcentaje = factura.Iva > 0 ? "2" : "0";
        var claveAcceso = factura.ClaveAcceso ?? GenerarNumeroAutorizacion(factura);
        
        sb.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
        sb.AppendLine("<factura xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" id=\"comprobante\" version=\"1.1.0\">");
        sb.AppendLine("  <infoTributaria>");
        sb.AppendLine($"    <ambiente>{ambiente}</ambiente>");
        sb.AppendLine($"    <tipoEmision>{tipoEmision}</tipoEmision>");
        sb.AppendLine($"    <razonSocial>{System.Security.SecurityElement.Escape(factura.RazonSocialEmisor)}</razonSocial>");
        sb.AppendLine($"    <nombreComercial>{System.Security.SecurityElement.Escape(factura.RazonSocialEmisor)}</nombreComercial>");
        sb.AppendLine($"    <ruc>{factura.RucEmisor}</ruc>");
        sb.AppendLine($"    <claveAcceso>{claveAcceso}</claveAcceso>");
        sb.AppendLine("    <codDoc>01</codDoc>");
        sb.AppendLine($"    <estab>{factura.CodigoEstablecimiento}</estab>");
        sb.AppendLine($"    <ptoEmi>{factura.PuntoEmision}</ptoEmi>");
        sb.AppendLine($"    <secuencial>{factura.Secuencial}</secuencial>");
        sb.AppendLine($"    <dirMatriz>{System.Security.SecurityElement.Escape(factura.DireccionEmisor)}</dirMatriz>");
        sb.AppendLine("  </infoTributaria>");
        sb.AppendLine("  <infoFactura>");
        sb.AppendLine($"    <fechaEmision>{factura.FechaEmision:dd/MM/yyyy}</fechaEmision>");
        sb.AppendLine($"    <dirEstablecimiento>{System.Security.SecurityElement.Escape(factura.DireccionEmisor)}</dirEstablecimiento>");
        
        if (!string.IsNullOrWhiteSpace(factura.ContribuyenteEspecial))
        {
            sb.AppendLine($"    <contribuyenteEspecial>{factura.ContribuyenteEspecial}</contribuyenteEspecial>");
        }
        
        sb.AppendLine($"    <obligadoContabilidad>{obligadoCont}</obligadoContabilidad>");
        sb.AppendLine($"    <tipoIdentificacionComprador>{tipoIdComprador}</tipoIdentificacionComprador>");
        sb.AppendLine($"    <razonSocialComprador>{System.Security.SecurityElement.Escape(factura.NombreCliente)}</razonSocialComprador>");
        sb.AppendLine($"    <identificacionComprador>{factura.RucCliente}</identificacionComprador>");
        sb.AppendLine($"    <totalSinImpuestos>{factura.Subtotal:F2}</totalSinImpuestos>");
        sb.AppendLine("    <totalDescuento>0.00</totalDescuento>");
        sb.AppendLine("    <totalConImpuestos>");
        sb.AppendLine("      <totalImpuesto>");
        sb.AppendLine("        <codigo>2</codigo>");
        sb.AppendLine($"        <codigoPorcentaje>{codigoPorcentaje}</codigoPorcentaje>");
        sb.AppendLine($"        <baseImponible>{factura.Subtotal:F2}</baseImponible>");
        sb.AppendLine($"        <valor>{factura.Iva:F2}</valor>");
        sb.AppendLine("      </totalImpuesto>");
        sb.AppendLine("    </totalConImpuestos>");
        sb.AppendLine("    <propina>0.00</propina>");
        sb.AppendLine($"    <importeTotal>{factura.Total:F2}</importeTotal>");
        sb.AppendLine($"    <moneda>{factura.Moneda}</moneda>");
        sb.AppendLine("    <pagos>");
        sb.AppendLine("      <pago>");
        sb.AppendLine("        <formaPago>20</formaPago>");
        sb.AppendLine($"        <total>{factura.Total:F2}</total>");
        sb.AppendLine("        <plazo>0</plazo>");
        sb.AppendLine("        <unidadTiempo>Días</unidadTiempo>");
        sb.AppendLine("      </pago>");
        sb.AppendLine("    </pagos>");
        sb.AppendLine("  </infoFactura>");
        sb.AppendLine("  <detalles>");

        foreach (var detalle in detalles)
        {
            var codPorcDetalle = detalle.ValorIva > 0 ? "2" : "0";
            sb.AppendLine("    <detalle>");
            sb.AppendLine($"      <codigoPrincipal>{System.Security.SecurityElement.Escape(detalle.CodigoProducto)}</codigoPrincipal>");
            sb.AppendLine("      <codigoAuxiliar>0</codigoAuxiliar>");
            sb.AppendLine($"      <descripcion>{System.Security.SecurityElement.Escape(detalle.Descripcion)}</descripcion>");
            sb.AppendLine($"      <cantidad>{detalle.Cantidad:F6}</cantidad>");
            sb.AppendLine($"      <precioUnitario>{detalle.PrecioUnitario:F6}</precioUnitario>");
            sb.AppendLine($"      <descuento>{detalle.Descuento:F2}</descuento>");
            sb.AppendLine($"      <precioTotalSinImpuesto>{detalle.Subtotal:F2}</precioTotalSinImpuesto>");
            sb.AppendLine("      <impuestos>");
            sb.AppendLine("        <impuesto>");
            sb.AppendLine("          <codigo>2</codigo>");
            sb.AppendLine($"          <codigoPorcentaje>{codPorcDetalle}</codigoPorcentaje>");
            sb.AppendLine($"          <tarifa>{detalle.PorcentajeIva:F2}</tarifa>");
            sb.AppendLine($"          <baseImponible>{detalle.Subtotal:F2}</baseImponible>");
            sb.AppendLine($"          <valor>{detalle.ValorIva:F4}</valor>");
            sb.AppendLine("        </impuesto>");
            sb.AppendLine("      </impuestos>");
            sb.AppendLine("    </detalle>");
        }

        sb.AppendLine("  </detalles>");
        sb.AppendLine("  <infoAdicional>");

        if (!string.IsNullOrWhiteSpace(factura.DireccionCliente))
        {
            sb.AppendLine($"    <campoAdicional nombre=\"Dirección\">{System.Security.SecurityElement.Escape(factura.DireccionCliente)}</campoAdicional>");
        }
        if (!string.IsNullOrWhiteSpace(factura.TelefonoCliente))
        {
            sb.AppendLine($"    <campoAdicional nombre=\"Teléfono\">{System.Security.SecurityElement.Escape(factura.TelefonoCliente)}</campoAdicional>");
        }
        if (!string.IsNullOrWhiteSpace(factura.EmailCliente))
        {
            sb.AppendLine($"    <campoAdicional nombre=\"Mail\">{System.Security.SecurityElement.Escape(factura.EmailCliente)}</campoAdicional>");
        }

        sb.AppendLine("  </infoAdicional>");
        sb.AppendLine("</factura>");

        return sb.ToString();
    }
}

