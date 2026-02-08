using Confluent.Kafka;
using KafkaProducer.Models;
using System.Text.Json;

namespace KafkaProducer.Services
{
    public class AppointmentProducer : IAppointmentEventProducer
    {
        private readonly IProducer<string, string> _producer;
        private readonly string _topic;
        private readonly ILogger<AppointmentProducer> _logger;

        public AppointmentProducer(ILogger<AppointmentProducer> logger , IConfiguration config)
        {
            _topic = config["Kafka:Topics:AppointedCreationEvent"];
            _logger = logger;
            var producerConfig = Helper.CreateProducerConfig(config);

            _producer = new ProducerBuilder<string,string>(producerConfig)
                .SetErrorHandler((_, e) =>
                {
                    logger.LogError("Kafka error: {Reason}", e.Reason);
                })
                .Build();
        }

        public async Task PublishAppointment(AppointmentEvent evt, CancellationToken cancellationToken)
        {
            try {

                cancellationToken.ThrowIfCancellationRequested();

                var key = evt.doctorID.ToString();
                var value = JsonSerializer.Serialize(evt);

                var result = await _producer.ProduceAsync(
                    _topic,
                    new Message<string, string>
                    {
                        Key = key,
                        Value = value
                    }, cancellationToken
                    );


                _logger.LogInformation("Kafka message produdeced | Topic = {Topic} Partition = {Parition} Offset = {Offset}",
                    result.Topic, result.Partition, result.Offset);
            }
            catch (OperationCanceledException cancelledException)
            {
                _logger.LogWarning("Kafka produce cancelled for appointment ID :" + evt.appointmentID);
                throw;
            }
            catch (ProduceException<string, string> ex)
            {
                _logger.LogError("Kafka produce failed for appointment ID :"  + evt.appointmentID);
                throw;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
