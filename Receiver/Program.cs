using Common;
using Grpc.Net.Client;
using GrpcAgent;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Receiver;

public class Program
{
    static void Main(string[] args)
    {
        var host = WebHost.CreateDefaultBuilder(args)
            .UseStartup<Startup>()
            .ConfigureKestrel(options =>
            {
                options.ConfigureHttpsDefaults(httpsOptions =>
                {
                    httpsOptions.ServerCertificate = GetDevelopmentCertificate();
                });
            })
            .UseUrls(EndpointsConstants.SubscribersAddress)
            .Build();
        
        host.Start();
        Subscribe(host);
        
        Console.WriteLine("Enter to exit");
        Console.ReadLine();
    }

    private static void Subscribe(IWebHost host)
    {
        var httpHandler = new HttpClientHandler();
        httpHandler.ServerCertificateCustomValidationCallback = 
            HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
        
        var channel = GrpcChannel.ForAddress(EndpointsConstants.BrokerAddress, 
            new GrpcChannelOptions { HttpHandler = httpHandler });
        
        var client = new Subscriber.SubscriberClient(channel);
        
        var address = host.ServerFeatures.Get<IServerAddressesFeature>().Addresses.First();
        Console.WriteLine($"Subscriber listening at: {address}");
        
        Console.WriteLine("Enter Topic:");
        var topic = Console.ReadLine()?.ToLower();
        
        if (string.IsNullOrEmpty(topic))
        {
            Console.WriteLine("Topic cannot be empty!");
            return;
        }
        
        var request = new SubscribeRequest() { Name = topic, Address = address };

        try
        {
            var reply = client.Subscribe(request);
            Console.WriteLine($"Subscribe reply: {reply.IsSuccess}");
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error: {e.Message}");
        }
    }
    
    private static System.Security.Cryptography.X509Certificates.X509Certificate2 GetDevelopmentCertificate()
    {
        const string certificateSubject = "localhost";
        
        using var store = new System.Security.Cryptography.X509Certificates.X509Store(
            System.Security.Cryptography.X509Certificates.StoreName.My, 
            System.Security.Cryptography.X509Certificates.StoreLocation.CurrentUser);
        
        store.Open(System.Security.Cryptography.X509Certificates.OpenFlags.ReadOnly);
        
        var certificates = store.Certificates.Find(
            System.Security.Cryptography.X509Certificates.X509FindType.FindBySubjectName,
            certificateSubject,
            false);
        
        return certificates.Count > 0 ? certificates[0] : null;
    }
}