using System.ComponentModel.DataAnnotations;

namespace SmsProvider.Models
{
    public class SendSmsModel
    {
        [Required]
        public List<int> Id { get; set; } // TODO : change name
     
        public string? SourceNumber { get; set; }
         
        [Required]
        public string Message { get; set; }

        public string? UserTag { get; set; }
    }

    public class SendSmsProviderModel
    {
        
        public string SourceNumber { get; set; }

        [Required]
        public string[] DestinationNumbers { get; set; }

        [Required]
        public string Message { get; set; }

        public string? UserTag { get; set; }

    }
}

