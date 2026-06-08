using System.ComponentModel.DataAnnotations;

namespace PuuMarket.ViewModel
{
    // Mudel toote redigeerimiseks
    public class ProductUpdateViewModel
    {

        public int Id { get; set; }

        [Required(ErrorMessage = "Toote nimi on kohustuslik")]
        [StringLength(100, MinimumLength = 3)]
        public string Name { get; set; }

 
        [Required(ErrorMessage = "Hind on kohustuslik")]
        [Range(0.01, 10000)]
        public decimal Price { get; set; }

     
        [Required(ErrorMessage = "Kogus on kohustuslik")]
        [Range(0, 10000)]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Kategooria on kohustuslik")]
        [StringLength(50)]
        public string Category { get; set; }
    }
}