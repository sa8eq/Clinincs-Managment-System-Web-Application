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

    }
}
