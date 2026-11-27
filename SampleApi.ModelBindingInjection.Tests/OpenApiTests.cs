using System.Text.Json;

namespace SampleApi.ModelBindingInjection.Tests;

public class OpenApiTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task DocumentListsTheThreeEndpointsWithNoFakePartnerNameField()
    {
        var json = await factory.CreateClient().GetStringAsync("/openapi/v1.json", TestContext.Current.CancellationToken);
        using var document = JsonDocument.Parse(json);
        var paths = document.RootElement.GetProperty("paths");

        Assert.True(paths.TryGetProperty("/route/payment/{partnerName}/{paymentId}", out _));
        Assert.True(paths.TryGetProperty("/header/payment/{paymentId}", out _));
        Assert.True(paths.TryGetProperty("/body/payments", out _));

        // The explicit IPartnerRequest.PartnerName must not leak into the document.
        Assert.DoesNotContain("PartnerName.Value", json);
        var bodySchema = document.RootElement.GetProperty("components").GetProperty("schemas").GetProperty("BodyPaymentsRequest");
        Assert.False(bodySchema.GetProperty("properties").TryGetProperty("partnerName", out _));
    }
}
