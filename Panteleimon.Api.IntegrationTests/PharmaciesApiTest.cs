using Microsoft.EntityFrameworkCore;
using Panteleimon.Domain.Owners;
using Panteleimon.Domain.Pharmacies;
using System.Net;
using System.Text.Json;

namespace Panteleimon.IntegrationTests;

[Collection(IntegrationCollection.Name)]
public sealed class PharmaciesApiTests(IntegrationFixture fixture)
{
    [Fact]
    public async Task Post_ValidPharmacy_Returns201_AndPersistsTrimmedPharmacy()
    {
        var name = IntegrationFixture.Unique("Apteka");
        var client = fixture.CreateClient();
        const double lat = 52.2297;
        const double lon = 21.0122;


        var ownerResponse = await client.PostAsJsonAsync(
            "/api/owners", new { name = IntegrationFixture.Unique("Acme") });
        Assert.Equal(HttpStatusCode.Created, ownerResponse.StatusCode);
        var ownerId = (await ownerResponse.Content.ReadFromJsonAsync<JsonElement>())
            .GetProperty("id").GetGuid();

        var response = await client.PostAsJsonAsync(
            "/api/pharmacies",
            new { ownerId, name = $"  {name}  ", latitude = lat, longitude = lon });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var id = body.GetProperty("id").GetGuid();
        Assert.EndsWith($"/api/pharmacies/{id}", response.Headers.Location!.ToString());

        await using var db = fixture.CreateDbContext();
        var stored = await db.Pharmacies.SingleAsync<Pharmacy>(p => p.Id == PharmacyId.From(id));
        Assert.Equal(name, stored.Name);
        Assert.Equal(OwnerId.From(ownerId), stored.OwnerId);
        Assert.Equal(lat, stored.Position.Latitude);
        Assert.Equal(lon, stored.Position.Longitude);
    }
}