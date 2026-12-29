using Microsoft.AspNetCore.Mvc;
using FlorivaBusinessLogic.DTO;
using FlorivaBusinessLogic.Interfaces;

namespace FlorivaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NurseriesController : ControllerBase
    {
        private readonly INurseryService nurseryService;
        private readonly IUserService userService;
        private readonly ILogger<NurseriesController> logger;

        public NurseriesController(INurseryService nurseryService, IUserService userService, ILogger<NurseriesController> logger)
        {
            this.nurseryService = nurseryService;
            this.userService = userService;
            this.logger = logger;
        }

        [HttpGet]
        public IActionResult GetNurseries()
        {
            var data = this.nurseryService.GetAll();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public IActionResult GetNurseries(int id)
        {
            var data = this.nurseryService.GetById(id);
            if (data == null)
                return NotFound("No Nursery found");

            return Ok(data);
        }

        [HttpGet("ByUser/{userId}")]
        public IActionResult GetNurseryByUser(int userId)
        {
            var data = this.nurseryService.GetByUser(userId);
            if (data == null)
                return NotFound("No Nursery found");

            return Ok(data);
        }

        [HttpPost]
        public IActionResult CreateNursery(NurseryCreateDTO dto)
        {
            if (this.userService.GetById(dto.UserId) == null)
                return BadRequest("User not found");

            if (this.nurseryService.GetByUser(dto.UserId) != null)
                return BadRequest("This user already has a nursery");

            try
            {
                var data = this.nurseryService.AddNursery(dto);
                return CreatedAtAction(nameof(GetNurseries), new { id = data.NurseryId }, data);
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, "Nursery create failed");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("{id}")]
        public IActionResult UpdateNursery(int id, NurseryUpdateDTO dto)
        {
            if (id != dto.NurseryId)
                return BadRequest("Id does not match");

            try
            {
                if (!this.nurseryService.UpdateNursery(id, dto))
                    return NotFound("No Nursery found");

                return NoContent();
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, "Nursery update failed");
                return StatusCode(500, "Internal server error");
            }
        }

       
        [HttpPut("{id}/Status")]
        public IActionResult ChangeStatus(int id, StatusUpdateDTO dto)
        {
            if (dto.Status != "Approved" && dto.Status != "Rejected")
                return BadRequest("Status should be Approved or Rejected");

            if (!this.nurseryService.ChangeStatus(id, dto.Status))
                return NotFound("No Nursery found");

            return NoContent();
        }
    }
}