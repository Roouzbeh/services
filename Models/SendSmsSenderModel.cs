using System.ComponentModel.DataAnnotations;

namespace SmsProvider.Models
{
    public class SendSmsSenderModel
    {
        [Required]
        public string SourceNumber { get; set; }

        [Required]
        public List<string> DestinationNumbers { get; set; }

        [Required]
        public string Message { get; set; }

        public string? UserTag { get; set; }
    }
}
