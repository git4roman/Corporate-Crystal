namespace CorporateERP.Models
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
        // Custom additions
        public string Title { get; set; }
        public string Message { get; set; }

        public string ReturnUrl { get; set; } = "/Dashboard";
    }
}
