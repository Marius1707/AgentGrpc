using Common;
using Grpc.Net.Client;
using GrpcAgent;

namespace Sender;

public abstract class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Publisher!");
        
        var httpHandler = new HttpClientHandler();
        httpHandler.ServerCertificateCustomValidationCallback = 
            HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
            
        var channel = GrpcChannel.ForAddress(EndpointsConstants.BrokerAddress,
            new GrpcChannelOptions { HttpHandler = httpHandler });
            
        var client = new Publisher.PublisherClient(channel);

        while (true)
        {
            Console.WriteLine("Enter Topic:");
            var topic = Console.ReadLine()?.ToLower();
            
            Console.WriteLine("Enter Content:");
            var content = Console.ReadLine();
            
            if (string.IsNullOrEmpty(topic) || string.IsNullOrEmpty(content))
            {
                Console.WriteLine("Topic and content cannot be empty!");
                continue;
            }
            
            var request = new PublishRequest() { Name = topic, Content = content };

            try
            {
                var reply = await client.PublishMessageAsync(request);
                Console.WriteLine($"Publish reply: {reply.IsSuccess}");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error: {e.Message}");
            }
        }
    }
}