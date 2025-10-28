using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace WEB_API_EFCore_Relationships1To1.Models
{
    public class Person
    {

        public int PersonId { get; set; }

        [Required]
        public string Name { get; set; } =string.Empty;

       
        public Passport? Passport { get; set; }
    }
}
