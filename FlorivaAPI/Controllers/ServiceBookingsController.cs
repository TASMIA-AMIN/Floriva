using Microsoft.AspNetCore.Mvc;
using FlorivaBusinessLogic.DTO;
using FlorivaBusinessLogic.Interfaces;

namespace FlorivaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServiceBookingsController : ControllerBase
    {
        private readonly IServiceBookingService serviceBookingService;
        private readonly ILogger<ServiceBookingsController> logger;

        public ServiceBookingsController(IServiceBookingService serviceBookingService, ILogger<ServiceBookingsController> logger)
        {
            this.serviceBookingService = serviceBookingService;
            this.logger = logger;
        }

        [HttpGet]
        public IActionResult GetBookings()
        {
            var data = this.serviceBookingService.GetAll();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public IActionResult GetBookings(int id)
        {
            var data = this.serviceBookingService.GetById(id);
            if (data == null)
                return NotFound("No Booking found");

            return Ok(data);
        }

       
        [HttpGet("ByUser/{userId}")]
        public IActionResult GetByUser(int userId)
        {
            return Ok(this.serviceBookingService.GetByUser(userId));
        }

       
        [HttpGet("ByNursery/{nurseryId}")]
        public IActionResult GetByNursery(int nurseryId)
        {
            return Ok(this.serviceBookingService.GetByNursery(nurseryId));
        }

        [HttpPost]
        public IActionResult CreateBooking(ServiceBookingCreateDTO dto)
        {
            if (dto.BookingDate.Date < DateTime.Today)
                return BadRequest("Booking date can not be in the past");

            if (!this.serviceBookingService.IsValidSelection(dto.UserId, dto.GardeningServiceId))
                return BadRequest("User or Gardening Service not found");

            try
            {
                var data = this.serviceBookingService.AddBooking(dto);
                return CreatedAtAction(nameof(GetBookings), new { id = data.BookingId }, data);
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, "Booking create failed");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("{id}")]
        public IActionResult UpdateBooking(int id, ServiceBookingUpdateDTO dto)
        {
            if (id != dto.BookingId)
                return BadRequest("Id does not match");

            var data = this.serviceBookingService.GetById(id);
            if (data == null)
                return NotFound("No Booking found");

            
            if (data.BookingStatus != "Pending")
                return BadRequest("Only pending booking can be edited");

            if (dto.BookingDate.Date < DateTime.Today)
                return BadRequest("Booking date can not be in the past");

            try
            {
                this.serviceBookingService.UpdateBooking(id, dto);
                return NoContent();
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, "Booking update failed");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteBooking(int id)
        {
            var data = this.serviceBookingService.GetById(id);
            if (data == null)
                return NotFound("No Booking found");

            if (data.BookingStatus != "Cancelled")
                return BadRequest("Only cancelled booking can be deleted");

            try
            {
                this.serviceBookingService.DeleteBooking(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, "Booking delete failed");
                return StatusCode(500, "Internal server error");
            }
        }


        [HttpPut("{id}/Status")]
        public IActionResult ChangeStatus(int id, StatusUpdateDTO dto)
        {
            var data = this.serviceBookingService.GetById(id);
            if (data == null)
                return NotFound("No Booking found");

            if (!this.serviceBookingService.IsValidStatusChange(data.BookingStatus, dto.Status))
                return BadRequest("Can not change status from " + data.BookingStatus + " to " + dto.Status);

            this.serviceBookingService.ChangeStatus(id, dto.Status);
            return NoContent();
        }
    }
}