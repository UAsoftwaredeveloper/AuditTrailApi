using Services.Utils;
using System.Text.Json;
using Xunit;

public class ObjectDiffUtilTests
{
    [Fact]
    public void Diff_Finds_Changes_Between_Objects()
    {
        var before = JsonDocument.Parse("{ \"id\":1, \"name\":\"A\", \"price\":100 }").RootElement;
        var after = JsonDocument.Parse("{ \"id\":1, \"name\":\"B\", \"price\":100 }").RootElement;

        var changes = ObjectDiffUtil.Diff(before, after);

        Assert.Single(changes);
        Assert.Equal("name", changes[0].Column, ignoreCase: true);
        Assert.Equal("A", changes[0].OldValue);
        Assert.Equal("B", changes[0].NewValue);
    }
}
