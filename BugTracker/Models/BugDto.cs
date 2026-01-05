using BugTracker.Models;
using System.ComponentModel.DataAnnotations;

namespace BugTracker.Models
{
    public class BugDto
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        public BugSeverity Severity { get; set; }
        
        public BugStatus Status { get; set; }
        
        public string? AssigneeId { get; set; }
    }
}
