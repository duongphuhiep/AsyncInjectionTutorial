using Microsoft.AspNetCore.Mvc;

namespace SampleApi.ModelBindingInjection.Requests;

public class HeaderPaymentRequest : IPartnerRequest
{
    [FromRoute]
    public int PaymentId { get; set; }

    [FromHeader(Name = "X-Partner-Name")]
    public string? RawPartnerName { get; set; }

    PartnerNameResult IPartnerRequest.PartnerName =>
        string.IsNullOrEmpty(RawPartnerName) ? new Missing() : new Found(RawPartnerName);
}
