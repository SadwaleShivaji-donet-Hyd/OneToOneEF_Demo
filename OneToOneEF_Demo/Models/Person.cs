using System.ComponentModel.DataAnnotations;

namespace OneToOneEF_Demo.Models
{
    public class Person
    {
        [Key]
        public int PersonId { get; set; }
        [Required]
        public string PersonName { get; set; }
        public Passport? Passport { get; set; }
    }
}
