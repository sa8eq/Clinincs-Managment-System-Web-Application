using CMSApi.DTOs.DoctoDTOs;
using CMSApi.DTOs.DoctoDTOs.CMSApi.DTOs.DoctorsDTOs;
using CMSApi.DTOs.DoctorsDTOs;
using CMSApi.DTOs.PatientDTOs;
using CMSData.Repos.Doctors;
using CMSEntities;
using CMSLogic;
using CMSLogic.Doctors;
using CMSLogic.Patients;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Net;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;


namespace CMSApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorController : ControllerBase
    {
        private readonly DoctorServices _doctorServices;

        public DoctorController(DoctorServices doctorServices)
        {
            _doctorServices = doctorServices ?? throw new ArgumentNullException(nameof(doctorServices));
        }

        [HttpGet("all", Name = "GetAllDoctors")]
        [ProducesResponseType(typeof(List<AllDoctorsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<AllDoctorsDto>>> GetAllDoctors(int pageNumber = 1, int pageSize = 1, CancellationToken ct = default)
        {
            if (pageNumber < 1 || pageSize < 1 || pageSize > 100)
            {
                return BadRequest();
            }

            List<AllDoctorsDto> d = new List<AllDoctorsDto>();

            var s = await _doctorServices.GetAllDoctors(pageNumber, pageSize, ct);

            if (s.IsSuccess && s.Data != null)
            {
                foreach (var c in s.Data)
                {
                    d.Add(new AllDoctorsDto
                    {
                        DoctorID = c.DoctorID,
                        FullName = c.FullName,
                        SpecialtyName = c.SpecialtyName,
                        LicenseNumber = c.LicenseNumber,
                        Phone = c.Phone,
                        IsActive = c.IsActive,

                    });
                }
                return Ok(d);
            }
            return NotFound();


        }

        [HttpGet("GetDoctorByID/{id:int}", Name ="GetDoctorByID")]
        [ProducesResponseType(typeof(DoctorDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<DoctorDto>> GetDoctorById(int id, CancellationToken ct = default)
        {
            if(id<1)
            {
                return BadRequest("Invalid ID, ID Must be Greater Than 0");
            }
            var s = await _doctorServices.GetDoctorByID(id, ct);
            if(!s.IsSuccess || s.Data == null)
            {
                return NotFound();
            }
            var f = s.Data;
            DoctorDto d = new DoctorDto
            {
                DoctorID = f.DoctorID,
                PersonID = f.PersonID,
                SpecialtyID = f.SpecialtyID,
                SpecialtyName = f.Specialty.SpecialtyName,
                LicenseNumber = f.LicenseNumber,
                HireDate = f.HireDate,
                IsActive = f.IsActive,

                FirstName = f.Person.FirstName,
                SecondName = f.Person.SecondName,
                ThirdName = f.Person.ThirdName,
                LastName = f.Person.LastName,
                Gender = f.Person.Gender,
                DateOfBirth = f.Person.DateOfBirth,

                Phone = f.Person.Phone,
                Email = f.Person.Email,
                Address = f.Person.Address,
                CreatedAt = f.Person.CreatedAt
            };
            return Ok(d);
        }

        [HttpGet("by-license/{licenseNumber}", Name ="GetDoctorByLicenseNumber")]
        [ProducesResponseType(typeof(DoctorDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<DoctorDto>> GetDoctorByLicenseNumber(string licenseNumber, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(licenseNumber))
            {
                return BadRequest("Invalid License Number");
            }
            var s = await _doctorServices.GetDoctorByLicenseNumber(licenseNumber, ct);
            if (!s.IsSuccess || s.Data == null)
            {
                return NotFound();
            }
            var f = s.Data;
            DoctorDto d = new DoctorDto
            {
                DoctorID = f.DoctorID,
                PersonID = f.PersonID,
                SpecialtyID = f.SpecialtyID,
                SpecialtyName = f.Specialty.SpecialtyName,
                LicenseNumber = f.LicenseNumber,
                HireDate = f.HireDate,
                IsActive = f.IsActive,

                FirstName = f.Person.FirstName,
                SecondName = f.Person.SecondName,
                ThirdName = f.Person.ThirdName,
                LastName = f.Person.LastName,
                Gender = f.Person.Gender,
                DateOfBirth = f.Person.DateOfBirth,

                Phone = f.Person.Phone,
                Email = f.Person.Email,
                Address = f.Person.Address,
                CreatedAt = f.Person.CreatedAt
            };
            return Ok(d);
        }

        [HttpGet("exists-by-license/{licenseNumber}", Name ="IsDoctorExistByLicenseNumber")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<bool>> IsDoctorExistsByLicenseNumber(string licenseNumber, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(licenseNumber))
            {
                return BadRequest("Invalid License Number");
            }

            var result = await _doctorServices.IsDoctorExistsByLicenseNumber(licenseNumber, ct);
            if (result.IsSuccess)
            {
                return Ok(result.Data);
            }

            return result.ErrorType switch
            {
                enServiceErrorType.Validation => BadRequest(result.ErrorMessage),
                enServiceErrorType.NotFound => NotFound(result.ErrorMessage),
                enServiceErrorType.Conflict => Conflict(result.ErrorMessage),
                _ => StatusCode(StatusCodes.Status500InternalServerError, result.ErrorMessage)
            };
        }

        [HttpPost(("AddDoctor"),Name = "AddNewDoctor")]
        [ProducesResponseType(typeof(DoctorDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<DoctorDto>> AddNewDoctor(CreateDoctorDto dto, CancellationToken ct = default)
        {
            if (dto == null)
            {
                return BadRequest();
            }

            Person p = new Person
            {
                FirstName = dto.FirstName,
                SecondName = dto.SecondName,
                ThirdName = dto.ThirdName,
                LastName = dto.LastName,
                Gender = dto.Gender,
                DateOfBirth = dto.DateOfBirth,
                Phone = dto.Phone,
                Email = dto.Email,
                Address = dto.Address
            };

            Doctor d = new Doctor
            {
                SpecialtyID = dto.SpecialtyID,
                LicenseNumber = dto.LicenseNumber,
                HireDate = DateTime.Today,
                IsActive = dto.IsActive
            };

            var result = await _doctorServices.AddNewDoctor(d, p, ct);

            if (!result.IsSuccess || result.Data <= 0)
            {
                return result.ErrorType switch
                {
                    enServiceErrorType.Validation => BadRequest(result.ErrorMessage),
                    enServiceErrorType.Conflict => Conflict(result.ErrorMessage),
                    _ => StatusCode(StatusCodes.Status500InternalServerError, result.ErrorMessage)
                };
            }

            var doctorDto = new DoctorDto
            {
                DoctorID = result.Data,
                PersonID = p.PersonID,
                FirstName = p.FirstName ?? string.Empty,
                SecondName = p.SecondName ?? string.Empty,
                ThirdName = p.ThirdName ?? string.Empty,
                LastName = p.LastName ?? string.Empty,
                Gender = p.Gender,
                DateOfBirth = p.DateOfBirth,
                Phone = p.Phone,
                Email = p.Email,
                Address = p.Address,
                SpecialtyID = d.SpecialtyID,
                LicenseNumber = d.LicenseNumber,
                HireDate = d.HireDate,
                IsActive = d.IsActive,
                CreatedAt = p.CreatedAt
            };

            return CreatedAtRoute("GetDoctorByID", new { id = doctorDto.DoctorID }, doctorDto);
        }

        [HttpPut(("UpdateDoctor"),Name = "UpdateDoctor")]
        [ProducesResponseType(typeof(DoctorDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<DoctorDto>> UpdateDoctor(UpdateDoctorDto dto, CancellationToken ct = default)
        {
            if (dto == null || dto.DoctorID < 1 || dto.PersonID < 1)
            {
                return BadRequest("Invalid doctor or person identifier.");
            }

            Person person = new Person
            {
                PersonID = dto.PersonID,
                FirstName = dto.FirstName,
                SecondName = dto.SecondName,
                ThirdName = dto.ThirdName,
                LastName = dto.LastName,
                Gender = dto.Gender,
                DateOfBirth = dto.DateOfBirth,
                Phone = dto.Phone,
                Email = dto.Email,
                Address = dto.Address
            };

            Doctor doctor = new Doctor
            {
                DoctorID = dto.DoctorID,
                PersonID = dto.PersonID,
                SpecialtyID = dto.SpecialtyID,
                LicenseNumber = dto.LicenseNumber,
                HireDate = dto.HireDate,
                IsActive = dto.IsActive
            };

            var result = await _doctorServices.UpdateDoctor(doctor, person, ct);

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

            var responseDto = new DoctorDto
            {
                DoctorID = doctor.DoctorID,
                PersonID = person.PersonID,
                SpecialtyID = doctor.SpecialtyID,
                LicenseNumber = doctor.LicenseNumber,
                HireDate = doctor.HireDate,
                IsActive = doctor.IsActive,
                FirstName = person.FirstName,
                SecondName = person.SecondName,
                ThirdName = person.ThirdName,
                LastName = person.LastName,
                Gender = person.Gender,
                DateOfBirth = person.DateOfBirth,
                Phone = person.Phone,
                Email = person.Email,
                Address = person.Address
            };

            return Ok(responseDto);
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteDoctor(int id, CancellationToken ct = default)
        {
            var result = await _doctorServices.DeleteDoctor(id, ct);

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

            return NoContent();
        }

   
    }
}