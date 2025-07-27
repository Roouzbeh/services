using Microsoft.EntityFrameworkCore;
using SmsProvider.Data;
using SmsProvider.Models;
using System.Text.Json;
using static SmsProvider.Data.AppDbContext;

namespace SmsProvider.Services
{
    public class SmsService(IConfiguration configuration, AppDbContext _db, HttpClient _httpClient) : ISmsService
    {
        private readonly string? _baseUrl = configuration["MyConfig:BaseUrl"];
        private readonly string? _token = configuration["MyConfig:ApiKey"];
        private readonly string? _sourceNumber = configuration["MyConfig:SourceNumber"];

        public async Task<ReportSmsResponseModel> ReportSms(string[] messageIds)
        {
            var endPoint = "/api/v1/sms/receive/deliverystatuswithtime";
            var fullUrl = $"{_baseUrl}{endPoint}";

            var payload = new
            {
                MessageIDs = messageIds
            };
            
            JsonContent content = JsonContent.Create(payload);
              
            _httpClient.DefaultRequestHeaders.Add("X-API-KEY", _token);

            var response = await _httpClient.PostAsync(fullUrl, content);
            var responseBody = await response.Content.ReadAsStringAsync();
             
            var apiResponse = JsonSerializer.Deserialize<ReportSmsResponseModel>(responseBody,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (apiResponse?.Result != null)
            {
                foreach (var item in apiResponse.Result)
                {
                    var message = await _db.Messages.FirstOrDefaultAsync(m => m.MessageId == item.messageId);
                    if (message != null)
                    {
                        message.Status = item.status;
                        message.DeliverTime = item.deliverTime;
                    }
                }

                await _db.SaveChangesAsync();
            }

            return apiResponse;
        }

        public async Task<SendSmsResponseModel> SendSms(SendSmsModel senderModel)
        {
            var endPoint = "/api/v1/sms/send/1tn";
            var fullUrl = $"{_baseUrl}{endPoint}";

            var apiResponse = new SendSmsResponseModel();

            var contacts = await _db.Contacts.Where(m => senderModel.Id.Contains(m.Id)).ToListAsync();
            var providermodel = new SendSmsProviderModel
            {
                SourceNumber = _sourceNumber,
                Message = senderModel.Message,
                DestinationNumbers = contacts.Select(m => m.PhoneNumber).ToArray(),
            };

            if (providermodel.DestinationNumbers.Length != senderModel.Id.Count)
            {
                apiResponse.Message = "Contact not found";
                apiResponse.Status = false;
                return apiResponse;
            }
            //var json = JsonSerializer.Serialize(providermodel);
            //var content = new StringContent(json, Encoding.UTF8, "application/json");

            JsonContent content = JsonContent.Create(providermodel);

            //_httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("X-API-KEY", _token);

            var response = await _httpClient.PostAsync(fullUrl, content);
            var responseBody = await response.Content.ReadAsStringAsync();

            apiResponse = JsonSerializer.Deserialize<SendSmsResponseModel>(responseBody ,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }); 


            if (apiResponse != null && apiResponse.Result.Any())
            {
                var messages = new List<Message>();

                foreach(var result in apiResponse.Result)
                {
                    var contact = contacts.Where(c => c.PhoneNumber == result.DestinationNumber).FirstOrDefault();

                    if (contact == null)
                        continue;

                    messages.Add(new Message
                    {
                        ContactId = contact.Id,
                        MessageId = result.MessageId,
                        Content = senderModel.Message,
                        Status = result.Status,
                        ResponseContent = apiResponse.Message
                    });
                }

                await _db.Messages.AddRangeAsync(messages);

                await _db.SaveChangesAsync();
            }

            return apiResponse;
        }

        public async Task UpdateStatusSms(UpdateSmsStatusModel updateSmsStatusModel)
        {
            if (updateSmsStatusModel.Status == 2)
            {

                var message = await _db.Messages.Where(m => m.MessageId == updateSmsStatusModel.MessageId).FirstOrDefaultAsync();

                if (message == null)
                {
                    message.Status = updateSmsStatusModel.Status;
                    message.DeliverTime = updateSmsStatusModel.ReciveDate;
                    await _db.SaveChangesAsync();
                }

                //await _db.Messages
                //    .Where(m => m.MessageId == updateSmsStatusModel.MessageId)
                //    .ExecuteUpdateAsync(setters => setters
                //                                        .SetProperty(m => m.Status, updateSmsStatusModel.Status)
                //                                        .SetProperty(m => m.DeliverTime, updateSmsStatusModel.ReciveDate)
                //                                        );

            }
        }
    }
}
