namespace SampleApi.ModelBindingInjection.Tests;

public class BodyEndpointTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private static object Item(int paymentId, string? partnerName) =>
        new { paymentId, issuer = new { partner = new { name = partnerName } } };

    private static object Body(params object[] items) => new { batch = new { items } };

    private Task<HttpResponseMessage> PostAsync(object body) =>
        factory.CreateClient().PostAsJsonAsync("/body/payments", body, TestContext.Current.CancellationToken);

    [Fact]
    public async Task SamePartnerNameInEachItem()
    {
        var response = await PostAsync(Body(Item(1, "helloexo"), Item(2, "helloexo")));

        response.EnsureSuccessStatusCode();
        var payments = await response.Content.ReadFromJsonAsync<Payment[]>(TestContext.Current.CancellationToken);
        Assert.Equal([501m, 601m], payments!.Select(p => p.Amount));
    }

    [Fact]
    public async Task DifferentPartnerNamesGive400()
    {
        var response = await PostAsync(Body(Item(1, "helloexo"), Item(2, "yesncf")));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("partnerName is ambiguous", await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task OneItemWithNoPartnerNameIsAmbiguous()
    {
        var response = await PostAsync(Body(Item(1, "helloexo"), Item(2, null)));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("partnerName is ambiguous", await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task NoPartnerNameGives400()
    {
        var response = await PostAsync(Body(Item(1, null)));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("partnerName is missing", await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task UnknownPartnerNameGives500()
    {
        var response = await PostAsync(Body(Item(1, "unknown-partner")));

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
    }
}
