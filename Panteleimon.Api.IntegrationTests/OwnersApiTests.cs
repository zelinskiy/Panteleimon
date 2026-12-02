using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Panteleimon.Domain.Owners;
using Xunit;

namespace Panteleimon.IntegrationTests;

[Collection(IntegrationCollection.Name)]
public sealed class OwnersApiTests(IntegrationFixture fixture)
{
    [Fact]
    public async Task Post_ValidOwner_Returns201_AndPersistsTrimmedOwner()
    {
        var name = IntegrationFixture.Unique("Acme");
        var client = fixture.CreateClient();

        var response = await client.PostAsJsonAsync("/api/owners", new { name = $"  {name}  " });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var id = body.GetProperty("id").GetGuid();
        Assert.EndsWith($"/api/owners/{id}", response.Headers.Location!.ToString());

        await using var db = fixture.CreateDbContext();
        var stored = await db.Owners.SingleAsync(o => o.Id == OwnerId.From(id));
        Assert.Equal(name, stored.Name);
    }
}