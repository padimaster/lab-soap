using CoreWCF;
using CoreWCF.Configuration;
using CoreWCF.Description;
using System.ServiceModel;
using VentasSOAP.Repositories;
using VentasSOAP.Services;

var builder = WebApplication.CreateBuilder(args);

// Add logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Debug);

// Add services to the container
builder.Services.AddServiceModelServices();
builder.Services.AddServiceModelMetadata();
builder.Services.AddSingleton<IFacturaRepository, FacturaRepository>();
builder.Services.AddSingleton<IFactura, FacturaService>();


var app = builder.Build();

// Configure the HTTP request pipeline
// Note: HTTPS redirection disabled for SOAP services to avoid issues
// Uncomment the line below if you need HTTPS redirection
// app.UseHttpsRedirection();

app.UseServiceModel(serviceBuilder =>
{
    serviceBuilder.AddService<FacturaService>(options =>
    {
        // Enable exception details in faults for debugging
        options.DebugBehavior.IncludeExceptionDetailInFaults = true;
    });
    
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
