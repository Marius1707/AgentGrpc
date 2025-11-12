namespace Broker.Properties.Models;

public class Message
{
    public Message(string name, string content )
    {
        Name = name;
        Content = content;
    }
    
    public string Name { get; set; }
    public string Content { get; set; }
}