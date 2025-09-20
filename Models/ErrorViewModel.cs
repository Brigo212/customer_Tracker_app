using CustomerTrackerApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomerTrackerApp.Models
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
