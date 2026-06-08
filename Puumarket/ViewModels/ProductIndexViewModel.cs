namespace PuuMarket.ViewModel
{
    // Mudel toodete nimekirja kuvamiseks
    public class ProductIndexViewModel
    {

        public int Id { get; set; }

        public string Name { get; set; }

        public decimal Price { get; set; }
 
        public int Quantity { get; set; }

        public string Category { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}