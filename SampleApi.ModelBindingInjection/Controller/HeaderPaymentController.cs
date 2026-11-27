using Microsoft.AspNetCore.Mvc;
using SampleApi.ModelBindingInjection.Requests;

namespace SampleApi.ModelBindingInjection.Controller;

// The built-in OpenAPI document lists a POCO controller only with this attribute.
[ApiExplorerSettings(IgnoreApi = false)]
public class HeaderPaymentController(IPaymentService _paymentService)
{
    [HttpGet("/header/payment/{paymentId}")]
    public Task<Payment> GetPaymentAsync(HeaderPaymentRequest request)
        => _paymentService.ComputeDerivedPaymentAsync(request.PaymentId);
}
