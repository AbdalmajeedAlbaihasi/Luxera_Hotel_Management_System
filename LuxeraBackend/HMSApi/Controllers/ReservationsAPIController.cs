using HMSApi.Services;
using HMSBusinessLayer;
using HMSShared.DTOs.Reservations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HMSApi.Controllers
{
    [Authorize(Policy = "CanManageHotel")]
    [Route("api/[controller]")]
    [ApiController]
    public class ReservationAPIController : ControllerBase
    {
        private readonly AuditBusiness _auditBusiness;
        private readonly UserContextService _userContext;

        public ReservationAPIController(
            AuditBusiness auditBusiness,
            UserContextService userContext)
        {
            _auditBusiness = auditBusiness;
            _userContext = userContext;
        }


        [HttpGet("All")]
        public ActionResult<IEnumerable<ReservationListDTO>>
            GetAllReservations()
        {
            var list =
                clsReservationsBusiness.GetAllReservations();

            if (list == null || list.Count == 0)
                return NotFound("No Reservations");

            return Ok(list);
        }


        [HttpGet("{id}")]
        public ActionResult<OneReservationListDTO>
            GetReservationById(int id)
        {
            if (id < 1)
                return BadRequest("Invalid ID");

            var reservation =
                clsReservationsBusiness.GetReservationByID(id);

            if (reservation == null)
                return NotFound("Reservation Not Found");

            return Ok(reservation);
        }


        [HttpPost("Add")]
        public ActionResult AddReservation(
            [FromBody] AddNewReservationDTO dto)
        {
            if (dto == null)
                return BadRequest("Invalid Data");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            dto.CreatedByUserID =
                _userContext.GetCurrentUserID();

            int newReservationID =
                clsReservationsBusiness.AddReservation(dto);

            if (newReservationID == -1)
                return BadRequest(
                    "Failed to add reservation"
                );

            _auditBusiness.AddLog(
                _userContext.GetCurrentUserID(),
                "ADD_RESERVATION",
                $"Added reservation ID {newReservationID}"
            );

            return Ok(new
            {
                ReservationID = newReservationID
            });
        }


        [HttpPut("Update/{id}")]
        public ActionResult UpdateReservation(
            int id,
            [FromBody] UpdateReservationDTO dto)
        {
            if (id < 1)
                return BadRequest("Invalid ID");

            if (dto == null)
                return BadRequest("Invalid Data");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            dto.ReservationID = id;

            dto.CreatedByUserID =
                _userContext.GetCurrentUserID();

            bool updated =
                clsReservationsBusiness.UpdateReservation(dto);

            if (!updated)
                return BadRequest("Update Failed");

            _auditBusiness.AddLog(
                _userContext.GetCurrentUserID(),
                "UPDATE_RESERVATION",
                $"Updated reservation ID {id}"
            );

            return Ok("Updated Successfully");
        }


        [HttpDelete("Delete/{id}")]
        public ActionResult DeleteReservation(int id)
        {
            if (id < 1)
                return BadRequest("Invalid ID");

            bool deleted =
                clsReservationsBusiness.DeleteReservation(id);

            if (!deleted)
                return NotFound(
                    "Reservation Not Found"
                );

            _auditBusiness.AddLog(
                _userContext.GetCurrentUserID(),
                "DELETE_RESERVATION",
                $"Deleted reservation ID {id}"
            );

            return Ok("Deleted Successfully");
        }


        [HttpGet("RoomNumbers")]
        public ActionResult<IEnumerable<RoomNumberDTO>>
            GetRoomNumbers()
        {
            var list =
                clsReservationsBusiness.GetRoomNumbers();

            if (list == null || list.Count == 0)
                return NotFound("No Rooms");

            return Ok(list);
        }


        [HttpGet("Timeline")]
        public ActionResult GetHotelTimeline(
            DateTime startDate,
            DateTime endDate)
        {
            if (startDate == DateTime.MinValue ||
                endDate == DateTime.MinValue)
            {
                return BadRequest("Invalid dates");
            }

            if (endDate < startDate)
            {
                return BadRequest(
                    "End date must be after start date"
                );
            }

            var list =
                clsReservationsBusiness.GetHotelTimeline(
                    startDate,
                    endDate
                );

            return Ok(list);
        }
    }
}