using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataClasses.Models
{
    public class AuditEntry
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
        [Required]
        public string EntityName { get; set; }

        [Required]
        public AuditAction Action { get; set; }

        [Required]
        public string UserId { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        [Required]
        [Column(TypeName = "nvarchar(max)")]        // JSON string containing the array of changes. Stored as text for generality.
        public string ChangesJson { get; set; }

        [Column(TypeName = "nvarchar(max)")]        // JSON string containing the array of changes. Stored as text for generality.
        // Optional raw object snapshots
        public string BeforeJson { get; set; }
        [Column(TypeName = "nvarchar(max)")]        // JSON string containing the array of changes. Stored as text for generality.
        public string AfterJson { get; set; }
    }
}
