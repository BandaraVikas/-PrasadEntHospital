using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using PrasadEntHospital.BusinessAccessLayer.Interface;

namespace PrasadEntHospital.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RegisterController : Controller
    {
        private readonly IRegisterBusinessService _registerBusinessService;

        public RegisterController(IRegisterBusinessService registerBusinessService)
        {
            _registerBusinessService = registerBusinessService;
        }

        [HttpPost("UserRegister")]
        public async Task<IActionResult> RegsiterUser(string userName, string email, string password)
        {
            try
            {
                if (string.IsNullOrEmpty(userName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                {
                    return BadRequest("Username, email, and password fields are required.");
                }

                var result = await _registerBusinessService.RegsiterUser(userName, email, password);

                return result == -1 ? BadRequest("Email Already Exists") : Ok("Register SucessFully");

            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpPost("CreateUser")]
        public async Task<IActionResult> CreateUser(string email, string passcode)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(passcode))
                {
                    BadRequest("email and passcode fields are required");
                }

                var result = await _registerBusinessService.CreateUser(email, passcode);
                return result == -1 ? Conflict("Email does not exist.")
                       : result == -2 ? Conflict("User account is inactive. Please contact support.")
                       : result == -3 ? Conflict("Invalid password. Please try again.") :
                       Ok("Login successful.");
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpPost("Login")]
        public async Task<IActionResult> LoginAuthentication(string email, string passcode)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(passcode))
                {
                    BadRequest("Email passcode fields are required");
                }

                var result = await _registerBusinessService.LoginAuthentication(email, passcode);

                return result == -1 ? Conflict("Email not found'")
                    : result == -2 ? Conflict("Invalid passcode")
                    : result == -3 ? Conflict("Account is inactive")
                    : Ok("Login successful");
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpPut("ChangePasscode")]
        public async Task<IActionResult> ChangePassword(int userId, string oldpasscode, string newpasscode)
        {
            try
            {
                if (userId <= 0 || string.IsNullOrWhiteSpace(oldpasscode) || string.IsNullOrWhiteSpace(newpasscode))
                {
                    BadRequest("userId,oldpassword,newpassword fields are required");
                }

                var result = await _registerBusinessService.ChangePassword(userId, oldpasscode, newpasscode);
                return result == -1 ? Conflict("Invalid UserId or OldPassCode")
                    : Ok("Password changed successfully");
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPassword(string email, string newPassword)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(newPassword))
                {
                    BadRequest("email newPassword fields are required");
                }

                var result = await _registerBusinessService.ResetPassword(email, newPassword);

                return result == -1 ? Conflict("The Email Address You Entered Was Not Found") : Ok("Password Reset Successfully ");

            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
