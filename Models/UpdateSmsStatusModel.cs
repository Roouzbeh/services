namespace SmsProvider.Models
{
    public class UpdateSmsStatusModel
    {
        public DateTime ReciveDate { get; set; }

        public int Status { get; set; }

        public long MessageId { get; set; }

        public string ErrorCode { get; set; }

        public DateTime DateTime { get; set; }

    }
}
