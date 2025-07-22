using SmsProvider.Models;

namespace SmsProvider.Services
{
    public interface ISmsService
    {
        public Task<SendSmsResponseModel> SendSms(SendSmsSenderModel senderModel);

        public Task<ReportSmsResponseModel> ReportSms(string[] messageId);
        
    }
}
