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
//ghConsole.WriteLine(queueName);

ServiceBusClient client = new ServiceBusClient(serviceBusConnectionString);  // to make conntection to azure service bus

// Processor (recommended over ReceiveMessage)
ServiceBusProcessor processor = client.CreateProcessor(queueName, new ServiceBusProcessorOptions  // specify the queue to be listened
{
    MaxConcurrentCalls = 1,  // means the cosniuemr can process 1 message at a Time . for prod env it should have value  5-10
    AutoCompleteMessages = false  // Means we need to explicitly Specify  the the message a complete once it it processed , ( i.e. it won't be auto removed from queue)
});


// this is the message process event which is  called once the StartProcessingAsync() is called 
// thee events should be written before the StartProcessingAsync() , else the message would be missed to get processed if message are recived before the event are added
processor.ProcessMessageAsync += async args =>
{
    try
    {
        string body = args.Message.Body.ToString();
        Console.WriteLine($"Received: {body}");

        // Business logic here
        await Task.Delay(1000);

        // Mark as completed
        await args.CompleteMessageAsync(args.Message);  // this will mark the message as processed and remove the message from queue
    }
    catch (Exception)
    {
        // Send back to queue
        await args.AbandonMessageAsync(args.Message);  // this will move the message back to queue and also increment the delivery retry count
    }
};

// this is the error event that gets called when there is some network related error 
// this one is not due to error in code
processor.ProcessErrorAsync += args =>
{
    Console.WriteLine(args.Exception);
    return Task.CompletedTask;
};

// Start listening
await processor.StartProcessingAsync();

Console.WriteLine("Consumer running...");
Console.ReadKey();

// Cleanup
// This StopProcessingAsync is called to gracefully close listening the message queue 
// IDeally on production the Consumer should keep listening continously , can shall be shut down gracefully via an endpoint 
await processor.StopProcessingAsync();
await processor.DisposeAsync();
await client.DisposeAsync();
