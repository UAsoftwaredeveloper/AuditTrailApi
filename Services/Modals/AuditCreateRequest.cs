using DataClasses.Models;
using System.Text.Json;

namespace Services.Modals
{
    public class AuditCreateRequest
    {
        public AuditAction Action { get; set; }
        public string EntityName { get; set; }

        // Accept arbitrary JSON objects
        public JsonElement Before { get; set; }
        public JsonElement After { get; set; }
    }
}
