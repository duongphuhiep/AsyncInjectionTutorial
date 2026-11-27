using Microsoft.AspNetCore.Mvc;

namespace SampleApi.AsyncInjection.Controller;

// The built-in OpenAPI document lists a POCO controller only with this attribute.
[ApiExplorerSettings(IgnoreApi = false)]
public class PaymentController(IPaymentService _paymentService, ICurrentPartnerProvider _currentPartnerProvider)
{
    [HttpGet("/payment/{partnerName}/{paymentId}")]
    public async Task<Payment> GetPaymentAsync([FromRoute] string partnerName, [FromRoute] int paymentId)
    {
        _currentPartnerProvider.ProvidePartnerName(partnerName);
        return await _paymentService.ComputeDerivedPaymentAsync(paymentId);
    }
}
