using Microsoft.EntityFrameworkCore;
using SmsProvider.Data;
using SmsProvider.Models;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace SmsProvider.Services
{
    public class SmsService(IConfiguration configuration,AppDbContext _db, HttpClient _httpClient) :ISmsService
    {
        private readonly string _baseUrl = configuration["MyConfig:BaseUrl"];
        private readonly string _token = configuration["MyConfig:ApiKey"];
        private readonly string _sourceNumber = configuration["MyConfig:SourceNumber"];

        public async Task<ReportSmsResponseModel> ReportSms(string[] messageIds)
        {
            var endPoint = "/api/v1/sms/receive/deliverystatuswithtime";
            var fullUrl = $"{_baseUrl}{endPoint}";

            // Convert array to JSON (very important!)
            var json = JsonSerializer.Serialize(messageIds);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("X-API-KEY", _token);

            var response = await _httpClient.PostAsync(fullUrl, content);
            var responseBody = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonSerializer.Deserialize<ReportSmsResponseModel>(responseBody,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (apiResponse?.Result != null)
            {
                foreach (var item in apiResponse.Result)
                {
                    // Update each message in database
                    var message = await _db.Messages.FirstOrDefaultAsync(m => m.MessageId == item.messageId);
                    if (message != null)
                    {
                        message.Status = item.status;
                        message.DeliverTime = item.deliverTime;
                        // _db.Messages.Update(message); // optional in EF Core
                    }
                }

                await _db.SaveChangesAsync();
            }

            return apiResponse;
        }

        public Task<SendSmsResponseModel> SendSms(SendSmsSenderModel senderModel)
        {
            var endPoint = "/api/v1/sms/receive/deliverystatuswithtime";
            var fullUrl = $"{_baseUrl}{endPoint}";

            // Convert array to JSON (very important!)
            var json = JsonSerializer.Serialize(senderModel);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("X-API-KEY", _token);

            var response = await _httpClient.PostAsync(fullUrl, content);
            var responseBody = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonSerializer.Deserialize<ReportSmsResponseModel>(responseBody,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (apiResponse?.Result != null)
            {
                foreach (var item in apiResponse.Result)
                {
                    // Update each message in database
                    var message = await _db.Messages.FirstOrDefaultAsync(m => m.MessageId == item.MessageId);
                    if (message != null)
                    {
                        message.Status = item.Status;
                        message.DeliverTime = item.DeliverTime;
                        // _db.Messages.Update(message); // optional in EF Core
                    }
                }

                await _db.SaveChangesAsync();
            }

            return apiResponse;
        }
    }
}
