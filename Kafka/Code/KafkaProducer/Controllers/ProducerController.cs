using KafkaProducer.Models;
using KafkaProducer.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KafkaProducer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProducerController : Controller
    {
        private readonly IAppointmentEventProducer _appointmenteventproducer;
        private readonly IConfiguration _config;
        public ProducerController(IAppointmentEventProducer appointmenteventproducer, IConfiguration config)
        {
            _appointmenteventproducer = appointmenteventproducer;
            _config = config;
        }


        [HttpPost]
        public async Task<IActionResult> BookAppointment(AppointmentReq req,CancellationToken cancelToken)
        {
            try {
                int appointmentID = 12345;             
                var evt = new AppointmentEvent(appointmentID, req.doctorID, req.patientID, req.appointmentTime, req.createdAt);
                await _appointmenteventproducer.PublishAppointment(evt, cancelToken);
                              
                return Ok("Appointment booked");
                
            }
            catch (Exception ex)
            {
                throw ex;
            }
         }

    }
}
