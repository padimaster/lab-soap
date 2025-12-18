# Guía de Pruebas con SoapUI - VentasSOAP

Este directorio contiene archivos de ejemplo para probar el servicio SOAP VentasSOAP usando SoapUI.

## Configuración del Servicio

- **Endpoint Base**: `http://localhost:5000` o `https://localhost:5001`
- **URL del Servicio**: `http://localhost:5000/FacturaService.svc`
- **WSDL**: `http://localhost:5000/FacturaService.svc?wsdl`
- **Namespace**: `http://tempuri.org/`

## Pasos para Configurar SoapUI

### Opción 1: Importar desde WSDL (Recomendado)

1. Abre SoapUI
2. Clic en **File > New SOAP Project**
3. Ingresa el nombre del proyecto: `VentasSOAP`
4. En **Initial WSDL**, ingresa: `http://localhost:5000/FacturaService.svc?wsdl`
5. Clic en **OK**
6. SoapUI generará automáticamente los requests para todas las operaciones

### Opción 2: Crear Proyecto Manualmente

1. Abre SoapUI
2. Clic en **File > New SOAP Project**
3. Ingresa el nombre del proyecto: `VentasSOAP`
4. Deja el WSDL vacío y clic en **OK**
5. Clic derecho en el proyecto > **New SOAP Service**
6. Ingresa el nombre: `FacturaService`
7. Ingresa la URL: `http://localhost:5000/FacturaService.svc`
8. Clic en **OK**

## Operaciones Disponibles

### 1. RegistrarFactura

**Descripción**: Registra una nueva factura con su detalle, o agrega un detalle a una factura existente.

**Request Example**:
- Ver archivo: `RegistrarFactura_Request.xml`
- Ver archivo: `RegistrarFactura_Request_AgregarDetalle.xml` (para agregar detalle a factura existente)

**Parámetros**:
- `factura`: Objeto FacturaDTO con Id, Numero, Cliente, Fecha
- `detalle`: Objeto DetalleDTO con Producto, Cantidad, PrecioUnitario

**Response**: String con mensaje de confirmación

### 2. ConsultarFacturas

**Descripción**: Obtiene todas las facturas registradas con sus detalles.

**Request Example**:
- Ver archivo: `ConsultarFacturas_Request.xml`

**Parámetros**: Ninguno

**Response**: Lista de FacturaCompletaDTO

## Archivos de Ejemplo

### RegistrarFactura_Request.xml
Request para registrar una nueva factura con su primer detalle.

### RegistrarFactura_Request_AgregarDetalle.xml
Request para agregar un detalle adicional a una factura existente (mismo Id).

### ConsultarFacturas_Request.xml
Request para consultar todas las facturas registradas.

## Cómo Usar los Archivos XML

1. En SoapUI, crea un nuevo Request
2. Copia el contenido del archivo XML correspondiente
3. Pega el contenido en el editor de SoapUI
4. Ajusta la URL del endpoint si es necesario
5. Clic en el botón **Play** (▶) para enviar la request

## Secuencia de Pruebas Recomendada

1. **Primera Prueba**: Usar `RegistrarFactura_Request.xml` para crear una factura nueva
2. **Segunda Prueba**: Usar `RegistrarFactura_Request_AgregarDetalle.xml` para agregar un detalle a la factura creada
3. **Tercera Prueba**: Usar `ConsultarFacturas_Request.xml` para verificar que ambas facturas fueron registradas correctamente

## Notas Importantes

- Asegúrate de que el servicio esté corriendo antes de hacer las pruebas
- El servicio usa persistencia en memoria, por lo que al reiniciar el servicio se perderán los datos
- Para probar con HTTPS, cambia la URL a `https://localhost:5001/FacturaService.svc`
- El formato de fecha debe ser ISO 8601: `YYYY-MM-DDTHH:mm:ss`

## Solución de Problemas

### Error: "Connection refused"
- Verifica que el servicio esté corriendo: `dotnet run`
- Verifica que el puerto sea correcto (5000 para HTTP, 5001 para HTTPS)

### Error: "WSDL not found"
- Asegúrate de que el servicio esté corriendo
- Verifica que el WSDL esté habilitado en Program.cs
- Intenta acceder directamente: `http://localhost:5000/FacturaService.svc?wsdl`

### Error: "Namespace mismatch"
- Verifica que el namespace en los requests sea: `http://tempuri.org/`
- Verifica que el namespace en el código del servicio coincida

