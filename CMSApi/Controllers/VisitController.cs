using CMSApi.DTOs.VisitDTOs;
using CMSLogic.Visits;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CMSApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VisitController : ControllerBase
    {
        private readonly VisitServices _visitServices;

        public VisitController(VisitServices visitServices)
        {
            _visitServices = visitServices;
        }

        [HttpGet("allvisits", Name = "GetAllVisits")]
        [ProducesResponseType(typeof(List<VisitDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<List<VisitDto>>> GetAllVisits(CancellationToken ct = default)
        {
            throw new System.NotImplementedException();
        }

        [HttpGet("get-by-id{id:int}", Name = "GetVisitById")]
        [ProducesResponseType(typeof(VisitDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<VisitDto>> GetVisitById(int id, CancellationToken ct = default)
        {
            throw new System.NotImplementedException();
        }

        [HttpGet("by-appointment-id/{appointmentId:int}", Name = "GetVisitByAppointmentId")]
        [ProducesResponseType(typeof(VisitDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<VisitDto>> GetVisitByAppointmentId(int appointmentId, CancellationToken ct = default)
        {
            throw new System.NotImplementedException();
        }

        [HttpPost("addvisit", Name = "AddNewVisit")]
        [ProducesResponseType(typeof(VisitDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<VisitDto>> AddNewVisit(CreateVisitDto dto, CancellationToken ct = default)
        {
            throw new System.NotImplementedException();
        }

        [HttpPut("update-visit/{id:int}", Name = "UpdateVisit")]
        [ProducesResponseType(typeof(VisitDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<VisitDto>> UpdateVisit(int id, UpdateVisitDto dto, CancellationToken ct = default)
        {
            throw new System.NotImplementedException();
        }

        [HttpDelete("delete-visit/{id:int}", Name = "DeleteVisit")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> DeleteVisit(int id, CancellationToken ct = default)
        {
            throw new System.NotImplementedException();
        }
    }
}