using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.DL.Contract;
using ProjectManagement.DL.Model;
using System.Security.Principal;

namespace Web.Api.ProjectManagement360.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUsers _users;
        public UsersController(IUsers users)
        {
            _users = users;
        }

        [HttpPost]
        [Route("RegisterUser")]
        public IActionResult InsertUsers([FromBody] UsersModel usersData)
        {
            if (usersData == null)
                return BadRequest("Bad Request");

           var result = _users.CreateUsres(usersData);
            return Ok(result);
        }

        [HttpPost]
        [Route("ModifyUser")]
        public IActionResult UpdateUsers([FromBody] UsersModel usersData)
        {
            if (usersData == null)
                return BadRequest("Bad Request");
            var result = _users.UpdateUsres(usersData);
            return Ok(result);
        }

        [HttpPost]
        [Route("DeleteUsers")]
        public IActionResult DeleteUsers(int UserId)
        {
            if (UserId == null)
                return BadRequest("Bad Request");

            var result = _users.DeleteUsres(UserId);

            return Ok();
        }

        [HttpGet]
        [Route("VerifyEmail")]
        public IActionResult VerifyEmail(string EmailId)
        {
            if (string.IsNullOrWhiteSpace(EmailId))
                return BadRequest("Email is required.");

            var exists = _users.VerifyEmail(EmailId); // should return true if exists

            if (exists)
            {
                return BadRequest("This Email Id is already used.");
            }

            return Ok("Email is available.");
        }
    }
}
