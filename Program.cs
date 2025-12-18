using CoreWCF;
using CoreWCF.Configuration;
using CoreWCF.Description;
using VentasSOAP;

using CoreWCF;
using CoreWCF.Configuration;
using CoreWCF.Description;
using VentasSOAP;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddServiceModelServices();
builder.Services.AddServiceModelMetadata();

var app = builder.Build();

// Configure the HTTP request pipeline
app.UseServiceModel(serviceBuilder =>
{
    // Service configuration will be added here
});

app.UseHttpsRedirection();

app.Run();
