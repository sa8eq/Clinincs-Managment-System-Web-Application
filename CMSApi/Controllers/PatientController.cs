using CMSApi.DTOs.PatientDTOs;
using CMSEntities;
using CMSLogic;
using CMSLogic.Patients;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
namespace CMSApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        private readonly PatientServices _patientServices;
        public PatientController(PatientServices patientServices)
        {
            _patientServices = patientServices;
        }

        [HttpGet("{id:int}", Name = "GetPatientByID")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(PatientDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PatientDto>> GetPatientByID(int id, CancellationToken ct = default)
        {
            if(id<1)
            {
                return BadRequest();
            }
            var p = await _patientServices.GetPatientByID(id, ct);

            if(p.IsSuccess && p.Data != null)
            {
                var c = p.Data;
                PatientDto dto = new PatientDto();

                dto.FirstName = c.Person.FirstName ?? string.Empty;
                dto.SecondName = c.Person.SecondName ?? string.Empty;
                dto.ThirdName = c.Person.ThirdName ?? string.Empty;
                dto.LastName = c.Person.LastName ?? string.Empty;

                dto.PatientID = c.PatientID;
                dto.PersonID = c.PersonID;
                dto.BloodType = c.BloodType;
                if(c.InsuranceCompanyID > 0)
                {
                    dto.InsuranceCompanyID = c.InsuranceCompanyID;
                    dto.InsuranceCompanyName = c.InsuranceCompany?.CompanyName;
                    dto.InsurancePolicyNumber = c.InsurancePolicyNumber;
                }
                dto.EmergencyContactPhone = c.EmergencyContactPhone;
                dto.Gender = c.Person.Gender;
                dto.DateOfBirth = c.Person.DateOfBirth;
                dto.Phone = c.Person.Phone;
                dto.Email = c.Person.Email;
                dto.Address = c.Person.Address;
                dto.CreatedAt = c.Person.CreatedAt;

                return Ok(dto);
            }
            return NotFound();
        }

        [HttpGet("all", Name = "GetAllPatients")]
        [ProducesResponseType(typeof(IEnumerable<AllPatientsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<AllPatientsDto>>> GetAllPatients(int pageNumber = 1, int pageSize = 10, CancellationToken ct = default)
        {
            if (pageNumber < 1 || pageSize < 1 || pageSize > 100)
            {
                return BadRequest();
            }
            List<AllPatientsDto> pl = new List<AllPatientsDto>();

            var p = await _patientServices.GetAllPatients(pageNumber, pageSize, ct);

            if (p.IsSuccess && p.Data != null)
            {
                foreach (var c in p.Data)
                {
                    pl.Add(new AllPatientsDto
                    {
                        PatientID = c.PatientID,
                        FullName = c.FullName,
                        BloodType = c.BloodType,
                        InsuranceCompanyName = c.InsuranceCompanyName ?? "None",
                        InsurancePolicyNumber = c.InsurancePolicyNumber ?? "None",
                        EmergencyContactPhone = c.EmergencyContactPhone
                    }
                    );
                }
                return Ok(pl);
            }
            return NotFound();
        }


        [HttpGet("ByPerson/{personID:int}", Name = "GetPatientByPersonID")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(PatientDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PatientDto>> GetPatientByPersonID(int personID, CancellationToken ct = default)
        {
            if(personID < 1)
            {
                return BadRequest();
            }
            var p = await _patientServices.GetPatientByPersonID(personID, ct);

            if (p.IsSuccess && p.Data != null)
            {
                var c = p.Data;
                PatientDto dto = new PatientDto();

                dto.FirstName = c.Person.FirstName ?? string.Empty;
                dto.SecondName = c.Person.SecondName ?? string.Empty;
                dto.ThirdName = c.Person.ThirdName ?? string.Empty;
                dto.LastName = c.Person.LastName ?? string.Empty;

                dto.PatientID = c.PatientID;
                dto.PersonID = c.PersonID;
                dto.BloodType = c.BloodType;
                if (c.InsuranceCompanyID > 0)
                {
                    dto.InsuranceCompanyID = c.InsuranceCompanyID;
                    dto.InsuranceCompanyName = c.InsuranceCompany?.CompanyName;
                    dto.InsurancePolicyNumber = c.InsurancePolicyNumber;
                }
                dto.EmergencyContactPhone = c.EmergencyContactPhone;
                dto.Gender = c.Person.Gender;
                dto.DateOfBirth = c.Person.DateOfBirth;
                dto.Phone = c.Person.Phone;
                dto.Email = c.Person.Email;
                dto.Address = c.Person.Address;
                dto.CreatedAt = c.Person.CreatedAt;

                return Ok(dto);
            }
            return NotFound();
        }

        [HttpGet("ByPolicyNumber/{policyNumber}", Name = "GetPatientByInsurancePolicyNumber")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(PatientDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PatientDto>> GetPatientByInsurancePolicyNumber(string policyNumber, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(policyNumber))
            {
                return BadRequest();
            }
            var p = await _patientServices.GetPatientByInsurancePolicyNumber(policyNumber, ct);

            if (p.IsSuccess && p.Data != null)
            {
                var c = p.Data;
                PatientDto dto = new PatientDto();

                dto.FirstName = c.Person.FirstName ?? string.Empty;
                dto.SecondName = c.Person.SecondName ?? string.Empty;
                dto.ThirdName = c.Person.ThirdName ?? string.Empty;
                dto.LastName = c.Person.LastName ?? string.Empty;

                dto.PatientID = c.PatientID;
                dto.PersonID = c.PersonID;
                dto.BloodType = c.BloodType;
                if (c.InsuranceCompanyID > 0)
                {
                    dto.InsuranceCompanyID = c.InsuranceCompanyID;
                    dto.InsuranceCompanyName = c.InsuranceCompany?.CompanyName;
                    dto.InsurancePolicyNumber = c.InsurancePolicyNumber;
                }
                dto.EmergencyContactPhone = c.EmergencyContactPhone;
                dto.Gender = c.Person.Gender;
                dto.DateOfBirth = c.Person.DateOfBirth;
                dto.Phone = c.Person.Phone;
                dto.Email = c.Person.Email;
                dto.Address = c.Person.Address;
                dto.CreatedAt = c.Person.CreatedAt;

                return Ok(dto);
            }
            return NotFound();
        }


        [HttpGet("IsPatientExistByPersonID/{personID:int}", Name = "IsPatientExistByPersonID")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> IsPatientExistByPersonID(int personID, CancellationToken ct = default)
        {
            if (personID < 1)
            {
                return BadRequest();
            }

            var result = await _patientServices.IsPatientExistsByPersonID(personID, ct);

            if (!result.IsSuccess)
            {
                return result.ErrorType == enServiceErrorType.Validation
                    ? BadRequest(result.ErrorMessage)
                    : StatusCode(StatusCodes.Status500InternalServerError, result.ErrorMessage);
            }

            return Ok(result.Data);
        }


        [HttpGet("IsPatientExistByInsurancePolicyNumber/{policyNumber}", Name = "IsPatientExistByInsurancePolicyNumber")]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> IsPatientExistByInsurancePolicyNumber(string policyNumber, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(policyNumber))
            {
                return BadRequest();
            }

            var result = await _patientServices.IsPatientExistsByInsurancePolicyNumber(policyNumber, ct);

            if (!result.IsSuccess)
            {
                return result.ErrorType == enServiceErrorType.Validation
                    ? BadRequest(result.ErrorMessage)
                    : StatusCode(StatusCodes.Status500InternalServerError, result.ErrorMessage);
            }

            return Ok(result.Data);
        }

        [HttpPost(Name = "AddNewPatient")]
        [ProducesResponseType(typeof(PatientDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PatientDto>> AddNewPatient(CreatePatientDto newP, CancellationToken ct = default)
        {
            if (newP == null)
            {
                return BadRequest();
            }

            Person per = new Person
            {
                FirstName = newP.FirstName,
                SecondName = newP.SecondName,
                ThirdName = newP.ThirdName,
                LastName = newP.LastName,
                Gender = newP.Gender,
                DateOfBirth = newP.DateOfBirth,
                Phone = newP.Phone,
                Email = newP.Email,
                Address = newP.Address
            };

            Patient p = new Patient
            {
                BloodType = newP.BloodType,
                InsuranceCompanyID = newP.InsuranceCompanyID,
                InsurancePolicyNumber = newP.InsurancePolicyNumber,
                EmergencyContactPhone = newP.EmergencyContactPhone
            };

            var result = await _patientServices.AddNewPatient(p, per, ct);

            if (!result.IsSuccess || result.Data <= 0)
            {
                return result.ErrorType switch
                {
                    enServiceErrorType.Validation => BadRequest(result.ErrorMessage),
                    enServiceErrorType.Conflict => Conflict(result.ErrorMessage),
                    _ => StatusCode(StatusCodes.Status500InternalServerError, result.ErrorMessage)
                };
            }

            var dto = new PatientDto
            {
                PatientID = result.Data,
                FirstName = per.FirstName ?? string.Empty,
                SecondName = per.SecondName ?? string.Empty,
                ThirdName = per.ThirdName ?? string.Empty,
                LastName = per.LastName ?? string.Empty,
                BloodType = p.BloodType,
                InsuranceCompanyID = p.InsuranceCompanyID,
                InsurancePolicyNumber = p.InsurancePolicyNumber,
                EmergencyContactPhone = p.EmergencyContactPhone,
                Gender = per.Gender,
                DateOfBirth = per.DateOfBirth,
                Phone = per.Phone,
                Email = per.Email,
                Address = per.Address
            };

            return CreatedAtRoute("GetPatientByID", new { id = dto.PatientID }, dto);
        }


        [HttpPut(Name = "UpdatePatient")]
        [ProducesResponseType(typeof(PatientDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PatientDto>> UpdatePatient(UpdatePatientDto patient, CancellationToken ct = default)
        {
            if(patient == null || patient.PatientID < 1 || patient.PersonID < 1)
            {
                return BadRequest("Invalid patient or person identifier.");
            }
            Person p = new Person
            {
                PersonID = patient.PersonID,
                FirstName = patient.FirstName,
                SecondName = patient.SecondName ?? null,
                ThirdName = patient.ThirdName ?? null,
                LastName = patient.LastName,
                Email = patient.Email,
                Phone = patient.Phone,
                Address = patient.Address,

            };
            Patient pt = new Patient
            {
                PatientID = patient.PatientID,
                PersonID = patient.PersonID,
                BloodType = patient.BloodType,
                EmergencyContactPhone = patient.EmergencyContactPhone,
                InsuranceCompanyID = patient.InsuranceCompanyID ?? null,
                InsurancePolicyNumber = patient.InsurancePolicyNumber ?? null
            };


            var result = await _patientServices.UpdatePatient(pt, p, ct);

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

            var responseDto = new PatientDto
            {
                PatientID = pt.PatientID,
                PersonID = p.PersonID,
                FirstName = p.FirstName,
                SecondName = p.SecondName,
                ThirdName = p.ThirdName,
                LastName = p.LastName,
                Email = p.Email,
                Phone = p.Phone,
                Address = p.Address,
                BloodType = pt.BloodType,
                InsuranceCompanyID = pt.InsuranceCompanyID,
                InsurancePolicyNumber = pt.InsurancePolicyNumber,
                EmergencyContactPhone = pt.EmergencyContactPhone
            };

            return Ok(responseDto);
        }


        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeletePatient(int id, CancellationToken ct = default)
        {
            var result = await _patientServices.DeletePatient(id, ct);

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
