using Microsoft.AspNetCore.Mvc;
using Serilog;
using SmsProvider.Models;
using SmsProvider.Services;
 using System.Text.Json;
using static SmsProvider.Data.AppDbContext;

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

                Log.Information("Test SendSms log at {Time}", DateTime.UtcNow);
                Log.Information("The Parameters is SendSmsModel {SendSmsModel} and token {token}", JsonSerializer.Serialize(senderModel), token);

                if (token != validToken)
                {
                    return Unauthorized("Invalid token.");
                }

               
                 var _result = await _smsService.SendSms(senderModel);
                 return Ok(_result);
               
             
            }
            catch (Exception ex)
            {
                Log.Error("Something went wrong! the exception is {ex.Message}",ex.Message);
                throw new Exception(ex.Message);
            }

        }

        [HttpPost("ReportSms")]
        public async Task<IActionResult> ReportSms([FromBody] string[] messageId)
        {
            try
            {
                Log.Information("Test ReportSms log at {Time}", DateTime.UtcNow);
                Log.Information("The Parameters is MessageIds {messageId}", messageId);

                var _result = await _smsService.ReportSms(messageId);
               return Ok(_result);
            }
            catch (Exception ex)
            {
                Log.Error("Something went wrong! the exception is {ex.Message}", ex.Message);
                throw new Exception(ex.Message);
            }
           
         }


        [HttpPost("UpdateStatus")]
        public async Task<IActionResult> UpdateSmsStatus([FromBody] UpdateSmsStatusModel updateSmsStatusModel)
        {
            try
            {
                Log.Information("Test UpdateSmsStatus (WebHook) log at {Time}", DateTime.UtcNow);
                 Log.Information("The Parameters is UpdateSmsStatusModel: {ModelJson}", JsonSerializer.Serialize(updateSmsStatusModel));

                await _smsService.UpdateStatusSms(updateSmsStatusModel);
                return Ok();
            }
            catch (Exception ex)
            {
                Log.Error("Something went wrong! the exception is {ex.Message}", ex.Message);

                throw new Exception(ex.Message);
            }

        }

    }
}
