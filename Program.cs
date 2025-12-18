using CoreWCF;
using CoreWCF.Configuration;
using CoreWCF.Description;
using SoapApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddServiceModelServices();
builder.Services.AddServiceModelMetadata();
builder.Services.AddSingleton<ISampleService, SampleService>();

var app = builder.Build();

// Configure the HTTP request pipeline
app.UseServiceModel(serviceBuilder =>
{
    serviceBuilder.AddService<SampleService>();
    serviceBuilder.AddServiceEndpoint<SampleService, ISampleService>(
        new BasicHttpBinding(),
        "/SampleService.svc");
    
    var serviceMetadataBehavior = app.Services.GetRequiredService<ServiceMetadataBehavior>();
    serviceMetadataBehavior.HttpGetEnabled = true;
});

app.UseHttpsRedirection();

app.Run();
