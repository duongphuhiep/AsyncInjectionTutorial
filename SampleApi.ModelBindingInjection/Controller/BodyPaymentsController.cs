using Microsoft.AspNetCore.Mvc;
using SampleApi.ModelBindingInjection.Requests;

namespace SampleApi.ModelBindingInjection.Controller;

// The built-in OpenAPI document lists a POCO controller only with this attribute.
[ApiExplorerSettings(IgnoreApi = false)]
public class BodyPaymentsController(IPaymentService _paymentService)
{
    [HttpPost("/body/payments")]
    public async Task<Payment[]> GetPaymentsAsync([FromBody] BodyPaymentsRequest request)
    {
        var payments = new List<Payment>();
        foreach (var item in request.Batch?.Items ?? [])
        {
            payments.Add(await _paymentService.ComputeDerivedPaymentAsync(item.PaymentId));
        }
        return [.. payments];
    }
}
