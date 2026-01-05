using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BugTracker.Models
{
    public class Bug
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        public BugSeverity Severity { get; set; }

        public BugStatus Status { get; set; } = BugStatus.Open;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? ResolvedDate { get; set; }

        // Relationships
        [Required]
        public string ReporterId { get; set; } = string.Empty;
        
        [ForeignKey("ReporterId")]
        public virtual ApplicationUser? Reporter { get; set; }

        public string? AssigneeId { get; set; }

        [ForeignKey("AssigneeId")]
        public virtual ApplicationUser? Assignee { get; set; }
    }
}
