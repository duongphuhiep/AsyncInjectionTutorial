using Microsoft.AspNetCore.Mvc;
using SampleApi.ModelBindingInjection.Requests;

namespace SampleApi.ModelBindingInjection.Controller;

// The built-in OpenAPI document lists a POCO controller only with this attribute.
[ApiExplorerSettings(IgnoreApi = false)]
public class RoutePaymentController(IPaymentService _paymentService)
{
    // PartnerNameFilter provides the partner name: the action does not call ProvidePartnerName.
    [HttpGet("/route/payment/{partnerName}/{paymentId}")]
    public Task<Payment> GetPaymentAsync(RoutePaymentRequest request)
        => _paymentService.ComputeDerivedPaymentAsync(request.PaymentId);
}
