using CMSApi.DTOs.UserDTOs;
using CMSApi.Global;
using CMSEntities;
using CMSLogic;
using CMSLogic.Users;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
namespace CMSApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserServices _userServices;
        public UserController(UserServices userServices)
        {
            _userServices = userServices;
        }

        [HttpGet("by-id{id:int}", Name = "GetUserById")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<UserDto>> GetUserById(int id, CancellationToken ct = default)
        {
            if (id < 1)
            {
                return BadRequest("The User ID Must Be Greater Than 0");
            }
            var result = await _userServices.GetUserByID(id, ct);
            if (!result.IsSuccess)
            {
                switch (result.ErrorType)
                {
                    case enServiceErrorType.Validation:
                        return BadRequest(result.ErrorMessage);

                    case enServiceErrorType.NotFound:
                        return NotFound(result.ErrorMessage);

                    default:
                        return StatusCode(StatusCodes.Status500InternalServerError, result.ErrorMessage);
                }
            }
            User r = result.Data;
            UserDto u = new UserDto
            {
                UserID = r.UserID,
                PersonID = r.PersonID,
                Username = r.Username,
                RoleID = r.RoleID,
                RoleName = r.Role.RoleName,
                IsActive = r.IsActive,

                FirstName = r.Person.FirstName,
                SecondName = r.Person.SecondName,
                ThirdName = r.Person.ThirdName,
                LastName = r.Person.LastName,
                Gender = r.Person.Gender,
                DateOfBirth = r.Person.DateOfBirth,
                Phone = r.Person.Phone,
                Email = r.Person.Email,
                Address = r.Person.Address,
                CreatedAt = r.Person.CreatedAt

            };
            return Ok(u);
        }

        [HttpGet("all-users", Name ="GetAllUsers")]
        [ProducesResponseType(typeof(List<GetAllUsersDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<GetAllUsersDto>>> GetAllUsers(CancellationToken ct = default)
        {
            var result = await _userServices.GetAllUsers(ct);
            if(!result.IsSuccess)
            {
                switch(result.ErrorType)
                {
                    case enServiceErrorType.Validation:
                        return BadRequest(result.ErrorMessage);

                    case enServiceErrorType.NotFound:
                        return NotFound(result.ErrorMessage);

                    default:
                        return StatusCode(StatusCodes.Status500InternalServerError, result.ErrorMessage);

                }
            }
            if(result.Data==null || result.Data.Count < 1)
            {
                return NotFound("There Are No Users In The Database");
            }
            List<GetAllUsersDto> all = new List<GetAllUsersDto>();
            foreach(User u in result.Data)
            {
                all.Add(new GetAllUsersDto
                {
                    UserID = u.UserID,
                    PersonID = u.PersonID,
                    Username = u.Username,
                    RoleID = u.RoleID,
                    RoleName = u.Role.RoleName,
                    IsActive = u.IsActive,
                    FirstName = u.Person.FirstName,
                    SecondName = u.Person.SecondName,
                    ThirdName = u.Person.ThirdName,
                    LastName = u.Person.LastName
                });
            }
            return Ok(all);
        }

        
        
        [HttpGet("by-username/{username}", Name = "GetUserByUsername")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<UserDto>> GetUserByUsername(string username, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return BadRequest("Invalid Username");
            }
            var result = await _userServices.GetUserByUsername(username, ct);
            if (!result.IsSuccess)
            {
                switch (result.ErrorType)
                {
                    case enServiceErrorType.Validation:
                        return BadRequest(result.ErrorMessage);

                    case enServiceErrorType.NotFound:
                        return NotFound(result.ErrorMessage);

                    default:
                        return StatusCode(StatusCodes.Status500InternalServerError, result.ErrorMessage);
                }
            }
            User r = result.Data;
            UserDto u = new UserDto
            {
                UserID = r.UserID,
                PersonID = r.PersonID,
                Username = r.Username,
                RoleID = r.RoleID,
                RoleName = r.Role.RoleName,
                IsActive = r.IsActive,

                FirstName = r.Person.FirstName,
                SecondName = r.Person.SecondName,
                ThirdName = r.Person.ThirdName,
                LastName = r.Person.LastName,
                Gender = r.Person.Gender,
                DateOfBirth = r.Person.DateOfBirth,
                Phone = r.Person.Phone,
                Email = r.Person.Email,
                Address = r.Person.Address,
                CreatedAt = r.Person.CreatedAt

            };
            return Ok(u);
        }

        [HttpGet("by-person/{personId:int}", Name = "GetUserByPersonId")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<UserDto>> GetUserByPersonId(int personId, CancellationToken ct = default)
        {
            if (personId < 1)
            {
                return BadRequest("Person ID Must Be Greator Than 0");
            }
            var result = await _userServices.GetUserByPersonID(personId, ct);
            if (!result.IsSuccess)
            {
                switch (result.ErrorType)
                {
                    case enServiceErrorType.Validation:
                        return BadRequest(result.ErrorMessage);

                    case enServiceErrorType.NotFound:
                        return NotFound(result.ErrorMessage);

                    default:
                        return StatusCode(StatusCodes.Status500InternalServerError, result.ErrorMessage);
                }
            }
            User r = result.Data;
            UserDto u = new UserDto
            {
                UserID = r.UserID,
                PersonID = r.PersonID,
                Username = r.Username,
                RoleID = r.RoleID,
                RoleName = r.Role.RoleName,
                IsActive = r.IsActive,

                FirstName = r.Person.FirstName,
                SecondName = r.Person.SecondName,
                ThirdName = r.Person.ThirdName,
                LastName = r.Person.LastName,
                Gender = r.Person.Gender,
                DateOfBirth = r.Person.DateOfBirth,
                Phone = r.Person.Phone,
                Email = r.Person.Email,
                Address = r.Person.Address,
                CreatedAt = r.Person.CreatedAt

            };
            return Ok(u);
        }

        [HttpGet("isexists/by-username/{username}", Name = "IsUserExistByUsername")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<bool>> IsUserExistsByUsername(string username, CancellationToken ct = default)
        {
            if(string.IsNullOrWhiteSpace(username))
            {
                return BadRequest("Invalid Username");
            }
            var result = await _userServices.IsUserExistsByUsername(username, ct);

            if(!result.IsSuccess)
            {
                switch (result.ErrorType)
                {
                    case enServiceErrorType.Validation:
                        return BadRequest(result.ErrorMessage);

                    case enServiceErrorType.NotFound:
                        return NotFound(result.ErrorMessage);

                    default:
                        return StatusCode(StatusCodes.Status500InternalServerError, result.ErrorMessage);
                }
            }
            return Ok(result.Data);
        }

        [HttpGet("isexists/by-person/{personId:int}", Name = "IsUserExistByPersonID")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<bool>> IsUserExistsByPersonId(int personId, CancellationToken ct = default)
        {
            if(personId<1)
            {
                return BadRequest("Person ID Must Be Greater Than 0");
            }
            var result = await _userServices.IsUserExistsByPersonID(personId, ct);

            if (!result.IsSuccess)
            {
                switch (result.ErrorType)
                {
                    case enServiceErrorType.Validation:
                        return BadRequest(result.ErrorMessage);

                    case enServiceErrorType.NotFound:
                        return NotFound(result.ErrorMessage);

                    default:
                        return StatusCode(StatusCodes.Status500InternalServerError, result.ErrorMessage);
                }
            }
            return Ok(result.Data);
        }

        [HttpPost("adduser", Name = "AddNewUser")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<UserDto>> AddNewUser(CreateUserDto user, CancellationToken ct = default)
        {
            if(user==null)
            {
                return BadRequest();
            }
            Person p = new Person
            {
                FirstName = user.FirstName,
                SecondName = user.SecondName,
                ThirdName = user.ThirdName,
                LastName = user.LastName,
                Gender = user.Gender,
                DateOfBirth = user.DateOfBirth,
                Phone = user.Phone,
                Email = user.Email,
                Address = user.Address
            };
            User u = new User
            {
                Username = user.Username,
                PasswordHash = clsPasswordHasher.HashPassword(user.Password),
                RoleID = user.RoleID,
                IsActive = user.IsActive
            };

            var result = await _userServices.AddNewUser(u, p,ct);

            if(!result.IsSuccess || result.Data == 0)
            {
                switch (result.ErrorType)
                {
                    case enServiceErrorType.Validation:
                        return BadRequest(result.ErrorMessage);
                    case enServiceErrorType.Conflict:
                        return Conflict(result.ErrorMessage);
                    default:
                        return StatusCode(StatusCodes.Status500InternalServerError, result.ErrorMessage);
                }
            }
            var d = await _userServices.GetUserByID(result.Data, ct);
            if(d.IsSuccess)
            {
                UserDto dto = new UserDto
                {
                    PersonID = d.Data.PersonID,
                    FirstName = d.Data.Person.FirstName,
                    SecondName = d.Data.Person.SecondName,
                    ThirdName = d.Data.Person.ThirdName,
                    LastName = d.Data.Person.LastName,
                    Gender = d.Data.Person.Gender,
                    DateOfBirth = d.Data.Person.DateOfBirth,
                    Phone = d.Data.Person.Phone,
                    Email = d.Data.Person.Email,
                    Address = d.Data.Person.Address,
                    CreatedAt = d.Data.Person.CreatedAt,

                    UserID = d.Data.UserID,
                    Username = d.Data.Username,
                    RoleID = d.Data.RoleID,
                    IsActive = d.Data.IsActive,
                    RoleName = d.Data.Role.RoleName,

                };
                return CreatedAtRoute("GetUserById", new { id = dto.UserID }, dto);
            }
            return BadRequest();
        }

        [HttpPut("updateuser",Name = "UpdateUser")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<UserDto>> UpdateUser(UpdateUserDto user, CancellationToken ct = default)
        {
            if (user == null || user.UserID < 1 || user.PersonID < 1)
            {
                return BadRequest("Invalid user or person identifier.");
            }

            Person p = new Person
            {
                PersonID = user.PersonID,
                FirstName = user.FirstName,
                SecondName = user.SecondName,
                ThirdName = user.ThirdName,
                LastName = user.LastName,
                Gender = user.Gender,
                DateOfBirth = user.DateOfBirth,
                Phone = user.Phone,
                Email = user.Email,
                Address = user.Address
            };

            User o = new User
            {
                UserID = user.UserID,
                PersonID = user.PersonID,
                Username = user.Username,
                PasswordHash = string.IsNullOrWhiteSpace(user.Password)
                    ? string.Empty
                    : clsPasswordHasher.HashPassword(user.Password),
                RoleID = user.RoleID,
                IsActive = user.IsActive
            };

            var result = await _userServices.UpdateUser(o, p, ct);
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

            var updatedUser = await _userServices.GetUserByID(o.UserID, ct);
            if (!updatedUser.IsSuccess || updatedUser.Data == null)
            {
                return StatusCode(StatusCodes.Status200OK, new { UserID = o.UserID });
            }

            var s = updatedUser.Data;
            var responseDTO = new UserDto
            {
                UserID = s.UserID,
                PersonID = s.PersonID,
                Username = s.Username,
                RoleID = s.RoleID,
                RoleName = s.Role?.RoleName ?? string.Empty,
                IsActive = s.IsActive,
                FirstName = s.Person?.FirstName ?? string.Empty,
                SecondName = s.Person?.SecondName,
                ThirdName = s.Person?.ThirdName,
                LastName = s.Person?.LastName ?? string.Empty,
                Gender = s.Person?.Gender ?? 0,
                DateOfBirth = s.Person?.DateOfBirth ?? default,
                Phone = s.Person?.Phone ?? string.Empty,
                Email = s.Person?.Email ?? string.Empty,
                Address = s.Person?.Address ?? string.Empty,
                CreatedAt = s.Person?.CreatedAt ?? default
            };

            return Ok(responseDTO);
        }


        [HttpDelete("deleteuser/{id:int}", Name ="DeleteUser")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteUser(int id, CancellationToken ct = default)
        {
            if(id<=0)
            {
                return BadRequest("User ID Must Be Greater Than 0");
            }
            var result = await _userServices.DeleteUser(id, ct);
            if(!result.IsSuccess)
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
