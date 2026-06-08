using System.ComponentModel.DataAnnotations;

namespace PuuMarket.ViewModel
{
    // Mudel töötaja redigeerimiseks
    public class WorkerUpdateViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Eesnimi on kohustuslik")]
        [StringLength(50)]
        public string FirstMidName { get; set; }

        [Required(ErrorMessage = "Perekonnanimi on kohustuslik")]
        [StringLength(50)]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Positsioon on kohustuslik")]
        [StringLength(100)]
        public string Position { get; set; }

        [Required(ErrorMessage = "Palk on kohustuslik")]
        [Range(0, 100000)]
        public decimal Salary { get; set; }

        [Required(ErrorMessage = "Palkamise kuupäev on kohustuslik")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime HireDate { get; set; }

        [Required(ErrorMessage = "Telefoninumber on kohustuslik")]
        [StringLength(20)]
        public string PhoneNumber { get; set; }
    }
}