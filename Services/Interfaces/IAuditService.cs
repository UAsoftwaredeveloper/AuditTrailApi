using DataClasses.Models;
using Services.Filters;
using Services.Modals;
using System.Text.Json;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface IAuditService
    {
        Task<AuditResponse> CreateAuditAsync(AuditAction action, string userId, string entityName, JsonElement? before, JsonElement? after);
        Task<PaginatedList<AuditResponse>> GetRecentAsync(CommonFilter filter);
    }
}
