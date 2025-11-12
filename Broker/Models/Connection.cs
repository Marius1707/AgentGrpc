using Grpc.Net.Client;

namespace Broker.Models;

public class Connection
{
    public Connection(string address, string name)
    {
        if (!address.StartsWith("http://") && !address.StartsWith("https://"))
        {
            address = "https://" + address;
        }

        Address = address;
        Name = name;

        var httpHandler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = 
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        };

        Channel = GrpcChannel.ForAddress(Address, new GrpcChannelOptions
        {
            HttpHandler = httpHandler
        });
    }

    public string Address { get; set; }
    public string Name { get; set; }
    public GrpcChannel Channel { get; set; }
}