namespace SampleApi.ModelBindingInjection.Tests;

public class HeaderEndpointTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task PartnerNameInTheHeader()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Partner-Name", "helloexo");

        var payment = await client.GetFromJsonAsync<Payment>("/header/payment/1", TestContext.Current.CancellationToken);

        Assert.Equal(501, payment!.Amount);
    }

    [Fact]
    public async Task NoHeaderGives400()
    {
        var response = await factory.CreateClient().GetAsync("/header/payment/1", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("partnerName is missing", await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }
}
