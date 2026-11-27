namespace SampleApi.ModelBindingInjection.Requests;

/// <summary>
/// The partner name is at the JSON path $.batch.items[*].issuer.partner.name.
/// All items must carry the same partner name.
/// </summary>
public class BodyPaymentsRequest : IPartnerRequest
{
    public PaymentBatch? Batch { get; set; }

    PartnerNameResult IPartnerRequest.PartnerName
    {
        get
        {
            string?[] names = [.. (Batch?.Items ?? []).Select(item => item.Issuer?.Partner?.Name).Distinct()];
            return names switch
            {
                [var only] when !string.IsNullOrEmpty(only) => new Found(only),
                [] or [null] or [""] => new Missing(),
                _ => new Ambiguous([.. names.OfType<string>()]),
            };
        }
    }
}

public class PaymentBatch
{
    public List<PaymentItem>? Items { get; set; }
}

public class PaymentItem
{
    public int PaymentId { get; set; }
    public Issuer? Issuer { get; set; }
}

public class Issuer
{
    public PartnerRef? Partner { get; set; }
}

public class PartnerRef
{
    public string? Name { get; set; }
}
