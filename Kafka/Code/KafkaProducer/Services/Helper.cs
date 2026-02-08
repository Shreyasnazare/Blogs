using Confluent.Kafka;

namespace KafkaProducer.Services
{
    public class Helper
    {
        internal static ProducerConfig CreateProducerConfig(IConfiguration config)
        {
            return new ProducerConfig
            {
                BootstrapServers = config["Kafka:BootstrapServers"],

                EnableIdempotence = true, // ensure no duplicate message in broker
                Acks = Acks.All,          // All replicas along with leader shoudl ack the Prodicer about the message being received

                MessageSendMaxRetries = int.MaxValue,
                RetryBackoffMs = 100,

                MaxInFlight = 5 ,  // producer can send this much message to borker without waiting for it's reply
                                   
                BatchSize = 64*1024,  // Batch size in bytes (multiple message can be send in batch instead of one by one)
                LingerMs = 5,         // maximun time in millisec the procuder will wait for batch to fill before sending to broker , even if batch is not full

                MessageTimeoutMs =300000 , // How long in ms kafka is allowed to keep trying to send one message before giving up
                RequestTimeoutMs = 30000, // how long kafka will wait for broker response of message being recieved before retry sending 

                ClientId = "appoint-service-producer" // used to identify the producer of message


            };

        }
    }
}
