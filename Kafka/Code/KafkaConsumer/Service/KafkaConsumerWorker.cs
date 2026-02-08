using Confluent.Kafka;
using KafkaConsumer.Model;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace KafkaConsumer.Service
{
    public class KafkaConsumerWorker : BackgroundService
    {
        private readonly ConsumerConfig _consumerConfig;
        private readonly string _topicname;
        private readonly ILogger<KafkaConsumerWorker> _logger;

        public KafkaConsumerWorker(IConfiguration config,ILogger<KafkaConsumerWorker> logger)
        {
            _consumerConfig = HelperClass.CreateConsumerConfig(config);
            _topicname = config["Kafka:Topics:AppointedCreationEvent"];
            _logger = logger;
        }
        
        // for backgeound serivce we must always ovveride the ExecuteAsync()
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
         {
            using var consumer = new ConsumerBuilder<string, string>(_consumerConfig).Build();
            try {

                // using here refers to dispose() will be auto called when scope of current block exit
               

                consumer.Subscribe(_topicname);

                while (!stoppingToken.IsCancellationRequested)
                {

                    try {  // if there is any error in proceing the message then consumer shall not exit || so this inner try catch is fpr that

                        var result = consumer.Consume(stoppingToken);  // consumer.Consume() returns exactly one message

                        // note the below message will have only message value 
                        // internally kafka will send the message to consumer in batches not one by one but we don't care
                        // since here we process one message at a time and then commit it's offset
                        var message = JsonSerializer.Deserialize<AppointmentEvent>(result?.Message.Value);  

                        // some business logic to process this message
                        //BusinessLogic()

                        //Commit after message is processed 

                        _logger.LogInformation("Message received {Message} from Partiton : {Partition} Timestamp : {TimeStamp}"
                            , result?.Message.Value
                            , result?.Partition.Value
                            , result?.Message.Timestamp
                            );

                        consumer.Commit(result); // commit the message offset
                    }
                    catch (ConsumeException ex)
                    {
                        _logger.LogError(ex,"kafka consume error");

                    }
                    catch(Exception ex)
                    {

                        _logger.LogError("Processing failed error",ex.Message);
                    }

                }
            }
            catch (Exception)
            {
                _logger.LogError("Error while reading message");
                throw;
            }
            finally {
                
                consumer.Close();// to leave the consumer group gracefully, commits final offsets if applicacble
            }

         }


      
    }
}
