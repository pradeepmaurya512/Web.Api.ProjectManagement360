using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.DL.Contract;
using ProjectManagement.DL.Model;

namespace Web.Api.ProjectManagement360.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccount _account;
        public AccountController(IAccount account)
        {
            _account = account;
        }

        [HttpPost]
        [AllowAnonymous]
        [Route("Login")]
        public IActionResult Login([FromBody] LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result =_account.Login(model.Email,model.Password);
                if (result)
                    return Ok("Valid user");
            }
            return BadRequest("Invalid user");
        }
        [HttpPost]
        [Route("ForgotPassword")]
        public IActionResult ForgotPassword([FromBody] LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = _account.ForgotPassword(model.Email, model.Password,model.NewPassword);
            }
            return Ok();
        }
      
        //[HttpPost]
        //[Route("ResetPassword")]
        //public IActionResult ResetPassword([FromBody] LoginViewModel model)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        var result = _account.ResetPassword(model.Email, model.Password);
        //    }
        //    return Ok();
        //}
    }
}
