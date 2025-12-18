using VentasSOAP.DTOs;

namespace VentasSOAP.Repositories;

public class FacturaRepository : IFacturaRepository
{
    private readonly List<FacturaCompletaDTO> _facturas;

    public FacturaRepository()
    {
        _facturas = new List<FacturaCompletaDTO>();
    }

    public FacturaCompletaDTO? ObtenerPorId(int id)
    {
        return _facturas.FirstOrDefault(f => f.Factura.Id == id);
    }

    public List<FacturaCompletaDTO> ObtenerTodas()
    {
        return _facturas.ToList();
    }

    public void Agregar(FacturaCompletaDTO factura)
    {
        if (factura == null)
            throw new ArgumentNullException(nameof(factura));

        _facturas.Add(factura);
    }

    public void AgregarDetalle(int facturaId, DetalleDTO detalle)
    {
        if (detalle == null)
            throw new ArgumentNullException(nameof(detalle));

        var factura = ObtenerPorId(facturaId);
        if (factura == null)
            throw new InvalidOperationException($"La factura con ID {facturaId} no existe.");

        factura.Detalles.Add(detalle);
    }

    public bool Existe(int id)
    {
        return _facturas.Any(f => f.Factura.Id == id);
    }
}

