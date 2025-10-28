using Microsoft.VisualBasic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OneToOneEF_Demo.Models
{
    public class Passport
    {
        [ForeignKey("Person")]
        public int PersonId { get; set; }
        [Key]
        public int PassportNumber { get; set; }
        public DateTime IssuedDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public Person? Person { get; set; }
    }
}
