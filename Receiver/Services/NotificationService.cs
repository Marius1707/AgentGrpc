using Grpc.Core;
using GrpcAgent;

namespace Receiver.Services
{
    public class NotificationService : Notifier.NotifierBase
    {
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(ILogger<NotificationService> logger)
        {
            _logger = logger;
        }

        public override Task<NotifyReply> Notify(NotifyRequest request, ServerCallContext context)
        {
            Console.WriteLine($"Received notification: {request.Content}");
            
            return Task.FromResult(new NotifyReply
            {
                IsSuccess = true
            });
        }   
    }
}