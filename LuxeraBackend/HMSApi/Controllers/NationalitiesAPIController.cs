using HMSBusinessLayer;
using HMSShared.DTOs.Nationalities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HMSApi.Controllers
{
    [Authorize(Policy = "CanManageHotel")]
    [Route("api/[controller]")]
    [ApiController]
    public class NationalityAPIController : ControllerBase
    {
        [HttpGet("All")]
        public ActionResult<IEnumerable<NationalityListDTO>>
            GetAllNationalities()
        {
            var list =
                clsNationalitiesBusiness.GetAllNationalities();

            if (list == null || list.Count == 0)
                return NotFound("No Nationalities");

            return Ok(list);
        }


        [HttpGet("{id}")]
        public ActionResult<NationalityListDTO>
            GetNationalityById(int id)
        {
            if (id < 1)
                return BadRequest("Invalid ID");

            var nationality =
                clsNationalitiesBusiness.GetNationalityByID(id);

            if (nationality == null)
                return NotFound("Nationality Not Found");

            return Ok(nationality);
        }
    }
}