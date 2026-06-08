namespace PuuMarket.ViewModel
{
    // Mudel töötaja üksikasjade kuvamiseks
    public class WorkerDetailsViewModel
    {
        public int Id { get; set; }

        public string FirstMidName { get; set; }

        public string LastName { get; set; }

        public string Position { get; set; }

        public decimal Salary { get; set; }

        public DateTime HireDate { get; set; }

        public string PhoneNumber { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}