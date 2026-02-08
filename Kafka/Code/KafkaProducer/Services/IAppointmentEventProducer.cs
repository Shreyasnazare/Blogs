using KafkaProducer.Models;

namespace KafkaProducer.Services
{
    public interface IAppointmentEventProducer
    {
        Task PublishAppointment(
            AppointmentEvent evt, CancellationToken cancellationToken);
            
    }
}
