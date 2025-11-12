using Broker.Models;
using Broker.Services.Interfaces;
using Grpc.Core;
using GrpcAgent;

namespace Broker.Services;

public class SubscriberServices(IConnectionStorageService connectionStorageService) : Subscriber.SubscriberBase
{
    public override Task<SubscribeReply> Subscribe(SubscribeRequest request, ServerCallContext context)
    {
        
        
        var connection = new Connection(request.Address, request.Name);
        connectionStorageService.Add(connection);
        
        Console.WriteLine($"New client subscribe: {connection.Name} {connection.Address}");
        
        return Task.FromResult(new SubscribeReply()
        {
            IsSuccess = true
        });
    }
}