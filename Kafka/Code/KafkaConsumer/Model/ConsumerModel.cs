namespace KafkaConsumer.Model
{
    public record AppointmentEvent(
        int appointmentID,
        int doctorID,
        int patiendID,
        DateTime appointmentTime,
        DateTime createdAt
        );
}
