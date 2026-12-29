using Microsoft.AspNetCore.Mvc;
using FlorivaBusinessLogic.DTO;
using FlorivaBusinessLogic.Interfaces;

namespace FlorivaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService userService;
        private readonly ILogger<UsersController> logger;

        public UsersController(IUserService userService, ILogger<UsersController> logger)
        {
            this.userService = userService;
            this.logger = logger;
        }

        [HttpGet]
        public IActionResult GetUsers()
        {
            var data = this.userService.GetAll();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public IActionResult GetUsers(int id)
        {
            var data = this.userService.GetById(id);
            if (data == null)
                return NotFound("No User found");

            return Ok(data);
        }

        [HttpPost]
        public IActionResult CreateUser(UserCreateDTO dto)
        {
          
            if (!this.userService.IsValidSelection(dto.RoleIds))
                return BadRequest("Please select a valid role");

            if (this.userService.EmailExists(dto.Email))
                return BadRequest("This email is already used");

            try
            {
                var data = this.userService.AddUser(dto);
                return CreatedAtAction(nameof(GetUsers), new { id = data.UserId }, data);
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, "User create failed");
                return StatusCode(500, "Internal server error");
            }
        }

       
        [HttpPost("Login")]
        public IActionResult Login(LoginDTO dto)
        {
            var data = this.userService.Login(dto);
            if (data == null)
                return Unauthorized("Invalid email or password");

            return Ok(data);
        }

        
        [HttpPost("Register")]
        public IActionResult Register(RegisterDTO dto)
        {
            if (this.userService.EmailExists(dto.Email))
                return BadRequest("This email is already used");

            try
            {
                var data = this.userService.Register(dto);
                return CreatedAtAction(nameof(GetUsers), new { id = data.UserId }, data);
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, "Registration failed");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, UserUpdateDTO dto)
        {
            if (id != dto.UserId)
                return BadRequest("Id does not match");

            if (!this.userService.IsValidSelection(dto.RoleIds))
                return BadRequest("Please select a valid role");

            if (this.userService.EmailExists(dto.Email, id))
                return BadRequest("This email is already used");

            try
            {
                if (!this.userService.UpdateUser(id, dto))
                    return NotFound("No User found");

                return NoContent();
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, "User update failed");
                return StatusCode(500, "Internal server error");
            }
        }

        
        [HttpPut("{id}/Profile")]
        public IActionResult UpdateProfile(int id, ProfileUpdateDTO dto)
        {
            if (id != dto.UserId)
                return BadRequest("Id does not match");

            try
            {
                if (!this.userService.UpdateProfile(id, dto))
                    return NotFound("No User found");

                return NoContent();
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, "Profile update failed");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("{id}/Status")]
        public IActionResult ChangeStatus(int id, UserStatusDTO dto)
        {
            if (!this.userService.ChangeStatus(id, dto.IsActive))
                return NotFound("No User found");

            return NoContent();
        }
    }
}