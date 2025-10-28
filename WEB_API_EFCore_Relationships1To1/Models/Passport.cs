using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace WEB_API_EFCore_Relationships1To1.Models
{
    public class Passport
    {

        [Key]
        public int PersonId {  get; set; }


        [Required]
        public string? PassportNumber {  get; set; }

        public DateTime IssueDate {  get; set; }

        [Required]
        public DateTime? ExpiryDate {  get; set; }

        [JsonIgnore]
        public Person? Person { get; set; }


    }
}
