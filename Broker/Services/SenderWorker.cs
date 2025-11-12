using Broker.Services.Interfaces;
using GrpcAgent;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Broker.Services
{
    public class SenderWorker : IHostedService, IDisposable
    {
        private Timer _timer; 
        private const int TimeToWait = 2000;
        private readonly IMessageStorageService _messageStorageService;
        private readonly IConnectionStorageService _connectionStorageService;
        private readonly ILogger<SenderWorker> _logger;
        private bool _disposed = false;

        public SenderWorker(
            IMessageStorageService messageStorageService,
            IConnectionStorageService connectionStorageService,
            ILogger<SenderWorker> logger)
        {
            _messageStorageService = messageStorageService;
            _connectionStorageService = connectionStorageService;
            _logger = logger;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("SenderWorker starting...");
            
            _timer = new Timer(DoSendWork, null, TimeSpan.Zero, TimeSpan.FromMilliseconds(TimeToWait));
            
            _logger.LogInformation("SenderWorker started successfully");
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("SenderWorker stopping...");
            
            _timer?.Change(Timeout.Infinite, 0);
            
            _logger.LogInformation("SenderWorker stopped");
            return Task.CompletedTask;
        }

        private void DoSendWork(object state)
        {
            try
            {
                while (!_messageStorageService.IsEmpty())
                {
                    var message = _messageStorageService.GetNext();
                    if (message == null)
                        return;

                    var connections = _connectionStorageService.GetConnectionsByName(message.Name);
                    
                    if (!connections.Any())
                    {
                        _logger.LogWarning($"No connections found for topic: {message.Name}");
                        continue;
                    }

                    foreach (var connection in connections)
                    {
                        try
                        {
                            var client = new Notifier.NotifierClient(connection.Channel);
                            var request = new NotifyRequest { Content = message.Content };

                            var reply = client.Notify(request);
                            _logger.LogInformation($"Sent to {connection.Name} at {connection.Address} with {message.Content}. Response: {reply.IsSuccess}");
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(e, $"Error sending to {connection.Name} at {connection.Address}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in DoSendWork method");
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _timer?.Dispose();
                }
                _disposed = true;
            }
        }
    }
}