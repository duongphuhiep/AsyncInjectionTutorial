namespace SampleApi.ModelBindingInjection.Tests;

public class RouteEndpointTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Theory]
    [InlineData("helloexo", 1, 501)]
    [InlineData("yesncf", 1, 101)]
    public async Task PartnerNameInTheRoute(string partnerName, int paymentId, decimal expectedAmount)
    {
        var payment = await factory.CreateClient().GetFromJsonAsync<Payment>(
            $"/route/payment/{partnerName}/{paymentId}", TestContext.Current.CancellationToken);

        Assert.Equal(paymentId, payment!.Id);
        Assert.Equal(expectedAmount, payment.Amount);
    }
}
