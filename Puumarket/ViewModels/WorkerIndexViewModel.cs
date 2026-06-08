namespace PuuMarket.ViewModel
{
    public class WorkerIndexViewModel
    {
        public int Id { get; set; }

        public string FirstMidName { get; set; }

        public string LastName { get; set; }

        public string Position { get; set; }

        public decimal Salary { get; set; }

        public DateTime HireDate { get; set; }

        public string PhoneNumber { get; set; }

        public string FullName => $"{LastName}, {FirstMidName}";
    }
}