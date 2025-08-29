using DataClasses.Models;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace Services.Modals
{
    public class AuditChange
    {
        public string Column { get; set; }
        public string? OldValue { get; set; }   // null allowed
        public string? NewValue { get; set; }   // null allowed    }
    }
        public class AuditResponse
    {
        public long Id { get; set; }
        public AuditAction Action { get; set; }
        public string EntityName { get; set; }
        public string UserId { get; set; }
        public DateTime Timestamp { get; set; }
        public List<AuditChange> Changes { get; set; }
    }
}
