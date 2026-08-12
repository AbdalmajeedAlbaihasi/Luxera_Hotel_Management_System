using HMSApi.Services;
using HMSBusinessLayer;
using HMSShared.DTOs.Rooms;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace HMSApi.Controllers
{
    [Authorize(Policy = "CanManageHotel")]
    [Route("api/[controller]")]
    [ApiController]
    public class RoomAPIController : ControllerBase
    {
        private readonly AuditBusiness _auditBusiness;
        private readonly UserContextService _userContext;

        public RoomAPIController(
            AuditBusiness auditBusiness,
            UserContextService userContext)
        {
            _auditBusiness = auditBusiness;
            _userContext = userContext;
        }

        [HttpGet("All")]
        public ActionResult<IEnumerable<RoomListDTO>> GetAllRooms()
        {
            var list = clsRoomsBusiness.GetAllRooms();

            if (list == null || list.Count == 0)
                return NotFound("No Rooms");

            return Ok(list);
        }

        [HttpGet("{id}")]
        public ActionResult<RoomListDTO> GetRoomById(int id)
        {
            if (id < 1)
                return BadRequest("Invalid ID");

            var room = clsRoomsBusiness.GetRoomByID(id);

            if (room == null)
                return NotFound("Room Not Found");

            return Ok(room);
        }

        [HttpPost("Add")]
        public ActionResult AddRoom([FromBody] AddNewRoomDTO dto)
        {
            if (dto == null)
                return BadRequest("Invalid Data");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            int newRoomID =
                clsRoomsBusiness.AddRoom(dto);

            if (newRoomID == -1)
                return BadRequest("Failed To Add");

            _auditBusiness.AddLog(
                _userContext.GetCurrentUserID(),
                "ADD_ROOM",
                $"Added room number {dto.RoomNumber}"
            );

            return Ok(new
            {
                RoomID = newRoomID
            });
        }

        [HttpPut("Update/{id}")]
        public ActionResult UpdateRoom(
            int id,
            [FromBody] UpdateRoomDTO dto)
        {
            if (id < 1)
                return BadRequest(new
                {
                    Error = "Invalid ID"
                });

            if (dto == null)
                return BadRequest(new
                {
                    Error = "Request body is null"
                });

            if (dto.RoomID != 0 && dto.RoomID != id)
                return BadRequest(new
                {
                    Error = "Route id does not match payload RoomID"
                });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            dto.RoomID = id;

            bool updated =
                clsRoomsBusiness.UpdateRoom(dto);

            if (!updated)
                return BadRequest(new
                {
                    Error = "Update Failed"
                });

            _auditBusiness.AddLog(
                _userContext.GetCurrentUserID(),
                "UPDATE_ROOM",
                $"Updated room ID {id}"
            );

            return Ok(new
            {
                Message = "Updated Successfully"
            });
        }

        [HttpDelete("Delete/{id}")]
        public ActionResult DeleteRoom(int id)
        {
            if (id < 1)
                return BadRequest("Invalid ID");

            try
            {
                bool deleted =
                    clsRoomsBusiness.DeleteRoom(id);

                if (!deleted)
                {
                    return BadRequest(
                        "Cannot delete room because it has reservations"
                    );
                }

                _auditBusiness.AddLog(
                    _userContext.GetCurrentUserID(),
                    "DELETE_ROOM",
                    $"Deleted room ID {id}"
                );

                return Ok("Deleted Successfully");
            }
            catch (SqlException)
            {
                return BadRequest(
                    "Cannot delete room because it is linked to reservations"
                );
            }
        }
    }
}