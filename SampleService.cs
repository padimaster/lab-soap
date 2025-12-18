using System.ServiceModel;

namespace SoapApi;

public class SampleService : ISampleService
{
    public string GetMessage(string name)
    {
        return $"Hello, {name}! Welcome to the SOAP API.";
    }

    public int AddNumbers(int a, int b)
    {
        return a + b;
    }
}

