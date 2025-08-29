using DataClasses.Models;
using DataPool.Data;
using Repositories.Interface;
namespace Repositories.Repository
{
    public class AuditRepository :Repository<AuditEntry>, IAuditRepository
    {
        public AuditRepository(AuditDbContext auditDbContext) : base(auditDbContext)
        {
        }
    }
}
