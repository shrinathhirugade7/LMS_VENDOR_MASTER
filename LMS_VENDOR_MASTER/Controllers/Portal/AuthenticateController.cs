using Helper_Master.Interfaces.IPortal;
using Helper_Master.Masters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMS_VENDOR_MASTER.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticateController : ControllerBase
    {
        IAuthService _IAuthService;
        public AuthenticateController(IAuthService AuthService)
        {
            _IAuthService = AuthService;
        }
        [Route("Login")]
        [HttpPost]
        public async Task<ActionResult> Login([FromBody] AuthenticateData obj)
        {
            AuthenticateData objuserMaster = new AuthenticateData();
            try
            {
                var getLoginDetailsTask =
                   Task.Run(() =>
                   {
                       objuserMaster = _IAuthService.Login(obj);
                   });
                await (getLoginDetailsTask);

                //if (objuserMaster.EmployeeId > 0)
                //{
                //    return Ok(objuserMaster);

                //}
                //else
                //{
                //    return Ok(objuserMaster);
                //}

                return Ok(objuserMaster);

            }
            catch (Exception ex)
            {
                return StatusCode(HttpContext.Response.StatusCode, ex.Message);
            }
        }
        [Route("Logout")]
        [HttpPost]
        [Authorize]
        public async Task<ActionResult> UserLogout([FromBody] AuthenticateData obj)
        {
            AuthenticateData objuserMaster = new AuthenticateData();
            string ResultMessage = string.Empty;
            try
            {
                    var getLogoutDetailsTask = Task.Run(() => { objuserMaster.Result = _IAuthService.Logout(obj); });
                    await Task.WhenAll(getLogoutDetailsTask);
                    if (objuserMaster.Result == "Invalid token")
                    {
                        return Ok(objuserMaster.Result);
                    }
                    else
                    {
                        return Ok(objuserMaster);
                    }
            }
            catch (Exception ex)
            {
                return StatusCode(HttpContext.Response.StatusCode, ex.Message);
            }
        }

        [Route("OTPVerification")]
        [HttpPost]
        public async Task<ActionResult> OTPVerification([FromBody] OTPData obj)
        {
            OTPData objotpMaster = new OTPData();
            string ResultMessage = string.Empty;
            try
            {
                if (User.Identity.IsAuthenticated)
                {

                    var getLogoutDetailsTask = Task.Run(() => { objotpMaster = _IAuthService.OTPVerification(obj); });
                    await Task.WhenAll(getLogoutDetailsTask);
                    return Ok(objotpMaster);
                }
                else return Unauthorized();
            }
            catch (Exception ex)
            {
                return StatusCode(HttpContext.Response.StatusCode, ex.Message);
            }
        }

        [Route("ResendOTP")]
		[HttpPost]
        [Authorize]
        public async Task<ActionResult> ResendOTP([FromBody] OTPData obj)
		{
			OTPData objotpMaster = new OTPData();
			string ResultMessage = string.Empty;
			try
			{
				
					var getLogoutDetailsTask = Task.Run(() => { objotpMaster = _IAuthService.ResendOTP(obj); });
				    await Task.WhenAll(getLogoutDetailsTask);
				    return Ok(objotpMaster);
			}
			catch (Exception ex)
			{
				return StatusCode(HttpContext.Response.StatusCode, ex.Message);
			}
		}
	}
}
