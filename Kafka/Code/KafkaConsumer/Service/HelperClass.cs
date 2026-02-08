using Confluent.Kafka;
using System.Diagnostics;

namespace KafkaConsumer.Service
{
    public class HelperClass
    {
        public static ConsumerConfig CreateConsumerConfig(IConfiguration config)
        {
            return new ConsumerConfig
            {
                BootstrapServers = config["Kafka:BootstrapServers"], // to connect to the kafka broker
                GroupId = "appointment-consumer_group1", // to identify which group the consumer belongs 

                AutoOffsetReset = AutoOffsetReset.Earliest, // Earlies means if there is no committed offset it will begin from offet 0
                EnableAutoCommit = false,//false means we should auto commit the message offset once it's processed 

                SessionTimeoutMs = 10000,
                HeartbeatIntervalMs = 3000,
                MaxPollIntervalMs = 300000
            }; 
        }
    }
}
