using HMSApi.Services;
using HMSBusinessLayer;
using HMSShared.DTOs.Client;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HMSApi.Controllers
{
    [Authorize(Policy = "CanManageHotel")]
    [Route("api/[controller]")]
    [ApiController]
    public class ClientAPIController : ControllerBase
    {
        private readonly AuditBusiness _auditBusiness;
        private readonly UserContextService _userContext;

        public ClientAPIController(
            AuditBusiness auditBusiness,
            UserContextService userContext)
        {
            _auditBusiness = auditBusiness;
            _userContext = userContext;
        }


        [HttpPost("Add", Name = "AddClient")]
        public ActionResult AddClient(
            [FromBody] AddNewClientDTO dto)
        {
            if (dto == null)
                return BadRequest("Invalid Data");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            dto.CreatedByUserID =
                _userContext.GetCurrentUserID();

            int newClientID =
                clsClientsBusiness.AddClient(dto);

            if (newClientID == -1)
                return BadRequest("Failed to add client");

            _auditBusiness.AddLog(
                _userContext.GetCurrentUserID(),
                "ADD_CLIENT",
                $"Added client {dto.FirstName} {dto.LastName}"
            );

            return CreatedAtRoute(
                "GetClientById",
                new { Id = newClientID },
                new
                {
                    ClientID = newClientID
                }
            );
        }


        [HttpPut("Update/{Id}", Name = "UpdateClient")]
        public ActionResult UpdateClient(
            int Id,
            [FromBody] UpdateClientDTO dto)
        {
            if (Id < 1 || dto == null)
                return BadRequest("Invalid Data");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            dto.ClientID = Id;

            dto.CreatedByUserID =
                _userContext.GetCurrentUserID();

            bool updated =
                clsClientsBusiness.UpdateClient(dto);

            if (!updated)
                return BadRequest("Update Failed");

            _auditBusiness.AddLog(
                _userContext.GetCurrentUserID(),
                "UPDATE_CLIENT",
                $"Updated client ID {Id}"
            );

            return Ok("Updated Successfully");
        }


        [HttpDelete("Delete/{Id}", Name = "DeleteClient")]
        public ActionResult DeleteClient(int Id)
        {
            if (Id < 1)
                return BadRequest("Invalid ID");

            bool deleted =
                clsClientsBusiness.DeleteClient(Id);

            if (!deleted)
                return NotFound("Client Not Found");

            _auditBusiness.AddLog(
                _userContext.GetCurrentUserID(),
                "DELETE_CLIENT",
                $"Deleted client ID {Id}"
            );

            return Ok("Deleted Successfully");
        }


        [HttpGet(
            "Get/ClientNames",
            Name = "GetClientNamesAndIDs")]
        public ActionResult<IEnumerable<ClientNameAndIDDTO>>
            GetClientNamesAndIDs()
        {
            var list =
                clsClientsBusiness.GetClientNamesAndIDs();

            if (list == null || list.Count == 0)
                return NotFound("No Clients Found");

            return Ok(list);
        }


        [HttpGet("All", Name = "GetAllClients")]
        public ActionResult<IEnumerable<ClientListDTO>>
            GetAllClients()
        {
            var list =
                clsClientsBusiness.GetAllClients();

            if (list == null || list.Count == 0)
                return NotFound("No Clients Found");

            return Ok(list);
        }


        [HttpGet("{Id}", Name = "GetClientById")]
        public ActionResult<ClientListDTO>
            GetClientById(int Id)
        {
            if (Id < 1)
                return BadRequest("Invalid ID");

            var client =
                clsClientsBusiness.GetClientByID(Id);

            if (client == null)
                return NotFound("Client Not Found");

            return Ok(client);
        }
    }
}