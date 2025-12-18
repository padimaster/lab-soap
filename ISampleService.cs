using System.ServiceModel;

namespace SoapApi;

[ServiceContract]
public interface ISampleService
{
    [OperationContract]
    string GetMessage(string name);

    [OperationContract]
    int AddNumbers(int a, int b);
}

