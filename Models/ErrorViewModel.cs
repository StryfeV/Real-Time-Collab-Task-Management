namespace Course_Management_System.Models
{
    // ViewModel for Error Handling
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
