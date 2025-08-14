// ErrorViewModel.cs
namespace ThirdTask.Models
{
    public class ErrorViewModel
    {
        // Unique identifier for the request 
        public string? RequestId { get; set; }

        // Indicates whether the RequestId is available
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
