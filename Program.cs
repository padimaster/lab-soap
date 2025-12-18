using CoreWCF;
using CoreWCF.Configuration;
using CoreWCF.Description;
using System.ServiceModel;
using VentasSOAP.Repositories;
using VentasSOAP.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddServiceModelServices();
builder.Services.AddServiceModelMetadata();
builder.Services.AddSingleton<IFacturaRepository, FacturaRepository>();
builder.Services.AddSingleton<IFactura, FacturaService>();

var app = builder.Build();

// Configure the HTTP request pipeline
// Note: UseHttpsRedirection should be before UseServiceModel for SOAP services
app.UseHttpsRedirection();

app.UseServiceModel(serviceBuilder =>
{
    serviceBuilder.AddService<FacturaService>();
    
    var basicHttpBinding = new CoreWCF.BasicHttpBinding();
    serviceBuilder.AddServiceEndpoint<FacturaService, IFactura>(
        basicHttpBinding,
        "/FacturaService.svc");
    
    // Configure metadata behavior for WSDL generation
    var serviceMetadataBehavior = app.Services.GetRequiredService<ServiceMetadataBehavior>();
    serviceMetadataBehavior.HttpGetEnabled = true;
    serviceMetadataBehavior.HttpsGetEnabled = true;
});

app.Run();
