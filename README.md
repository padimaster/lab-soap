# VentasSOAP

Sistema de registro de facturación simplificado implementado como servicio SOAP para cumplir con los requisitos del SRI (Servicio de Rentas Internas) de Ecuador.

## Descripción

Este proyecto implementa un servicio SOAP que permite:
- Registrar facturas con sus detalles
- Consultar todas las facturas registradas
- Generar respuestas en formato de autorización SRI ecuatoriano

## Tecnologías

- **.NET 10.0**
- **CoreWCF** - Para servicios SOAP en .NET Core
- **SOAP** - Protocolo de comunicación
- **WSDL** - Descripción del servicio web

## Estructura del Proyecto

```
VentasSOAP/
├── DTOs/                    # Data Transfer Objects
│   ├── AutorizacionResponseDTO.cs
│   ├── DetalleDTO.cs
│   ├── FacturaCompletaDTO.cs
│   └── FacturaDTO.cs
├── Repositories/            # Patrón Repository
│   ├── FacturaRepository.cs
│   └── IFacturaRepository.cs
├── Services/                # Servicios SOAP
│   ├── FacturaService.cs
│   └── IFactura.cs
├── SoapUI/                  # Archivos de prueba para SoapUI
│   ├── ConsultarFacturas_Request.xml
│   ├── RegistrarFactura_Request.xml
│   ├── RegistrarFactura_Request_AgregarDetalle.xml
│   ├── RegistrarFactura_Request_SegundaFactura.xml
│   ├── VentasSOAP-soapui-project.xml
│   └── README_SOAPUI.md
└── Program.cs               # Configuración de la aplicación
```

## Requisitos

- .NET 10.0 SDK o superior
- Visual Studio 2022, VS Code, o cualquier editor compatible con .NET

## Instalación

1. Clonar el repositorio:
```bash
git clone <url-del-repositorio>
cd avanzadas
```

2. Restaurar las dependencias:
```bash
dotnet restore
```

3. Compilar el proyecto:
```bash
dotnet build
```

4. Ejecutar el servicio:
```bash
dotnet run
```

El servicio estará disponible en:
- HTTP: `http://localhost:5236/FacturaService.svc`
- WSDL: `http://localhost:5236/FacturaService.svc?wsdl`

## Uso

### Endpoints SOAP

#### 1. RegistrarFactura
Registra una nueva factura o agrega un detalle a una factura existente.

**Parámetros:**
- `factura`: FacturaDTO con la información de la factura
- `detalle`: DetalleDTO con el detalle del producto/servicio

**Respuesta:** AutorizacionResponseDTO con el formato de autorización SRI

#### 2. ConsultarFacturas
Obtiene todas las facturas registradas con sus detalles.

**Parámetros:** Ninguno

**Respuesta:** Lista de AutorizacionResponseDTO

### Pruebas con SoapUI

1. Importar el proyecto SoapUI desde `SoapUI/VentasSOAP-soapui-project.xml`
2. O usar los archivos XML de ejemplo en la carpeta `SoapUI/`
3. Asegurarse de que el servicio esté corriendo antes de hacer las pruebas

Ver `SoapUI/README_SOAPUI.md` para más detalles.

## Formato de Factura Ecuatoriana

El sistema está adaptado a los requisitos del SRI de Ecuador:
- Formato de número de factura: `{Establecimiento}-{PuntoEmision}-{Secuencial}`
- Campos obligatorios: RUC emisor, razón social, dirección, etc.
- Cálculo automático de IVA (15% por defecto)
- Generación de XML de comprobante en formato SRI
- Respuesta en formato de autorización SRI

## Características

- ✅ Patrón Repository para acceso a datos
- ✅ DTOs para transferencia de datos
- ✅ Validaciones según requisitos SRI
- ✅ Cálculo automático de totales e IVA
- ✅ Generación de XML de comprobante
- ✅ Respuestas en formato de autorización SRI
- ✅ WSDL automático para descubrimiento del servicio
- ✅ Logging para debugging

## Notas Importantes

- El servicio usa persistencia en memoria (List), por lo que al reiniciar el servicio se perderán los datos
- Para producción, se recomienda implementar persistencia en base de datos
- Los números de autorización son simulados para propósitos de prueba
- El formato de fecha debe ser ISO 8601: `YYYY-MM-DDTHH:mm:ss`

## Licencia

Este proyecto es parte de un workshop académico.

## Autor

Desarrollado como parte de un proyecto académico sobre servicios SOAP.

