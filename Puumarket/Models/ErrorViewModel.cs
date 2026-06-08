namespace PuuMarket.Models
{
    // Mudel veateateid kuvamiseks
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}