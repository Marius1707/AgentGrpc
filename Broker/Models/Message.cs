namespace Broker.Models;

public class Message(string name, string content)
{
    public string Name { get; set; } = name;
    public string Content { get; set; } = content;
}