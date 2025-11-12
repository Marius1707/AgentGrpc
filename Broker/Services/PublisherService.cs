using Broker.Models;
using Broker.Services.Interfaces;
using Grpc.Core;
using GrpcAgent;

namespace Broker.Services;

public class PublisherService : Publisher.PublisherBase
{
    private readonly IMessageStorageService _messageStorageService;
    private readonly ILogger<PublisherService> _logger;
    
    public PublisherService(IMessageStorageService messageStorageService, ILogger<PublisherService> logger)
    {
        _messageStorageService = messageStorageService;
        _logger = logger;
    }
    
    public override Task<PublishReply> PublishMessage(PublishRequest request, ServerCallContext context)
    {
        _logger.LogInformation($"Received publish request - Topic: {request.Name}, Content: {request.Content}");
        
        try
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                _logger.LogWarning("Publish request rejected: Topic name is empty");
                return Task.FromResult(new PublishReply { IsSuccess = false });
            }

            if (string.IsNullOrWhiteSpace(request.Content))
            {
                _logger.LogWarning("Publish request rejected: Content is empty");
                return Task.FromResult(new PublishReply { IsSuccess = false });
            }

            var message = new Message(request.Name, request.Content);
            _messageStorageService.Add(message);
            
            _logger.LogInformation($"Message added to storage - Topic: {request.Name}, Content: {request.Content}");

            return Task.FromResult(new PublishReply
            {
                IsSuccess = true
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error processing publish request - Topic: {request.Name}, Content: {request.Content}");
            return Task.FromResult(new PublishReply
            {
                IsSuccess = false
            });
        }
    }
}