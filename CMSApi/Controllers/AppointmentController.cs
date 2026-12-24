using CMSApi.DTOs.AppointmentsDTOs;
using CMSEntities;
using CMSLogic;
using CMSLogic.Appointments;
using CMSLogic.DoctorSchedules;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CMSApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentController : ControllerBase
    {
        private readonly AppointmentServices _appointmentServices;
        private readonly DoctorScheduleServices _doctorScheduleServices;
        public AppointmentController(AppointmentServices services, DoctorScheduleServices doctorScheduleServices)
        {
            _appointmentServices = services;
            _doctorScheduleServices = doctorScheduleServices;
        }

        [HttpGet("allappointments", Name = "GetAllAppointments")]
        [ProducesResponseType(typeof(List<AppointmentDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<List<AppointmentDto>>> GetAllAppointments(int pageNumber=1, int pageSize=10,CancellationToken ct = default)
        {
            var r = await _appointmentServices.GetAllAppointments(pageNumber, pageSize, ct);

            if (!r.IsSuccess)
            {
                switch (r.ErrorType)
                {
                    case enServiceErrorType.Validation:
                        return BadRequest(r.ErrorMessage);

                    case enServiceErrorType.NotFound:
                        return NotFound(r.ErrorMessage);

                    default:
                        return StatusCode(StatusCodes.Status500InternalServerError, r.ErrorMessage);

                }
            }
            List<AppointmentDto> la = new List<AppointmentDto>();
            foreach (var i in r.Data)
            {
                la.Add(new AppointmentDto
                {
                    AppointmentID = i.AppointmentID,
                    PatientID = i.PatientID,
                    PatientName = i.PatientName,
                    DoctorID = i.DoctorID,
                    DoctorName = i.DoctorName,
                    SpecialtyName = i.SpecialtyName,
                    ServiceID = i.ServiceID,
                    ServiceName = i.ServiceName,
                    AppointmentDate = i.AppointmentDate,
                    Status = i.Status,
                    Notes = i.Notes
                });
            }
            return Ok(la);
        }

        [HttpGet("get-by-id/{id:int}", Name = "GetAppointmentById")]
        [ProducesResponseType(typeof(AppointmentDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<AppointmentDto>> GetAppointmentById(int id, CancellationToken ct = default)
        {
            if (id <= 0)
            {
                return BadRequest("Appointment ID must be greater than zero.");
            }

            var r = await _appointmentServices.GetAppointmentByID(id, ct);
            if (!r.IsSuccess)
            {
                switch (r.ErrorType)
                {
                    case enServiceErrorType.Validation:
                        return BadRequest(r.ErrorMessage);

                    case enServiceErrorType.NotFound:
                        return NotFound(r.ErrorMessage);

                    default:
                        return StatusCode(StatusCodes.Status500InternalServerError, r.ErrorMessage);

                }
            }
            if(r.Data == null)
            {
                return NotFound($"There Is No Appointment With ID: {id}");
            }
            var f = r.Data;
            AppointmentDto d = new AppointmentDto
            {
                AppointmentID = f.AppointmentID,
                PatientID = f.PatientID,
                PatientName = f.PatientName,
                DoctorName = f.DoctorName,
                SpecialtyName = f.SpecialtyName,
                ServiceID = f.ServiceID,
                ServiceName = f.ServiceName,
                AppointmentDate = f.AppointmentDate,
                Status = f.Status,
                Notes = f.Notes
            };

            return Ok(d);
        }

        [HttpGet("check-conflict", Name = "CheckAppointmentConflict")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<bool>> CheckAppointmentConflict(int doctorId, DateTime appointmentDate, int excludeAppointmentId = -1, CancellationToken ct = default)
        {
            if (doctorId <= 0 || appointmentDate == default)
            {
                return BadRequest("Doctor ID and appointment date are required.");
            }

            var result = await _appointmentServices.CheckAppointmentConflict(
                doctorId,
                appointmentDate,
                excludeAppointmentId,
                ct);

            if (!result.IsSuccess)
            {
                return result.ErrorType switch
                {
                    enServiceErrorType.Validation => BadRequest(result.ErrorMessage),
                    enServiceErrorType.NotFound => NotFound(result.ErrorMessage),
                    enServiceErrorType.Conflict => Conflict(result.ErrorMessage),
                    _ => StatusCode(StatusCodes.Status500InternalServerError, result.ErrorMessage)
                };
            }

            return Ok(result.Data);
        }

        [HttpGet("booked-slots", Name = "GetBookedSlotsForDoctor")]
        [ProducesResponseType(typeof(List<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<List<string>>> GetBookedSlotsForDoctor(int doctorId, DateTime Date, CancellationToken ct = default)
        {
            if (doctorId <= 0 || Date == default)
            {
                return BadRequest("Doctor ID and appointment date are required.");
            }

            var r = await _appointmentServices.GetBookedSlotsForDoctor(doctorId, Date, ct);

            if (!r.IsSuccess)
            {
                switch (r.ErrorType)
                {
                    case enServiceErrorType.Validation:
                        return BadRequest(r.ErrorMessage);

                    case enServiceErrorType.NotFound:
                        return NotFound(r.ErrorMessage);

                    default:
                        return StatusCode(StatusCodes.Status500InternalServerError, r.ErrorMessage);

                }
            }

            return Ok(r.Data);
        }

        [HttpGet("available-slots", Name = "GetAvailableSlotsForDoctor")]
        [ProducesResponseType(typeof(List<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<List<string>>> GetAvailableSlotsForDoctor(int doctorId, DateTime Date, int slotMinutes = 20, CancellationToken ct = default)
        {
            if (doctorId <= 0 || Date == default)
                return BadRequest("Doctor ID and appointment date are required.");

            slotMinutes = slotMinutes > 0 ? slotMinutes : 20;

            // 1. جلب جدول دوام الطبيب لليوم المطلوب
            var scheduleResult = await _doctorScheduleServices.GetDoctorScheduleByDoctorIDAsync(doctorId, ct);
            if (!scheduleResult.IsSuccess)
            {
                switch (scheduleResult.ErrorType)
                {
                    case enServiceErrorType.Validation:
                        return BadRequest(scheduleResult.ErrorMessage);

                    case enServiceErrorType.NotFound:
                        return NotFound(scheduleResult.ErrorMessage);

                    default:
                        return StatusCode(StatusCodes.Status500InternalServerError, scheduleResult.ErrorMessage);

                }
            }

            int targetDay = (int)Date.DayOfWeek;
            var daySchedules = scheduleResult.Data.Where(s => s.DayOfWeek == targetDay && s.EndTime > s.StartTime).ToList();

            if (daySchedules.Count == 0)
                return Ok("There Is No Available Appointments In This Day For This Doctor");

            var bookedResult = await _appointmentServices.GetBookedSlotsForDoctor(doctorId, Date, ct);
            if (!bookedResult.IsSuccess)
            {
                switch (bookedResult.ErrorType)
                {
                    case enServiceErrorType.Validation:
                        return BadRequest(bookedResult.ErrorMessage);

                    case enServiceErrorType.NotFound:
                        return NotFound(bookedResult.ErrorMessage);

                    default:
                        return StatusCode(StatusCodes.Status500InternalServerError, bookedResult.ErrorMessage);

                }
            }

            var bookedSet = bookedResult.Data.ToHashSet();

            var step = TimeSpan.FromMinutes(slotMinutes);
            var available = new List<string>();

            foreach (var s in daySchedules)
            {
                for (var t = s.StartTime; t.Add(step) <= s.EndTime; t = t.Add(step))
                {
                    var slot = t.ToString(@"hh\:mm");
                    if (!bookedSet.Contains(slot))
                        available.Add(slot);
                }
            }

            return Ok(available.OrderBy(x => x).ToList());
        }
        
        [HttpPost("addappointment", Name = "AddNewAppointment")]
        [ProducesResponseType(typeof(AppointmentDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<AppointmentDto>> AddNewAppointment(CreateAppointmentDto app, CancellationToken ct = default)
        {
            if (app == null || app.PatientID <= 0 || app.DoctorID <= 0 || app.UserID <= 0 || app.ServiceID <= 0 || app.AppointmentDate <= DateTime.Now)
            {
                return BadRequest("Appointment data is required.");
            }

            Appointment a = new Appointment
            {
                PatientID = app.PatientID,
                DoctorID = app.DoctorID,
                UserID = app.UserID,
                ServiceID = app.ServiceID,
                AppointmentDate = app.AppointmentDate,
                Status = app.Status ?? "Pending",
                Notes = app.Notes
            };

            var result = await _appointmentServices.AddNewAppointment(a, ct);
            if (!result.IsSuccess)
            {
                switch (result.ErrorType)
                {
                    case enServiceErrorType.Validation:
                        return BadRequest(result.ErrorMessage);
                    case enServiceErrorType.NotFound:
                        return NotFound(result.ErrorMessage);
                    case enServiceErrorType.Conflict:
                        return Conflict(result.ErrorMessage);
                    default:
                        return StatusCode(StatusCodes.Status500InternalServerError, result.ErrorMessage);
                }
            }

            var r = await _appointmentServices.GetAppointmentByID(result.Data, ct);
            if (!r.IsSuccess)
            {
                switch (r.ErrorType)
                {
                    case enServiceErrorType.Validation:
                        return BadRequest(r.ErrorMessage);
                    case enServiceErrorType.NotFound:
                        return NotFound(r.ErrorMessage);
                    default:
                        return StatusCode(StatusCodes.Status500InternalServerError, r.ErrorMessage);
                }
            }

            if (r.Data == null)
            {
                return NotFound($"There Is No Appointment With ID: {result.Data}");
            }

            var f = r.Data;
            var dto = new AppointmentDto
            {
                AppointmentID = f.AppointmentID,
                PatientID = f.PatientID,
                PatientName = f.PatientName,
                DoctorID = f.DoctorID,
                DoctorName = f.DoctorName,
                SpecialtyName = f.SpecialtyName,
                ServiceID = f.ServiceID,
                ServiceName = f.ServiceName,
                AppointmentDate = f.AppointmentDate,
                Status = f.Status,
                Notes = f.Notes
            };

            return CreatedAtRoute("GetAppointmentById", new { id = result.Data }, dto);
        }

        [HttpPut("updateappointment", Name = "UpdateAppointment")]
        [ProducesResponseType(typeof(AppointmentDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<AppointmentDto>> UpdateAppointment(UpdateAppointmentDto appointment, CancellationToken ct = default)
        {
            if (appointment == null || appointment.AppointmentID <= 0)
                return BadRequest("Invalid or mismatched appointment identifier.");

            if (appointment.PatientID <= 0 || appointment.DoctorID <= 0 || appointment.UserID <= 0 || appointment.ServiceID <= 0 || appointment.AppointmentDate == default)
                return BadRequest("Appointment data is required.");

            var entity = new Appointment
            {
                AppointmentID = appointment.AppointmentID,
                PatientID = appointment.PatientID,
                DoctorID = appointment.DoctorID,
                UserID = appointment.UserID,
                ServiceID = appointment.ServiceID,
                AppointmentDate = appointment.AppointmentDate,
                Status = appointment.Status,
                Notes = appointment.Notes
            };

            var result = await _appointmentServices.UpdateAppointment(entity, ct);
            if (!result.IsSuccess)
            {
                switch (result.ErrorType)
                {
                    case enServiceErrorType.Validation:
                        return BadRequest(result.ErrorMessage);
                    case enServiceErrorType.NotFound:
                        return NotFound(result.ErrorMessage);
                    case enServiceErrorType.Conflict:
                        return Conflict(result.ErrorMessage);
                    default:
                        return StatusCode(StatusCodes.Status500InternalServerError, result.ErrorMessage);
                }
            }

            var updated = await _appointmentServices.GetAppointmentByID(appointment.AppointmentID, ct);
            if (!updated.IsSuccess)
            {
                switch (updated.ErrorType)
                {
                    case enServiceErrorType.Validation:
                        return BadRequest(updated.ErrorMessage);
                    case enServiceErrorType.NotFound:
                        return NotFound(updated.ErrorMessage);
                    default:
                        return StatusCode(StatusCodes.Status500InternalServerError, updated.ErrorMessage);
                }
            }

            if (updated.Data == null)
                return NotFound($"There Is No Appointment With ID: {appointment.AppointmentID}");

            var f = updated.Data;
            var dto = new AppointmentDto
            {
                AppointmentID = f.AppointmentID,
                PatientID = f.PatientID,
                PatientName = f.PatientName,
                DoctorID = f.DoctorID,
                DoctorName = f.DoctorName,
                SpecialtyName = f.SpecialtyName,
                ServiceID = f.ServiceID,
                ServiceName = f.ServiceName,
                AppointmentDate = f.AppointmentDate,
                Status = f.Status,
                Notes = f.Notes
            };

            return Ok(dto);
        }

    }
}