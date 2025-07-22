namespace SmsProvider.Models
{
    public class SendSmsResponseModel
    {
        public List<ResultItem> Result { get; set; }
        public int StatusCode { get; set; }
        public bool Status { get; set; }
        public string Message { get; set; }
    }
    public class ResultItem
    {
        public string DestinationNumber { get; set; }
        public long MessageId { get; set; }
        public int Status { get; set; }
    }
}
