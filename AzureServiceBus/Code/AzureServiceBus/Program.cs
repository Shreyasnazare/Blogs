using Microsoft.Extensions.Configuration;
using Azure.Messaging.ServiceBus;
using System.Text.Json;

// Build configuration
IConfiguration config = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddEnvironmentVariables()
    .Build();

string serviceBusConnectionString =
    config["ServiceBus:ConnectionString"];

string queueName =
    config["ServiceBus:QueueName"];

//Console.WriteLine(serviceBusConnectionString);
//Console.WriteLine(queueName);

ServiceBusClient client = new ServiceBusClient(serviceBusConnectionString);  // make a connection to azure service bus

// Create sender
ServiceBusSender sender = client.CreateSender(queueName);  // specify the queue to which message to be pushed

// Sample payload
var order = new
{
    OrderId = Guid.NewGuid(), // Ideally this should be unique value if the duplication Detection is set to True in Azure service Queue
    Product = "Laptop",
    Price = 1200,
    CreatedAt = DateTime.UtcNow
};

// Serialize
string json = JsonSerializer.Serialize(order);

// Create message
ServiceBusMessage message = new ServiceBusMessage(json)
{
    ContentType = "application/json",   // Supported formats are json , PDF , text etc..
    MessageId = order.OrderId.ToString()
};

// Add custom properties
message.ApplicationProperties.Add("OrderType", "Online");  // this is the meta dat we attahc to the message , the consumer can process the message as per this property and it's busniess logic  

// Send
await sender.SendMessageAsync(message);

Console.WriteLine("Message sent");  

// Cleanup
await sender.DisposeAsync();
await client.DisposeAsync();