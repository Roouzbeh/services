namespace SmsProvider.Models
{
    public class ReportSmsResponseModel
    {
        public List<ReportResultItem> Result { get; set; }
        public int StatusCode { get; set; }
        public bool Status { get; set; }
        public string Message { get; set; }
    }
    public class ReportResultItem
    {
        public long messageId { get; set; }
        public int status { get; set; }
        public DateTime deliverTime { get; set; }
    }
}
