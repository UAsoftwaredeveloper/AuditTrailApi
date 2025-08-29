using AuditTrailApi.Data;
using AuditTrailApi.Repositories;
using AuditTrailApi.Services;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using Xunit;

public class AuditServiceTests
{
    private AuditDbContext CreateInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<AuditDbContext>()
            .UseInMemoryDatabase(databaseName: System.Guid.NewGuid().ToString())
            .Options;
        return new AuditDbContext(options);
    }

    [Fact]
    public async System.Threading.Tasks.Task CreateAuditAsync_Saves_AuditEntry_For_Update()
    {
        var db = CreateInMemoryDb();
        var repo = new AuditRepository(db);
        var service = new AuditService(repo);

        var before = JObject.Parse("{ \"id\":1, \"name\":\"Old\" }");
        var after = JObject.Parse("{ \"id\":1, \"name\":\"New\" }");
        var response = await service.CreateAuditAsync(AuditTrailApi.Models.AuditAction.Updated, "test-user", "Product", before, after);

        Assert.NotNull(response);
        Assert.Single(response.Changes);
        Assert.Equal("name", response.Changes[0].Column);
    }
}
