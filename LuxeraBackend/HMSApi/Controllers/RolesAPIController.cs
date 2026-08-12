using HMSApi.Services;
using HMSBusinessLayer;
using HMSShared.DTOs.Roles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HMSApi.Controllers
{
    [Authorize(Policy = "CanManageHotel")]
    [Route("api/[controller]")]
    [ApiController]
    public class RoleAPIController : ControllerBase
    {
        private readonly AuditBusiness _auditBusiness;
        private readonly UserContextService _userContext;

        public RoleAPIController(
            AuditBusiness auditBusiness,
            UserContextService userContext)
        {
            _auditBusiness = auditBusiness;
            _userContext = userContext;
        }


        [HttpGet("All", Name = "GetAllRoles")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<RoleListDTO>> GetAllRoles()
        {
            var list = clsRolesBusiness.GetAllRoles();

            if (list == null || list.Count == 0)
                return NotFound("No Roles");

            return Ok(list);
        }


        [HttpGet("{Id}", Name = "GetRoleById")]
        public ActionResult<RoleListDTO> GetRoleById(int Id)
        {
            if (Id < 1)
                return BadRequest("Invalid ID");

            var role =
                clsRolesBusiness.GetRoleByID(Id);

            if (role == null)
                return NotFound("Role Not Found");

            return Ok(role);
        }


        [HttpGet("ByName/{roleName}", Name = "GetRoleByName")]
        public ActionResult<RoleListDTO> GetRoleByName(string roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName))
                return BadRequest("Invalid Role Name");

            var role =
                clsRolesBusiness.GetRoleByName(roleName);

            if (role == null)
                return NotFound("Role Not Found");

            return Ok(role);
        }


        [HttpGet("Exists/{roleName}", Name = "IsRoleNameExists")]
        public ActionResult IsRoleNameExists(string roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName))
                return BadRequest("Invalid Role Name");

            bool exists =
                clsRolesBusiness.IsRoleNameExists(roleName);

            return Ok(new
            {
                Exists = exists
            });
        }


        [HttpPost("Add", Name = "AddRole")]
        public ActionResult AddRole(
            [FromBody] AddNewRoleDTO dto)
        {
            if (dto == null)
                return BadRequest("Invalid Data");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            int newRoleID =
                clsRolesBusiness.AddRole(dto);

            if (newRoleID == -1)
                return BadRequest("Failed to add role");

            _auditBusiness.AddLog(
                _userContext.GetCurrentUserID(),
                "ADD_ROLE",
                $"Added role {dto.RoleName}"
            );

            return CreatedAtRoute(
                "GetRoleById",
                new
                {
                    Id = newRoleID
                },
                new
                {
                    RoleID = newRoleID,
                    RoleName = dto.RoleName
                }
            );
        }


        [HttpPut("Update/{Id}", Name = "UpdateRole")]
        public ActionResult UpdateRole(
            int Id,
            [FromBody] UpdateRoleDTO dto)
        {
            if (Id < 1 || dto == null)
                return BadRequest("Invalid Data");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            dto.RoleID = Id;

            bool updated =
                clsRolesBusiness.UpdateRole(dto);

            if (!updated)
                return BadRequest("Update Failed");

            _auditBusiness.AddLog(
                _userContext.GetCurrentUserID(),
                "UPDATE_ROLE",
                $"Updated role ID {Id}"
            );

            return Ok("Updated Successfully");
        }


        [HttpDelete("Delete/{Id}", Name = "DeleteRole")]
        public ActionResult DeleteRole(int Id)
        {
            if (Id < 1)
                return BadRequest("Invalid ID");

            bool deleted =
                clsRolesBusiness.DeleteRole(Id);

            if (!deleted)
                return NotFound("Role Not Found");

            _auditBusiness.AddLog(
                _userContext.GetCurrentUserID(),
                "DELETE_ROLE",
                $"Deleted role ID {Id}"
            );

            return Ok("Deleted Successfully");
        }
    }
}