using CoreWCF;
using CoreWCF.Configuration;
using CoreWCF.Description;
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
app.UseServiceModel(serviceBuilder =>
{
    serviceBuilder.AddService<FacturaService>();
    serviceBuilder.AddServiceEndpoint<FacturaService, IFactura>(
        new BasicHttpBinding(),
        "/FacturaService.svc");
    
    var serviceMetadataBehavior = app.Services.GetRequiredService<ServiceMetadataBehavior>();
    serviceMetadataBehavior.HttpGetEnabled = true;
});

app.UseHttpsRedirection();

app.Run();
