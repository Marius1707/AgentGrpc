using System.Collections.Concurrent;
using Broker.Models;
using Broker.Services.Interfaces;

namespace Broker.Services;

public class MessageStorageService : IMessageStorageService
{
    private readonly ConcurrentQueue<Message?> _messages = new();

    public void Add(Message message)
    {
        _messages.Enqueue(message);
    }

    public Message? GetNext()
    {
        Message? message;
        _messages.TryDequeue(out message);
        
        return message;
    }

    public bool IsEmpty()
    {
        return _messages.IsEmpty;
    }
}