using Microsoft.AspNetCore.Mvc;
using FlorivaBusinessLogic.DTO;
using FlorivaBusinessLogic.Interfaces;

namespace FlorivaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly IRoleService roleService;

        public RolesController(IRoleService roleService)
        {
            this.roleService = roleService;
        }

        [HttpGet]
        public IActionResult GetRoles()
        {
            return Ok(this.roleService.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetRoles(int id)
        {
            var data = this.roleService.GetById(id);
            if (data == null)
                return NotFound("No Role found");

            return Ok(data);
        }

        [HttpPost]
        public IActionResult CreateRole(RoleCreateDTO dto)
        {
            if (this.roleService.RoleNameExists(dto.RoleName))
                return BadRequest("This role already exists");

            var data = this.roleService.AddRole(dto);
            return CreatedAtAction(nameof(GetRoles), new { id = data.RoleId }, data);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteRole(int id)
        {
            if (this.roleService.HasUsers(id))
                return BadRequest("This role has users. Remove the role from users first");

            if (!this.roleService.DeleteRole(id))
                return NotFound("No Role found");

            return NoContent();
        }
    }
}