# Guía de Pruebas con SoapUI - VentasSOAP

Este directorio contiene archivos de ejemplo para probar el servicio SOAP VentasSOAP usando SoapUI.

## Configuración del Servicio

- **Endpoint Base HTTP**: `http://localhost:5236` (puerto por defecto en desarrollo)
- **Endpoint Base HTTPS**: `https://localhost:7197` (puerto por defecto en desarrollo)
- **URL del Servicio**: `http://localhost:5236/FacturaService.svc` o `https://localhost:7197/FacturaService.svc`
- **WSDL**: `http://localhost:5236/FacturaService.svc?wsdl` o `https://localhost:7197/FacturaService.svc?wsdl`
- **Namespace**: `http://tempuri.org/`

**Nota**: Los puertos pueden variar. Verifica los puertos en `Properties/launchSettings.json` o en la consola cuando ejecutes `dotnet run`.

## Pasos para Configurar SoapUI

### Opción 0: Importar Proyecto SoapUI (Más Rápido) ⭐

1. Asegúrate de que el servicio esté corriendo: `dotnet run`
2. Abre SoapUI
3. Clic en **File > Open Project**
4. Selecciona el archivo: `VentasSOAP-soapui-project.xml`
5. El proyecto se cargará con todas las operaciones y requests preconfigurados
6. Ajusta el endpoint si tu puerto es diferente (por defecto: `http://localhost:5236/FacturaService.svc`)
7. ¡Listo! Puedes ejecutar los tests directamente

**Ventajas**:
- ✅ No necesitas configurar nada manualmente
- ✅ Incluye todos los requests de ejemplo
- ✅ Incluye un Test Suite con casos de prueba
- ✅ Listo para usar inmediatamente

### Opción 1: Importar desde WSDL (Recomendado si no usas el proyecto)

**IMPORTANTE**: Asegúrate de que el servicio esté corriendo antes de importar el WSDL.

1. Ejecuta el servicio: `dotnet run` (en el directorio del proyecto)
2. Verifica que el servicio esté corriendo y anota el puerto (aparece en la consola)
3. Abre SoapUI
4. Clic en **File > New SOAP Project**
5. Ingresa el nombre del proyecto: `VentasSOAP`
6. En **Initial WSDL**, ingresa: `http://localhost:5236/FacturaService.svc?wsdl` (ajusta el puerto si es diferente)
7. Clic en **OK**
8. SoapUI generará automáticamente los requests para todas las operaciones

**Si obtienes error "Premature end of file"**:
- Verifica que el servicio esté corriendo
- Prueba acceder al WSDL directamente en el navegador: `http://localhost:5236/FacturaService.svc?wsdl`
- Si ves XML en el navegador, el WSDL está funcionando. Intenta copiar la URL exacta del navegador
- Si no ves nada o hay error, verifica que el servicio esté configurado correctamente

### Opción 2: Crear Proyecto Manualmente

1. Abre SoapUI
2. Clic en **File > New SOAP Project**
3. Ingresa el nombre del proyecto: `VentasSOAP`
4. Deja el WSDL vacío y clic en **OK**
5. Clic derecho en el proyecto > **New SOAP Service**
6. Ingresa el nombre: `FacturaService`
7. Ingresa la URL: `http://localhost:5236/FacturaService.svc` (ajusta el puerto si es diferente)
8. Clic en **OK**

## Operaciones Disponibles

### 1. RegistrarFactura

**Descripción**: Registra una nueva factura con su detalle, o agrega un detalle a una factura existente. 
Adaptado para facturación ecuatoriana según requisitos del SRI (Servicio de Rentas Internas).

**Request Example**:
- Ver archivo: `RegistrarFactura_Request.xml`
- Ver archivo: `RegistrarFactura_Request_AgregarDetalle.xml` (para agregar detalle a factura existente)

**Parámetros**:
- `factura`: Objeto FacturaDTO con:
  - **Emisor**: RucEmisor, RazonSocialEmisor, DireccionEmisor
  - **Cliente**: RucCliente, NombreCliente, DireccionCliente
  - **Factura**: NumeroFactura (formato: 001-001-000000001), FechaEmision, FormaPago
  - **Totales**: Subtotal, Iva, Total (se calculan automáticamente)
- `detalle`: Objeto DetalleDTO con:
  - CodigoProducto, Descripcion, Cantidad, PrecioUnitario
  - Descuento, PorcentajeIva (12% por defecto en Ecuador)
  - Subtotal, ValorIva, Total (se calculan automáticamente)

**Características**:
- ✅ Cálculo automático de subtotales, IVA (12%) y totales
- ✅ Validación de RUC del emisor y cliente (obligatorios)
- ✅ Formato de número de factura ecuatoriano (001-001-000000001)
- ✅ Identificación por número de factura (no por ID)

**Response**: String con mensaje de confirmación incluyendo el total calculado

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
- Verifica que el puerto sea correcto (por defecto 5236 para HTTP, 7197 para HTTPS)
- Revisa el puerto en la consola cuando ejecutas `dotnet run` o en `Properties/launchSettings.json`

### Error: "WSDL not found" o "Premature end of file"
- **Paso 1**: Asegúrate de que el servicio esté corriendo (`dotnet run`)
- **Paso 2**: Prueba acceder al WSDL directamente en el navegador: `http://localhost:5236/FacturaService.svc?wsdl`
- **Paso 3**: Si ves XML en el navegador, el WSDL está funcionando. Copia la URL exacta del navegador y úsala en SoapUI
- **Paso 4**: Si no ves nada o hay error 404, verifica:
  - Que el servicio esté corriendo
  - Que el puerto sea correcto
  - Que la ruta sea `/FacturaService.svc?wsdl`
- **Paso 5**: Si el problema persiste, intenta usar HTTP en lugar de HTTPS (o viceversa)
- **Paso 6**: Verifica que `ServiceMetadataBehavior.HttpGetEnabled = true` esté configurado en Program.cs

### Error: "Namespace mismatch"
- Verifica que el namespace en los requests sea: `http://tempuri.org/`
- Verifica que el namespace en el código del servicio coincida

