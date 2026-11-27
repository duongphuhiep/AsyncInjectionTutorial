using Microsoft.AspNetCore.Mvc;

namespace SampleApi.ManualInjection.Controller;

// The built-in OpenAPI document lists a POCO controller only with this attribute.
[ApiExplorerSettings(IgnoreApi = false)]
public class PaymentController(IPaymentRepositoryFactory _partnerRepositoryFactory)
{
    [HttpGet("/payment/{partnerName}/{paymentId}")]
    public async Task<Payment> GetPaymentAsync([FromRoute] string partnerName, [FromRoute] int paymentId)
    {
        var paymentRepository = await _partnerRepositoryFactory.CreateAsync(partnerName);
        var paymentService = new PaymentService(paymentRepository);
        return await paymentService.ComputeDerivedPaymentAsync(paymentId);
    }
}