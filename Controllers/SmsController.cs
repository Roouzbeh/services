using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmsProvider.Models;
using SmsProvider.Services;

namespace SmsProvider.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SmsController(ISmsService _smsService) : ControllerBase
    {
       
        [HttpPost("SendSms")]
        public async Task<IActionResult> SendSms([FromBody] SendSmsModel senderModel,[FromHeader] string token)
        {
            try
            {
                const string validToken = "xcvyui123kdjfh#$%";

                if (token != validToken)
                {
                    return Unauthorized("Invalid token.");
                }

               
                 var _result = await _smsService.SendSms(senderModel);
                 return Ok(_result);
               
             
            }
            catch (Exception ex)
            {
                //_result.Messages = new List<string>() { ex.ToString() };
                throw new Exception(ex.Message);
            }

        }

        [HttpPost("ReportSms")]
        public async Task<IActionResult> ReportSms([FromBody] string[] messageId)
        {
            try
            {
                var _result = await _smsService.ReportSms(messageId);
               return Ok(_result);
            }
            catch (Exception ex)
            {
               
                throw new Exception(ex.Message);
            }
           
         }


        [HttpPost("UpdateStatus")]
        public async Task<IActionResult> UpdateSmsStatus([FromBody] UpdateSmsStatusModel updateSmsStatusModel)
        {
            try
            {
                await _smsService.UpdateStatusSms(updateSmsStatusModel);
                return Ok();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

    }
}
