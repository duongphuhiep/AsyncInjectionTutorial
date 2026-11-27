using Microsoft.AspNetCore.Mvc;

namespace SampleApi.ModelBindingInjection.Requests;

public class RoutePaymentRequest : IPartnerRequest
{
    [FromRoute(Name = "partnerName")]
    public string? RawPartnerName { get; set; }

    [FromRoute]
    public int PaymentId { get; set; }

    PartnerNameResult IPartnerRequest.PartnerName =>
        string.IsNullOrEmpty(RawPartnerName) ? new Missing() : new Found(RawPartnerName);
}
