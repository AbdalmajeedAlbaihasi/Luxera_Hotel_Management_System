using HMSShared.DTOs.Users;
using HMSApi.Services;
using HMSBusinessLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HMSApi.Controllers
{
    [Authorize(Policy = "CanManageUsers")]
    [Route("api/[controller]")]
    [ApiController]
    public class UserAPIController : ControllerBase
    {
        private readonly AuditBusiness _auditBusiness;
        private readonly UserContextService _userContext;

        public UserAPIController(
            AuditBusiness auditBusiness,
            UserContextService userContext)
        {
            _auditBusiness = auditBusiness;
            _userContext = userContext;
        }


        // =========================
        // Get All Users
        // =========================

        [HttpGet("All", Name = "GetAllUsers")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<UserListDTO>> GetAllUsers()
        {
            var users = clsUsersBusiness.GetAllUsers();

            if (users == null || users.Count == 0)
                return NotFound("No Users");

            return Ok(users);
        }


        // =========================
        // Get User By ID
        // =========================

        [HttpGet("{Id}", Name = "GetUserById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<OneUserListDTO> GetUserById(int Id)
        {
            if (Id < 1)
                return BadRequest(new
                {
                    Error = "Invalid ID"
                });

            var user =
                clsUsersBusiness.GetUserByID(Id);

            if (user == null)
                return NotFound(new
                {
                    Error = "User not found"
                });

            return Ok(user);
        }


        // =========================
        // Get User By Username
        // =========================

        [HttpGet("ByUsername/{username}",
            Name = "GetUserByUsername")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<OneUserListDTO> GetUserByUsername(
            string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return BadRequest("Invalid Username");

            var user =
                clsUsersBusiness.GetUserByUsername(username);

            if (user == null)
                return NotFound("User Not Found");

            return Ok(user);
        }


        // =========================
        // Add User
        // =========================

        [HttpPost("Add", Name = "AddUser")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult AddUser(
            [FromBody] AddNewUserDTO dto)
        {
            if (dto == null)
                return BadRequest("Invalid Data");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            int newUserID =
                clsUsersBusiness.AddUser(dto);

            if (newUserID == -1)
            {
                return BadRequest(
                    "Failed to add user"
                );
            }

            _auditBusiness.AddLog(
                _userContext.GetCurrentUserID(),
                "ADD_USER",
                $"Added user {dto.UserName}"
            );

            return CreatedAtRoute(
                "GetUserById",
                new
                {
                    Id = newUserID
                },
                new
                {
                    UserID = newUserID
                }
            );
        }


        // =========================
        // Update User
        // =========================

        [HttpPut("Update/{Id}",
            Name = "UpdateUser")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult UpdateUser(
            int Id,
            [FromBody] UpdateUserDTO dto)
        {
            if (Id < 1)
            {
                return BadRequest(new
                {
                    Error = "Invalid ID"
                });
            }

            if (dto == null)
            {
                return BadRequest(new
                {
                    Error = "Request body is null"
                });
            }

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            dto.UserID = Id;

            var currentUser =
                clsUsersBusiness.GetUserByID(Id);

            if (currentUser == null)
            {
                return NotFound(new
                {
                    Error = "User Not Found"
                });
            }

            // Keep old image if no new image is sent
            if (string.IsNullOrWhiteSpace(dto.ImagePath))
            {
                dto.ImagePath =
                    currentUser.ImagePath;
            }

            bool updated =
                clsUsersBusiness.UpdateUser(dto);

            if (!updated)
            {
                return BadRequest(new
                {
                    Error = "Update Failed"
                });
            }

            _auditBusiness.AddLog(
                _userContext.GetCurrentUserID(),
                "UPDATE_USER",
                $"Updated user ID {Id}"
            );

            return Ok(new
            {
                Message = "Updated Successfully"
            });
        }


        // =========================
        // Delete User
        // =========================

        [HttpDelete("Delete/{id}",
            Name = "DeleteUser")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult DeleteUser(int id)
        {
            if (id < 1)
            {
                return BadRequest(new
                {
                    Error = "Invalid ID"
                });
            }

            var result =
                clsUsersBusiness.DeleteUser(id);

            if (!result.Success)
            {
                return BadRequest(new
                {
                    Error = result.Message
                });
            }

            _auditBusiness.AddLog(
                _userContext.GetCurrentUserID(),
                "DELETE_USER",
                $"Deleted user ID {id}"
            );

            return Ok(new
            {
                Message = result.Message
            });
        }
    }
}