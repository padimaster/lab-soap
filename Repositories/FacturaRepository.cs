using VentasSOAP.DTOs;

namespace VentasSOAP.Repositories;

public class FacturaRepository : IFacturaRepository
{
    private readonly List<FacturaCompletaDTO> _facturas;

    public FacturaRepository()
    {
        _facturas = new List<FacturaCompletaDTO>();
    }

    public FacturaCompletaDTO? ObtenerPorNumero(string numeroFactura)
    {
        if (string.IsNullOrWhiteSpace(numeroFactura))
            return null;

        return _facturas.FirstOrDefault(f => 
            f.Factura.NumeroFactura.Equals(numeroFactura, StringComparison.OrdinalIgnoreCase));
    }

    public List<FacturaCompletaDTO> ObtenerTodas()
    {
        return _facturas.ToList();
    }

    public void Agregar(FacturaCompletaDTO factura)
    {
        if (factura == null)
            throw new ArgumentNullException(nameof(factura));

        if (string.IsNullOrWhiteSpace(factura.Factura.NumeroFactura))
            throw new ArgumentException("El número de factura es obligatorio.", nameof(factura));

        // Verificar que no exista una factura con el mismo número
        if (ExistePorNumero(factura.Factura.NumeroFactura))
            throw new InvalidOperationException($"Ya existe una factura con el número {factura.Factura.NumeroFactura}.");

        _facturas.Add(factura);
    }

    public void AgregarDetallePorNumero(string numeroFactura, DetalleDTO detalle)
    {
        if (detalle == null)
            throw new ArgumentNullException(nameof(detalle));

        if (string.IsNullOrWhiteSpace(numeroFactura))
            throw new ArgumentException("El número de factura es obligatorio.", nameof(numeroFactura));

        var factura = ObtenerPorNumero(numeroFactura);
        if (factura == null)
            throw new InvalidOperationException($"La factura con número {numeroFactura} no existe.");

        factura.Detalles.Add(detalle);
    }

    public bool ExistePorNumero(string numeroFactura)
    {
        if (string.IsNullOrWhiteSpace(numeroFactura))
            return false;

        return _facturas.Any(f => 
            f.Factura.NumeroFactura.Equals(numeroFactura, StringComparison.OrdinalIgnoreCase));
    }
}

