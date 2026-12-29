using Microsoft.AspNetCore.Mvc;
using FlorivaBusinessLogic.DTO;
using FlorivaBusinessLogic.Interfaces;

namespace FlorivaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GardeningServicesController : ControllerBase
    {
        private readonly IGardeningServiceService gardeningServiceService;
        private readonly INurseryService nurseryService;
        private readonly ILogger<GardeningServicesController> logger;

        public GardeningServicesController(IGardeningServiceService gardeningServiceService, INurseryService nurseryService,
            ILogger<GardeningServicesController> logger)
        {
            this.gardeningServiceService = gardeningServiceService;
            this.nurseryService = nurseryService;
            this.logger = logger;
        }

        [HttpGet]
        public IActionResult GetGardeningServices()
        {
            var data = this.gardeningServiceService.GetAll();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public IActionResult GetGardeningServices(int id)
        {
            var data = this.gardeningServiceService.GetById(id);
            if (data == null)
                return NotFound("No Gardening Service found");

            return Ok(data);
        }

       
        [HttpGet("Available")]
        public IActionResult GetAvailable()
        {
            return Ok(this.gardeningServiceService.GetAvailable());
        }

       
        [HttpGet("ByNursery/{nurseryId}")]
        public IActionResult GetByNursery(int nurseryId)
        {
            return Ok(this.gardeningServiceService.GetByNursery(nurseryId));
        }

        [HttpPost]
        public IActionResult CreateGardeningService(GardeningServiceCreateDTO dto)
        {
            if (this.nurseryService.GetById(dto.NurseryId) == null)
                return BadRequest("Nursery not found");

            try
            {
                var data = this.gardeningServiceService.AddGardeningService(dto);
                return CreatedAtAction(nameof(GetGardeningServices), new { id = data.GardeningServiceId }, data);
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, "Gardening service create failed");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("{id}")]
        public IActionResult UpdateGardeningService(int id, GardeningServiceUpdateDTO dto)
        {
            if (id != dto.GardeningServiceId)
                return BadRequest("Id does not match");

            try
            {
                if (!this.gardeningServiceService.UpdateGardeningService(id, dto))
                    return NotFound("No Gardening Service found");

                return NoContent();
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, "Gardening service update failed");
                return StatusCode(500, "Internal server error");
            }
        }

       
        [HttpPut("{id}/Status")]
        public IActionResult ChangeStatus(int id, StatusUpdateDTO dto)
        {
            if (dto.Status != "Approved" && dto.Status != "Rejected")
                return BadRequest("Status should be Approved or Rejected");

            if (!this.gardeningServiceService.ChangeStatus(id, dto.Status))
                return NotFound("No Gardening Service found");

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteGardeningService(int id)
        {
            try
            {
                if (!this.gardeningServiceService.DeleteGardeningService(id))
                    return NotFound("No Gardening Service found");

                return NoContent();
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, "Gardening service delete failed");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}