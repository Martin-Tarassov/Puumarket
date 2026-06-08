using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PuuMarket.Models
{
    // Töötaja mudel - esindab üht töötajat andmebaasis
    public class Worker
    {
        public int Id { get; set; }

        [Column("FirstName")]
        public string FirstMidName { get; set; }

        public string LastName { get; set; }
        public string Position { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Salary { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime HireDate { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}