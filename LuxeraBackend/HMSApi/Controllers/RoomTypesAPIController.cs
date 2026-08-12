using HMSApi.Services;
using HMSBusinessLayer;
using HMSShared.DTOs.RoomTypes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HMSApi.Controllers
{
    [Authorize(Policy = "CanManageHotel")]
    [Route("api/[controller]")]
    [ApiController]
    public class RoomTypeAPIController : ControllerBase
    {
        private readonly AuditBusiness _auditBusiness;
        private readonly UserContextService _userContext;

        public RoomTypeAPIController(
            AuditBusiness auditBusiness,
            UserContextService userContext)
        {
            _auditBusiness = auditBusiness;
            _userContext = userContext;
        }


        [HttpGet("All")]
        public ActionResult<IEnumerable<RoomTypeListDTO>> GetAllRoomTypes()
        {
            var list = clsRoomTypesBusiness.GetAllRoomTypes();

            if (list == null || list.Count == 0)
                return NotFound("No Room Types");

            return Ok(list);
        }


        [HttpGet("{id}")]
        public ActionResult<RoomTypeListDTO> GetRoomTypeById(int id)
        {
            if (id < 1)
                return BadRequest("Invalid ID");

            var roomType =
                clsRoomTypesBusiness.GetRoomTypeByID(id);

            if (roomType == null)
                return NotFound("Room Type Not Found");

            return Ok(roomType);
        }


        [HttpGet("ByName/{typeName}")]
        public ActionResult<RoomTypeListDTO> GetRoomTypeByName(
            string typeName)
        {
            if (string.IsNullOrWhiteSpace(typeName))
                return BadRequest("Invalid Type Name");

            var roomType =
                clsRoomTypesBusiness.GetRoomTypeByName(typeName);

            if (roomType == null)
                return NotFound("Room Type Not Found");

            return Ok(roomType);
        }


        [HttpPost("Add")]
        public ActionResult AddRoomType(
            [FromBody] AddNewRoomTypeDTO dto)
        {
            if (dto == null)
                return BadRequest("Invalid Data");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            int newRoomTypeID =
                clsRoomTypesBusiness.AddRoomType(dto);

            if (newRoomTypeID == -1)
                return BadRequest("Failed To Add");

            _auditBusiness.AddLog(
                _userContext.GetCurrentUserID(),
                "ADD_ROOM_TYPE",
                $"Added room type {dto.TypeName}"
            );

            return Ok(new
            {
                RoomTypeID = newRoomTypeID
            });
        }


        [HttpPut("Update/{id}")]
        public ActionResult UpdateRoomType(
            int id,
            [FromBody] UpdateRoomTypeDTO dto)
        {
            if (id < 1 || dto == null)
                return BadRequest("Invalid Data");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            dto.RoomTypeID = id;

            bool updated =
                clsRoomTypesBusiness.UpdateRoomType(dto);

            if (!updated)
                return BadRequest("Update Failed");

            _auditBusiness.AddLog(
                _userContext.GetCurrentUserID(),
                "UPDATE_ROOM_TYPE",
                $"Updated room type ID {id}"
            );

            return Ok();
        }


        [HttpDelete("Delete/{id}")]
        public ActionResult DeleteRoomType(int id)
        {
            if (id < 1)
                return BadRequest("Invalid ID");

            bool deleted =
                clsRoomTypesBusiness.DeleteRoomType(id);

            if (!deleted)
                return NotFound("Room Type Not Found");

            _auditBusiness.AddLog(
                _userContext.GetCurrentUserID(),
                "DELETE_ROOM_TYPE",
                $"Deleted room type ID {id}"
            );

            return Ok();
        }
    }
}