using Broker.Models;
using Broker.Services.Interfaces;

namespace Broker.Services;

public class ConnectionStorageServices : IConnectionStorageService
{
    private readonly List<Connection> _connections = new();
    private readonly Lock _locker = new();

    public void Add(Connection connection)
    {
        lock (_locker)
        {
            _connections.Add(connection);
        }
    }

    public void Remove(string address)
    {
        lock (_locker)
        {
            _connections.RemoveAll(x => x.Address == address);
        }
    }
    
    public IList<Connection> GetConnectionsByName(string name)
    {
        var filteredConnections = _connections.Where(x => x.Name == name).ToList();
        return filteredConnections;
    }
    
}