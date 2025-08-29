using DataClasses.Models;
using Microsoft.EntityFrameworkCore;
using Repositories.Interface;
using Services.Extensions;
using Services.Filters;
using Services.Interfaces;
using Services.Modals;
using Services.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace Services.Services
{
    public class AuditService : IAuditService
    {
        private readonly IAuditRepository _repo;
        private JsonSerializerOptions JsonSerializerOptions = new JsonSerializerOptions
        {
            DefaultBufferSize = int.MaxValue,
            MaxDepth = int.MaxValue,
            PropertyNameCaseInsensitive = true,
        };

        public AuditService(IAuditRepository repo) { _repo = repo; }

        public async Task<AuditResponse> CreateAuditAsync(
            AuditAction action,
            string userId,
            string entityName,
            JsonElement? before,
            JsonElement? after)
        {
            List<AuditChange> changes;

            switch (action)
            {
                case AuditAction.Created:
                    // Consider all non-null fields in `after` as new columns
                    changes = ObjectDiffUtil.Diff(default(JsonElement?), after);
                    break;

                case AuditAction.Deleted:
                    // All fields from `before` as old values
                    changes = ObjectDiffUtil.Diff(before, default(JsonElement?));
                    break;

                case AuditAction.Updated:
                default:
                    changes = ObjectDiffUtil.Diff(before, after)
                        .Where(c => c.OldValue != null || c.NewValue != null)
                        .Where(c => !Equals(c.OldValue?.ToString(), c.NewValue?.ToString()))
                        .ToList();
                    break;
            }

            var entry = new AuditEntry
            {
                EntityName = entityName,
                Action = action,
                UserId = userId,
                Timestamp = DateTime.UtcNow,
                ChangesJson = JsonSerializer.Serialize(changes),

                // ✅ Safe JSON serialization
                BeforeJson = before.HasValue && before.Value.ValueKind != JsonValueKind.Undefined
                    ? before.Value.ToString()
                    : null,

                AfterJson = after.HasValue && after.Value.ValueKind != JsonValueKind.Undefined
                    ? after.Value.ToString()
                    : null
            };

            var created = await _repo.Insert(entry);
            return new AuditResponse
            {
                Id = created.Id,
                Action = created.Action,
                EntityName = created.EntityName,
                UserId = created.UserId,
                Timestamp = created.Timestamp,
                Changes = changes
            };
        }

        public async Task<PaginatedList<AuditResponse>> GetRecentAsync(CommonFilter filter)
        {
            var query = _repo.GetAll(deleted: false)
                .WhereIf(
                    !string.IsNullOrWhiteSpace(filter.Query),
                    x => EF.Functions.Like(x.EntityName, $"%{filter.Query}%")
                          || EF.Functions.Like(x.UserId, $"%{filter.Query}%")
                )
                .OrderByDescending(x => x.Timestamp) // Sort by latest first
                .Select(i => new AuditResponse
                {
                    Id = i.Id,
                    Action = i.Action,
                    EntityName = i.EntityName,
                    UserId = i.UserId,
                    Timestamp = i.Timestamp,
                    Changes = !string.IsNullOrWhiteSpace(i.ChangesJson)
                        ? JsonSerializer.Deserialize<List<AuditChange>>(i.ChangesJson,JsonSerializerOptions)
                        : new List<AuditChange>()
                });

            // Paginate using the extension method
            return await Task.FromResult(new PaginatedList<AuditResponse>(query,filter.PageSize,filter.PageNumber));
        }
    }
}
