using System.Data;

namespace KafkaProducer.Models
{
    public record AppointmentEvent(
        int appointmentID,
        int doctorID,
        int patiendID,
        DateTime appointmentTime,
        DateTime createdAt
        );


    public class AppointmentReq { 
        public  int doctorID { get; set; }
        public int patientID { get; set; }
        public DateTime appointmentTime { get; set; }
        public DateTime createdAt { get; set; }
       
    }
    
   
}
