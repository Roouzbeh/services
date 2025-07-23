using SmsProvider.Models;

namespace SmsProvider.Services
{
    public interface ISmsService
    {
        public Task<SendSmsResponseModel> SendSms(SendSmsModel senderModel);

        public Task<ReportSmsResponseModel> ReportSms(string[] messageId);
        
        public Task UpdateStatusSms(UpdateSmsStatusModel updateSmsStatusModel);
    }
}
